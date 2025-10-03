// Decompiled with JetBrains decompiler
// Type: Help
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class Help : MonoBehaviour
{
  private const int MinBugReportChars = 10;
  private const int SUBMIT_BUG_SCREEN = 2;
  private const int VIEW_TICKET_SCREEN = 3;
  [SerializeField]
  private Transform loadSpinner;
  [SerializeField]
  private Transform loadingPanel;
  [SerializeField]
  private GameObject helpMenuOption;
  [Header("Buttons")]
  [SerializeField]
  private Button bugReportButton;
  [SerializeField]
  private Button supportTicketButton;
  [SerializeField]
  private Button managerHandbookButton;
  [SerializeField]
  private Button retryButton;
  [SerializeField]
  private Button submitBugReturnButton;
  [SerializeField]
  private Button supportTicketReturnButton;
  [Header("Views")]
  [SerializeField]
  private HelpSubmitBugView submitBugView;
  [SerializeField]
  private HelpSupportTicketView supportTicketView;
  private HelpModel helpModel;
  private Dictionary<string, object> tempsavedPostData;

  public static Help Instance { get; private set; }

  private void Start() => Help.Instance = this;

  public void Init(string defaultErrorMessage)
  {
    this.helpModel = HelpModel.GetInstance();
    if (defaultErrorMessage != "")
      this.DefaultToReportBug();
    this.retryButton.onClick.AddListener(new UnityAction(this.GetInitialData));
    this.retryButton.gameObject.SetActive(false);
    this.managerHandbookButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowManagerHandbookModal));
    this.supportTicketView.Populate();
    if (!Constants.IS_BETA)
    {
      this.bugReportButton.onClick.AddListener((UnityAction) (() =>
      {
        this.helpMenuOption.SetActive(false);
        this.ShowScreens(2);
      }));
      this.supportTicketButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        this.helpMenuOption.SetActive(false);
        this.ShowScreens(3);
      }));
    }
    this.bugReportButton.gameObject.SetActive(Constants.IS_BETA);
    this.supportTicketButton.gameObject.SetActive(Constants.IS_BETA);
    this.submitBugReturnButton.onClick.AddListener(new UnityAction(this.OnClickSubmitBugReturnButton));
    this.supportTicketReturnButton.onClick.AddListener(new UnityAction(this.OnClickTicketSupportReturnButton));
    this.GetInitialData();
    this.ShowScreens(0);
  }

  private void OnClickSubmitBugReturnButton()
  {
    this.submitBugView.gameObject.SetActive(false);
    this.helpMenuOption.SetActive(true);
  }

  private void OnClickTicketSupportReturnButton()
  {
    this.supportTicketView.gameObject.SetActive(false);
    this.helpMenuOption.SetActive(true);
  }

  public void ShowHelpSpinner(bool val)
  {
    if (!((Object) this.loadSpinner != (Object) null))
      return;
    this.retryButton.gameObject.SetActive(false);
    this.loadingPanel.Find("LoadSpin").gameObject.SetActive(true);
    this.loadingPanel.Find("LoadSpin(2)").gameObject.SetActive(true);
    this.loadSpinner.gameObject.SetActive(val);
  }

  public void ShowRetryHelper()
  {
    if (!((Object) this.loadSpinner != (Object) null))
      return;
    this.loadSpinner.gameObject.SetActive(true);
    this.loadingPanel.Find("LoadSpin").gameObject.SetActive(false);
    this.loadingPanel.Find("LoadSpin(2)").gameObject.SetActive(false);
    this.retryButton.gameObject.SetActive(true);
  }

  public void DefaultToReportBug()
  {
    this.helpMenuOption.SetActive(false);
    this.ShowScreens(2);
  }

  public void GetInitialData()
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>(), new AjaxRequestUnityWebRequestCallback(this.GetInitialDataCallback), AjaxRequest.DataTitles.retrieveSupportTickets);
  }

  public void GetInitialDataCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      this.ShowHelpSpinner(false);
      this.helpModel.ticketData = JsonConvert.DeserializeObject<InitialSupportData>(data.ToString()).ticketData;
      if (this.helpModel.ticketData != null && this.helpModel.ticketData.Comments.Count != 0)
      {
        this.supportTicketView.DrawTicket(this.helpModel.ticketData);
        this.bugReportButton.gameObject.SetActive(false);
        this.supportTicketButton.gameObject.SetActive(true);
      }
      else
      {
        this.bugReportButton.gameObject.SetActive(true);
        this.supportTicketButton.gameObject.SetActive(false);
      }
      if (!Constants.IS_BETA)
        return;
      this.bugReportButton.gameObject.SetActive(false);
      this.supportTicketButton.gameObject.SetActive(false);
    }
    else
      this.ShowRetryHelper();
  }

  public void ShowScreens(int ScreenToShow)
  {
    this.supportTicketView.gameObject.SetActive(ScreenToShow == 3);
    this.submitBugView.gameObject.SetActive(ScreenToShow == 2);
  }

  public void GetS3SignedUrl()
  {
    CustomerDataController.Instance.GetCurUserID();
    int selectedSaveSlot = Save.LastSelectedSaveSlot;
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "filenames",
        (object) new string[2]
        {
          Save.GetEasySaveFileName(selectedSaveSlot),
          Save.GetDatabaseFileName(selectedSaveSlot)
        }
      }
    }, new AjaxRequestUnityWebRequestCallback(this.GetS3SignedUrlSupportTicketCallBack), AjaxRequest.DataTitles.getS3SignedURL);
  }

  private void UpdateSubmitBugSend(List<SignedUrlPassBack> SignedUrlList = null)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("please-wait"));
    if (SignedUrlList != null)
    {
      int selectedSaveSlot = Save.LastSelectedSaveSlot;
      Save.GetEasySaveFileName(selectedSaveSlot);
      Save.GetDatabaseFileName(selectedSaveSlot);
      List<string> stringList = new List<string>();
      foreach (SignedUrlPassBack signedUrl in SignedUrlList)
        stringList.Add(signedUrl.PlainURL);
      this.tempsavedPostData["savegameurls"] = (object) stringList;
    }
    ajaxRequest.PostAsync(this.tempsavedPostData, new AjaxRequestUnityWebRequestCallback(this.SubmitBugCallback), AjaxRequest.DataTitles.sendSupportTicket);
  }

  public void GetS3SignedUrlSupportTicketCallBack(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      List<SignedUrlPassBack> signedUrlPassBackList = JsonConvert.DeserializeObject<List<SignedUrlPassBack>>(data["s3urls"].ToString());
      int selectedSaveSlot = Save.LastSelectedSaveSlot;
      this.UpdateSubmitBugSend(signedUrlPassBackList);
      if (selectedSaveSlot == -1)
        return;
      App.instance.upload.StartTicketFileUpload(signedUrlPassBackList);
    }
    else
      this.UpdateSubmitBugSend();
  }

  public void SubmitBug(string report)
  {
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("please-wait"));
    if (report.Length < 10)
    {
      global::UI.GetInstance().HideGenericLoading();
      Helpers.ShowToast(Translation.SingularReplace("enter-bug-description", 10.ToString()));
    }
    else
    {
      this.tempsavedPostData = (Dictionary<string, object>) null;
      AjaxRequest ajaxRequest = new AjaxRequest();
      CustomerDataController.Instance.GenerateNewDeviceData();
      int selectedSaveSlot = Save.LastSelectedSaveSlot;
      List<SignedUrlPassBack> signedUrlPassBackList = new List<SignedUrlPassBack>();
      Dictionary<string, object> postData = new Dictionary<string, object>()
      {
        {
          "message",
          (object) report
        },
        {
          "device",
          (object) CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CustomerDeviceData
        },
        {
          "purchasetotal",
          (object) CustomerDataController.Instance.CustomerDataHolder.Userdata.PurchaseTotal
        },
        {
          "savegameurls",
          (object) signedUrlPassBackList
        }
      };
      if (selectedSaveSlot == -1)
      {
        ajaxRequest.PostAsync(postData, new AjaxRequestUnityWebRequestCallback(this.SubmitBugCallback), AjaxRequest.DataTitles.sendSupportTicket);
      }
      else
      {
        this.tempsavedPostData = postData;
        this.GetS3SignedUrl();
      }
      ModalController.Instance().CloseModal();
    }
  }

  public void SubmitBugCallback(UnityWebRequest response)
  {
    string text;
    if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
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
    global::UI.GetInstance().HideGenericLoading();
    Helpers.ShowToast(text);
  }

  public void SwitchToSubmitBug()
  {
    this.helpMenuOption.SetActive(false);
    this.ShowScreens(2);
  }
}
