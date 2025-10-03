// Decompiled with JetBrains decompiler
// Type: ShopController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using Singular;
using SMSeries.Publishing.GiveawayEvents;
using SMSeries.ShopLogic;
using SMSeries.UI.Shop;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

#nullable disable
public class ShopController : MonoBehaviour, IDetailedStoreListener, IStoreListener
{
  public static Action<string> OnNonInAppPurchaseProcessed;
  public static Action<string> OnPurchaseProcessed;
  public static ShopController Instance;
  public ProductBackgrounds productBackgrounds;
  private ProductVariantConfig productVariantConfig;
  private Dictionary<string, string> shopPrices;
  private IStoreController m_StoreController;
  private IExtensionProvider m_StoreExtensionProvider;
  public int curError = -1;

  public static void NonInAppPurchaseProcessed(string productId)
  {
    Action<string> purchaseProcessed = ShopController.OnNonInAppPurchaseProcessed;
    if (purchaseProcessed == null)
      return;
    purchaseProcessed(productId);
  }

  public ProductCollection Products => this.m_StoreController.products;

  public ProductVariantConfig ProductVariantConfig
  {
    get
    {
      if (this.productVariantConfig == null || RemoteConfig.UseEditorRemoteConfig)
        this.productVariantConfig = RemoteConfig.GetJSON<ProductVariantConfig>(RemoteKeys.ProductVariantConfig, "{\"ProductCatalogue\":[{\"Type\":\"Gold\",\"Products\":[{\"ProductID\":\"sm25_gold_1\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_2\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_3\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_4\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_5\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_6\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_7\",\"Variant\":\"\"},{\"ProductID\":\"sm25_gold_8\",\"Variant\":\"\"}]},{\"Type\":\"Bundle\",\"Products\":[{\"ProductID\":\"sm25_bundle_offer\",\"Variant\":\"\"},{\"ProductID\":\"sm25_bundle_starter\",\"Variant\":\"\"},{\"ProductID\":\"sm25_bundle_super\",\"Variant\":\"\"},{\"ProductID\":\"sm25_bundle_mega\",\"Variant\":\"\"},{\"ProductID\":\"sm25_bundle_champion\",\"Variant\":\"\"},{\"ProductID\":\"sm25_bundle_ultimate\",\"Variant\":\"\"}]},{\"Type\":\"AdFree\",\"Products\":[{\"ProductID\":\"sm25_enhanced_edition\",\"Variant\":\"\"}]},{\"Type\":\"VIP\",\"Products\":[{\"ProductID\":\"sm25_ultimate_edition\",\"Variant\":\"\"}]}]}");
      return this.productVariantConfig;
    }
  }

  public Dictionary<string, string> ShopPrices
  {
    get
    {
      if (this.shopPrices == null)
      {
        this.shopPrices = new Dictionary<string, string>();
        if (this.m_StoreController != null)
        {
          foreach (UnityEngine.Purchasing.Product product in this.m_StoreController.products.all)
            this.shopPrices.Add(product.definition.id, product.metadata.localizedPriceString);
        }
      }
      return this.shopPrices;
    }
  }

  public static bool WithinSaleWindow()
  {
    long num1 = RemoteConfig.GetValue(RemoteKeys.SaleStartTime, 1577836800000L);
    long num2 = RemoteConfig.GetValue(RemoteKeys.SaleEndTime, 1577880000000L);
    DateTime serverTime = CustomerDataController.Instance.ServerTime;
    DateTime dateTime1 = Constants.UnixEpochTime.AddMilliseconds((double) num1);
    DateTime dateTime2 = Constants.UnixEpochTime.AddMilliseconds((double) num2);
    return serverTime >= dateTime1 && serverTime <= dateTime2;
  }

  public static bool EligibleForNewUserSale()
  {
    NewUserSaleData json = RemoteConfig.GetJSON<NewUserSaleData>(RemoteKeys.NewUserSale, "{\"IsActive\":false,\"MaxRetentionDay\":4}");
    return json.IsActive && json.GetLastEligibleDate() >= DateTime.Now;
  }

  private void Awake()
  {
    if ((UnityEngine.Object) ShopController.Instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      ShopController.Instance = this;
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  private void OnEnable()
  {
    ShopController.OnPurchaseProcessed += new Action<string>(this.CheckPurchasedVIP);
  }

  private void OnDisable()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.CheckPurchasedVIP);
  }

