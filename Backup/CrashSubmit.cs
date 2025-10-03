// Decompiled with JetBrains decompiler
// Type: CrashSubmit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class CrashSubmit : MonoBehaviour
{
  private Dictionary<string, object> tempsavedPostData;
  private bool onlyErrorLogNoSaveLocalSave;

  public void SubmitCrash(
    string report,
    string userComment,
    bool HasAlreadyUploaded,
    bool sendErrorLog,
    bool onlyErrorLogNoSave = false)
  {
    ModalController.Instance().CloseModal();
    UI.GetInstance().ShowGenericLoading(Translation.GetText("please-wait"));
    AjaxRequest ajaxRequest = new AjaxRequest();
    CustomerDataController.Instance.GenerateNewDeviceData();
    int selectedSaveSlot = Save.LastSelectedSaveSlot;
    List<SignedUrlPassBack> signedUrlPassBackList = new List<SignedUrlPassBack>();
    CrashInfo crashInfo = new CrashInfo();
    if (Save.CurrentSlot == selectedSaveSlot)
    {
      crashInfo.SaveVersion = Save.buildVersion;
      crashInfo.SaveUid = Save.saveUID;
    }
    else
    {
      try
      {
        if (selectedSaveSlot > -1)
        {
          SaveMetadata saveMetadata = Save.LoadMetaData(selectedSaveSlot);
          if (saveMetadata != null)
          {
            crashInfo.SaveVersion = saveMetadata.BuildVersion;
            crashInfo.SaveUid = saveMetadata.SaveUID;
          }
        }
      }
      catch (Exception ex)
      {
      }
    }
    if (string.IsNullOrEmpty(userComment) || string.IsNullOrWhiteSpace(userComment))
      userComment = "No Comment Submitted.";
    crashInfo.UserComment = userComment;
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
        (object) CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CustomerDeviceData
      },
      {
        "saveurls",
        (object) signedUrlPassBackList
      }
    };
    if (selectedSaveSlot == -1 || HasAlreadyUploaded && !onlyErrorLogNoSave)
    {
      ajaxRequest.PostAsync(postData, new AjaxRequestUnityWebRequestCallback(this.SubmitCrashCallback), AjaxRequest.DataTitles.sendCrashReport);
    }
    else
    {
      this.tempsavedPostData = postData;
      this.GetS3SignedUrl(sendErrorLog, onlyErrorLogNoSave);
    }
  }

  public void SubmitCrashCallback(UnityWebRequest response)
  {
    string text;
    if ((CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)) ? 1 : 0) != 0)
      text = Translation.TemplateReplace(Translation.GetText("bug-report-success"), new Dictionary<string, string>()
      {
        {
          "Bug Report",
          Translation.GetText("bug-report")
        }
      });
    else
      text = Translation.TemplateReplace(Translation.GetText("bug-report-failure"), new Dictionary<string, string>()
      {
        {
          "Bug Report",
          Translation.GetText("bug-report")
        }
      });
    Helpers.ShowToast(text);
    UI.GetInstance().HideGenericLoading();
    ModalController.Instance().CloseModal();
  }

  public void GetS3SignedUrl(bool sendErrorLog, bool onlyErrorLogNoSave = false)
  {
    CustomerDataController.Instance.GetCurUserID();
    int selectedSaveSlot = Save.LastSelectedSaveSlot;
    string easySaveFileName = Save.GetEasySaveFileName(selectedSaveSlot);
    string databaseFileName = Save.GetDatabaseFileName(selectedSaveSlot);
    string str = "SM25_ErrorLog.txt";
    string[] strArray;
    if (sendErrorLog && !onlyErrorLogNoSave)
      strArray = new string[3]
      {
        easySaveFileName,
        databaseFileName,
        str
      };
    else if (sendErrorLog & onlyErrorLogNoSave)
    {
      strArray = new string[1]{ str };
      this.onlyErrorLogNoSaveLocalSave = onlyErrorLogNoSave;
    }
    else
      strArray = new string[2]
      {
        easySaveFileName,
        databaseFileName
      };
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "filenames",
        (object) strArray
      }
    }, new AjaxRequestUnityWebRequestCallback(this.GetS3SignedCrashTicketCallback), AjaxRequest.DataTitles.getS3SignedURL);
  }

  public void GetS3SignedCrashTicketCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      List<SignedUrlPassBack> signedUrlPassBackList = JsonConvert.DeserializeObject<List<SignedUrlPassBack>>(data["s3urls"].ToString());
      int selectedSaveSlot = Save.LastSelectedSaveSlot;
      this.UpdateSubmitCrashSend(signedUrlPassBackList);
      if (this.onlyErrorLogNoSaveLocalSave)
      {
        this.StartTicketFileUploadNoSaves(signedUrlPassBackList, true);
      }
      else
      {
        if (selectedSaveSlot == -1)
          return;
        App.instance.upload.StartTicketFileUpload(signedUrlPassBackList, true);
      }
    }
    else
      this.UpdateSubmitCrashSend();
  }

  private void UpdateSubmitCrashSend(List<SignedUrlPassBack> SignedUrlList = null)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    if (SignedUrlList != null)
    {
      List<string> stringList = new List<string>();
      foreach (SignedUrlPassBack signedUrl in SignedUrlList)
        stringList.Add(signedUrl.PlainURL);
      this.tempsavedPostData["saveurls"] = (object) stringList;
    }
    ajaxRequest.PostAsync(this.tempsavedPostData, new AjaxRequestUnityWebRequestCallback(this.SubmitCrashCallback), AjaxRequest.DataTitles.sendCrashReport);
  }

  public void StartTicketFileUploadNoSaves(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
  {
    App.GetInstance().StartCoroutine(this.UploadTicketFile(signedURLS, silentUpload));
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
}
