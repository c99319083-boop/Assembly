// Decompiled with JetBrains decompiler
// Type: NumberPad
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
public class NumberPad : MonoBehaviour
{
  private const int MaxStringLength = 10;
  public System.Action OnValueChanged;
  [SerializeField]
  private Transform LiveBidsModal;
  [SerializeField]
  private LiveBidCurrentBids CurrentBidsPanel;
  [SerializeField]
  private Transform CloseModalButton;
  public double offerValue;
  private TextMeshProUGUI valueText;
  private Transform numberPadPanel;
  private Button agentFeeSubmitButton;
  private Button submitButton;
  private AuctionBid userBid;
  private LiveBidController liveBidController;
  private PlayerData playerData;
  private ManagedClub managedClub;
  private int previousOffer;
  private int agentFeeCost;
  private double totalSigningOnFee;

  public void ValueChanged()
  {
    System.Action onValueChanged = this.OnValueChanged;
    if (onValueChanged == null)
      return;
    onValueChanged();
  }

  public void Populate()
  {
    this.GetComponent<KeyboardInput>().OnKeyPressed += new Action<KeyCode>(this.OnKeyPressed);
    this.valueText = this.transform.Find("Current Bid Panel/Current Bid").GetComponent<TextMeshProUGUI>();
    this.InitialiseNumberPad();
    this.InitialiseNumberpadButtons();
    this.SetupSendingBids();
  }

  private void SetupSendingBids()
  {
    this.agentFeeCost = this.playerData.CalculateAgentFee();
    this.submitButton.interactable = false;
    this.submitButton.onClick.RemoveAllListeners();
    this.submitButton.onClick.AddListener(new UnityAction(this.OnClickSubmitBidButton));
    this.agentFeeSubmitButton.interactable = false;
    this.agentFeeSubmitButton.onClick.RemoveAllListeners();
    this.agentFeeSubmitButton.onClick.AddListener(new UnityAction(this.OnClickSubmitBidButton));
  }

  private void OnClickSubmitBidButton()
  {
    if (this.offerValue + this.totalSigningOnFee > this.managedClub.Balance)
      Helpers.ShowToast(Translation.GetText("insufficient-funds"));
    else if (!TransfersController.instance.PlayerAuction.IsBidRealistic((int) this.offerValue))
    {
      this.DisplayBidTooLowContent();
      this.ButtonOnClickClear();
    }
    else
    {
      if (this.offerValue <= 0.0 || this.offerValue <= (double) this.previousOffer)
        return;
      this.SubmitBid();
    }
  }