  private IEnumerator PurchaseProcessed(string productID)
  {
    while (!Application.isFocused)
      yield return (object) null;
    yield return (object) new WaitForEndOfFrame();
    global::UI.GetInstance()?.HideGenericLoading();
    Helpers.ShowToast(Translation.GetText("purchased"));
    Action<string> purchaseProcessed = ShopController.OnPurchaseProcessed;
    if (purchaseProcessed != null)
      purchaseProcessed(productID);
  }

  private void CheckPurchasedVIP(string productID)
  {
    if (!ShopProducts.IsVIPProduct(productID) || !Save.SaveSlotLoaded)
      return;
    Game.instance.CurrentFacilities.PurchasedVIP();
    ModalController.Instance().ShowUEPurchaseModal();
  }

  public bool IsInitialized()
  {
    return this.m_StoreController != null && this.m_StoreExtensionProvider != null;
  }

  public void BeginInitialize() => this.InitializePurchasing();

  private void InitializePurchasing()
  {
    UnityEngine.Debug.Log((object) "###ShopController() :: initialisation");
    if (this.IsInitialized())
    {
      UnityEngine.Debug.Log((object) "###ShopController() :: shop already intiialzed");
    }
    else
    {
      UnityEngine.Debug.Log((object) "###ShopController() :: Constructing Builder!");
      ConfigurationBuilder builder = ConfigurationBuilder.Instance((IPurchasingModule) StandardPurchasingModule.Instance());
      foreach (string consumableProduct in ShopProducts.ConsumableProducts)
        builder.AddProduct(consumableProduct, UnityEngine.Purchasing.ProductType.Consumable, new IDs()
        {
          {
            consumableProduct,
            new string[1]{ "GooglePlay" }
          },
          {
            consumableProduct,
            new string[1]{ "MacAppStore" }
          }
        });
      foreach (string consumableProduct in ShopProducts.NonConsumableProducts)
        builder.AddProduct(consumableProduct, UnityEngine.Purchasing.ProductType.NonConsumable, new IDs()
        {
          {
            consumableProduct,
            new string[1]{ "GooglePlay" }
          },
          {
            consumableProduct,
            new string[1]{ "MacAppStore" }
          }
        });
      UnityEngine.Debug.Log((object) "###ShopController() :: Calling UnityPurchasing.Initalise()");
      UnityEngine.Debug.Log((object) ("###ShopController() :: using version --> " + StandardPurchasingModule.Instance().Version));
      UnityPurchasing.Initialize((IDetailedStoreListener) this, builder);
    }
  }

  public bool UserAbleToPurchase(bool logs = false)
  {
    bool purchase = true;
    if (!this.IsInitialized())
    {
      purchase = false;
      if (logs)
      {
        if (this.curError != -1)
        {
          if ((InitializationFailureReason) Enum.Parse(typeof (InitializationFailureReason), this.curError.ToString()) == InitializationFailureReason.PurchasingUnavailable)
            Helpers.ShowToast(Translation.GetText("shop-unavailable-disabled"));
          else
            Helpers.ShowToast(Translation.GetText("shop-unavailable"));
        }
        else
          Helpers.ShowToast(Translation.GetText("shop-unavailable"));
      }
    }
    return purchase;
  }

  public string GetPriceText(string productID) => SteamManager.GetPriceText(productID);

  public void OnInitializeFailed(InitializationFailureReason error)
  {
    AnalyticsController.LogEvent("shopInitialisationFailed", "failureReason", error.ToString());
    UnityEngine.Debug.LogWarning((object) ("###ShopController() -- OnInitializeFailed(). ERROR Reason == " + error.ToString()));
    this.curError = (int) error;
  }

