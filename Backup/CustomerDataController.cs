// Decompiled with JetBrains decompiler
// Type: CustomerDataController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SMSeries.Publishing.NewsFeed;
using SMSeries.Publishing.PromoEvents;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public class CustomerDataController : MonoBehaviour
{
  private Coroutine claimObjectivesSaveRoutine;
  private List<string> objectivesToSave = new List<string>();
  public static System.Action OnCreditBalanceChanged;
  public static System.Action OnBoostsBalanceChanged;
  public static System.Action OnCashTokenBalanceChanged;
  public static System.Action OnManagerTraitBalanceChanged;
  public static System.Action OnXPBalanceChanged;
  public static System.Action OnDailyLoginRewardClaimed;
  public static System.Action OnCustomerDataChanged;
  public static System.Action OnGiveawayRewardClaimed;
  public static CustomerDataController Instance;
  public CustomerData CustomerDataHolder;
  public DateTime minValue = Constants.UnixEpochTime;
  public bool FirstTimeUserProfile;
  public bool newUserOnboarding;
  public bool TimerIsMisMatched;
  public DateTime ServerTime;
  private global::SaveUserManagerProfile saveUserManagerProfile = new global::SaveUserManagerProfile();
  public const string SM22_GAME_TYPE_TITLE = "SM22";

  public bool IsEnhancedEditionUser
  {
    get
    {
      return this.CustomerDataHolder.Userdata.SpecialEditionStatus.IsEnhancedEditionUser || this.CustomerDataHolder.Userdata.SpecialEditionStatus.IsUltimateEditionUser || ShopProducts.InGameItems.HasPurchasedEnhancedEdition() || ShopProducts.InGameItems.HasPurchasedUltimateEdition();
    }
  }

  public bool IsUltimateEditionUser
  {
    get
    {
      return this.CustomerDataHolder.Userdata.SpecialEditionStatus.IsUltimateEditionUser || ShopProducts.InGameItems.HasPurchasedUltimateEdition();
    }
  }

  public bool IsVIPUser => this.IsUltimateEditionUser;

  public bool IsSteamUser => true;

  public string VertexOffer => this.CustomerDataHolder.Userdata.VertexOffer;

  public string SteamCurrencyCode
  {
    get
    {
      string steamCurrencyCode = this.CustomerDataHolder.Userdata.SteamCurrencyCode;
      return string.IsNullOrEmpty(steamCurrencyCode) ? "USD" : steamCurrencyCode;
    }
  }

  public List<string> FreeGiftIdsClaimed => this.CustomerDataHolder.Userdata.FreeGiftIdsClaimed;

  public int SaveSlots => this.CustomerDataHolder.Userdata.SaveSlots;

  public int MaxValidSaveSlotIndex
  {
    get
    {
      if (this.IsUltimateEditionUser)
        return int.MaxValue;
      return this.IsEnhancedEditionUser ? 1 + (int) ShopProducts.InGameItems.SmEnhancedEdition.SaveSlots : 1;
    }
  }

  public int GoldBalance => this.CustomerDataHolder.Userdata.Gold;

  public int BoostsBalance => this.CustomerDataHolder.Userdata.Boosts;

  public int CashTokenBalance => this.CustomerDataHolder.Userdata.CashTokens;

  public int XPBalance => this.ManagerProfile.ManagerXP;

  public int TraitsBalance => this.CustomerDataHolder.Userdata.ManagerPoints;

  public bool GiveawayClaimedToday
  {
    get
    {
      DateTime dateTime = this.CustomerDataHolder.Userdata.GiveawayClaimDateTime;
      DateTime date1 = dateTime.Date;
      dateTime = DateTime.UtcNow;
      DateTime date2 = dateTime.Date;
      return date1 == date2;
    }
  }

  public int ManagerLevel => this.CustomerDataHolder.Userdata.ManagerLevel;

  public int XPRequiredForNextLevel
  {
    get => UserManagerProfileController.GetLevel(this.ManagerLevel).NextLevelXPRequired;
  }

  public UserManagerProfileContainer ManagerProfile
  {
    get => this.CustomerDataHolder.Userdata.UserManagerProfile;
  }

  public Dictionary<string, DailyLoginRewardsContents> DailyLoginConfig
  {
    get => this.CustomerDataHolder.Metadata.DailyLoginRewardsDict;
  }

  public List<int> ClaimedRewards => this.CustomerDataHolder.Userdata.ClaimedDailyLoginRewards;

  public int ConsecutiveLoginDays
  {
    get => this.CustomerDataHolder.Userdata.RegisterdDailyLoginDates.Count;
  }

  public double LastLoginDate
  {
    get => Math.Round(double.Parse(PlayerPrefs.GetString("lastlogindate", "0")));
  }

  public void SetLastLoginDate(DateTime dateTime)
  {
    PlayerPrefs.SetString("lastlogindate", dateTime.Subtract(Constants.UnixEpochTime).TotalMilliseconds.ToString());
  }

  public bool HasUnclaimedDailyReward
  {
    get
    {
      foreach (KeyValuePair<string, DailyLoginRewardsContents> keyValuePair in this.DailyLoginConfig)
      {
        int num = int.Parse(keyValuePair.Key);
        bool flag = this.ClaimedRewards.Contains(num);
        if (this.ConsecutiveLoginDays >= num && !flag)
          return true;
      }
      return false;
    }
  }

  public bool CustomerDataLoaded
  {
    get => this.CustomerDataHolder != null && this.CustomerDataHolder.Userdata != null;
  }

  public void Awake()
  {
    if ((UnityEngine.Object) CustomerDataController.Instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.transform.gameObject);
      CustomerDataController.Instance = this;
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.transform.gameObject);
  }

  public void Update()
  {
    this.ServerTime = this.ServerTime.AddSeconds((double) Time.unscaledDeltaTime);
    if (!this.TimerIsMisMatched)
      return;
    this.TimerIsMisMatched = false;
  }

  public void OnApplicationPause(bool pause)
  {
    if (!InitGameSplashScreen.InitialiseFlag.InitialisingDone() || pause)
      return;
    this.TimerIsMisMatched = true;
    this.StartCoroutine(this.WaitForCorrectTime());
  }

  private IEnumerator WaitForCorrectTime()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    CustomerDataController customerDataController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) new WaitUntil(new Func<bool>(customerDataController.\u003CWaitForCorrectTime\u003Eb__71_0));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public async Task<string> GetCustomerData()
  {
    CustomerDataController customerDataController = this;
    CrashReportLogging.Log("Customer Data - Call to Server");
    return await new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "promoEventId",
        (object) RemoteConfig.GetJSON<PromoEventConfig>(RemoteKeys.PromoEventConfig, "{\"EventActive\":false,\"EventID\":\"\"}").EventID
      },
      {
        "lang",
        (object) PlayerPrefs.GetString("PrefLang", "en_EN")
      }
    }, new AjaxRequestUnityWebRequestCallback(customerDataController.GetCustomerDataCallback), AjaxRequest.DataTitles.serverRetrieveData);
  }

  private void GetCustomerDataCallback(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      JObject jobject = JObject.Parse(response.downloadHandler.text);
      bool success = CustomerDataController.JsonDataGetSuccess(jobject);
      CrashReportLogging.Log("Customer Data - Get Data Callback = " + success.ToString());
      if (success)
      {
        this.FillCustomerData(jobject);
      }
      else
      {
        Debug.LogError((object) $"###CustomerData### -- Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
        ServerRequestController.Instance.ShowRetryError("Failed to retrieve customer data", true, new UnityAction(this.RetryAction));
      }
    }
    else
    {
      Debug.LogError((object) $"###CustomerData### -- Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
      ServerRequestController.Instance.ShowRetryError($"Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}", true, new UnityAction(this.RetryAction));
    }
  }

  [ContextMenu("Fetch Latest Customer Data")]
  public async void FetchLatestCustomerData()
  {
    this.UpdateCustomerData(JObject.Parse(await this.GetCustomerData()));
  }

  private void RetryAction() => SteamAuthenticationController.ValidateUser();

  public void FillCustomerData(JObject parsedResult)
  {
    this.CustomerDataHolder = JsonConvert.DeserializeObject<CustomerData>(parsedResult.ToString());
    CrashReportLogging.Log("Customer Data - JSON Response Deserialised");
    if (this.CustomerDataHolder.Userdata.UserManagerProfile == null)
      this.FreshUserProfileSetUp();
    if (this.CustomerDataHolder.Userdata.CurrentEvent == null)
      this.CustomerDataHolder.Userdata.CurrentEvent = new PromoEvent();
    if (this.CustomerDataHolder.Userdata.CurrentEventProgress == null)
      this.CustomerDataHolder.Userdata.CurrentEventProgress = new PromoEventProgress();
    if (new DateTime(this.CustomerDataHolder.Userdata.UserManagerProfile.LastRewardAdWatchedTime).Date < DateTime.Now.Date)
      this.CustomerDataHolder.Userdata.UserManagerProfile.RewardAdsWatched = 0;
    this.FirstGameLaunchSetUp(false);
    if (!InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone)
      InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone = true;
    this.LogStartupFirebaseEvents();
    ShopController.Instance.BeginInitialize();
    System.Action customerDataChanged = CustomerDataController.OnCustomerDataChanged;
    if (customerDataChanged == null)
      return;
    customerDataChanged();
  }

  private void LogStartupFirebaseEvents()
  {
    AnalyticsController.LogEvent("ABTestTracking", "abTestTracker", RemoteConfig.GetValue(RemoteKeys.ABTestTracker, "NULL"));
    AnalyticsController.LogEvent("sessionStartingBalance", new Dictionary<string, string>()
    {
      {
        "credits",
        this.GoldBalance.ToString()
      },
      {
        "boosts",
        this.BoostsBalance.ToString()
      },
      {
        "cashTokens",
        this.CashTokenBalance.ToString()
      },
      {
        "saves",
        this.SaveSlots.ToString()
      },
      {
        "vipStatus",
        this.IsVIPUser.ToString()
      }
    });
    this.TrackUserDeviceAspectRatio();
  }

  private void TrackUserDeviceAspectRatio()
  {
    AnalyticsController.LogEvent("aspectRatio", "aspectRatio", AspectRatioCalculator.GetAspectRatio(Display.main.systemWidth, Display.main.systemHeight));
  }

  public void UpdateCustomerData(JObject parsedResult)
  {
    SpecialEditionStatus specialEditionStatus = this.CustomerDataHolder.Userdata.SpecialEditionStatus;
    PromoEvent currentEvent = this.CustomerDataHolder.Userdata.CurrentEvent;
    PromoEventProgress currentEventProgress = this.CustomerDataHolder.Userdata.CurrentEventProgress;
    List<NewsFeedDataEntry> newsfeedEntries = this.CustomerDataHolder.Userdata.NewsfeedEntries;
    this.CustomerDataHolder = JsonConvert.DeserializeObject<CustomerData>(parsedResult.ToString());
    if (this.CustomerDataHolder.Userdata.CurrentEvent == null)
      this.CustomerDataHolder.Userdata.CurrentEvent = currentEvent;
    if (this.CustomerDataHolder.Userdata.CurrentEventProgress == null)
      this.CustomerDataHolder.Userdata.CurrentEventProgress = currentEventProgress;
    if (this.CustomerDataHolder.Userdata.NewsfeedEntries == null)
      this.CustomerDataHolder.Userdata.NewsfeedEntries = newsfeedEntries;
    if (this.CustomerDataHolder.Userdata.UserManagerProfile == null)
      this.FreshUserProfileSetUp();
    if (this.CustomerDataHolder.Userdata.SpecialEditionStatus == null)
      this.CustomerDataHolder.Userdata.SpecialEditionStatus = specialEditionStatus;
    this.FirstGameLaunchSetUp(true);
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged != null)
      creditBalanceChanged();
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged != null)
      boostsBalanceChanged();
    System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
    if (tokenBalanceChanged == null)
      return;
    tokenBalanceChanged();
  }

  public void FirstGameLaunchSetUp(bool skipAds)
  {
    if (this.CustomerDataHolder.Userdata.FreePackDate <= 0L)
      this.CustomerDataHolder.Userdata.FreePackDate = ((DateTimeOffset) this.ServerTime).ToUnixTimeMilliseconds();
    if (this.CustomerDataHolder.Userdata.UserManagerProfile.RewardVideoFreePackDate <= 0L)
      this.CustomerDataHolder.Userdata.UserManagerProfile.RewardVideoFreePackDate = ((DateTimeOffset) this.ServerTime).ToUnixTimeMilliseconds();
    if (this.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName != null && this.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName.Length > 20)
      this.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName = this.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName.Substring(0, 20);
    AdsController.Instance.Init();
    PlayerPrefs.SetString("prefserversaveslots", this.CustomerDataHolder.Userdata.SaveSlots.ToString());
    if (!PlayerPrefs.HasKey("prefcurrency"))
      MonetaryHelpers.SetCurrency(this.CustomerDataHolder.Userdata.UserManagerProfile.CustomerDeviceData.CountryCode);
    int num = skipAds ? 1 : 0;
  }

  private void FreshUserProfileSetUp()
  {
    this.FirstTimeUserProfile = true;
    UserManagerProfileContainer profileContainer = new UserManagerProfileContainer()
    {
      DataPackHolder = new DataPackContainer(),
      ManagerXP = 0,
      BaseManagerType = ManagerType.Unselected
    };
    profileContainer.DataPackHolder.ForceDataPackChange = ForceDataPackSelectionStatus.Yes;
    this.CustomerDataHolder.Userdata.UserManagerProfile = profileContainer;
    this.GenerateNewDeviceData();
    UserManagerProfileController.SpecialOfferSetNew("sm25_bundle_starter_offer");
  }

  public CustomerDeviceData GenerateNewDeviceData()
  {
    CustomerDeviceData newDeviceData = new CustomerDeviceData();
    newDeviceData.PopulateData();
    if (this.CustomerDataHolder.Userdata != null)
      this.CustomerDataHolder.Userdata.UserManagerProfile.CustomerDeviceData = newDeviceData;
    return newDeviceData;
  }

  public void RequestSaveUserManagerProfile()
  {
    UnityEngine.Debug.Log((object) nameof (RequestSaveUserManagerProfile));
    this.saveUserManagerProfile.TriggerOnce();
  }

  public async void SaveUserManagerProfile(
    AjaxRequestUnityWebRequestCallback callback,
    Dictionary<string, object> callBackedVars = null)
  {
    this.CustomerDataHolder.Userdata.UserManagerProfile.AdvertisingID = await this.GetAdvertisingID();
    this.GenerateNewDeviceData();
    string str1 = JsonConvert.SerializeObject((object) this.CustomerDataHolder.Userdata.UserManagerProfile, Formatting.Indented);
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> postData = new Dictionary<string, object>()
    {
      {
        "userprofile",
        (object) str1
      },
      {
        "gameType",
        (object) "SM22"
      }
    };
    if (callBackedVars != null)
    {
      string str2 = await ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.serverSaveData, callBackedVars: callBackedVars);
    }
    else
    {
      string str3 = await ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.serverSaveData);
    }
  }

  private async Task<string> GetAdvertisingID() => "unknown";

  public void UpdateMetaData(JObject parsedMetaDeta)
  {
    MetaDataContainer metaDataContainer = JsonConvert.DeserializeObject<MetaDataContainer>(parsedMetaDeta.ToString());
    if (this.CustomerDataHolder == null)
      return;
    this.CustomerDataHolder.Metadata = metaDataContainer;
    this.ServerTime = Constants.UnixEpochTime.AddMilliseconds((double) this.CustomerDataHolder.Metadata.ServerTime);
    SteamManager.ShopPricesUpdate(parsedMetaDeta);
  }

  public bool HasPurchasedItem(string itemName)
  {
    return this.CustomerDataHolder.Userdata.PurchasedShopItems.FirstOrDefault<PurchasedShopItem>((Func<PurchasedShopItem, bool>) (i => i.PurchasedItemID == itemName)) != null;
  }

  public bool IsValidApplicationVersion() => true;

  public void SaveUserDataCallback(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
      {
        if (InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone)
          return;
        InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone = true;
      }
      else
      {
        Debug.LogError((object) $"###CustomerData### -- Error from SaveUserDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
        ServerRequestController.Instance.ShowRetryError($"Error from SaveUserDataCallback -- {response.responseCode.ToString()} ----- {response.error}", true, (UnityAction) (() => this.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(this.SaveUserDataCallback))));
      }
    }
    else
    {
      Debug.LogError((object) $"###CustomerData### -- Error from SaveUserDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
      ServerRequestController.Instance.ShowRetryError($"Error from SaveUserDataCallback -- {response.responseCode.ToString()} ----- {response.error}", true, (UnityAction) (() => this.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(this.SaveUserDataCallback))));
    }
  }

  public async Task ConsumeItem(
    int boostAmount,
    int creditAmount,
    AjaxRequestUnityWebRequestCallback callback,
    Dictionary<string, object> callBackedVars = null)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    if (creditAmount > 0)
    {
      if (this.CustomerDataHolder.Userdata.Gold - creditAmount >= 0)
      {
        dictionary.Add("Credits", (object) creditAmount);
      }
      else
      {
        this.ShowNotEnoughModal(true);
        return;
      }
    }
    if (boostAmount > 0)
    {
      if (this.CustomerDataHolder.Userdata.Boosts - boostAmount >= 0)
      {
        dictionary.Add("Boosts", (object) boostAmount);
      }
      else
      {
        this.ShowNotEnoughModal(false);
        return;
      }
    }
    Dictionary<string, object> postData = new Dictionary<string, object>()
    {
      {
        "items",
        (object) JsonConvert.SerializeObject((object) dictionary, Formatting.Indented)
      }
    };
    if (callBackedVars != null)
    {
      string str = JsonConvert.SerializeObject((object) callBackedVars, Formatting.Indented);
      postData.Add(nameof (callback), (object) str);
    }
    string str1 = await ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.consumeItem);
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged != null)
      creditBalanceChanged();
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged != null)
      boostsBalanceChanged();
    System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
    if (tokenBalanceChanged == null)
      return;
    tokenBalanceChanged();
  }

  public async void RequestPreOrderRewardSet()
  {
    CustomerDataController customerDataController = this;
    if ((UnityEngine.Object) UI.GetInstance() != (UnityEngine.Object) null)
      UI.GetInstance().ShowGenericLoading();
    string str = await new AjaxRequest().PostAsync(new Dictionary<string, object>(), new AjaxRequestUnityWebRequestCallback(customerDataController.RequestPreorderBonusSetCallBack), AjaxRequest.DataTitles.claimPreOrderBonus);
  }

  private void RequestPreorderBonusSetCallBack(UnityWebRequest response)
  {
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    int num = CustomerDataController.JsonDataGetSuccess(jobject) ? 1 : 0;
    if ((UnityEngine.Object) UI.GetInstance() != (UnityEngine.Object) null)
      UI.GetInstance().HideGenericLoading();
    if (num != 0)
    {
      this.UpdateCustomerData(jobject);
      Helpers.ShowToast(Translation.GetText("credits-received").Replace("{Number}", CustomerDataController.Instance.CustomerDataHolder.Metadata.ReleaseDayRewards.RewardCreditsAmount.ToString()));
    }
    else
      Helpers.ShowToast(Translation.GetText("error-server"));
  }

  private void ShowNotEnoughModal(bool isCredits)
  {
    if ((UnityEngine.Object) UI.GetInstance() != (UnityEngine.Object) null)
      UI.GetInstance().HideGenericLoading();
    if (!((UnityEngine.Object) ModalController.Instance() != (UnityEngine.Object) null))
      return;
    if (isCredits)
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
    else
      ModalController.Instance().ShowConfirmModal(Translation.GetText("not-enough-boosts"), Translation.GetText("not-enough-boosts"), (System.Action) (() =>
      {
        ModalController.Instance().CloseAllModals();
        ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Boosts);
      }), Translation.GetText("go-to-shop"));
  }

  public void SetCreditAmount(int creditAmount, string source = "")
  {
    AnalyticsController.TrackCreditsOutEvent(creditAmount, source);
    this.CustomerDataHolder.Userdata.Gold = creditAmount;
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged == null)
      return;
    creditBalanceChanged();
  }

  public void AddCredits(int creditAmount, string source)
  {
    this.CustomerDataHolder.Userdata.Gold += creditAmount;
    AnalyticsController.TrackCreditsInEvent((long) creditAmount, source);
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged == null)
      return;
    creditBalanceChanged();
  }

  public bool HasEnoughCredits(int creditCost) => this.GoldBalance >= creditCost;

  public void SetCurUserBoostAmount(int value)
  {
    this.CustomerDataHolder.Userdata.Boosts = value;
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged == null)
      return;
    boostsBalanceChanged();
  }

  public void SetCashTokenAmount(int value)
  {
    this.CustomerDataHolder.Userdata.CashTokens = value;
    System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
    if (tokenBalanceChanged == null)
      return;
    tokenBalanceChanged();
  }

  public void SetManagerTraitPointsAmount(int value)
  {
    this.CustomerDataHolder.Userdata.ManagerPoints = value;
    System.Action traitBalanceChanged = CustomerDataController.OnManagerTraitBalanceChanged;
    if (traitBalanceChanged == null)
      return;
    traitBalanceChanged();
  }

  public void AddBoosts(int value, string source)
  {
    this.CustomerDataHolder.Userdata.Boosts += value;
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged != null)
      boostsBalanceChanged();
    AnalyticsController.LogEvent("boostIn", new Dictionary<string, string>()
    {
      {
        "number",
        value.ToString()
      },
      {
        nameof (source),
        source
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public void AddCashTokens(int value)
  {
    this.CustomerDataHolder.Userdata.CashTokens += value;
    System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
    if (tokenBalanceChanged == null)
      return;
    tokenBalanceChanged();
  }

  public void AddBadge(string value) => this.CustomerDataHolder.Userdata.Badges.Add(value);

  public void AddKit(string value) => this.CustomerDataHolder.Userdata.Kits.Add(value);

  public void AddManagerItem(string value)
  {
    this.CustomerDataHolder.Userdata.ManagerItems.Add(value);
  }

  public DateTime GetFreePackEndTime()
  {
    if (this.CustomerDataHolder.Userdata.FreePackDate <= 0L)
      this.CustomerDataHolder.Userdata.FreePackDate = ((DateTimeOffset) this.ServerTime).ToUnixTimeMilliseconds();
    return this.minValue.AddMilliseconds((double) this.CustomerDataHolder.Userdata.FreePackDate);
  }

  public double DaysPassedSincelastPurchase()
  {
    double num1 = 3560.0;
    foreach (PurchasedShopItem purchasedShopItem in this.CustomerDataHolder.Userdata.PurchasedShopItems)
    {
      double num2 = this.DaysPassedSincePurchasedItem(purchasedShopItem.PurchaseDate);
      if (num2 < num1)
        num1 = num2;
    }
    return num1;
  }

  private double DaysPassedSincePurchasedItem(long purchaseDateData)
  {
    DateTime dateTime = this.minValue.AddMilliseconds((double) purchaseDateData);
    double totalDays = (this.ServerTime - dateTime).TotalDays;
    return dateTime != this.minValue && totalDays >= 0.0 ? totalDays : 0.0;
  }

  public bool HasBoughtCurrentSpecialOffer()
  {
    string specialOfferType = this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferType;
    DateTime dateTime1 = this.minValue.AddMilliseconds((double) this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferEndTime);
    DateTime dateTime2 = dateTime1.AddDays(-1.0);
    foreach (PurchasedShopItem purchasedShopItem in this.CustomerDataHolder.Userdata.PurchasedShopItems)
    {
      if (purchasedShopItem.PurchasedItemID == specialOfferType)
      {
        DateTime dateTime3 = this.minValue.AddMilliseconds((double) purchasedShopItem.PurchaseDate);
        if (dateTime3 >= dateTime2 && dateTime3 <= dateTime1)
          return true;
      }
    }
    return false;
  }

  public double GetMoneySpentInPastTime(int days)
  {
    double moneySpentInPastTime = 0.0;
    DateTime dateTime1 = this.ServerTime.AddDays((double) -days);
    foreach (PurchasedShopItem purchasedShopItem in this.CustomerDataHolder.Userdata.PurchasedShopItems)
    {
      DateTime dateTime2 = this.minValue.AddMilliseconds((double) purchasedShopItem.PurchaseDate);
      if (dateTime2 >= dateTime1 && dateTime2 <= this.ServerTime)
        moneySpentInPastTime += purchasedShopItem.RealWorldValue;
    }
    return moneySpentInPastTime;
  }

  public double CurUserSpentAmount()
  {
    if (this.CustomerDataHolder.Userdata.PurchaseTotal < 0.0)
      this.CustomerDataHolder.Userdata.PurchaseTotal = 0.0;
    return this.CustomerDataHolder.Userdata.PurchaseTotal;
  }

  public DateTime GetSpecialOfferEndTime()
  {
    if (this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferEndTime <= 0L)
      this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferEndTime = ((DateTimeOffset) this.ServerTime.AddDays(1.0)).ToUnixTimeMilliseconds();
    return this.minValue.AddMilliseconds((double) this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferEndTime);
  }

  public string GetSpecialOfferType()
  {
    return this.CustomerDataHolder.Userdata.UserManagerProfile.SpecialOfferType;
  }

  public bool CanHaveSpecialOffer()
  {
    bool flag = false;
    if (this.GetSpecialOfferEndTime() > CustomerDataController.Instance.ServerTime)
      flag = true;
    if (this.HasBoughtCurrentSpecialOffer())
      flag = false;
    return flag;
  }

  public void UpdateFreePackTime(long Val) => this.CustomerDataHolder.Userdata.FreePackDate = Val;

  public string GetCurUserID() => SteamClient.SteamId.ToString();

  public static async Task<string> GetAuthToken()
  {
    return await SteamAuthenticationController.GetAuthenticationToken();
  }

  [ContextMenu("Test One Time Reward")]
  public void TestOneTimeReward()
  {
    this.ConsumeNewUserReward(RemoteConfig.GetValue(RemoteKeys.NewUserRewardID, "sm25_newuser_reward"));
  }

  public bool CanShowPreOrderBonusClaim()
  {
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). -- Starting check for if user is viable for pre-order reward");
    DateTime dateTime1 = this.minValue.AddMilliseconds((double) this.CustomerDataHolder.Metadata.SettingsContainer.ReleaseDate);
    DateTime dateTime2 = dateTime1.AddDays(4.0).AddHours(1.0);
    DateTime dateTime3 = dateTime1.AddDays(30.0);
    DateTime dateTime4 = this.minValue.AddMilliseconds((double) this.CustomerDataHolder.Userdata.RegistrationDate);
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). customer registration date: " + dateTime4.ToShortDateString());
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). bonusQualificationDate time: " + dateTime2.ToShortDateString());
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). preOrderBonusCutOff time: " + dateTime3.ToShortDateString());
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). this.ServerTime: " + this.ServerTime.ToShortDateString());
    CrashReportLogging.LogToConsole("CanShowPreOrderBonusClaim(). this.CustomerDataHolder.Userdata.ReleaseRewardClaimed = " + this.CustomerDataHolder.Userdata.ReleaseRewardClaimed.ToString());
    return !this.CustomerDataHolder.Userdata.ReleaseRewardClaimed && this.ServerTime < dateTime3 && dateTime4 < dateTime2;
  }

  public static bool JsonDataGetSuccess(JObject data)
  {
    if (data.ContainsKey("success"))
      return (bool) data["success"];
    return data.ContainsKey("code") && (int) data["code"] == 200;
  }

  public void RequestDataDeletion(string emailAddress, AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        nameof (emailAddress),
        (object) emailAddress
      },
      {
        "cancelRequest",
        (object) false
      }
    }, callback, AjaxRequest.DataTitles.GDPRDataDeletion);
  }

  public void RequestData(string emailAddress, AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        nameof (emailAddress),
        (object) emailAddress
      }
    }, callback, AjaxRequest.DataTitles.GDPRDataRequest);
  }

  public void ConsumeNewUserReward(string productID)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> postData = new Dictionary<string, object>();
    postData.Add("rewardcode", (object) productID);
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(this.ConsumeNewUserRewardCallback);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.GiveIngameReward);
  }

  public void ClaimGiveawayReward()
  {
    this.CustomerDataHolder.Userdata.GiveawayClaimDate = (long) DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalMilliseconds;
    System.Action giveawayRewardClaimed = CustomerDataController.OnGiveawayRewardClaimed;
    if (giveawayRewardClaimed == null)
      return;
    giveawayRewardClaimed();
  }

  private void ConsumeNewUserRewardCallback(UnityWebRequest response)
  {
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    bool flag = jobject.ContainsKey("reward");
    CustomerDataController.Instance.CustomerDataHolder.Userdata.StarterBundleRewarded = flag;
    if (!flag)
      return;
    CustomerDataController.OneTimeRewardData oneTimeRewardData = JsonConvert.DeserializeObject<CustomerDataController.OneTimeRewardData>(jobject["reward"].ToString());
    CustomerDataController.Instance.CustomerDataHolder.Userdata.Gold += oneTimeRewardData.Credits;
    CustomerDataController.Instance.CustomerDataHolder.Userdata.Boosts += oneTimeRewardData.Boosts;
    Dictionary<string, string> parameters = new Dictionary<string, string>();
    int num = oneTimeRewardData.Credits;
    parameters.Add("creditsClaimed", num.ToString());
    num = oneTimeRewardData.Boosts;
    parameters.Add("boostsClaimed", num.ToString());
    AnalyticsController.LogEvent("starterPackClaimed", parameters);
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged != null)
      creditBalanceChanged();
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged != null)
      boostsBalanceChanged();
    ModalController.Instance().ShowNewUserStarterPackClaimModal(oneTimeRewardData.Credits, oneTimeRewardData.Boosts);
  }

  public void ClaimDailyLoginReward(int rewardID)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> postData = new Dictionary<string, object>();
    postData.Add(nameof (rewardID), (object) rewardID);
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(this.ClaimDailyLoginRewardsCallBack);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.claimDailyLogin);
  }

  private void ClaimDailyLoginRewardsCallBack(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      this.CustomerDataHolder.Userdata.Gold = (int) data["updatedCredits"];
      this.CustomerDataHolder.Userdata.Boosts = (int) data["updatedBoosts"];
      if (data.ContainsKey("updatedCashTokens"))
        this.CustomerDataHolder.Userdata.CashTokens = (int) data["updatedCashTokens"];
      List<long> longList = JsonConvert.DeserializeObject<List<long>>(data["updatedRegisterDailyDates"].ToString());
      this.CustomerDataHolder.Userdata.RegisterdDailyLoginDates = longList;
      this.CustomerDataHolder.Userdata.ClaimedDailyLoginRewards = JsonConvert.DeserializeObject<List<int>>(data["updatedDailyRewards"].ToString());
      AnalyticsController.LogEvent("dailyLoginReward", "loginDay", longList.Count.ToString());
    }
    else
      UnityEngine.Debug.LogError((object) ("Daily Login - Failed to give reward. Error:" + response.error));
    UI.GetInstance().HideGenericLoading();
    System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
    if (creditBalanceChanged != null)
      creditBalanceChanged();
    System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
    if (boostsBalanceChanged != null)
      boostsBalanceChanged();
    System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
    if (tokenBalanceChanged != null)
      tokenBalanceChanged();
    System.Action loginRewardClaimed = CustomerDataController.OnDailyLoginRewardClaimed;
    if (loginRewardClaimed == null)
      return;
    loginRewardClaimed();
  }

  public void ClaimObjectiveReward(ClubObjectiveSubType objective)
  {
    this.StopClaimedObjectivesSaveRoutine();
    AjaxRequest.SimplePost(new Dictionary<string, object>()
    {
      {
        "objectiveName",
        (object) objective.ToString()
      }
    }, (AjaxRequestUnityWebRequestCallback) (response => this.ClaimObjectiveRewardCallBack(response, objective)), AjaxRequest.DataTitles.ClaimObjectiveReward);
  }

  private void ClaimObjectiveRewardCallBack(
    UnityWebRequest response,
    ClubObjectiveSubType claimedObjectiveType)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      ObjectivesController.Instance.CheckClaimThreshold(++CustomerDataController.Instance.CustomerDataHolder.Userdata.ObjectivesClaimedCount);
      if (data["updatedCredits"] != null)
      {
        this.CustomerDataHolder.Userdata.Gold = (int) data["updatedCredits"];
        System.Action creditBalanceChanged = CustomerDataController.OnCreditBalanceChanged;
        if (creditBalanceChanged != null)
          creditBalanceChanged();
      }
      if (data["updatedBoosts"] != null)
      {
        this.CustomerDataHolder.Userdata.Boosts = (int) data["updatedBoosts"];
        System.Action boostsBalanceChanged = CustomerDataController.OnBoostsBalanceChanged;
        if (boostsBalanceChanged != null)
          boostsBalanceChanged();
      }
      if (data["updatedCashTokens"] != null)
      {
        this.CustomerDataHolder.Userdata.CashTokens = (int) data["updatedCashTokens"];
        System.Action tokenBalanceChanged = CustomerDataController.OnCashTokenBalanceChanged;
        if (tokenBalanceChanged != null)
          tokenBalanceChanged();
      }
      if (data["updatedXP"] != null)
      {
        int updatedCurrentXP = (int) data["updatedXP"];
        this.CustomerDataHolder.Userdata.UserManagerProfile.ManagerXP = updatedCurrentXP;
        System.Action xpBalanceChanged = CustomerDataController.OnXPBalanceChanged;
        if (xpBalanceChanged != null)
          xpBalanceChanged();
        UserManagerProfileController.LocallyUpdateManagerLevelIfRequired(updatedCurrentXP, this.CustomerDataHolder.Userdata.ManagerLevel);
      }
      string objectiveName = data["objectiveName"]?.ToString();
      ObjectivesController.Instance.SetClaimed(claimedObjectiveType);
      this.StopClaimedObjectivesSaveRoutine();
      this.claimObjectivesSaveRoutine = this.StartCoroutine(this.StartClaimedObjectivesSaveRoutine(objectiveName));
    }
    else
    {
      ClubObjectivesData claimedObjective = ClubObjectives.GetNextMilestoneForClaimedObjective(claimedObjectiveType);
      if (claimedObjective != null)
        ClubObjectives.RemoveObjective(ObjectivesController.Instance.GetActiveClubObjective(claimedObjective.SubType));
      ObjectivesController.Instance.CheckClaimThreshold(CustomerDataController.Instance.CustomerDataHolder.Userdata.ObjectivesClaimedCount);
    }
  }

  private IEnumerator StartClaimedObjectivesSaveRoutine(string objectiveName)
  {
    this.objectivesToSave.Add(objectiveName);
    yield return (object) new WaitForEndOfFrame();
    Helpers.ShowSaveToast("saving-objectives");
    yield return (object) new WaitForSeconds(5f);
    ObjectivesController.Instance.SaveObjectivesWhenClaimed(this.objectivesToSave);
    this.objectivesToSave.Clear();
  }

  private void StopClaimedObjectivesSaveRoutine()
  {
    if (this.claimObjectivesSaveRoutine == null)
      return;
    this.StopCoroutine(this.claimObjectivesSaveRoutine);
    this.claimObjectivesSaveRoutine = (Coroutine) null;
  }

  public void UpdateXP(int amount)
  {
    AjaxRequest.SimplePost(new Dictionary<string, object>()
    {
      {
        "xp",
        (object) amount
      }
    }, new AjaxRequestUnityWebRequestCallback(this.UpdateXPCallBack), AjaxRequest.DataTitles.RewardXP);
  }

  private void UpdateXPCallBack(UnityWebRequest response)
  {
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(jobject))
      return;
    UserManagerProfileController.GetUserManagerProfileCurrent();
    int managerLevel1 = CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel;
    this.UpdateCustomerData(jobject);
    UserManagerProfileController.GetUserManagerProfileCurrent();
    int managerLevel2 = CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel;
    if (managerLevel2 <= managerLevel1)
      return;
    UserManagerProfileController.OnManagerLevelledUp(managerLevel2);
    UserManagerReputation.IncreaseBadgeLevelIfRequired(managerLevel2);
  }

  private struct OneTimeRewardData
  {
    [JsonProperty("Boosts")]
    public int Boosts { get; set; }

    [JsonProperty("Credits")]
    public int Credits { get; set; }
  }
}
