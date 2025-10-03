// Decompiled with JetBrains decompiler
// Type: InboxScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InboxScreen : MonoBehaviour
{
  private const float ScrollTime = 0.4f;
  public static Action<int> OnMessageRead;
  public static Action<int> OnUpdateUnreadMessageCount;
  public static Dictionary<GameObject, int> MessageHeaders = new Dictionary<GameObject, int>();
  [SerializeField]
  private Sprite positiveSprite;
  [SerializeField]
  private Sprite negativeSprite;
  [Header("Club Message Components")]
  [SerializeField]
  private List<ManagerCard> managerCards;
  [Header("Player Message Components")]
  [SerializeField]
  private PlayerCard singlePlayerCard;
  [SerializeField]
  private List<PlayerCard> playerCards;
  private GameObject InboxContainer;
  private GameObject MessageContainer;
  private ScrollRect scrollRect;
  private GameObject barButton1;
  private GameObject barButton2;
  private GameObject barButton3;
  private GameObject barResponseButton;
  private GameObject barButtonShop;
  private GameObject barButtonVid;
  private GameObject barButtonBoost;
  private GameObject barButtonCoins;
  private GameObject inboxPanel;
  private GameObject messageRow;
  private GameObject dateRow;
  private GameObject noMessageText;
  private List<MessageFilterType> activeFilterTypes = new List<MessageFilterType>();
  private TMP_Dropdown FilterDropdown;

  public static GameObject CurrentMessagePanel { get; set; }

  public static Message CurrentMessage { get; set; }

  public int CurrentMessageID { get; set; }

  public static RectTransform SelectedMessagePosition(int messageID)
  {
    GameObject gameObject1 = InboxScreen.MessageHeaders.Where<KeyValuePair<GameObject, int>>((Func<KeyValuePair<GameObject, int>, bool>) (x => x.Value == messageID)).Select<KeyValuePair<GameObject, int>, GameObject>((Func<KeyValuePair<GameObject, int>, GameObject>) (x => x.Key)).FirstOrDefault<GameObject>();
    if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
      return gameObject1.GetComponent<RectTransform>();
    GameObject gameObject2 = InboxScreen.MessageHeaders.Select<KeyValuePair<GameObject, int>, GameObject>((Func<KeyValuePair<GameObject, int>, GameObject>) (x => x.Key)).FirstOrDefault<GameObject>();
    return !((UnityEngine.Object) gameObject2 != (UnityEngine.Object) null) ? (RectTransform) null : gameObject2.GetComponent<RectTransform>();
  }

  public static void UpdateMessage(
    Message eventMessage,
    string playerResponse,
    string chosenOption = null,
    bool neutralResponse = false)
  {
    if (eventMessage == null)
      return;
    if (!string.IsNullOrEmpty(chosenOption))
    {
      InboxScreen.CreateManagerText(chosenOption);
      eventMessage.Text += $"{(ValueType) '⫬'} {"⌐"} {chosenOption}";
    }
    if (playerResponse != null)
    {
      if (neutralResponse)
      {
        InboxScreen.CreateNeutralText(playerResponse);
        eventMessage.Text += $"{(ValueType) '⫬'} {"⫭"} {playerResponse}";
      }
      else
      {
        InboxScreen.CreatePlayerText(playerResponse);
        eventMessage.Text += $"{(ValueType) '⫬'} {"⌙"} {playerResponse}";
      }
    }
    if (global::UI.GetInstance().g_currentscreen == 26 && (UnityEngine.Object) InboxScreen.CurrentMessagePanel != (UnityEngine.Object) null)
    {
      Transform transform = InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel/MessageRespPanel");
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
        transform.gameObject.SetActive(false);
    }
    else
      eventMessage.Read = false;
    eventMessage.HasResponses = false;
    eventMessage.Date = Game.instance.CurrentDate;
  }

  public static void AppendMessage(Message eventMessage, string textToAppend, bool timeStamp = false)
  {
    if (eventMessage == null)
      return;
    if (!timeStamp)
    {
      InboxScreen.CreateNeutralText(textToAppend);
      eventMessage.Text += $"{(ValueType) '⫬'} {"⫭"} {textToAppend}";
    }
    else
    {
      InboxScreen.CreateTimeStampText(textToAppend);
      eventMessage.Text += $"{(ValueType) '⫬'} {"￢"} {textToAppend}";
    }
  }

  private static void CreatePlayerText(string playerResponse)
  {
    InboxScreen.CreateTextChainElement("LeftMessageHolder", playerResponse);
  }

  private static void CreateManagerText(string chosenOption)
  {
    InboxScreen.CreateTextChainElement("RightMessageHolder", chosenOption);
  }

  private static void CreateTimeStampText(string timeStamp)
  {
    InboxScreen.CreateTextChainElement("TimeStampMessageHolder", timeStamp);
  }

  private static void CreateNeutralText(string textMessage, bool timeStamp = false)
  {
    if (global::UI.GetInstance().g_currentscreen != 26 || !((UnityEngine.Object) InboxScreen.CurrentMessagePanel != (UnityEngine.Object) null))
      return;
    Transform transform = InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel");
    if (!((UnityEngine.Object) transform.Find("CenterMessageHolder") != (UnityEngine.Object) null))
      return;
    transform.transform.Find("CenterMessageHolder/Panel/Image").gameObject.SetActive(false);
    bool moraleText = textMessage.Contains("morale");
    InboxScreen.CreateTextChainElement("CenterMessageHolder", textMessage, moraleText);
  }

  private static void DisplayMoraleArrow(string textMessage, Transform responseHolder)
  {
    Sprite sprite = textMessage.Contains("risen") ? global::UI.GetInstance().InboxScreen.positiveSprite : global::UI.GetInstance().InboxScreen.negativeSprite;
    responseHolder.transform.Find("Panel/Image").GetComponent<Image>().sprite = sprite;
  }

  private static void CreateTextChainElement(
    string messageHolderType,
    string textMessage,
    bool moraleText = false)
  {
    if (global::UI.GetInstance().g_currentscreen != 26 || !((UnityEngine.Object) InboxScreen.CurrentMessagePanel != (UnityEngine.Object) null))
      return;
    Transform parent = InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel");
    if (!((UnityEngine.Object) parent != (UnityEngine.Object) null))
      return;
    Transform transform = parent.Find(messageHolderType);
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(transform.gameObject, parent);
    gameObject.transform.Find("Panel/Text").GetComponent<TMP_Text>().text = textMessage;
    if (moraleText)
    {
      gameObject.transform.Find("Panel/Image").gameObject.SetActive(true);
      InboxScreen.DisplayMoraleArrow(textMessage, gameObject.transform);
    }
    InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel/MessageRespPanel").SetAsLastSibling();
    gameObject.SetActive(true);
  }

  private void OnEnable()
  {
    InboxScreen.OnUpdateUnreadMessageCount += new Action<int>(this.UpdateUnreadMessageBlob);
  }

  private void OnDisable()
  {
    InboxScreen.OnUpdateUnreadMessageCount -= new Action<int>(this.UpdateUnreadMessageBlob);
  }

  private void Awake()
  {
    this.InboxContainer = this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer").gameObject;
    this.scrollRect = this.InboxContainer.transform.Find("ScrollView").GetComponent<ScrollRect>();
    this.MessageContainer = this.transform.Find("ScreenContainer/ScreenContent/MessageContainer").gameObject;
    this.barButton1 = this.MessageContainer.transform.Find("ButtonPanel/Button1").gameObject;
    this.barButton2 = this.MessageContainer.transform.Find("ButtonPanel/Button2").gameObject;
    this.barButton3 = this.MessageContainer.transform.Find("ButtonPanel/Button3").gameObject;
    this.barResponseButton = this.MessageContainer.transform.Find("ButtonPanel/ResponseButton").gameObject;
    this.barButtonShop = this.MessageContainer.transform.Find("ButtonPanel/ShopBtn").gameObject;
    this.barButtonVid = this.MessageContainer.transform.Find("ButtonPanel/WatchVidBtn").gameObject;
    this.barButtonBoost = this.MessageContainer.transform.Find("ButtonPanel/BoostBtn").gameObject;
    this.barButtonCoins = this.MessageContainer.transform.Find("ButtonPanel/CoinBuyBtn").gameObject;
  }

  public void DrawInboxScreen(int messageID = -1, bool displayMessage = false, MessageFilterType filter = MessageFilterType.All)
  {
    this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/Header/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("inbox");
    this.FilterDropdown = this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/Header/DropDownButton").GetComponent<TMP_Dropdown>();
    this.inboxPanel = this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/ScrollView/Viewport/InboxPanel").gameObject;
    this.messageRow = this.inboxPanel.transform.Find("MessageRow").gameObject;
    this.dateRow = this.inboxPanel.transform.Find("DateRow").gameObject;
    this.noMessageText = this.transform.Find("ScreenContainer/ScreenContent/Inbox/NoMessageText").gameObject;
    if (messageID == -1)
    {
      filter = MessageFilterType.All;
      messageID = this.FindOldestUnread();
    }
    if (filter != MessageFilterType.All)
      this.UpdateFilterDropdown((int) filter);
    else
      this.SetupFilterDropDown();
    this.DrawScreen(messageID, displayMessage, filter);
  }

  private void UpdateFilterDropdown(int filterValue)
  {
    this.FilterDropdown.SetValueWithoutNotify(filterValue);
    this.FilterDropdown.RefreshShownValue();
  }

  private void SetupFilterDropDown()
  {
    this.FilterDropdown.options.Clear();
    this.activeFilterTypes = new List<MessageFilterType>();
    Enum.GetValues(typeof (MessageFilterType));
    this.activeFilterTypes = Game.instance.CurrentManagedClub.messages.Select<Message, MessageFilterType>((Func<Message, MessageFilterType>) (x => x.FilterType)).Distinct<MessageFilterType>().ToList<MessageFilterType>();
    this.activeFilterTypes.Add(MessageFilterType.All);
    this.activeFilterTypes.Sort();
    foreach (MessageFilterType activeFilterType in this.activeFilterTypes)
      this.FilterDropdown.options.Add(new TMP_Dropdown.OptionData()
      {
        text = this.GetFilterName(activeFilterType)
      });
    this.FilterDropdown.RefreshShownValue();
    this.FilterDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 => this.DrawScreen(-1, true, this.activeFilterTypes[this.FilterDropdown.value])));
  }

  private string GetFilterName(MessageFilterType filterType)
  {
    switch (filterType)
    {
      case MessageFilterType.All:
        return Translation.GetText("all");
      case MessageFilterType.Club:
        return Translation.GetText("club");
      case MessageFilterType.Player:
        return Translation.GetText("Squad-Player");
      case MessageFilterType.Competition:
        return Translation.GetText("competitions");
      case MessageFilterType.Transfer:
        return Translation.GetText("transfers");
      case MessageFilterType.Manager:
        return Translation.GetText("Squad-Manager");
      case MessageFilterType.Job:
        return Translation.GetText("jobs");
      case MessageFilterType.Shop:
        return Translation.GetText("purchase");
      case MessageFilterType.Media:
        return Translation.GetText("media");
      case MessageFilterType.Award:
        return Translation.GetText("awards");
      case MessageFilterType.Event:
        return Translation.GetText("event");
      default:
        return string.Empty;
    }
  }

  private int FindOldestUnread()
  {
    return Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => !x.Read)).Select<Message, int>((Func<Message, int>) (x => x.MessageId)).FirstOrDefault<int>();
  }

  public void RefreshInboxScreen(int messageID = -1, bool newEvent = false)
  {
    MessageFilterType messageFilterType = MessageFilterType.All;
    this.SetupFilterDropDown();
    if (messageID < 0 && global::UI.GetInstance().g_currentscreen == 26)
    {
      messageFilterType = (MessageFilterType) this.FilterDropdown.value;
      messageID = this.CurrentMessageID;
    }
    if (messageID < 0)
    {
      messageFilterType = MessageFilterType.All;
      messageID = this.FindOldestUnread();
    }
    this.UpdateFilterDropdown((int) messageFilterType);
    this.DrawScreen(messageID, true, messageFilterType);
    this.RefreshMessage(messageID);
    this.ShowInBoxMessage();
    if (!newEvent || global::UI.GetInstance().g_currentscreen == 26)
      return;
    global::UI.GetInstance().ChangeScreen(26, (object) messageID);
    if (global::UI.GetInstance().g_currentscreen != 26)
      return;
    InboxScreen.DisplayTextChain(Game.instance.CurrentManagedClub.messages.LastOrDefault<Message>((Func<Message, bool>) (x => x.MessageId == messageID)));
  }

  public void RefreshMessage(int messageID)
  {
    this.MoveInbox(messageID);
    this.DisplayMessageContent(messageID);
    this.CurrentMessageID = messageID;
    if (global::UI.GetInstance().g_currentscreen != 26)
      return;
    this.RefreshHeader(messageID);
  }

  private void RefreshHeader(int messageID)
  {
    IEnumerable<KeyValuePair<GameObject, int>> source = InboxScreen.MessageHeaders.Where<KeyValuePair<GameObject, int>>((Func<KeyValuePair<GameObject, int>, bool>) (x => x.Value == messageID));
    GameObject messageClone = source != null ? source.Select<KeyValuePair<GameObject, int>, GameObject>((Func<KeyValuePair<GameObject, int>, GameObject>) (x => x.Key)).FirstOrDefault<GameObject>() : (GameObject) null;
    if (!((UnityEngine.Object) messageClone != (UnityEngine.Object) null))
      return;
    Message msg = Game.instance.CurrentManagedClub.messages.FirstOrDefault<Message>((Func<Message, bool>) (x => x.MessageId == messageID));
    InboxScreen.DrawMessageHeaderIcons(messageClone, msg);
    foreach (KeyValuePair<GameObject, int> messageHeader in InboxScreen.MessageHeaders)
    {
      if ((UnityEngine.Object) messageHeader.Key != (UnityEngine.Object) null)
        messageHeader.Key.transform.Find("MessageContent/MessageHighlight").gameObject?.SetActive(messageHeader.Value == messageID);
    }
  }

  private void ResetScreen()
  {
    this.UpdateMessageBlobs();
    this.noMessageText.GetComponent<TextMeshProUGUI>().text = Translation.GetText("NoInboxMessages");
    this.MessageContainer.SetActive(false);
    this.messageRow.SetActive(false);
    this.dateRow.SetActive(false);
    for (int index = 3; index < this.inboxPanel.transform.childCount; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.inboxPanel.transform.GetChild(index).gameObject);
  }

  private void DrawScreen(int messageID, bool displayMessageContent = false, MessageFilterType filter = MessageFilterType.All)
  {
    Game instance = Game.instance;
    this.ResetScreen();
    List<Message> list = this.GetMessageList(filter).OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>();
    if (messageID == -1)
      messageID = this.GetNewestMessageID(list);
    if (instance.managedClub == null || instance.managedClub.Length == 0 || instance.CurrentManagedClub == null || list.Count == 0)
    {
      this.NoClubOrNoMessages();
    }
    else
    {
      this.noMessageText.SetActive(false);
      this.ShowMessageContainer(true);
      this.DrawMessages(list, messageID);
      if (!displayMessageContent)
        return;
      this.MoveInbox(messageID);
      this.ScrollTo(messageID);
      this.ShowInBoxMessage();
      this.DisplayMessageContent(messageID);
    }
  }

  public int GetNewestMessageID(MessageFilterType filter)
  {
    return this.GetNewestMessageID(this.GetMessageList(filter).OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>());
  }

  private int GetNewestMessageID(List<Message> messages)
  {
    return messages.Count > 0 ? messages[messages.Count - 1].MessageId : -1;
  }

  private void NoClubOrNoMessages()
  {
    this.messageRow.SetActive(false);
    this.dateRow.SetActive(false);
    this.noMessageText.SetActive(true);
    this.ShowMessageContainer(false);
  }

  private void ShowMessageContainer(bool show)
  {
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer").gameObject.SetActive(true);
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageContent").gameObject.SetActive(show);
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageHeading").gameObject.SetActive(show);
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/ButtonPanel").gameObject.SetActive(show);
    this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/Header/Controls/LeftButton").GetComponent<Button>().interactable = show;
    this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/Header/Controls/RightButton").GetComponent<Button>().interactable = show;
    this.ShowInBoxMessage();
  }

  private void DrawMessages(List<Message> messages, int selectedMessageID)
  {
    string str = "";
    messages.OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date));
    InboxScreen.MessageHeaders.Clear();
    for (int index = messages.Count - 1; index > -1; --index)
    {
      Message message = messages[index];
      string messageDate = TimeDateHelpers.FormatShortDateForVersion(message.Date);
      if (str != messageDate)
      {
        str = messageDate;
        this.DrawDateHeader(index, messageDate);
      }
      this.DrawMessageHeader(selectedMessageID, index, message);
    }
  }

  private void DrawMessageHeader(int selectedMessageID, int i, Message message)
  {
    GameObject messageClone = UnityEngine.Object.Instantiate<GameObject>(this.messageRow, this.inboxPanel.transform, false);
    messageClone.name = "Message " + i.ToString();
    messageClone.transform.Find("MessageContent/MessageHeader").GetComponent<TextMeshProUGUI>().text = message.title;
    messageClone.transform.Find("MessageContent/MessageHeader").GetComponent<TextMeshProUGUI>().color = Color.white;
    messageClone.transform.Find("MessageContent/MessageImage").gameObject.SetActive(message.HasResponses);
    messageClone.SetActive(true);
    GameObject messageHighlight = messageClone.transform.Find("MessageContent/MessageHighlight").gameObject;
    messageHighlight.gameObject.SetActive(selectedMessageID == message.MessageId);
    InboxScreen.DrawMessageHeaderIcons(messageClone, message);
    messageClone.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnMessageHeaderClick(message, messageClone, messageHighlight)));
    InboxScreen.MessageHeaders.Add(messageClone, message.MessageId);
  }

  private void OnMessageHeaderClick(
    Message message,
    GameObject messageClone,
    GameObject messageHighlight)
  {
    this.MoveInbox(message.MessageId);
    this.CurrentMessageID = message.MessageId;
    messageHighlight.gameObject.SetActive(true);
    GameObject gameObject = this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageContent").gameObject;
    message.Read = true;
    InboxScreen.DrawMessageHeaderIcons(messageClone, message);
    messageClone.transform.Find("MessageContent/MessageImageRead").GetComponent<RectTransform>().sizeDelta = new Vector2(60f, 60f);
    if (!this.MessageContainer.activeSelf || !gameObject.activeSelf)
      return;
    this.ShowInBoxMessage();
    this.DisplayMessageContent(message.MessageId);
    this.ScrollTo(messageClone.GetComponent<RectTransform>());
  }

  private void ScrollTo(RectTransform target) => this.scrollRect.ScrollTo(target, 0.4f);

  public void ScrollTo(int messageID)
  {
    this.scrollRect.ScrollTo(InboxScreen.SelectedMessagePosition(messageID), 0.4f);
  }

  private void DrawDateHeader(int i, string messageDate)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.dateRow, this.inboxPanel.transform, false);
    gameObject.name = "Date " + i.ToString();
    gameObject.transform.Find("MessageDate").GetComponent<TextMeshProUGUI>().text = messageDate;
    gameObject.SetActive(true);
  }

  public void MoveInbox(int messageSelected)
  {
    Helpers.GetLocale();
    if (!((UnityEngine.Object) this.InboxContainer != (UnityEngine.Object) null))
      return;
    this.InboxContainer.SetActive(true);
    int num1 = 0;
    int num2 = 0;
    string str1 = "";
    List<Message> messageList = this.GetMessageList();
    for (int index = 0; index < messageList.Count; ++index)
    {
      string str2 = messageList[index].Date.DayAbbrvDateMonthAbbrvYear();
      if (str1 != str2)
      {
        str1 = str2;
        ++num1;
        if (messageSelected <= index)
          ++num2;
      }
      if ((UnityEngine.Object) GameObject.Find("Message " + index.ToString()) != (UnityEngine.Object) null)
      {
        GameObject gameObject = this.inboxPanel.transform.Find("Message " + index.ToString()).gameObject;
        gameObject.transform.Find("MessageContent/MessageHighlight").gameObject.gameObject.SetActive(false);
        gameObject.transform.Find("MessageContent/MessageImageRead").GetComponent<RectTransform>().sizeDelta = new Vector2(60f, 60f);
      }
    }
    messageList.OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>();
  }

  private static void DrawMessageHeaderIcons(GameObject messageClone, Message msg)
  {
    if (msg == null)
      return;
    messageClone.transform.Find("MessageContent/MessageImageRead").GetComponent<RectTransform>().sizeDelta = new Vector2(60f, 60f);
    messageClone.transform.Find("MessageContent/MessageImage").gameObject.SetActive(msg.HasResponses);
    messageClone.transform.Find("MessageContent/MessageImageClosed").gameObject.SetActive(false);
    messageClone.transform.Find("MessageContent/MessageImageClosed").gameObject.SetActive(!msg.Read);
    messageClone.transform.Find("MessageContent/MessageImageRead").gameObject.SetActive(msg.Read);
  }

  public void UpdateMessageBlobs()
  {
    Action<int> unreadMessageCount = InboxScreen.OnUpdateUnreadMessageCount;
    if (unreadMessageCount == null)
      return;
    unreadMessageCount(Messages.UnreadMessageCount);
  }

  private void UpdateUnreadMessageBlob(int unopenedMessageCount)
  {
    Transform transform = this.transform.Find("ScreenContainer/ScreenContent/Inbox/InboxContainer/Header/MessageBlob");
    transform.Find("Text").GetComponent<TextMeshProUGUI>().text = unopenedMessageCount.ToString();
    transform.gameObject.SetActive(unopenedMessageCount > 0);
  }

  public void DeleteMessage(int messageID)
  {
    if (messageID < 0)
      return;
    Messages.DeleteByID(messageID);
    if (!InboxScreen.MessageHeaders.ContainsValue(messageID))
      return;
    GameObject gameObject = InboxScreen.MessageHeaders.Where<KeyValuePair<GameObject, int>>((Func<KeyValuePair<GameObject, int>, bool>) (x => x.Value == messageID)).Select<KeyValuePair<GameObject, int>, GameObject>((Func<KeyValuePair<GameObject, int>, GameObject>) (x => x.Key)).FirstOrDefault<GameObject>();
    if (!((UnityEngine.Object) gameObject != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
  }

  private void ResetButtons()
  {
    this.barButton1.GetComponent<Button>().interactable = true;
    this.barButton1.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButton1.SetActive(false);
    this.barButton2.GetComponent<Button>().interactable = true;
    this.barButton2.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButton2.SetActive(false);
    this.barButton3.GetComponent<Button>().interactable = true;
    this.barButton3.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButton3.SetActive(false);
    this.barResponseButton.GetComponent<Button>().interactable = true;
    this.barResponseButton.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barResponseButton.SetActive(false);
    this.barButtonShop.GetComponent<Button>().interactable = true;
    this.barButtonShop.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButtonShop.SetActive(false);
    this.barButtonVid.GetComponent<Button>().interactable = true;
    this.barButtonVid.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButtonVid.SetActive(false);
    this.barButtonBoost.GetComponent<Button>().interactable = true;
    this.barButtonBoost.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButtonBoost.SetActive(false);
    this.barButtonCoins.GetComponent<Button>().interactable = true;
    this.barButtonCoins.GetComponent<Button>().onClick.RemoveAllListeners();
    this.barButtonCoins.SetActive(false);
  }

  private bool DeletableCheck(Message message)
  {
    bool flag;
    switch (message.Type)
    {
      case eMessageType.TransferBidAccepted:
      case eMessageType.TransferBidRejected:
      case eMessageType.TransfersLoanBidAccepted:
      case eMessageType.TransfersLoanBidRejected:
        flag = false;
        break;
      case eMessageType.Event:
        if (message.Player.IsOldEventMessage)
        {
          flag = true;
          break;
        }
        goto case eMessageType.TransferBidAccepted;
      default:
        flag = true;
        break;
    }
    return flag;
  }

  private void ShowInBoxMessage()
  {
    this.MessageContainer.SetActive(true);
    this.gameObject.GetComponent<Animator>().Play("InBoxIn", 0, 0.0f);
  }

  private void DisplayMessageContent(int messageID)
  {
    List<Message> messageList = this.GetMessageList();
    messageList.OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date));
    if (messageList.Count <= 0)
      return;
    this.ResetButtons();
    Message message = messageList.Where<Message>((Func<Message, bool>) (x => x.MessageId == messageID)).FirstOrDefault<Message>();
    if (message == null)
      message = messageList[messageList.Count - 1];
    CrashReportLogging.Log($"Inbox - Displaying Message Content for Message with Template Id: {message.TemplateID}");
    Button component = this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageHeading/DeleteButton").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    if (this.DeletableCheck(message))
    {
      component.gameObject.SetActive(true);
      component.onClick.AddListener((UnityAction) (() =>
      {
        this.DeleteMessage(message.MessageId);
        if (messageID - 1 < 0)
          this.RefreshInboxScreen(messageID);
        else
          this.RefreshInboxScreen(messageID - 1);
      }));
    }
    else
      component.gameObject.SetActive(false);
    message.Read = true;
    Action<int> onMessageRead = InboxScreen.OnMessageRead;
    if (onMessageRead != null)
      onMessageRead(message.MessageId);
    TasklistManager.CheckForMessageID(message.MessageId);
    this.UpdateMessageBlobs();
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageHeading/MessageTitle").GetComponent<TextMeshProUGUI>().text = message.title;
    GameObject messagePrefab = this.SetupMessageGameObject(message);
    messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Panel/MessageText").GetComponent<TextMeshProUGUI>().text = message.Text;
    messagePrefab.SetActive(true);
    InboxScreen.CurrentMessagePanel = messagePrefab;
    InboxScreen.CurrentMessage = message;
    this.SetupButtons(message);
    this.DisplayCommonContent(message, messagePrefab);
    switch (message.SubType)
    {
      case MessageSubType.Club:
        this.DisplayClubMessage(message, messagePrefab.transform);
        break;
      case MessageSubType.Player:
        this.DisplayPlayerMessage(message, messagePrefab.transform);
        break;
      case MessageSubType.Match:
        this.DisplayMatchMessage(message, messagePrefab);
        break;
      case MessageSubType.Competition:
        this.DisplayCompetitionMessage(message, messagePrefab);
        break;
    }
  }

  private void SetupButtons(Message message)
  {
    GameObject gameObject1 = this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/ButtonPanel").gameObject;
    gameObject1.SetActive(true);
    for (int index = 0; index < 3; ++index)
    {
      GameObject gameObject2 = gameObject1.transform.Find("Button" + (index + 1).ToString()).gameObject;
      if (index < message.ButtonTypes.Count)
      {
        TextMeshProUGUI component = gameObject2.transform.Find("Text").GetComponent<TextMeshProUGUI>();
        ButtonInfo buttonType = message.ButtonTypes[index];
        string text = Translation.GetText(buttonType.TextKey);
        component.text = text;
        buttonType = message.ButtonTypes[index];
        this.SetupButton(buttonType.Type, gameObject2, message);
      }
      else
        gameObject2.SetActive(false);
    }
  }

  private void SetupButton(MessageButtonType type, GameObject button, Message message)
  {
    if (type == MessageButtonType.Boost)
      return;
    button.SetActive(true);
    button.GetComponent<Button>().onClick.RemoveAllListeners();
    switch (type)
    {
      case MessageButtonType.New_Vacancies:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(56)));
        break;
      case MessageButtonType.All_Transfers:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(92)));
        break;
      case MessageButtonType.Respond_To_Offer:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          PlayerData data = Game.playerData(message.Player.PlayerId);
          List<AuctionBid> bids = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayerAuction(data.Id);
          if (bids.Count > 0)
            ModalController.Instance().ShowReceivedTransferBidsModal(data, bids);
          message.HasResponses = false;
        }));
        break;
      case MessageButtonType.Finance_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(96 /*0x60*/)));
        break;
      case MessageButtonType.Squad_List_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(9)));
        break;
      case MessageButtonType.Manager_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(15)));
        break;
      case MessageButtonType.Tactics_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(14)));
        break;
      case MessageButtonType.Training_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(68)));
        break;
      case MessageButtonType.Continental_Comp_Screen:
        int screenID = 83;
        CompetitionScreenAutoSelectData competitionData = new CompetitionScreenAutoSelectData(message.Club.CompetitionID, false);
        if (message.Club.CompetitionID == CompetitionID.ScottishLeagueCup)
        {
          screenID = 79;
          competitionData.DomesticCupID = 105;
        }
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(screenID, (object) competitionData)));
        break;
      case MessageButtonType.Move_To_First_Team:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => Player.MoveToFirstTeamNewPlayer(message.Player.PlayerId)));
        break;
      case MessageButtonType.Set_Squad_Number:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          if (Game.playerData(message.Player.PlayerId).SquadNo == (byte) 0)
            ModalController.Instance().ShowSquadNumberModal(message.Player.PlayerId);
          else
            ModalController.Instance().ShowSquadNumberModal();
        }));
        break;
      case MessageButtonType.Negotiate_Contract:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          PlayerProfileHelpers.OfferContract(Game.playerData(message.Player.PlayerId));
          message.HasResponses = false;
        }));
        break;
      case MessageButtonType.Show_Next_Match_Preview:
        short oppClubID = (int) message.Match.FixtureMessage.homeClubId == (int) Game.GetCurrentUserClubID() ? message.Match.FixtureMessage.awayClubId : message.Match.FixtureMessage.homeClubId;
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowOppositionClubModal((int) oppClubID)));
        break;
      case MessageButtonType.Jobs_Page:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(56)));
        break;
      case MessageButtonType.Board_Page:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(53)));
        break;
      case MessageButtonType.Cash_Injection:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Cash)));
        break;
      case MessageButtonType.Finances_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(96 /*0x60*/)));
        break;
      case MessageButtonType.Search_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(6)));
        break;
      case MessageButtonType.Youth_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(41)));
        break;
      case MessageButtonType.Schedule_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(95)));
        break;
      case MessageButtonType.Facilities_Overview_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(45)));
        break;
      case MessageButtonType.League_Tables_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(77)));
        break;
      case MessageButtonType.Move_To_Reserves:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => Player.MoveToReserveTeamNewPlayer(message.Player.PlayerId)));
        break;
      case MessageButtonType.Boost:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          List<int> playerIDs = new List<int>();
          if (message.Player != null)
            playerIDs.Add(message.Player.PlayerId);
          else if (message.Players != null)
            playerIDs = message.Players.Select<PlayerMessage, int>((Func<PlayerMessage, int>) (x => x.PlayerId)).ToList<int>();
          ModalController.Instance().ShowBoostSquadModal(playerIDs);
        }));
        break;
      case MessageButtonType.Show_Player_Profile_Modal:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          if (message.HasResponses && !message.IsEventType)
            message.HasResponses = false;
          ModalController.Instance().ShowPlayerProfileModal(message.Player.PlayerId);
        }));
        break;
      case MessageButtonType.View_Match_Report_Modal:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowMatchReportModal(message.Match.FixtureMessage.GetFixtureObject())));
        break;
      case MessageButtonType.View_Season_Overview:
        button.transform.Find("Text").GetComponent<TextMeshProUGUI>().text += " - not working yet";
        break;
      case MessageButtonType.Show_Award_Nominations:
        List<int> nominations = new List<int>()
        {
          message.Players[0].PlayerId,
          message.Players[1].PlayerId,
          message.Players[2].PlayerId
        };
        if (nominations != null && nominations.Count > 0)
        {
          button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowAwardNominationsModal(message.Club.AwardType, nominations, nominations[0])));
          break;
        }
        break;
      case MessageButtonType.View_End_Of_Season_Screen:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(97)));
        break;
      case MessageButtonType.Goal_Top_50:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTop50Modal(AwardType.Goal50)));
        break;
      case MessageButtonType.NxtGn_Top_50:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTop50Modal(AwardType.NxGnU19)));
        break;
      case MessageButtonType.Accept_Job_Offer:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowConfirmModal(Translation.GetText("confirm"), Translation.TemplateReplace(Translation.GetText("take-control-confirm"), new Dictionary<string, string>()
        {
          {
            "Club Name",
            Game.clubData(message.Club.ClubId).GetName()
          }
        }), (System.Action) (() => Game.instance.jobApplicationManager.ConfirmTakeJob(message.Club.ClubId)))));
        break;
      case MessageButtonType.Reject_Job_Offer:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          MessageManager.JobOfferRejected(message.Club.ClubId);
          this.DeleteMessage(this.CurrentMessageID);
          this.RefreshInboxScreen(this.CurrentMessageID - 1);
        }));
        break;
      case MessageButtonType.Team_Of_The_Month:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamOfMonth(message.Date.Month - 1, message.Club.LeagueID)));
        break;
      case MessageButtonType.Team_Of_The_Year:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamOfYear(message.Club.LeagueID)));
        break;
      case MessageButtonType.Select_Response:
        if (message.TemplateID == MessageId.PlayerEvent_BigGamePlayers_Entry)
        {
          button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(15)));
          break;
        }
        break;
      case MessageButtonType.Loan_To_Buy_Reject:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => MessageButtonsLoan.TerminateLoanToBuy(Game.playerData(message.Player.PlayerId))));
        break;
      case MessageButtonType.Loan_To_Buy_Accept:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => MessageButtonsLoan.ConfirmLoanToBuy(Game.playerData(message.Player.PlayerId))));
        break;
      case MessageButtonType.Respond_To_Loan_Bid:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
        {
          if (message.Player.MessageLoan == null)
            message.Player.MessageLoan = TransfersController.instance.LoanManager.UnprocessedLoanBid(message.Player.PlayerId, (int) message.Player.ClubFromID);
          PlayerData playerData = Game.playerData(message.Player.PlayerId);
          ModalController.Instance().ShowLoanResponseModal(playerData, message.Player.MessageLoan);
        }));
        break;
      case MessageButtonType.Loan_Report_Modal:
        if (message.TemplateID == MessageId.Loan_Report)
        {
          button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowLoanReportModal()));
          break;
        }
        break;
      case MessageButtonType.InternationalJobOffers:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowInternationalJobOffersModal()));
        break;
      case MessageButtonType.ViewScoutNetwork:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(64 /*0x40*/)));
        break;
      case MessageButtonType.ViewScoutReports:
        button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(66)));
        break;
      case MessageButtonType.Objectives:
        button.GetComponent<Button>().onClick.AddListener(new UnityAction(ModalController.Instance().ShowObjectivesModalSeason));
        break;
    }
    button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ToggleMessageResponseBlob()));
  }

  private List<Message> GetMessageList(MessageFilterType filterType = MessageFilterType.All)
  {
    List<Message> messageList = new List<Message>();
    return (filterType != MessageFilterType.All ? (IEnumerable<Message>) Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.FilterType == filterType)).ToList<Message>() : (IEnumerable<Message>) Game.instance.CurrentManagedClub.messages).OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>();
  }

  private void DisplayCommonContent(Message message, GameObject messagePrefab)
  {
    GameObject gameObject = messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Panel/MessageRespPanel").gameObject;
    gameObject.SetActive(false);
    this.transform.Find("ScreenContainer/ScreenContent/MessageContainer/MessageHeading/date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(message.Date);
    if (message.HasResponses)
    {
      if (message.Player.IsEventType || message.IsEventType)
      {
        this.DisplayCommonEventContent(message, gameObject);
        gameObject.SetActive(true);
      }
      else if (message.Club.IsEventType)
      {
        this.DisplayCommonEventContent(message, gameObject);
        gameObject.SetActive(true);
      }
      global::UI.UpdateContinueButton();
    }
    else
      gameObject.SetActive(false);
    if (!message.Player.IsEventType)
      return;
    this.barButton1.gameObject.SetActive(message.HasResponses);
  }

  private void DisplayCommonEventContent(Message message, GameObject responsePanel)
  {
    for (int index = 0; index < 5; ++index)
      responsePanel.transform.Find("MessageResponseRowPanel" + index.ToString()).gameObject.SetActive(false);
    RandomGameEvent randomGameEvent = (RandomGameEvent) null;
    if (message.Player.IsEventType)
    {
      List<PlayerEvent> list = Game.instance.eventSystemController.PooledEvents.OfType<PlayerEvent>().ToList<PlayerEvent>();
      try
      {
        randomGameEvent = (RandomGameEvent) list.FirstOrDefault<PlayerEvent>((Func<PlayerEvent, bool>) (x => x.EventID == message.Player.EventID && x.Player.Id == message.Player.PlayerId));
      }
      catch (Exception ex)
      {
        this.DeleteMessage(message.MessageId);
      }
    }
    else if (message.IsEventType)
      randomGameEvent = (RandomGameEvent) Game.instance.eventSystemController.PooledEvents.OfType<PlayerEvent>().ToList<PlayerEvent>().FirstOrDefault<PlayerEvent>((Func<PlayerEvent, bool>) (x => x.EventID == message.EventId));
    else if (message.Club != null)
      randomGameEvent = (RandomGameEvent) Game.instance.eventSystemController.PooledEvents.OfType<ClubEvent>().ToList<ClubEvent>().FirstOrDefault<ClubEvent>((Func<ClubEvent, bool>) (x => x.EventID == message.Club.EventID));
    if (randomGameEvent == null || !(randomGameEvent.CurrentNode is OptionsNode currentNode))
      return;
    this.SetUpOptionsNode(responsePanel, randomGameEvent, currentNode);
  }

  private void SetUpOptionsNode(
    GameObject responsePanel,
    RandomGameEvent randomGameEvent,
    OptionsNode optionsNode)
  {
    Button selectButton = this.barButton1.GetComponent<Button>();
    selectButton.interactable = optionsNode.Options.Count <= 0;
    this.ResetResponseHighlights(responsePanel, optionsNode);
    for (int i = 0; i < optionsNode.Options.Count; ++i)
      this.SetUpEventResponse((Node) optionsNode, responsePanel, i);
    selectButton.onClick.AddListener((UnityAction) (() =>
    {
      if (optionsNode.ChosenOption >= 0)
      {
        randomGameEvent.Nodes[randomGameEvent.CurrentNodeID].Execute();
        selectButton.onClick.RemoveAllListeners();
        TasklistManager.RemoveTask(TaskType.RandomGameEvent);
        selectButton.gameObject.SetActive(false);
        this.ToggleMessageResponseBlob();
      }
      else
      {
        if (optionsNode.Options.Count != 0)
          return;
        selectButton.onClick.RemoveAllListeners();
        optionsNode.Execute();
      }
    }));
  }

  private void ToggleMessageResponseBlob()
  {
    CrashReportLogging.LogToConsole("Call made to ToggleMessageResponseBlob");
    if (InboxScreen.MessageHeaders == null)
      return;
    foreach (KeyValuePair<GameObject, int> messageHeader in InboxScreen.MessageHeaders)
    {
      CrashReportLogging.LogToConsole("Finding Message...");
      if (messageHeader.Value == this.CurrentMessageID)
      {
        Message message = Game.instance.CurrentManagedClub.messages.FirstOrDefault<Message>((Func<Message, bool>) (x => x.MessageId == this.CurrentMessageID));
        if (message == null)
          break;
        CrashReportLogging.LogToConsole("Found Message...");
        messageHeader.Key.transform.Find("MessageContent/MessageImage").gameObject.SetActive(message.HasResponses);
        break;
      }
    }
  }

  private void HighlightSelectedResponse(GameObject responsePanel, OptionsNode optionsNode)
  {
    for (int index = 0; index < optionsNode.Options.Count; ++index)
      responsePanel.transform.Find("MessageResponseRowPanel" + index.ToString()).transform.Find("CellHighlight").gameObject.SetActive(optionsNode.Options[index].OptionID == optionsNode.ChosenOption);
  }

  private void ResetResponseHighlights(GameObject responsePanel, OptionsNode optionsNode)
  {
    for (int index = 0; index < optionsNode.Options.Count; ++index)
      responsePanel.transform.Find("MessageResponseRowPanel" + index.ToString()).transform.Find("CellHighlight").gameObject.SetActive(false);
  }

  private Button SetUpEventResponse(Node node, GameObject responsePanel, int i)
  {
    Transform transform = responsePanel.transform.Find("MessageResponseRowPanel" + i.ToString());
    transform.gameObject.SetActive(true);
    Button component = transform.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    OptionsNode optionsNode = node as OptionsNode;
    if (optionsNode != null)
    {
      transform.GetComponentInChildren<TextMeshProUGUI>().text = optionsNode.Options[i].OptionText;
      component.onClick.AddListener((UnityAction) (() =>
      {
        optionsNode.ChosenOption = optionsNode.Options[i].OptionID;
        this.barButton1.GetComponent<Button>().interactable = true;
        this.HighlightSelectedResponse(responsePanel, optionsNode);
      }));
    }
    return component;
  }

  private void DisplayClubMessage(Message message, Transform messagePrefab)
  {
    Image component = messagePrefab.Find("MessageDetailsContainer/ScrollView/Image").GetComponent<Image>();
    component.gameObject.SetActive(true);
    if (message.Club.CompetitionID != CompetitionID.None)
    {
      if (Game.instance.g_competitions[message.Club.CompetitionID].IsInternationalMode && InternationalController.Instance.ManagedAssociation.AssociationID != CountryAssociationID.NoAssociation)
        ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam(InternationalController.Instance.ManagedAssociation.Data.AssociationID), component);
      else
        ImageController.GetInstance().LoadImage((int) message.Club.CompetitionID, component, ImageType.ContiComp);
    }
    else
    {
      short id = message.Club.ClubId > (short) -1 ? message.Club.ClubId : Game.GetCurrentUserClubID();
      ImageController.GetInstance().LoadImage((int) id, component, ImageType.Club);
    }
    Transform parent = this.managerCards[0].transform.parent;
    parent.gameObject.SetActive(message.Players != null && message.Players.Count > 1);
    if (message.Players == null)
      return;
    parent.DisableAllChildren();
    for (int index = 0; index < message.Players.Count; ++index)
    {
      if (index < this.managerCards.Count)
      {
        this.DrawManagerCard(message.Players[index].PlayerId, this.managerCards[index]);
      }
      else
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.managerCards[0].gameObject, this.managerCards[0].transform.parent);
        this.DrawManagerCard(message.Players[index].PlayerId, gameObject.GetComponent<ManagerCard>());
      }
    }
  }

  private void DisplayCompetitionMessage(Message message, GameObject messagePrefab)
  {
    Image component = messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").GetComponent<Image>();
    component.gameObject.SetActive(true);
    ImageController.GetInstance().LoadImage(message.SponsorId, component, ImageType.ContiComp);
  }

  private void DisplayMatchMessage(Message message, GameObject messagePrefab)
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    GameObject gameObject1 = messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Panel/FirstFixturePanel").gameObject;
    GameObject gameObject2 = messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Panel/ImportantFixturesPanel").gameObject;
    List<MatchMessage> matches = message.Matches;
    GameObject gameObject3 = messagePrefab.transform.Find("MessageDetailsContainer/ResultPanel").gameObject;
    if (matches != null && matches.Count > 0)
    {
      gameObject1.SetActive(true);
      gameObject1.transform.Find("Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("first-fixture-title");
      this.DisplayMatchBar(gameObject1.transform.Find("Fixture").gameObject, matches[0]);
      if (matches.Count > 1)
      {
        gameObject2.SetActive(true);
        gameObject2.transform.Find("Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("important-fixtures-title");
        for (int index = 1; index < 4; ++index)
        {
          if (index < matches.Count)
          {
            gameObject2.transform.Find("Fixture" + index.ToString()).gameObject.SetActive(true);
            this.DisplayMatchBar(gameObject2.transform.Find("Fixture" + index.ToString()).gameObject, matches[index]);
          }
          else
            gameObject2.transform.Find("Fixture" + index.ToString()).gameObject.SetActive(false);
        }
      }
      else
      {
        gameObject2.SetActive(false);
        gameObject2.transform.Find("Fixture1").gameObject.SetActive(false);
        gameObject2.transform.Find("Fixture2").gameObject.SetActive(false);
        gameObject2.transform.Find("Fixture3").gameObject.SetActive(false);
      }
      gameObject3.SetActive(false);
      messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").gameObject.SetActive(true);
      ImageController.GetInstance().LoadImage((int) currentManagedClubId, messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").GetComponent<Image>(), ImageType.Club);
    }
    else
    {
      gameObject1.SetActive(false);
      gameObject2.SetActive(false);
      if (message.Match != null)
      {
        messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").gameObject.SetActive(false);
        this.DisplayMatchDetails(gameObject3, message);
      }
      else
      {
        gameObject3.SetActive(false);
        messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").gameObject.SetActive(true);
        ImageController.GetInstance().LoadImage((int) currentManagedClubId, messagePrefab.transform.Find("MessageDetailsContainer/ScrollView/Image").GetComponent<Image>(), ImageType.Club);
      }
    }
  }

  private void DisplayMatchBar(GameObject bar, MatchMessage match)
  {
    bar.SetActive(true);
    bar.GetComponent<Button>().onClick.RemoveAllListeners();
    bar.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowOppositionClubModal((int) match.MessageImportantFixture.Opponent)));
    ImageController.GetInstance().LoadImage((int) match.MessageImportantFixture.Opponent, bar.transform.Find("Image").GetComponent<Image>(), ImageType.Club);
    bar.transform.Find("Image").GetComponent<Button>().onClick.RemoveAllListeners();
    bar.transform.Find("Image").GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowOppositionClubModal((int) match.MessageImportantFixture.Opponent)));
    string str = match.MessageImportantFixture.Venue == "[H]" || match.MessageImportantFixture.Venue == "home" ? Translation.GetText("next-fixture-home") : Translation.GetText("next-fixture-away");
    bar.transform.Find("LocationText").GetComponent<TextMeshProUGUI>().text = str;
    bar.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = Club.GetShortName(match.MessageImportantFixture.Opponent);
    bar.transform.Find("Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShorterDateForVersion(match.MessageImportantFixture.Date);
    bar.transform.Find("CompName").GetComponent<TextMeshProUGUI>().text = Helpers.GetCompetitionName(match.MessageImportantFixture.CompetitionType, match.MessageImportantFixture.CompetitionID);
  }

  private void DisplayMatchDetails(GameObject panel, Message message)
  {
    Fixture fixtureObject = message.Match.FixtureMessage.GetFixtureObject();
    panel.SetActive(fixtureObject != (Fixture) null);
    if (!(fixtureObject != (Fixture) null))
      return;
    string competitionName = Helpers.GetCompetitionName(fixtureObject.competitiontype, fixtureObject.CompetitionID);
    int attendance = fixtureObject.attendance;
    int homePenalties = (int) fixtureObject.homePenalties;
    int awayPenalties = (int) fixtureObject.awayPenalties;
    int homeScore = (int) fixtureObject.homeScore;
    int awayScore = (int) fixtureObject.awayScore;
    int homeTeamId = (int) fixtureObject.HomeTeamID;
    int awayTeamId = (int) fixtureObject.AwayTeamID;
    string name = StadiumData.GetName(fixtureObject.stadiumid);
    panel.transform.Find("TopPanel/CompText").GetComponent<TextMeshProUGUI>().text = competitionName;
    ImageController.GetInstance().LoadImage(awayTeamId, panel.transform.Find("ContentPanel/AwayTeamBadge").GetComponent<Image>(), ImageType.Club);
    ImageController.GetInstance().LoadImage(homeTeamId, panel.transform.Find("ContentPanel/HomeTeamBadge").GetComponent<Image>(), ImageType.Club);
    if (fixtureObject.competitiontype != eCompetitionType.Friendly)
      Helpers.LoadCompetitionImage(fixtureObject.competitiontype, fixtureObject.CompetitionID, panel.transform.Find("TopPanel/CompImage").GetComponent<Image>());
    if (attendance > 0 && message.IsFullMatch)
    {
      panel.transform.Find("ContentPanel/ScorePanel/homeback/hometeamscore").gameObject.SetActive(true);
      panel.transform.Find("ContentPanel/ScorePanel/homeback/hometeamscore").GetComponent<TextMeshProUGUI>().text = homeScore.ToString();
      panel.transform.Find("ContentPanel/ScorePanel/awayback/awayteamscore").gameObject.SetActive(true);
      panel.transform.Find("ContentPanel/ScorePanel/awayback/awayteamscore").GetComponent<TextMeshProUGUI>().text = awayScore.ToString();
      if (fixtureObject.competitiontype == eCompetitionType.Continental)
      {
        ContinentalSecondLegDetails secondLegDetails = Competition.IsContinentalSecondLeg(fixtureObject);
        if (secondLegDetails.isSecondLeg)
        {
          int num1 = (int) fixtureObject.homeScore + (int) secondLegDetails.firstLegFix.homeScore;
          int num2 = (int) fixtureObject.awayScore + (int) secondLegDetails.firstLegFix.awayScore;
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(true);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/agg").gameObject.SetActive(true);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen").gameObject.SetActive(false);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/agg/aggregatescore").GetComponent<TextMeshProUGUI>().text = $"{num1.ToString()} - {num2.ToString()}";
        }
        else
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/agg").gameObject.SetActive(false);
        if (homePenalties > 0 || awayPenalties > 0)
        {
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(true);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/agg").gameObject.SetActive(false);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/pentitle").gameObject.SetActive(true);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/pentitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("PenMarker");
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/penscore").gameObject.SetActive(true);
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/penscore").GetComponent<TextMeshProUGUI>().text = $"{homePenalties.ToString()} - {awayPenalties.ToString()}";
        }
        else
          panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(false);
      }
      else if (homePenalties > 0 || awayPenalties > 0)
      {
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(true);
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/agg").gameObject.SetActive(false);
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/pentitle").gameObject.SetActive(true);
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/pentitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("PenMarker");
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/penscore").gameObject.SetActive(true);
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel/pen/penscore").GetComponent<TextMeshProUGUI>().text = $"{homePenalties.ToString()} - {awayPenalties.ToString()}";
      }
      else
        panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(false);
      panel.transform.Find("ContentPanel/Attendance").GetComponent<TextMeshProUGUI>().text = Util.NumberFormatter((float) attendance);
    }
    else
    {
      panel.transform.Find("ContentPanel/Attendance").GetComponent<TextMeshProUGUI>().text = name;
      panel.transform.Find("ContentPanel/ScorePanel/awayback/awayteamscore").gameObject.SetActive(false);
      panel.transform.Find("ContentPanel/ScorePanel/homeback/hometeamscore").gameObject.SetActive(false);
      panel.transform.Find("ContentPanel/ScorePanel/AggPenPanel").gameObject.SetActive(false);
    }
  }

  private void DisplayPlayerMessage(Message message, Transform messagePrefab)
  {
    Transform transform1 = InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel");
    foreach (Transform transform2 in transform1)
    {
      if (transform2.name.Contains("Holder") && transform2.gameObject.activeInHierarchy)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform2.gameObject);
    }
    if (message.Player.IsEventType)
    {
      InboxScreen.DisplayTextChain(message);
    }
    else
    {
      transform1.Find("MessageText").gameObject.SetActive(true);
      transform1.Find("MessageAuthor").gameObject.SetActive(false);
    }
    List<PlayerMessage> players = message.Players;
    PlayerMessage player = message.Player;
    Transform parent = this.playerCards[0].transform.parent;
    parent.gameObject.SetActive(players != null && players.Count > 1);
    Image component = messagePrefab.Find("MessageDetailsContainer/ScrollView/Image").GetComponent<Image>();
    component.gameObject.SetActive(players != null && players.Count > 1);
    this.singlePlayerCard.gameObject.SetActive(false);
    GameObject gameObject1 = messagePrefab.Find("MessageDetailsContainer/ScrollView/Panel/ImportantFixturesPanel").gameObject;
    gameObject1.SetActive(false);
    if (players != null && players.Count > 0)
    {
      if (players.Count > 1)
      {
        ImageController.GetInstance().LoadImage((int) Game.instance.CurrentManagedClubId, component, ImageType.Club);
        parent.DisableAllChildren();
        for (int index = 0; index < players.Count; ++index)
        {
          if (index < this.playerCards.Count)
          {
            this.DrawSinglePlayer(players[index].PlayerId, this.playerCards[index], message);
            if (this.ShouldShowInjuryContent(message.TemplateID))
              this.DisplayInjuryContent(players[0].PlayerId, message, gameObject1);
          }
          else
          {
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.playerCards[0].gameObject, this.playerCards[0].transform.parent);
            this.DrawSinglePlayer(players[index].PlayerId, gameObject2.GetComponent<PlayerCard>(), message);
          }
        }
      }
      else
      {
        if (players.Count != 1)
          return;
        this.DrawSinglePlayer(players[0].PlayerId, this.singlePlayerCard, message);
        if (!this.ShouldShowInjuryContent(message.TemplateID))
          return;
        this.DisplayInjuryContent(players[0].PlayerId, message, gameObject1);
      }
    }
    else if (player.MessageTransfer != null)
    {
      this.DrawSinglePlayer(player.MessageTransfer.PlayerId, this.singlePlayerCard, message);
    }
    else
    {
      if (player == null)
        return;
      this.DrawSinglePlayer(player.PlayerId, this.singlePlayerCard, message);
      if (!this.ShouldShowInjuryContent(message.TemplateID))
        return;
      this.DisplayInjuryContent(player.PlayerId, message, gameObject1);
    }
  }

  private static void DisplayTextChain(Message message)
  {
    InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/Panel/MessageText").GetComponent<TextMeshProUGUI>().text = "";
    foreach (string str in message.Text.Split('⫬', StringSplitOptions.None))
    {
      if (str.Contains("⌐"))
        InboxScreen.CreateManagerText(str.Replace("⌐", ""));
      else if (str.Contains("⌙"))
        InboxScreen.CreatePlayerText(str.Replace("⌙", ""));
      else if (str.Contains("⫭"))
        InboxScreen.CreateNeutralText(str.Replace("⫭", ""));
      else if (str.Contains("￢"))
        InboxScreen.CreateTimeStampText(str.Replace("￢", ""));
    }
  }

  private void DrawSinglePlayer(int playerID, PlayerCard card, Message msg)
  {
    if (!((UnityEngine.Object) card != (UnityEngine.Object) null))
      return;
    PlayerData playerData;
    if (Game.instance.g_PlayerData.TryGetValue(playerID, out playerData))
    {
      card.gameObject.SetActive(true);
      card.Populate(playerData);
      if (msg != null && msg.TemplateID != MessageId.Player_Retired)
        return;
      card.RemoveOnClick();
    }
    else
      card.gameObject.SetActive(false);
  }

  private void DrawManagerCard(int managerId, ManagerCard card)
  {
    if (!((UnityEngine.Object) card != (UnityEngine.Object) null))
      return;
    ManagerData personData;
    if (Game.instance.ManagerController.ManagerDataList.TryGetValue(managerId, out personData))
    {
      card.gameObject.SetActive(true);
      card.Populate(personData);
    }
    else
      card.gameObject.SetActive(false);
  }

  public static void DrawSinglePlayer(int playerID, Message msg)
  {
    if (global::UI.GetInstance().g_currentscreen != 26 || !((UnityEngine.Object) InboxScreen.CurrentMessagePanel != (UnityEngine.Object) null))
      return;
    Transform transform = InboxScreen.CurrentMessagePanel.transform.Find("MessageDetailsContainer/ScrollView/PlayerCard");
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return;
    if (Game.instance.g_PlayerData.ContainsKey(playerID))
    {
      PlayerData personData = Game.playerData(playerID);
      transform.GetComponent<PlayerCard>().Populate(personData);
      if (msg.TemplateID == MessageId.Player_Retired)
        transform.GetComponent<PlayerCard>().RemoveOnClick();
    }
    transform.gameObject.SetActive(Game.instance.g_PlayerData.ContainsKey(playerID));
  }

  private bool ShouldShowInjuryContent(MessageId messageId)
  {
    return messageId == MessageId.Player_Injured_From_Training || messageId == MessageId.Player_Injured_From_Last_Match || messageId == MessageId.Player_Long_Term_Injured;
  }

  private void DisplayInjuryContent(int playerID, Message message, GameObject fixturePanel)
  {
    fixturePanel.SetActive(message.Matches.Count > 0);
    fixturePanel.transform.Find("Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("banned-player-text");
    List<MatchMessage> matches = message.Matches;
    if (matches.Count <= 0)
      return;
    for (int index = 0; index < 3; ++index)
    {
      GameObject gameObject = fixturePanel.transform.Find("Fixture" + (index + 1).ToString()).gameObject;
      gameObject.SetActive(index < matches.Count);
      if (index < matches.Count)
        this.DisplayMatchBar(gameObject, matches[index]);
    }
  }

  private GameObject SetupMessageGameObject(Message message)
  {
    this.MessageContainer.transform.Find("MessageContent/ClubMessage").gameObject.SetActive(false);
    this.MessageContainer.transform.Find("MessageContent/PlayerMessage").gameObject.SetActive(false);
    this.MessageContainer.transform.Find("MessageContent/FixtureMessage").gameObject.SetActive(false);
    GameObject gameObject;
    switch (message.SubType)
    {
      case MessageSubType.Player:
        gameObject = this.MessageContainer.transform.Find("MessageContent/PlayerMessage").gameObject;
        break;
      case MessageSubType.Match:
        gameObject = this.MessageContainer.transform.Find("MessageContent/FixtureMessage").gameObject;
        break;
      default:
        gameObject = this.MessageContainer.transform.Find("MessageContent/ClubMessage").gameObject;
        break;
    }
    return gameObject;
  }
}
