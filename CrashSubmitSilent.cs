// Decompiled with JetBrains decompiler
// Type: CrashSubmitSilent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class CrashSubmitSilent : MonoBehaviour
{
  private Dictionary<string, object> tempsavedPostData;
  private bool onlyErrorLogNoSaveLocalSav;

  public void SubmitCrash(string report, bool sendErrorLog)
  {
    CustomerDeviceData newDeviceData = CustomerDataController.Instance.GenerateNewDeviceData();
    List<SignedUrlPassBack> signedUrlPassBackList = new List<SignedUrlPassBack>();
    CrashInfo crashInfo = new CrashInfo();
    if (Save.CurrentSlot != -1)
    {
      crashInfo.SaveVersion = Save.buildVersion;
      crashInfo.SaveUid = Save.saveUID;
    }
    Dictionary<string, object> postData = new Dictionary<string, object>()
    {
      {
        "errormessage",
        (object) report
      },
      {
        "crashinfo",
        (object) crashInfo
      },
      {
        "devicedata",
        (object) newDeviceData
      },
      {
        "saveurls",
        (object) signedUrlPassBackList
      }
    };
    if (!sendErrorLog)
    {
      this.PostAsync(postData, new AjaxRequestUnityWebRequestCallback(this.SubmitCrashCallback), AjaxRequest.DataTitles.sendCrashReport);
    }
    else
    {
      this.tempsavedPostData = postData;
      this.GetS3SignedUrl();
    }
  }

  public void SubmitCrashCallback(UnityWebRequest response)
  {
    CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text));
  }

  public void GetS3SignedUrl()
  {
    CustomerDataController.Instance.GetCurUserID();
    this.PostAsync(new Dictionary<string, object>()
    {
      {
        "filenames",
        (object) new string[1]{ "SM25_ErrorLog.txt" }
      }
    }, new AjaxRequestUnityWebRequestCallback(this.GetS3SignedCrashTicketCallback), AjaxRequest.DataTitles.getS3SignedURL);
  }

  public void GetS3SignedCrashTicketCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      List<SignedUrlPassBack> signedUrlPassBackList1 = new List<SignedUrlPassBack>();
      List<SignedUrlPassBack> signedUrlPassBackList2 = JsonConvert.DeserializeObject<List<SignedUrlPassBack>>(data["s3urls"].ToString());
      this.UpdateSubmitCrashSend(signedUrlPassBackList2);
      this.StartTicketFileUploadNoSaves(signedUrlPassBackList2, true);
    }
    else
      this.UpdateSubmitCrashSend();
  }

  private void UpdateSubmitCrashSend(List<SignedUrlPassBack> SignedUrlList = null)
  {
    if (SignedUrlList != null)
    {
      List<string> stringList = new List<string>();
      foreach (SignedUrlPassBack signedUrl in SignedUrlList)
        stringList.Add(signedUrl.PlainURL);
      this.tempsavedPostData["saveurls"] = (object) stringList;
    }
    this.PostAsync(this.tempsavedPostData, new AjaxRequestUnityWebRequestCallback(this.SubmitCrashCallback), AjaxRequest.DataTitles.sendCrashReport);
  }

  public void StartTicketFileUploadNoSaves(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
  {
    RuntimeErrorHandler.GetInstance().StartCoroutine(this.UploadTicketFile(signedURLS, silentUpload));
  }

  public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
  {
    string str = "SM25_ErrorLog.txt";
    string signedUrl = "test";
    foreach (SignedUrlPassBack signedUrlPassBack in signedURLS)
    {
      if (signedUrlPassBack.SignedName.Contains(str))
        signedUrl = signedUrlPassBack.SignedURL;
    }
    byte[] uploadData = File.ReadAllBytes(Application.persistentDataPath + "/outputlog.txt");
    yield return (object) App.instance.StartCoroutine(this.UploadPart(signedUrl, uploadData, silentUpload, 1));
  }

  private IEnumerator UploadPart(
    string signedUrl,
    byte[] uploadData,
    bool silentUpload,
    int partNum)
  {
    using (UnityWebRequest www = UnityWebRequest.Put(signedUrl, uploadData))
    {
      yield return (object) www.SendWebRequest();
      if (!silentUpload)
      {
        if (www.isNetworkError || www.isHttpError)
          Helpers.ShowToast(Translation.GetText("msg-save-failed"));
        else
          Helpers.ShowToast($"{Translation.GetText("upload-complete")} # {partNum.ToString()}");
      }
      else if (!www.isNetworkError)
      {
        int num = www.isHttpError ? 1 : 0;
      }
      yield return (object) ("Finished #" + partNum.ToString());
      www.Dispose();
    }
  }

  public async Task<string> PostAsync(
    Dictionary<string, object> postData,
    AjaxRequestUnityWebRequestCallback callback,
    AjaxRequest.DataTitles linkType = AjaxRequest.DataTitles.generic,
    int timeoutLength = 30)
  {
    string serverURL;
    switch (linkType)
    {
      case AjaxRequest.DataTitles.sendCrashReport:
        serverURL = "https://prod-sm25.invinciblesstudio.com/CreateCrashReport";
        break;
      case AjaxRequest.DataTitles.getS3SignedURL:
        serverURL = "https://prod-sm25.invinciblesstudio.com/GetS3SignedURL";
        break;
      default:
        serverURL = "https://prod-sm25.invinciblesstudio.com/";
        break;
    }
    App.LogConsole("###CrashSubmitSilent.Post(), URL in use:" + serverURL);
    string authToken = await CustomerDataController.GetAuthToken();
    postData.Add("uid", (object) CustomerDataController.Instance.GetCurUserID());
    postData.Add("token", (object) authToken);
    postData.Add("platform", (object) Constants.ASSET_BUNDLE_BUILD_TYPE);
    postData.Add("version", (object) Application.version);
    postData.Add("authtype", (object) "Steam");
    postData.Add("applicationidentifier", (object) Application.identifier);
    string str1 = JsonConvert.SerializeObject((object) postData, Formatting.Indented);
    UnityWebRequest uwr = UnityWebRequest.PostWwwForm(Uri.EscapeUriString(serverURL), str1);
    UploadHandler uploadHandler = (UploadHandler) new UploadHandlerRaw(Encoding.UTF8.GetBytes(str1));
    uploadHandler.contentType = "application/json";
    uwr.uploadHandler = uploadHandler;
    uwr.timeout = timeoutLength;
    using (uwr)
    {
      uwr.SendWebRequest();
      while (!uwr.isDone)
        await Task.Delay(100);
      if (this.isParseable(uwr))
      {
        JObject jobject = JObject.Parse(uwr.downloadHandler.text);
        if (jobject.ContainsKey("metadata"))
        {
          JObject parsedMetaDeta = JObject.Parse(jobject["metadata"].ToString());
          CustomerDataController.Instance.UpdateMetaData(parsedMetaDeta);
        }
      }
      callback(uwr);
    }
    string str2 = "";
    serverURL = (string) null;
    uwr = (UnityWebRequest) null;
    return str2;
  }

  public bool isParseable(UnityWebRequest result)
  {
    bool flag = true;
    try
    {
      JObject.Parse(result.downloadHandler.text);
    }
    catch (Exception ex)
    {
      flag = false;
    }
    return flag;
  }
}
