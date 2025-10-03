// Decompiled with JetBrains decompiler
// Type: SteamManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SMSeries.Publishing.GiveawayEvents;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class SteamManager : MonoBehaviour
{
  private const int appID = 3217240;
  private static SteamManager instance;
  private static bool everInitialized;
  private bool initialized;
  public static Dictionary<string, SteamManager.ShopPricesObjectData> ShopPricesDataDict = new Dictionary<string, SteamManager.ShopPricesObjectData>();
  private string pendingProductId;

  public static SteamManager Instance
  {
    get
    {
      return (UnityEngine.Object) SteamManager.instance == (UnityEngine.Object) null ? new GameObject(nameof (SteamManager)).AddComponent<SteamManager>() : SteamManager.instance;
    }
  }

  public static bool Initialized => SteamManager.Instance.initialized;

  private void Awake()
  {
    if ((UnityEngine.Object) SteamManager.instance != (UnityEngine.Object) null)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
    else
    {
      SteamManager.instance = this;
      SteamUser.OnMicroTxnAuthorizationResponse += new Action<AppId, ulong, bool>(this.OnPurchaseFinished);
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      if (SteamManager.everInitialized)
        throw new Exception("Tried to Initialize the SteamAPI twice in one session!");
      try
      {
        if (SteamClient.RestartAppIfNecessary(3217240U))
        {
          Application.Quit();
          return;
        }
      }
      catch (DllNotFoundException ex)
      {
        Debug.LogException(new Exception("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + ex?.ToString()), (UnityEngine.Object) this);
        Application.Quit();
        return;
      }
      SteamClient.Init(3217240U);
      this.initialized = true;
      SteamManager.everInitialized = true;
    }
  }

  private void OnDestroy()
  {
    if ((UnityEngine.Object) SteamManager.instance != (UnityEngine.Object) this)
      return;
    SteamManager.instance = (SteamManager) null;
    if (!this.initialized)
      return;
    SteamClient.Shutdown();
  }

  private void Update()
  {
    if (!this.initialized)
      return;
    SteamClient.RunCallbacks();
  }

  public async void InitSteamTransaction(string productId)
  {
    SteamManager steamManager = this;
    int num;
    if (num != 0 && ShopProducts.IsNonConsumable(productId) && ShopProducts.InGameItems.HasPurchasedNonConsumableProduct(productId))
    {
      UI.GetInstance().HideGenericLoading();
    }
    else
    {
      try
      {
        AjaxRequest ajaxRequest = new AjaxRequest();
        string letterIsoLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
        Dictionary<string, object> postData1 = new Dictionary<string, object>()
        {
          {
            "steamUserId",
            (object) CustomerDataController.Instance.GetCurUserID()
          },
          {
            "productid",
            (object) productId
          },
          {
            "lang",
            (object) (letterIsoLanguageName ?? "en")
          }
        };
        if (productId == "sms_multi_reward")
          steamManager.AppendGiveawayEventPostData(postData1);
        steamManager.DebugLogPostData(postData1);
        steamManager.pendingProductId = productId;
        Dictionary<string, object> postData2 = postData1;
        AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(steamManager.InitSteamTransactionCallback);
        string str = await ajaxRequest.PostAsync(postData2, callback, AjaxRequest.DataTitles.InitialiseSteamPayment);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("Steam IAP - Error in InitSteamTransaction() " + ex.Message));
      }
    }
  }

  private void DebugLogPostData(Dictionary<string, object> postData)
  {
    string str = "";
    foreach (KeyValuePair<string, object> keyValuePair in postData)
      str += $"Key: {keyValuePair.Key} Value: {keyValuePair.Value} | ";
  }

  private void AppendGiveawayEventPostData(Dictionary<string, object> postData)
  {
    UnityEngine.Debug.Log((object) "Product is GiveawayEventRedeemAll. Appending Event Id, CurrentDay & Indexes to postData");
    postData.Add("rewardGiveawayEvent", (object) GiveawayEvent.ActiveEventId);
    postData.Add("rewardGiveawayDay", (object) GiveawayEvent.CurrentEvent.CurrentDay.ToString());
    postData.Add("rewardGiveawayIndexes", (object) string.Join(",", GiveawayEvent.ActiveEventIndexes));
  }

  private void InitSteamTransactionCallback(UnityWebRequest response)
  {
    JObject.Parse(response.downloadHandler.text);
  }

  private async void OnPurchaseFinished(AppId appid, ulong orderid, bool success)
  {
    SteamManager steamManager = this;
    int num;
    if (num == 0 || success)
    {
      try
      {
        AjaxRequest ajaxRequest = new AjaxRequest();
        Dictionary<string, object> postData1 = new Dictionary<string, object>()
        {
          {
            "orderId",
            (object) orderid
          }
        };
        if (steamManager.pendingProductId == "sms_multi_reward")
          steamManager.AppendGiveawayEventPostData(postData1);
        Dictionary<string, object> postData2 = postData1;
        AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(steamManager.OnPurchaseFinishedCallBack);
        string str = await ajaxRequest.PostAsync(postData2, callback, AjaxRequest.DataTitles.FinaliseSteamPayment);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("Steam IAP - Error in FinalizeSteamTransaction() " + ex.Message));
      }
    }
    else
    {
      steamManager.pendingProductId = (string) null;
      UI.GetInstance().HideGenericLoading();
    }
  }

  private void OnPurchaseFinishedCallBack(UnityWebRequest response)
  {
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(jobject))
    {
      if (jobject.ContainsKey("userdata"))
        CustomerDataController.Instance.UpdateCustomerData(jobject);
      Helpers.ShowToast(Translation.GetText("purchased"));
      if (!string.IsNullOrEmpty(this.pendingProductId))
      {
        Action<string> purchaseProcessed = ShopController.OnPurchaseProcessed;
        if (purchaseProcessed != null)
          purchaseProcessed(this.pendingProductId);
      }
    }
    this.pendingProductId = (string) null;
    UI.GetInstance().HideGenericLoading();
  }

  public static void ShopPricesUpdate(JObject parsedMetaDeta)
  {
    bool flag = SteamManager.ShopPricesDataDict.Count <= 0;
    Dictionary<string, SteamManager.ShopPricesObjectData> dictionary = new Dictionary<string, SteamManager.ShopPricesObjectData>();
    foreach (KeyValuePair<string, JToken> keyValuePair in JObject.Parse(parsedMetaDeta["SteamItems"].ToString()))
    {
      SteamManager.ShopPricesObjectData pricesObjectData = JsonConvert.DeserializeObject<SteamManager.ShopPricesObjectData>(keyValuePair.Value.ToString());
      if (flag)
        dictionary.Add(keyValuePair.Key, pricesObjectData);
      else if (SteamManager.ShopPricesDataDict.ContainsKey(keyValuePair.Key))
        SteamManager.ShopPricesDataDict[keyValuePair.Key] = pricesObjectData;
      else
        dictionary.Add(keyValuePair.Key, pricesObjectData);
    }
    if (!flag)
      return;
    SteamManager.ShopPricesDataDict = dictionary;
  }

  public static string GetPriceText(string productID)
  {
    Translation.GetText("unavailable");
    try
    {
      return SteamManager.ShopPricesDataDict[productID].GetPriceText();
    }
    catch (Exception ex)
    {
      throw new Exception("###GetShopPrice() -- Error occured, likely missing price, PRODUCT ID == " + productID);
    }
  }

  [Serializable]
  public class ShopPricesObjectData
  {
    [JsonProperty("AUD")]
    public float AUDValue;
    [JsonProperty("BRL")]
    public float BRLValue;
    [JsonProperty("CLP")]
    public float CLPValue;
    [JsonProperty("COP")]
    public float COPValue;
    [JsonProperty("CZK")]
    public float CZKValue;
    [JsonProperty("DKK")]
    public float DKKValue;
    [JsonProperty("EUR")]
    public float EURValue;
    [JsonProperty("GBP")]
    public float GBPValue;
    [JsonProperty("IDR")]
    public float IDRValue;
    [JsonProperty("IQD")]
    public float IQDValue;
    [JsonProperty("JPY")]
    public float JPYValue;
    [JsonProperty("KRW")]
    public float KRWValue;
    [JsonProperty("MYR")]
    public float MYRValue;
    [JsonProperty("MXN")]
    public float MXNValue;
    [JsonProperty("NOK")]
    public float NOKValue;
    [JsonProperty("PLN")]
    public float PLNValue;
    [JsonProperty("SEK")]
    public float SEKValue;
    [JsonProperty("CHF")]
    public float CHFValue;
    [JsonProperty("THB")]
    public float THBValue;
    [JsonProperty("TRY")]
    public float TRYValue;
    [JsonProperty("CNY")]
    public float CNYValue;
    [JsonProperty("USD")]
    public float USDValue;

    public string GetPriceText()
    {
      float num1;
      switch (CustomerDataController.Instance.SteamCurrencyCode)
      {
        case "AUD":
          num1 = this.AUDValue;
          break;
        case "BRL":
          num1 = this.BRLValue;
          break;
        case "CHF":
          num1 = this.CHFValue;
          break;
        case "CLP":
          num1 = this.CLPValue;
          break;
        case "CNY":
          num1 = this.CNYValue;
          break;
        case "COP":
          num1 = this.COPValue;
          break;
        case "CZK":
          num1 = this.CZKValue;
          break;
        case "DKK":
          num1 = this.DKKValue;
          break;
        case "EUR":
          num1 = this.EURValue;
          break;
        case "GBP":
          num1 = this.GBPValue;
          break;
        case "IDR":
          num1 = this.IDRValue;
          break;
        case "IQD":
          num1 = this.IQDValue;
          break;
        case "JPY":
          num1 = this.JPYValue;
          break;
        case "KRW":
          num1 = this.KRWValue;
          break;
        case "MXN":
          num1 = this.MXNValue;
          break;
        case "MYR":
          num1 = this.MYRValue;
          break;
        case "NOK":
          num1 = this.NOKValue;
          break;
        case "PLN":
          num1 = this.PLNValue;
          break;
        case "SEK":
          num1 = this.SEKValue;
          break;
        case "THB":
          num1 = this.THBValue;
          break;
        case "TRY":
          num1 = this.TRYValue;
          break;
        case "USD":
          num1 = this.USDValue;
          break;
        default:
          num1 = -1f;
          break;
      }
      float num2 = num1;
      CultureInfo provider = CultureInfo.CurrentCulture;
      if ((double) num2 == -1.0)
      {
        provider = new CultureInfo("en-US", false);
        num2 = this.USDValue;
      }
      float num3 = num2 / 100f;
      return string.Format((IFormatProvider) provider, "{0:C}", (object) num3);
    }
  }
}
