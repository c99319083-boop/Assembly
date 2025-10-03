// Decompiled with JetBrains decompiler
// Type: LoanOfferModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LoanOfferModal : MonoBehaviour
{
  public static System.Action OnLoanBidPlaced;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private TMP_Text initialBidInfo;
  [Header("Squad Status")]
  [SerializeField]
  private SquadStatusDropdown squadStatusDropdown;
  [SerializeField]
  private TMP_Text selectedSquadStatus;
  [Header("Contract Length")]
  [SerializeField]
  private Slider contractLengthSlider;
  [SerializeField]
  private TMP_Text selectedContractLength;
  [Header("Option To Buy")]
  [SerializeField]
  private Toggle optionToBuyToggle;
  [SerializeField]
  private TMP_Text selectedOptionToBuy;
  private PlayerData playerData;
  private LoanBid loanBid;
  private List<DateTime> loanEndDates = new List<DateTime>();
  private bool willingToLoan;

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.loanEndDates = Game.CurrentUserClubAssociation.LoanEndDates;
    this.willingToLoan = playerData.ClubData.IsWillingToLoanPlayerToUserClub(playerData) == eBidStatus.LoanBidAccepted;
    LoanBid loanBid = new LoanBid();
    loanBid.PlayerId = playerData.Id;
    loanBid.ClubBidFromId = Game.GetCurrentUserClubID();
    loanBid.ClubBidToId = playerData.ClubId;
    loanBid.Amount = 0;
    loanBid.Contract = new ContractInfo();
    loanBid.Date = Game.instance.CurrentDate;
    this.loanBid = loanBid;
    this.playerCard.Populate(playerData);
    this.PopulateFeedbackPanel();
    this.PopulateOptionsPanel();
  }

  private void PopulateFeedbackPanel()
  {
    eBidStatus playerToUserClub = this.playerData.ClubData.IsWillingToLoanPlayerToUserClub(this.playerData);
    if (this.willingToLoan)
    {
      this.initialBidInfo.SetText(Translation.GetText("season-loan-length"));
      this.initialBidInfo.text += "\n\n";
      this.initialBidInfo.text += this.GetOptionToBuyText();
    }
    else
      this.initialBidInfo.SetText(TranslationHelpers.GetBidStatusString(this.playerData, playerToUserClub));
  }

  private string GetOptionToBuyText()
  {
    return Translation.TemplateReplace(this.playerData.IsLoanCandidate ? Translation.GetText("otb-consider-selling") : Translation.GetText("otb-loan-but-not-sell"), new Dictionary<string, string>()
    {
      {
        "Club Name",
        $"<color=#EFAD3F>{Game.clubData(this.playerData.ClubId).Name}</color>"
      },
      {
        "Player Name",
        $"<color=#EFAD3F>{this.playerData.Name}</color>"
      },
      {
        "Value",
        $"<color=#EFAD3F>{MonetaryHelpers.GetValueText((double) this.playerData.Value)}</color>"
      }
    });
  }

  private void PopulateOptionsPanel()
  {
    this.PopulateSquadStatus();
    this.PopulateLoanDuration();
    this.PopulateOptionToBuy();
    this.PopulateConfirmBidButton();
  }

  private void PopulateSquadStatus()
  {
    if (this.willingToLoan)
      this.squadStatusDropdown.Init(PlayerSquadStatus.GetAvailableSquadStatuses(this.playerData, PlayerSquadStatus.Mode.LoanBid), ePlayerSquadStatus.FirstTeam, new Action<ePlayerSquadStatus>(this.OnSquadStatusValueChanged));
    this.squadStatusDropdown.GetComponent<TMP_Dropdown>().interactable = this.willingToLoan;
  }

  private void OnSquadStatusValueChanged(ePlayerSquadStatus newStatus)
  {
    this.selectedSquadStatus.SetText(PlayerSquadStatus.GetStatusString(newStatus));
    this.loanBid.Contract.SquadStatus = newStatus;
  }

  private void PopulateLoanDuration()
  {
    int num = this.loanEndDates.Count - 1;
    this.contractLengthSlider.interactable = this.willingToLoan;
    if (!this.willingToLoan)
      return;
    this.contractLengthSlider.maxValue = (float) num;
    this.contractLengthSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnContractLengthValueChanged));
    this.SetLoanDuration(this.contractLengthSlider.value);
  }

  private void OnContractLengthValueChanged(float value) => this.SetLoanDuration(value);

  private void SetLoanDuration(float value)
  {
    this.loanBid.Duration = (short) value;
    this.selectedContractLength.SetText(TimeDateHelpers.FormatShortDateForVersion(this.loanEndDates[(int) value]));
  }

  private void PopulateOptionToBuy()
  {
    bool isLoanCandidate = this.playerData.IsLoanCandidate;
    this.optionToBuyToggle.interactable = this.willingToLoan & isLoanCandidate;
    if (this.willingToLoan & isLoanCandidate)
      this.optionToBuyToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnOptionToBuyValueChanged));
    this.optionToBuyToggle.GetComponent<SlideToggle>().OnValueChanged(false);
    this.selectedOptionToBuy.SetText(this.GetOptionToBuyLabelText(this.optionToBuyToggle.isOn));
  }

  private void OnOptionToBuyValueChanged(bool enable)
  {
    this.loanBid.Amount = enable ? this.playerData.LoanOptionToBuyFee : 0;
    this.selectedOptionToBuy.SetText(this.GetOptionToBuyLabelText(enable));
  }

  private string GetOptionToBuyLabelText(bool optionToBuyEnabled)
  {
    string optionToBuyLabelText = $"{Translation.GetText("player-wages")}: {MonetaryHelpers.GetValueText((double) this.playerData.Contract.Wage)}";
    if (optionToBuyEnabled)
      optionToBuyLabelText = $"{optionToBuyLabelText}\n{Translation.GetText("expected-transfer-amount")} : {MonetaryHelpers.GetValueText((double) this.playerData.Value)}";
    return optionToBuyLabelText;
  }

  private void PopulateConfirmBidButton()
  {
    if (this.willingToLoan)
      this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickSubmitLoanBid));
    this.confirmButton.interactable = this.willingToLoan;
  }

  private void OnClickSubmitLoanBid()
  {
    if (this.playerData.PlayerBidAllowed(true) && Game.instance.g_ClubData[(int) this.loanBid.ClubBidFromId].squad.CanLoanInPlayers)
    {
      this.loanBid.Date = this.loanEndDates[(int) this.loanBid.Duration];
      if (TransfersController.instance.LoanManager.TryPlaceLoanBid(this.loanBid, this.playerData))
      {
        Helpers.ShowToast(Translation.GetText("loan-bid-placed"));
        Messages.RefreshMessages();
        System.Action onLoanBidPlaced = LoanOfferModal.OnLoanBidPlaced;
        if (onLoanBidPlaced != null)
          onLoanBidPlaced();
        ModalController.Instance().CloseModal();
        return;
      }
    }
    this.ShowGenericRejectedToast();
  }

  private void ShowGenericRejectedToast()
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      }
    };
    Helpers.ShowToast(Translation.TemplateReplace(Translation.GetText("msg-transfer-rejected-title"), replacements));
  }
}
