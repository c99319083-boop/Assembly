// Decompiled with JetBrains decompiler
// Type: HelpSupportTicketView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class HelpSupportTicketView : MonoBehaviour
{
  private const int MinSupportReplyChars = 4;
  private const int TicketStatusClosed = 3;
  private GameObject supportTicketConversation;
  private GameObject supportTicketCustomerMsg;
  private GameObject supportTicketStaffMsg;
  private GameObject supportTicketMessageBox;
  private Button supportTicketMessageBtn;
  private long cacheSupportTicketDate;

  public void Populate()
  {
    this.supportTicketConversation = this.transform.Find("ConversationPanel/Conversation").gameObject;
    this.supportTicketCustomerMsg = this.transform.Find("ConversationPanel/Conversation/CustomerMessage").gameObject;
    this.supportTicketStaffMsg = this.transform.Find("ConversationPanel/Conversation/StaffMessage").gameObject;
    this.supportTicketMessageBox = this.transform.Find("InputBox/InputField").gameObject;
    this.transform.Find("InputBox/InputField/Placeholder").GetComponent<Text>().text = Translation.GetText("enter-text");
    this.supportTicketMessageBtn = this.transform.Find("InputBox/SendBtn").GetComponent<Button>();
    this.supportTicketMessageBtn.onClick.RemoveAllListeners();
    this.supportTicketMessageBtn.onClick.AddListener((UnityAction) (() => this.SendReply()));
    this.ClearScreen();
  }

  public void DrawTicket(TicketData ticketData)
  {
    this.cacheSupportTicketDate = 0L;
    if (!(ticketData.TicketID != "0") || string.IsNullOrEmpty(ticketData.TicketID) || string.IsNullOrWhiteSpace(ticketData.TicketID))
      return;
    this.cacheSupportTicketDate = ticketData.Date;
    for (int index = 0; index < ticketData.Comments.Count; ++index)
    {
      string str = $"t_{ticketData.TicketID}_{index.ToString()}";
      if ((UnityEngine.Object) this.supportTicketConversation.transform.Find(str) == (UnityEngine.Object) null)
        this.AddSupportTicketMessage(str, ticketData.Comments[index]);
    }
    if (ticketData.Status != 3)
      return;
    this.transform.Find("InputBox").gameObject.SetActive(false);
    this.transform.Find("ConversationPanel/Conversation/TicketClosed").gameObject.SetActive(true);
    this.transform.Find("ConversationPanel/Conversation/TicketClosed").SetAsLastSibling();
    this.transform.Find("ConversationPanel/Conversation/TicketClosed/SendBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Help.Instance.SwitchToSubmitBug()));
    this.transform.Find("ConversationPanel/Conversation/TicketClosed/SendBtn").gameObject.SetActive(true);
    this.transform.Find("ConversationPanel/Conversation/TicketClosed/SendBtn/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("submit-bug");
    this.transform.Find("ConversationPanel/Conversation/TicketClosed/MessageBubble/Text").GetComponent<Text>().text = Translation.GetText("ticket-closed");
  }

  public void AddSupportTicketMessage(string msgId, SupportMessage supportMessage)
  {
    int num = Translation.GetLanguageISOCultureCode(PlayerPrefs.GetString("PrefLang")) == "en-EN" ? 1 : 0;
    GameObject gameObject;
    string str;
    if (supportMessage.UserComment)
    {
      gameObject = UnityEngine.Object.Instantiate<GameObject>(this.supportTicketCustomerMsg.gameObject, this.supportTicketConversation.transform, false);
      str = CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName;
    }
    else
    {
      gameObject = UnityEngine.Object.Instantiate<GameObject>(this.supportTicketStaffMsg.gameObject, this.supportTicketConversation.transform, false);
      str = Translation.GetText("support");
    }
    Transform transform1 = gameObject.transform.Find("MessageBubble");
    Transform transform2 = gameObject.transform.Find("MessageInfo");
    DateTime timeMilliseconds = TimeDateHelpers.UnixTimeStampToDateTimeMilliseconds(supportMessage.CommentDate);
    transform1.GetComponentInChildren<TextMeshProUGUI>().text = supportMessage.Comment;
    transform2.Find("Name").GetComponent<TextMeshProUGUI>().text = str;
    transform2.Find("DateTime").GetComponent<TextMeshProUGUI>().text = timeMilliseconds.DateMonthAbbrvYearHourMinutes();
    gameObject.name = msgId;
    gameObject.SetActive(true);
  }

  public void SendReply()
  {
    string text = this.supportTicketMessageBox.GetComponent<InputField>().text;
    if (text.Length >= 4)
    {
      AjaxRequest ajaxRequest = new AjaxRequest();
      Dictionary<string, object> dictionary = new Dictionary<string, object>()
      {
        {
          "message",
          (object) text
        },
        {
          "supportdate",
          (object) this.cacheSupportTicketDate
        }
      };
      if ((UnityEngine.Object) Help.Instance != (UnityEngine.Object) null)
        Help.Instance.ShowHelpSpinner(true);
      Dictionary<string, object> postData = dictionary;
      AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(this.SendMessageCallback);
      ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.sendSupportTicketReply);
    }
    else
      Helpers.ShowToast(Translation.SingularReplace("enter-valid-feedback", 4.ToString()));
  }

  public void SendMessageCallback(UnityWebRequest response)
  {
    int num = CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)) ? 1 : 0;
    GameObject gameObject = GameObject.Find("SubmitBug_Modal(Clone)");
    string text;
    if (num != 0)
    {
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        ModalController.Instance().CloseAllModals();
      text = Translation.SingularReplace("bug-report-success", Translation.GetText("bug-report"));
    }
    else
    {
      text = Translation.SingularReplace("bug-report-failure", Translation.GetText("bug-report"));
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null && (UnityEngine.Object) Help.Instance != (UnityEngine.Object) null)
        Help.Instance.ShowHelpSpinner(false);
    }
    Helpers.ShowToast(text);
  }

  public void ClearScreen()
  {
    foreach (Transform transform in this.transform.Find("ConversationPanel/Conversation").gameObject.transform)
    {
      if (transform.name == "StaffMessage" || transform.name == "CustomerMessage" || transform.name == "TicketClosed")
        transform.gameObject.SetActive(false);
      else
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
  }
}
