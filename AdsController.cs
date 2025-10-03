// Decompiled with JetBrains decompiler
// Type: AdsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using SMSeries.Publishing;
using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class AdsController : MonoBehaviour
{
  public const int InterstialShowRate = 4;
  private float interstitialAdTimer;
  private long initialInterstitialInterval = 300;
  private long defaultInterstitialInterval = 1200;
  private bool initialDurationElapsed;
  public bool eligibleForInterstitial;
  public static AdsController Instance;
  private int playerId;
  public AdMobController adMobRewardsController;
  public AdMobInterstitialsController adMobInterstitialsController;
  private static bool? isInitialized;
  private Coroutine adReloadCoroutine;
  private float _lastAdReloadTime = -10f;
  private const float AdReloadDebounceSeconds = 1f;
  public const string HAS_ACCEPTED_TARGETTED_ADS = "hasacceptedtargetedadsnew";
  private const float reloadIntervalSeconds = 2400f;

  public bool DisableInterstitialAds { get; set; }

  public int InterstitialAdsShown { get; set; }

  public long InterstitialAdInterval
  {
    get
    {
      return !this.initialDurationElapsed ? this.initialInterstitialInterval : this.defaultInterstitialInterval;
    }
  }

  public RewardAdsConfig RewardAdsConfig { get; set; } = new RewardAdsConfig();

  public bool AdInProgress { get; set; }

  public void Awake()
  {
    if ((UnityEngine.Object) AdsController.Instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      AdsController.Instance = this;
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  public void Start()
  {
    this.adMobRewardsController = this.GetComponent<AdMobController>();
    this.adMobInterstitialsController = this.GetComponent<AdMobInterstitialsController>();
  }

  private void StartAdReloadTimer()
  {
    if (this.adReloadCoroutine != null)
      this.StopCoroutine(this.adReloadCoroutine);
    this.adReloadCoroutine = this.StartCoroutine(this.AdReloadRoutine());
  }

  private IEnumerator AdReloadRoutine()
  {
    while (true)
    {
      do
      {
        yield return (object) new WaitForSeconds(2400f);
        if ((UnityEngine.Object) this.adMobRewardsController != (UnityEngine.Object) null)
          this.adMobRewardsController.PreloadRewardAd();
      }
      while (CustomerDataController.Instance.IsEnhancedEditionUser || !((UnityEngine.Object) this.adMobInterstitialsController != (UnityEngine.Object) null));
      this.adMobInterstitialsController.LoadInterstitialAd();
    }
  }

  private void InitializeGoogleMobileAds()
  {
    if (AdsController.isInitialized.HasValue)
      return;
    MobileAds.SetiOSAppPauseOnBackground(true);
    MobileAds.RaiseAdEventsOnUnityMainThread = true;
    AdsController.isInitialized = new bool?(false);
    PlayerPrefs.SetString("analyticsAcquireInterstitialAdvert", Guid.NewGuid().ToString());
    MobileAds.Initialize((Action<InitializationStatus>) (initStatus =>
    {
      if (initStatus == null)
      {
        Debug.LogError((object) "##ADMOB Initialization failed.");
        AdsController.isInitialized = new bool?();
      }
      else
      {
        AdsController.isInitialized = new bool?(true);
        this.adMobRewardsController.PreloadRewardAd();
        this.adMobInterstitialsController.LoadInterstitialAd();
      }
    }));
  }

  public void SetTestDevice()
  {
  }

  public bool ShouldShowInterstitial()
  {
    int num = PlayerPrefs.GetInt("sessions", 0);
    if (this.DisableInterstitialAds)
      return false;
    if (!this.eligibleForInterstitial)
    {
      CrashReportLogging.Log($"ShouldShowInterstitial - User's Not Eligible. Time Not Elapsed ({$"{this.interstitialAdTimer}/{this.InterstitialAdInterval}"})");
      return false;
    }
    if (num <= 0)
    {
      CrashReportLogging.Log("ShouldShowInterstitial - User's 1st Session");
      return false;
    }
    if (CustomerDataController.Instance.IsEnhancedEditionUser)
    {
      CrashReportLogging.Log("ShouldShowInterstitial - Ad Free/VIP User");
      return false;
    }
    if (App.instance.matchdayBoost == null || !App.instance.matchdayBoost.PlayerBoostedThisMatchday)
      return true;
    CrashReportLogging.Log("ShouldShowInterstitial - User Applied Matchday Player Boost");
    return false;
  }

  public RewardVideoType RandomisedFreePackVideoReward()
  {
    float num = UnityEngine.Random.value;
    bool ultimateEditionUser = CustomerDataController.Instance.IsUltimateEditionUser;
    return (double) num > 0.5 ? (!ultimateEditionUser ? RewardVideoType.FreePackRewardVideoCash : RewardVideoType.DoubleFreePackRewardVideoCash) : ((double) num > 0.25 ? (!ultimateEditionUser ? RewardVideoType.FreePackRewardVideoBoosts : RewardVideoType.DoubleFreePackRewardVideoBoosts) : ((double) num > 0.1 ? (!ultimateEditionUser ? RewardVideoType.FreePackRewardVideoCreditsOne : RewardVideoType.DoubleFreePackRewardVideoCreditsOne) : (!ultimateEditionUser ? RewardVideoType.FreePackRewardVideoCreditsTwo : RewardVideoType.DoubleFreePackRewardVideoCreditsTwo)));
  }

  public void ShowRewardVideoPlacementRandomReward()
  {
    this.adMobRewardsController.ShowAd(this.RandomisedFreePackVideoReward());
  }

  public void ShowRewardVideo(RewardVideoType rewardType, int playerID = -1)
  {
    if ((UnityEngine.Object) this.adMobRewardsController == (UnityEngine.Object) null)
      return;
    this.adMobRewardsController.ShowAd(rewardType, playerID);
  }

  private void OnConsentInfoUpdated(FormError consentError)
  {
    if (consentError != null)
      UnityEngine.Debug.LogError((object) $"OnConsentInfoUpdated() - {consentError.ErrorCode}, {consentError.Message}");
    else
      ConsentForm.LoadAndShowConsentFormIfRequired((Action<FormError>) (formError =>
      {
        if (formError != null)
          UnityEngine.Debug.LogError((object) $"LoadAndShowConsentFormIfRequired() - {formError.ErrorCode}, {formError.Message}");
        else if (ConsentInformation.ConsentStatus == ConsentStatus.Obtained)
          this.ProcessAdConsent(true);
        else
          this.ProcessAdConsent(false);
      }));
  }

  public void ShowInterstitial()
  {
    this.adMobInterstitialsController.ShowInterstitialAd();
    this.eligibleForInterstitial = false;
    this.interstitialAdTimer = 0.0f;
  }

  private void Update() => this.UpdateInterstitialTimer();

  private void UpdateInterstitialTimer()
  {
    this.interstitialAdTimer += Time.deltaTime;
    if ((double) this.interstitialAdTimer <= (double) this.InterstitialAdInterval)
      return;
    if (!this.initialDurationElapsed)
      this.initialDurationElapsed = true;
    this.eligibleForInterstitial = true;
  }

  public void SetBaseAdValues()
  {
    this.interstitialAdTimer = 0.0f;
    this.initialDurationElapsed = false;
    this.eligibleForInterstitial = false;
    this.InterstitialAdsShown = 0;
    this.DisableInterstitialAds = false;
    this.AdInProgress = false;
  }

  public void Init()
  {
    this.SetBaseAdValues();
    if (RemoteConfig.GetValue(RemoteKeys.RaiseAdEventsOnMainThread, false))
      MobileAds.RaiseAdEventsOnUnityMainThread = true;
    this.CheckCurrentConsentTracking();
    this.initialInterstitialInterval = RemoteConfig.GetValue(RemoteKeys.InitialInterstitialInterval, 300L);
    this.defaultInterstitialInterval = RemoteConfig.GetValue(RemoteKeys.DefaultInterstitialInterval, 1200L);
  }

  private void CheckCurrentConsentTracking() => this.ShowGoogleConsentTracking();

  private void ProcessAdConsent(bool hasConsent)
  {
  }

  private void ShowGoogleConsentTracking()
  {
  }

  private void OnApplicationFocus(bool hasFocus)
  {
  }

  private void ReloadAllAdsIfNeeded()
  {
    if ((double) Time.realtimeSinceStartup - (double) this._lastAdReloadTime < 2400.0)
      return;
    this.adMobRewardsController?.PreloadRewardAd();
    this.adMobInterstitialsController?.LoadInterstitialAd();
    this._lastAdReloadTime = Time.realtimeSinceStartup;
  }

  public void ToggleAdInspector()
  {
    MobileAds.OpenAdInspector((Action<AdInspectorError>) (error => { }));
  }
}
