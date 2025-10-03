// Decompiled with JetBrains decompiler
// Type: AdMobController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using GoogleMobileAds.Api;
using Singular;
using SMSeries.Publishing;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AdMobController : MonoBehaviour
{
  private const string AdUnitId = "unused";
  private Dictionary<RewardVideoType, RewardedAd> rewardedAdsDict = new Dictionary<RewardVideoType, RewardedAd>();
  public static Action<Facility> OnReduceFacilityUpgradeTime;
  public static System.Action OnRewardAdWatched;
  public static System.Action OnScoutReportAdWatched;
  public static System.Action OnPreMatchBoostAdWatched;
  public static Action<int> OnGiveBoostCallback;
  public static System.Action PreseasonRefereshAdWatched;
  private RewardVideoType currentRewardVideoType;
  private RewardedAd currentAdShown;
  public AdRewardsManager adRewardsManager = new AdRewardsManager();

  public static AdMobController Instance { get; private set; }

  public RewardAdsConfig RewardAdsConfig { get; set; } = new RewardAdsConfig();

  public bool AdsLimitEnabled => this.RewardAdsConfig.Enabled;

  public int AdsWatched
  {
    get
    {
      return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.RewardAdsWatched;
    }
    private set
    {
      ++CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.RewardAdsWatched;
    }
  }

  public int AdsLimit => this.RewardAdsConfig.AdLimit;

  public int AdsRemaining => this.AdsLimit - this.AdsWatched;

  public bool RewardAdLimitReached => this.AdsWatched >= this.AdsLimit;

  private void Awake()
  {
    if ((UnityEngine.Object) AdMobController.Instance != (UnityEngine.Object) null && (UnityEngine.Object) AdMobController.Instance != (UnityEngine.Object) this)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
    else
    {
      AdMobController.Instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    }
  }

  private void Start()
  {
    this.RewardAdsConfig = RemoteConfig.GetJSON<RewardAdsConfig>(RemoteKeys.RewardAdsConfig, "{\"Enabled\":false,\"AdLimit\":0}");
    this.adRewardsManager = this.GetComponent<AdRewardsManager>();
  }

  public void PreloadRewardAd() => this.LoadRewardedAd(RewardVideoType.None);

  private void LoadRewardedAd(RewardVideoType type, System.Action successAction = null)
  {
    string adUnitId = type.GetAdUnitId();
    if (adUnitId == null)
      return;
    AdsController.Instance.AdInProgress = false;
    AdRequest adRequest = new AdRequest();
    ServerSideVerificationOptions options = new ServerSideVerificationOptions();
    string curUserId = CustomerDataController.Instance.GetCurUserID();
    string str = curUserId;
    options.UserId = curUserId;
    options.CustomData = str;
    RewardedAd.Load(adUnitId, adRequest, (Action<RewardedAd, LoadAdError>) ((ad, error) =>
    {
      if (error != null || ad == null)
        return;
      this.rewardedAdsDict[type] = ad;
      this.RegisterEventHandlers(ad, type);
      ad.SetServerSideVerificationOptions(options);
      System.Action action = successAction;
      if (action == null)
        return;
      action();
    }));
  }

  public void ShowAd(RewardVideoType type, int playerID = -1)
  {
    int num = this.CanShowADChecks(type) ? 1 : 0;
    CrashReportLogging.LogToConsole($"###ADMOBShowRewardVideo(). Called, with the values, RewardType --> {type.ToString()}  playerID --> {playerID.ToString()}");
    if (num == 0)
    {
      this.AttemptToReloadAd(type, playerID);
    }
    else
    {
      RewardedAd rewardedAd = this.rewardedAdsDict[type];
      this.currentAdShown = rewardedAd;
      this.currentRewardVideoType = type;
      if (playerID != -1)
      {
        if ((UnityEngine.Object) this.adRewardsManager == (UnityEngine.Object) null)
          this.adRewardsManager = new AdRewardsManager();
        this.adRewardsManager.playerId = playerID;
      }
      AdsController.Instance.AdInProgress = true;
      rewardedAd.Show((Action<GoogleMobileAds.Api.Reward>) (reward =>
      {
        this.TrackRewardAdWatched();
        this.GiveRewardedAdReward(type);
        AdsController.Instance.AdInProgress = false;
      }));
    }
  }

  private void AttemptToReloadAd(RewardVideoType type, int playerID)
  {
    this.LoadRewardedAd(type);
    this.StartCoroutine(this.TryShowAdAfterLoad(type, playerID));
  }

  private IEnumerator TryShowAdAfterLoad(RewardVideoType type, int playerID)
  {
    float timeout = 3f;
    float timer = 0.0f;
    while ((double) timer < (double) timeout)
    {
      yield return (object) null;
      timer += Time.unscaledDeltaTime;
      if (this.rewardedAdsDict.ContainsKey(type) && this.rewardedAdsDict[type].CanShowAd())
      {
        this.ShowAd(type, playerID);
        yield break;
      }
    }
    Helpers.ShowToast(Translation.GetText("reward-ad-failed-msg"));
  }

  private bool CanShowADChecks(RewardVideoType type)
  {
    if (this.AdsLimitEnabled && this.RewardAdLimitReached)
    {
      Helpers.ShowToast(Translation.GetText("daily-rewardlimit-toast"));
      return false;
    }
    if (this.rewardedAdsDict.ContainsKey(type) && this.rewardedAdsDict[type].CanShowAd())
      return true;
    this.rewardedAdsDict.ContainsKey(type);
    return false;
  }

  private void GiveRewardedAdReward(RewardVideoType type)
  {
    CrashReportLogging.Log("AdsController Giving reward for " + type.ToString());
    this.adRewardsManager.GiveRewardForVideo(type);
    ++this.AdsWatched;
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
    Save.SaveData();
    System.Action onRewardAdWatched = AdMobController.OnRewardAdWatched;
    if (onRewardAdWatched == null)
      return;
    onRewardAdWatched();
  }

  private void TrackRewardAdWatched()
  {
    AnalyticsController.LogEvent("adRewardWatched", SKAdNetworkController.Instance.IsAbleToTrack());
  }

  private void RegisterEventHandlers(RewardedAd ad, RewardVideoType type)
  {
    ad.OnAdFullScreenContentClosed += (System.Action) (() =>
    {
      this.LoadRewardedAd(type);
      AudioController.Instance.ChangeStateForAdvert(false);
    });
    ad.OnAdFullScreenContentFailed += (Action<AdError>) (error =>
    {
      AnalyticsController.LogEvent("adReward_failed");
      this.LoadRewardedAd(type);
      AudioController.Instance.ChangeStateForAdvert(false);
    });
    ad.OnAdPaid += new Action<AdValue>(this.HandleAdPaidEvent);
    ad.OnAdImpressionRecorded += (System.Action) (() => { });
    ad.OnAdClicked += (System.Action) (() => { });
    ad.OnAdFullScreenContentOpened += (System.Action) (() => AudioController.Instance.ChangeStateForAdvert(true));
  }

  public bool IsVideoAvailable(RewardVideoType type)
  {
    return (!this.AdsLimitEnabled || !this.RewardAdLimitReached) && this.rewardedAdsDict.ContainsKey(type) && this.rewardedAdsDict[type] != null && this.rewardedAdsDict[type].CanShowAd();
  }

  public void HandleAdPaidEvent(AdValue adValue)
  {
    long num = adValue.Value;
    string currencyCode = adValue.CurrencyCode;
    int precision = (int) adValue.Precision;
    double revenue = (double) adValue.Value / 1000000.0;
    ResponseInfo responseInfo = this.currentAdShown.GetResponseInfo();
    responseInfo.GetResponseId();
    AdapterResponseInfo adapterResponseInfo = responseInfo.GetLoadedAdapterResponseInfo();
    string adSourceName = adapterResponseInfo.AdSourceName;
    string sourceInstanceId = adapterResponseInfo.AdSourceInstanceId;
    string sourceInstanceName = adapterResponseInfo.AdSourceInstanceName;
    SingularSDK.AdRevenue(new SingularAdData(adSourceName, currencyCode, revenue).WithAdUnitId(sourceInstanceId).WithAdUnitName(sourceInstanceName).WithNetworkName(adSourceName).WithAdPlacmentName(this.currentRewardVideoType.ToString()).WithAdType("reward"));
  }
}