  public void SubmitBidCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(jobject))
    {
      this.submitButton.gameObject.SetActive(true);
      this.agentFeeSubmitButton.gameObject.SetActive(false);
      this.LogLiveBidEnteredEvent();
      this.previousOffer = (int) this.offerValue;
      this.ProcessPurchaseRequest(jobject);
      global::UI.GetInstance().HideGenericLoading();
      this.liveBidController.UpdateUsersBid((int) this.offerValue, this.userBid);
      this.LiveBidsModal.transform.Find("Container/Content/OfferContractPanel/Right/Numberpad Panel/ValuePanel/AgentFee").gameObject.SetActive(false);
      this.ButtonOnClickClear();
      AnalyticsController.LogInGamePurchaseEvent("agentfee", this.agentFeeCost);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, disableShop: true);
  }

  private void ProcessPurchaseRequest(JObject jsonData)
  {
    int creditAmount = (int) jsonData["updatedvalues"][(object) "Credits"];
    CustomerDataController.Instance.SetCreditAmount(creditAmount, "submitBid");
  }

  private void DisplayBidTooLowContent()
  {
    this.CurrentBidsPanel.DisplayUserInfoText(Translation.TemplateReplace(Translation.GetText("transfer-amount-insufficient"), new Dictionary<string, string>()
    {
      {
        "Club Name",
        Club.GetName(this.playerData.ClubId)
      },
      {
        "amount",
        MonetaryHelpers.GetLongValueText((double) TransfersController.instance.PlayerAuction.RequiredBidAmount * 0.75)
      }
    }));
    this.CurrentBidsPanel.ChangeInforTextPanelColour(true);
  }

  private void InitialiseNumberPad()
  {
    this.numberPadPanel = this.transform.Find("NumPad");
    this.liveBidController = this.LiveBidsModal.GetComponent<LiveBidController>();
    this.playerData = this.liveBidController.PlayerData;
    this.managedClub = Game.instance.CurrentManagedClub;
    this.agentFeeSubmitButton = this.transform.Find("AgentFeeSubmitBidButton").GetComponent<Button>();
    this.submitButton = this.transform.Find("SubmitBidButton").GetComponent<Button>();
    this.submitButton.gameObject.SetActive(TransfersController.instance.BypassAgentFee);
    this.agentFeeSubmitButton.gameObject.SetActive(!TransfersController.instance.BypassAgentFee);
  }

  private void InitialiseNumberpadButtons()
  {
    for (int index = 0; index < 10; ++index)
    {
      int keyNumber = index;
      this.numberPadPanel.Find("Num" + keyNumber.ToString()).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ButtonOnClick(keyNumber)));
    }
    this.numberPadPanel.Find("Clear").GetComponent<Button>().onClick.AddListener(new UnityAction(this.ButtonOnClickClear));
    this.numberPadPanel.Find("Delete").GetComponent<Button>().onClick.AddListener(new UnityAction(this.ButtonOnClickDelete));
  }

  private void ButtonOnClick(int keyNumber)
  {
    string valueString = this.ResetValueString();
    double offerValue = 0.0;
    if (valueString.Length > 10)
      return;
    this.SetValueText(this.UpdateValueString(valueString, keyNumber, ref offerValue), offerValue);
  }

  private void ButtonOnClickDelete()
  {
    string str = this.ResetValueString();
    if (!(str != "0"))
      return;
    string s = str.Remove(str.Length - 1, 1);
    if (s.Length == 0)
      s = "0";
    double offerVal = double.Parse(s);
    string valueString = MonetaryHelpers.GetLongValueText(offerVal);
    if (valueString.Length == 0)
      valueString = App.CurrencySymbol + "0";
    this.SetValueText(valueString, offerVal);
  }

  private void ButtonOnClickClear()
  {
    if (!(this.ResetValueString() != "0"))
      return;
    double offerVal = double.Parse("0");
    this.SetValueText(MonetaryHelpers.GetLongValueText(offerVal), offerVal);
  }

  private string ResetValueString()
  {
    return this.valueText.text.Replace(App.CurrencySymbol, "").Replace(",", "").Replace(Translation.GetText("p/w"), "").Replace(" ", "");
  }

  private string UpdateValueString(string valueString, int number, ref double offerValue)
  {
    string str = (string) null;
    if (valueString == App.CurrencySymbol + "0")
    {
      if (number > 0)
      {
        offerValue = (double) number;
        str = App.CurrencySymbol + number.ToString();
      }
    }
    else
    {
      string s = valueString + number.ToString();
      offerValue = char.IsNumber(valueString[0]) ? double.Parse(s) : double.Parse(s.Substring(1));
      str = MonetaryHelpers.GetLongValueText(offerValue);
    }
    return str;
  }

  private void SetValueText(string valueString, double offerVal)
  {
    this.totalSigningOnFee = (double) this.playerData.CalculateTotalSigningFee(this.managedClub.ClubID);
    this.valueText.color = offerVal + this.totalSigningOnFee > this.managedClub.Balance ? Color.red : Color.white;
    this.valueText.SetText(valueString);
    this.offerValue = offerVal;
    this.agentFeeSubmitButton.interactable = offerVal > (double) this.previousOffer;
    this.submitButton.interactable = offerVal > (double) this.previousOffer;
    this.ValueChanged();
  }

  private void SubmitBid()
  {
    if (this.userBid == null && !TransfersController.instance.BypassAgentFee)
    {
      this.userBid = new AuctionBid(this.playerData, Game.instance.CurrentManagedClubId, (int) this.offerValue);
      this.AgentFeeBid();
    }
    else
    {
      if (this.userBid == null)
        this.userBid = new AuctionBid(this.playerData, Game.instance.CurrentManagedClubId, (int) this.offerValue);
      this.userBid.Amount = (int) this.offerValue;
      this.previousOffer = (int) this.offerValue;
      this.liveBidController.UpdateUsersBid((int) this.offerValue, this.userBid);
      this.ButtonOnClickClear();
      this.CloseModalButton.gameObject.SetActive(false);
    }
    this.CurrentBidsPanel.ChangeInforTextPanelColour();
    this.submitButton.interactable = this.liveBidController.AuctionEnded;
  }

  private void AgentFeeBid()
  {
    bool flag = CustomerDataController.Instance.HasEnoughCredits(this.agentFeeCost);
    if (flag)
    {
      global::UI.GetInstance().ShowGenericLoading();
      CustomerDataController.Instance.ConsumeItem(0, this.agentFeeCost, new AjaxRequestUnityWebRequestCallback(this.SubmitBidCallback));
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, this.agentFeeCost, true);
    this.CloseModalButton.gameObject.SetActive(!flag);
  }

  private void LogLiveBidEnteredEvent()
  {
    AnalyticsController.LogEvent("liveBidEntered", new Dictionary<string, string>()
    {
      {
        "valueCash",
        MonetaryHelpers.GetValueText((double) this.playerData.Value)
      },
      {
        "agentFee",
        this.agentFeeCost.ToString()
      },
      {
        "playerID",
        this.playerData.Id.ToString()
      },
      {
        "playerRating",
        this.playerData.Rating.ToString()
      },
      {
        "clubBalance",
        MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance)
      },
      {
        "SaveID",
        Save.saveUID
      }
    });
  }

  public void EndAuction()
  {
    this.ToggleNumPadButtons(false);
    this.agentFeeSubmitButton.gameObject.SetActive(false);
    this.submitButton.gameObject.SetActive(false);
  }

  private void ToggleNumPadButtons(bool active)
  {
    for (int index = 0; index < 10; ++index)
      this.numberPadPanel.Find("Num" + index.ToString()).GetComponent<Button>().interactable = active;
    this.numberPadPanel.Find("Clear").GetComponent<Button>().interactable = active;
    this.numberPadPanel.Find("Delete").GetComponent<Button>().interactable = active;
  }

  private void OnKeyPressed(KeyCode keyCode)
  {
    switch (keyCode)
    {
      case KeyCode.Backspace:
        this.ButtonOnClickDelete();
        break;
      case KeyCode.Alpha0:
      case KeyCode.Keypad0:
        this.ButtonOnClick(0);
        break;
      case KeyCode.Alpha1:
      case KeyCode.Keypad1:
        this.ButtonOnClick(1);
        break;
      case KeyCode.Alpha2:
      case KeyCode.Keypad2:
        this.ButtonOnClick(2);
        break;
      case KeyCode.Alpha3:
      case KeyCode.Keypad3:
        this.ButtonOnClick(3);
        break;
      case KeyCode.Alpha4:
      case KeyCode.Keypad4:
        this.ButtonOnClick(4);
        break;
      case KeyCode.Alpha5:
      case KeyCode.Keypad5:
        this.ButtonOnClick(5);
        break;
      case KeyCode.Alpha6:
      case KeyCode.Keypad6:
        this.ButtonOnClick(6);
        break;
      case KeyCode.Alpha7:
      case KeyCode.Keypad7:
        this.ButtonOnClick(7);
        break;
      case KeyCode.Alpha8:
      case KeyCode.Keypad8:
        this.ButtonOnClick(8);
        break;
      case KeyCode.Alpha9:
      case KeyCode.Keypad9:
        this.ButtonOnClick(9);
        break;
      case KeyCode.Delete:
        this.ButtonOnClickClear();
        break;
    }
  }
}