  public async Task<string> VerifyWithServerInAppProduct(UnityEngine.Purchasing.Product product, string purchaseToken)
  {
    Dictionary<string, string> nameValueCollection = new Dictionary<string, string>()
    {
      {
        "productid",
        product.definition.id
      },
      {
        "transactionid",
        purchaseToken
      },
      {
        "localprice",
        product.metadata.localizedPrice.ToString()
      },
      {
        "currencycode",
        product.metadata.isoCurrencyCode
      },
      {
        "orderid",
        product.transactionID
      },
      {
        "receipt",
        product.receipt
      },
      {
        "customeruid",
        CustomerDataController.Instance.GetCurUserID()
      }
    };
    if (product.definition.id == "sms_multi_reward")
    {
      UnityEngine.Debug.Log((object) "Product is GiveawayEventRedeemAll. Appending Event Id, CurrentDay & Indexes to postData");
      nameValueCollection.Add("rewardGiveawayEvent", GiveawayEvent.ActiveEventId);
      nameValueCollection.Add("rewardGiveawayDay", GiveawayEvent.CurrentEvent.CurrentDay.ToString());
      nameValueCollection.Add("rewardGiveawayIndexes", string.Join(",", GiveawayEvent.ActiveEventIndexes));
    }
    return await (await new HttpClient().PostAsync("https://prod-sm25.invinciblesstudio.com/ProcessAndroidPayment", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) nameValueCollection))).Content.ReadAsStringAsync();
  }

  public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
  {
    try
    {
      JObject.Parse(args.purchasedProduct.receipt);
      JObject jobject = JObject.Parse("");
      if (CustomerDataController.JsonDataGetSuccess(jobject))
      {
        string id = args.purchasedProduct.definition.id;
        this.LogSingularInAppPurchaseEvent(args.purchasedProduct);
        this.UpdateCustomerData(jobject);
        if (jobject.ContainsKey("itemsadded"))
          this.HandleItemsAdded(jobject);
        this.StartCoroutine(this.PurchaseProcessed(id));
        return PurchaseProcessingResult.Complete;
      }
      this.StartCoroutine(this.ShopPurchaseFailure());
      return PurchaseProcessingResult.Pending;
    }
    catch (Exception ex)
    {
      this.StartCoroutine(this.ShopPurchaseFailure());
      return PurchaseProcessingResult.Pending;
    }
  }

  private void HandleItemsAdded(JObject resultObj)
  {
    JObject jobject = (JObject) resultObj["itemsadded"];
    jobject.Remove("ProductID");
    jobject.Remove("SaleProductID");
    jobject.Remove("ProductType");
    jobject.Remove("PurchaseTotal");
    if (!jobject.ContainsKey("Cash"))
      return;
    this.ConsumeCashToAdd();
  }

  private void LogSingularInAppPurchaseEvent(UnityEngine.Purchasing.Product product)
  {
    try
    {
      if (!SKAdNetworkController.Instance.IsAbleToTrack())
        return;
      SingularSDK.InAppPurchase(product, (Dictionary<string, object>) null);
    }
    catch (Exception ex)
    {
    }
  }

  private void UpdateCustomerData(JObject resultObj)
  {
    try
    {
      if (!resultObj.ContainsKey("userdata"))
        return;
      CustomerDataController.Instance.UpdateCustomerData(resultObj);
    }
    catch (Exception ex)
    {
    }
  }

  private IEnumerator ShopPurchaseFailure()
  {
    yield return (object) null;
    if ((UnityEngine.Object) global::UI.GetInstance() != (UnityEngine.Object) null)
      global::UI.GetInstance().HideGenericLoading();
  }

  public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, PurchaseFailureReason failureReason)
  {
    global::UI.GetInstance().HideGenericLoading();
  }

  public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
  {
    AnalyticsController.LogEvent("shopInitialisationSuccess");
    CrashReportLogging.LogToConsole("###ShopController() :: OnInitialized Called Success.");
    this.m_StoreController = controller;
    this.m_StoreExtensionProvider = extensions;
    if (!this.IsInitialized())
      return;
    PurchaseValidator.ValidateNonConsumableReceipts();
  }

  private async Task<string> GetAppleAppReceipt()
  {
    IAppleConfiguration appleConfiguration = ConfigurationBuilder.Instance((IPurchasingModule) StandardPurchasingModule.Instance()).Configure<IAppleConfiguration>();
    if (string.IsNullOrEmpty(appleConfiguration.appReceipt))
    {
      Debug.LogError((object) "Apple app receipt is empty. If app is in development and running in TestFlight no receipt data will have been cached on the device (as usually handled via App Store). Call StoreController.RefreshAppleAppReceipt() to force getting of receipt data.");
      return (string) null;
    }
    return await (await new HttpClient().PostAsync("https://prod-sm25.invinciblesstudio.com/ProcessAppleAppReceipt", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
    {
      {
        "customeruid",
        CustomerDataController.Instance.GetCurUserID()
      },
      {
        "receipt",
        appleConfiguration.appReceipt
      }
    }))).Content.ReadAsStringAsync();
  }

  public void PurchaseInAppProduct(string productId)
  {
    AnalyticsController.LogEvent("inAppProductView", new Dictionary<string, string>()
    {
      {
        "productID",
        productId
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
    SteamManager.Instance.InitSteamTransaction(productId);
  }

  private void LogInAppPurchaseEvent(string productId)
  {
    AnalyticsController.LogEvent("inAppPurchase", new Dictionary<string, string>()
    {
      {
        "productID",
        productId
      },
      {
        "location",
        FirebaseEventLogger.GetScreenName(App.instance.ui.g_currentscreen)
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "cohortName",
        RemoteConfig.GetValue(RemoteKeys.ABTestTracker, "NULL")
      }
    });
  }

  private void LogCreditEvent(string productId)
  {
    ShopProducts.ProductType productType = ShopProducts.GetProductType(productId);
    long amount = 0;
    switch (productType)
    {
      case ShopProducts.ProductType.Gold:
        amount = ShopProducts.InGameItems.GetGoldItem(productId).Gold;
        break;
      case ShopProducts.ProductType.Bundle:
        amount = ShopProducts.InGameItems.GetBundleItem(productId).Gold;
        break;
      case ShopProducts.ProductType.UltimateEdition:
        amount = ShopProducts.InGameItems.GetUltimateEditionItem(productId).Gold;
        break;
    }
    if (amount <= 0L)
      return;
    AnalyticsController.TrackCreditsInEvent(amount, productId);
  }

  public void ConsumeCashToAdd()
  {
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.CashToAdd <= 0L || GameStateChecker.CurrentGameState != GameState.InGame || !Save.SaveSlotLoaded)
      return;
    new AjaxRequest().PostAsync(new Dictionary<string, object>(), new AjaxRequestUnityWebRequestCallback(this.ConsumeCashToAddCallBack), AjaxRequest.DataTitles.consumeCashToAdd);
  }

  private void ConsumeCashToAddCallBack(UnityWebRequest response)
  {
    if (!string.IsNullOrEmpty(response.error))
      return;
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    long amount = (long) data["orignalCashToAddAmount"];
    long num = (long) data["updatedCashToAdd"];
    CustomerDataController.Instance.CustomerDataHolder.Userdata.CashToAdd = num;
    if (GameStateChecker.CurrentGameState != GameState.InGame || Save.CurrentSlot <= -1)
      throw new Exception($"ConsumeCashToAdd -- Succeeded, but failed to give cash due to not on SM22... --> UID -- {CustomerDataController.Instance.GetCurUserID()} previous cashToAddAmount --> {amount.ToString()}");
    ShopHelpers.GiveCashConsumeCashToAdd((double) amount);
  }

  public void OnInitializeFailed(InitializationFailureReason error, string message)
  {
    AnalyticsController.LogEvent("shopInitialisationFailed", "failureReason", error.ToString());
    UnityEngine.Debug.LogWarning((object) ("###ShopController() -- OnInitializeFailed(). ERROR Reason == " + error.ToString()));
    UnityEngine.Debug.LogWarning((object) ("###ShopController() -- OnInitializeFailed(). ERROR Message == " + message));
    this.curError = (int) error;
  }

  public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, PurchaseFailureDescription failureDescription)
  {
    UnityEngine.Debug.LogWarning((object) $"###ShopController() -- OnPurchaseFailed(). Purchase failed. ProductId: {failureDescription.productId} | Reason: {failureDescription.reason} | Message: {failureDescription.message}");
    global::UI.GetInstance().HideGenericLoading();
  }

  public class AppleAppReceipt
  {
    public string receipt_type;
    public int adam_id;
    public int app_item_id;
    public string bundle_id;
    public string application_version;
    public int download_id;
    public int version_external_identifier;
    public string receipt_creation_date;
    public string receipt_creation_date_ms;
    public string receipt_creation_date_pst;
    public string request_date;
    public string request_date_ms;
    public string request_date_pst;
    public string original_purchase_date;
    public string original_purchase_date_ms;
    public string original_purchase_date_pst;
    public string original_application_version;
    public object[] in_app;
    public string preorder_date;
    public string preorder_date_ms;
    public string preorder_date_pst;
  }
}
