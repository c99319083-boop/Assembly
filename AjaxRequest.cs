// Decompiled with JetBrains decompiler
// Type: AjaxRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public class AjaxRequest
{
  private const int DefaultTimeout = 30;

  public bool IsParseable(string webResponseText, out JObject jsonData)
  {
    try
    {
      jsonData = JObject.Parse(webResponseText);
    }
    catch (Exception ex)
    {
      jsonData = (JObject) null;
      return false;
    }
    return true;
  }

  public async Task<string> PostAsync(
    Dictionary<string, object> postData,
    AjaxRequestUnityWebRequestCallback callback,
    AjaxRequest.DataTitles linkType = AjaxRequest.DataTitles.generic,
    int timeoutLength = 30,
    Dictionary<string, object> callBackedVars = null)
  {
    Dictionary<string, object> tempPayloadObj = new Dictionary<string, object>();
    if (postData != null)
      tempPayloadObj = postData.ToDictionary<KeyValuePair<string, object>, string, object>((Func<KeyValuePair<string, object>, string>) (entry => entry.Key), (Func<KeyValuePair<string, object>, object>) (entry => entry.Value));
    string serverURL = AjaxRequest.GetServerUrl(linkType);
    App.LogConsole("###AjaxRequest.Post(), URL in use:" + serverURL);
    string authToken = await CustomerDataController.GetAuthToken();
    string curUserId = CustomerDataController.Instance.GetCurUserID();
    postData.Add("token", (object) authToken);
    postData.Add("uid", (object) curUserId);
    postData.Add("platform", (object) Constants.ASSET_BUNDLE_BUILD_TYPE);
    postData.Add("version", (object) Application.version);
    postData.Add("authtype", (object) "Steam");
    postData.Add("applicationidentifier", (object) Application.identifier);
    if (callBackedVars != null)
      postData.Add(nameof (callback), (object) JsonConvert.SerializeObject((object) callBackedVars, Formatting.Indented));
    string str1 = JsonConvert.SerializeObject((object) postData, Formatting.Indented);
    UnityWebRequest uwr = UnityWebRequest.PostWwwForm(Uri.EscapeUriString(serverURL), str1);
    UploadHandler uploadHandler = (UploadHandler) new UploadHandlerRaw(Encoding.UTF8.GetBytes(str1));
    uploadHandler.contentType = "application/json";
    uwr.uploadHandler = uploadHandler;
    uwr.timeout = timeoutLength;
    ++ServerRequestController.Instance.requestAttempts;
    string str2;
    using (uwr)
    {
      uwr.SendWebRequest();
      while (!uwr.isDone)
        await Task.Delay(100);
      string text = uwr.downloadHandler.text;
      JObject jsonData;
      if (!this.IsParseable(text, out jsonData) || uwr.isNetworkError)
      {
        this.HandleSpecificError(tempPayloadObj, linkType, callback, uwr, timeoutLength, callBackedVars);
      }
      else
      {
        ServerRequestController.Instance.ResetHideLoadingPanel();
        if (jsonData.ContainsKey("metadata"))
        {
          string json = jsonData["metadata"].ToString();
          if (!string.IsNullOrEmpty(json))
          {
            JObject parsedMetaDeta = JObject.Parse(json);
            CustomerDataController.Instance.UpdateMetaData(parsedMetaDeta);
          }
        }
        AjaxRequestUnityWebRequestCallback webRequestCallback = callback;
        if (webRequestCallback != null)
          webRequestCallback(uwr);
      }
      str2 = uwr == null || uwr.downloadHandler == null ? "" : text;
    }
    tempPayloadObj = (Dictionary<string, object>) null;
    serverURL = (string) null;
    uwr = (UnityWebRequest) null;
    return str2;
  }

  public static async Task SimplePost(
    Dictionary<string, object> postData,
    AjaxRequestUnityWebRequestCallback callback,
    AjaxRequest.DataTitles link,
    int timeoutLength = 30)
  {
    postData.Add("uid", (object) CustomerDataController.Instance.GetCurUserID());
    Dictionary<string, object> dictionary = postData;
    dictionary.Add("token", (object) await CustomerDataController.GetAuthToken());
    dictionary = (Dictionary<string, object>) null;
    postData.Add("platform", (object) Constants.ASSET_BUNDLE_BUILD_TYPE);
    postData.Add("version", (object) Application.version);
    postData.Add("authtype", (object) "Steam");
    postData.Add("applicationidentifier", (object) Application.identifier);
    UnityWebRequestAsyncOperation asyncOperation;
    using (UnityWebRequest webRequest = UnityWebRequest.Post(AjaxRequest.GetServerUrl(link), JsonConvert.SerializeObject((object) postData), "application/json"))
    {
      webRequest.timeout = timeoutLength;
      asyncOperation = webRequest.SendWebRequest();
      while (!asyncOperation.isDone)
        await Task.Delay(10);
      callback(webRequest);
    }
    asyncOperation = (UnityWebRequestAsyncOperation) null;
  }

  private static string GetServerUrl(AjaxRequest.DataTitles linkType)
  {
    string serverUrl;
    switch (linkType)
    {
      case AjaxRequest.DataTitles.consumeCashToAdd:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ConsumeCashToAdd";
        break;
      case AjaxRequest.DataTitles.sendUpFailedRecoverItemTicket:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/CreateFailedPayment";
        break;
      case AjaxRequest.DataTitles.buyNonIapItem:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/BuyNonIapItems";
        break;
      case AjaxRequest.DataTitles.sendCrashReport:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/CreateCrashReport";
        break;
      case AjaxRequest.DataTitles.getS3SignedURL:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GetS3SignedURL";
        break;
      case AjaxRequest.DataTitles.sendFeedBack:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/SubmitFeedback";
        break;
      case AjaxRequest.DataTitles.sendSupportTicketReply:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/SendReply";
        break;
      case AjaxRequest.DataTitles.sendSupportTicket:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/CreateSupportTicket";
        break;
      case AjaxRequest.DataTitles.retrieveSupportTickets:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/RetrieveSupportTickets";
        break;
      case AjaxRequest.DataTitles.careerHistoryRetrieve:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/RetrieveUserCareerHistory";
        break;
      case AjaxRequest.DataTitles.giveFreepack:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GiveFreePack";
        break;
      case AjaxRequest.DataTitles.consumeItem:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ConsumeItems";
        break;
      case AjaxRequest.DataTitles.ClaimStarterRewardBundlePack:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/RewardStarterUserBundle";
        break;
      case AjaxRequest.DataTitles.claimDailyLogin:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ClaimDailyLoginReward";
        break;
      case AjaxRequest.DataTitles.claimPreOrderBonus:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GiveReleaseDayRewards";
        break;
      case AjaxRequest.DataTitles.datapacksUpload:
        serverUrl = "https://api.footballdatapacks.com/v1/UploadDatapack";
        break;
      case AjaxRequest.DataTitles.datapacksUploadURL:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/CreateDatapackURL";
        break;
      case AjaxRequest.DataTitles.datapacksRetrieve:
        serverUrl = "https://api.footballdatapacks.com/v1/RetrieveDatapackList";
        break;
      case AjaxRequest.DataTitles.datapacksSearch:
        serverUrl = "https://api.footballdatapacks.com/v1/SearchDatapacks";
        break;
      case AjaxRequest.DataTitles.serverAuthFirebase:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/AuthenticateFirebaseUser";
        break;
      case AjaxRequest.DataTitles.serverRetrieveData:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/RetrieveUserData";
        break;
      case AjaxRequest.DataTitles.serverSaveData:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/SaveUserManagerProfile";
        break;
      case AjaxRequest.DataTitles.generic:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/";
        break;
      case AjaxRequest.DataTitles.GDPRDataRequest:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GDPRRequestData";
        break;
      case AjaxRequest.DataTitles.GDPRDataDeletion:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GDPRRequestAccountDeletion";
        break;
      case AjaxRequest.DataTitles.GiveIngameReward:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GiveIngameReward";
        break;
      case AjaxRequest.DataTitles.ApplyCashTokens:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ApplyCashTokens";
        break;
      case AjaxRequest.DataTitles.ConfirmCashTokens:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ConfirmCashTokens";
        break;
      case AjaxRequest.DataTitles.GetEvent:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GetEvent";
        break;
      case AjaxRequest.DataTitles.GetEventProgress:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/GetEventProgress";
        break;
      case AjaxRequest.DataTitles.UpdateEventProgress:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/UpdateEventProgress";
        break;
      case AjaxRequest.DataTitles.ResetEventProgress:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ResetEventProgress";
        break;
      case AjaxRequest.DataTitles.ClaimEventReward:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ClaimEventReward";
        break;
      case AjaxRequest.DataTitles.ReportDataPack:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ReportDatapack";
        break;
      case AjaxRequest.DataTitles.InitialiseSteamPayment:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/InitialiseSteamPayment";
        break;
      case AjaxRequest.DataTitles.FinaliseSteamPayment:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/FinaliseSteamPayment";
        break;
      case AjaxRequest.DataTitles.SteamServerAuth:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/AuthenticateUser";
        break;
      case AjaxRequest.DataTitles.ClaimGiveawayReward:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ClaimFreeGiveawayReward";
        break;
      case AjaxRequest.DataTitles.ClaimObjectiveReward:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ClaimObjectiveReward";
        break;
      case AjaxRequest.DataTitles.RewardXP:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/RewardXP";
        break;
      case AjaxRequest.DataTitles.ClaimFreeGiftReward:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/ClaimFreeGift";
        break;
      case AjaxRequest.DataTitles.PurchaseManagerTrait:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/PurchaseManagerTrait";
        break;
      default:
        serverUrl = "https://prod-sm25.invinciblesstudio.com/";
        break;
    }
    return serverUrl;
  }

  private void HandleSpecificError(
    Dictionary<string, object> tempLoad,
    AjaxRequest.DataTitles linkType,
    AjaxRequestUnityWebRequestCallback callback,
    UnityWebRequest response,
    int timeoutLength,
    Dictionary<string, object> callBackedVars = null)
  {
    if ((UnityEngine.Object) UI.GetInstance() != (UnityEngine.Object) null)
      UI.GetInstance().HideGenericLoading();
    string text = Translation.GetText("error-server");
    if (callBackedVars == null)
      ServerRequestController.Instance.ShowRetryError(text, true, (UnityAction) (() => this.PostAsync(tempLoad, callback, linkType, timeoutLength)));
    else
      ServerRequestController.Instance.ShowRetryError(text, true, (UnityAction) (() => this.PostAsync(tempLoad, callback, linkType, timeoutLength, callBackedVars)));
  }

  public enum DataTitles
  {
    consumeCashToAdd,
    sendUpFailedRecoverItemTicket,
    buyNonIapItem,
    sendCrashReport,
    getS3SignedURL,
    sendFeedBack,
    sendSupportTicketReply,
    sendSupportTicket,
    retrieveSupportTickets,
    careerHistorySaveEntry,
    careerHistoryRetrieve,
    giveFreepack,
    consumeItem,
    managerLevelUp,
    ClaimStarterRewardBundlePack,
    claimDailyLogin,
    claimPreOrderBonus,
    newsFeedRetrieve,
    datapacksUpload,
    datapacksUploadURL,
    datapacksRetrieve,
    datapacksSearch,
    serverAuthFirebase,
    serverRetrieveData,
    serverSaveData,
    giveChallengeReward,
    generic,
    ProcessPredictions,
    ClaimPredictionsPrize,
    GDPRDataRequest,
    GDPRDataDeletion,
    GiveIngameReward,
    ApplyCashTokens,
    ConfirmCashTokens,
    GetEvent,
    GetEventProgress,
    UpdateEventProgress,
    ResetEventProgress,
    ClaimEventReward,
    ReportDataPack,
    InitialiseSteamPayment,
    FinaliseSteamPayment,
    SteamServerAuth,
    ClaimGiveawayReward,
    ClaimObjectiveReward,
    RewardXP,
    ClaimFreeGiftReward,
    PurchaseManagerTrait,
  }
}
