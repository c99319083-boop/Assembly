// Decompiled with JetBrains decompiler
// Type: OfferContractModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class OfferContractModal : MonoBehaviour
{
  private const double MaxWageModifier = 3.0;
  public static System.Action OnContractOfferPlaced;
  [SerializeField]
  private PlayerCard playerCard;
  private PlayerData playerData;
  private ContractInfo contractInfo;
  private double offeredWage;
  [SerializeField]
  private Button submitButton;
  [SerializeField]
  private Button cancelButton;
  [SerializeField]
  private NumPad numPad;
  [Header("Demands & Feedback")]
  [SerializeField]
  private Animation playerInfoAnimation;
  [SerializeField]
  private TMP_Text feedbackText;
  [SerializeField]
  private TMP_Text desiredSquadStatus;
  [SerializeField]
  private TMP_Text desiredContractLength;
  [SerializeField]
  private TMP_Text desiredWages;
  [Header("User Offer")]
  [SerializeField]
  private SquadStatusDropdown squadStatusDropdown;
  [SerializeField]
  private TMP_Dropdown contractLengthDropdown;
  [SerializeField]
  private TMP_Text currentWageDemand;
  [SerializeField]
  private TMP_Text signingOnFee;
  private PlayerSquadStatus.Mode mode;
  [Header("Player Patience")]
  [SerializeField]
  private Image overallPatienceSprite;
  [SerializeField]
  private Image squadStatusPatienceSprite;
  [SerializeField]
  private Image contractLengthPatienceSprite;
  [SerializeField]
  private Image wagePatienceSprite;
  private PlayerPatience playerPatience;

  private bool HasConcern
  {
    get => this.playerData.IsOwnedByManagedClub && this.playerData.HasNonWageConcern;
  }

  private bool WantsToLeaveClub
  {
    get => this.playerData.IsOwnedByManagedClub && !this.playerData.WillPlayerRenewContract();
  }

  private void OnEnable()
  {
    this.numPad.OnValueChanged += new Action<double>(this.OnValueChangedNumPad);
  }

  private void OnDisable()
  {
    this.numPad.OnValueChanged -= new Action<double>(this.OnValueChangedNumPad);
  }

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.mode = playerData.IsOwnedByManagedClub ? PlayerSquadStatus.Mode.OwnPlayer : PlayerSquadStatus.Mode.TransferBid;
    this.contractInfo = ContractInfo.GetDefaultNewContractDemands(playerData);
    this.contractInfo.SigningFee = (int) playerData.CalculateTotalSigningFee(Game.instance.CurrentManagedClubId);
    this.playerPatience = new PlayerPatience(this.contractInfo, this.HasConcern, this.WantsToLeaveClub);
    this.numPad.SetMaximumValue((double) this.contractInfo.DemandedWages * 3.0);
    this.playerCard.Populate(playerData);
    this.PopulateDemandsPanel();
    this.UpdatePlayerPatienceUI();
    this.PopulateOptionsPanel();
    this.submitButton.onClick.AddListener(new UnityAction(this.OnClickSubmitOfferButton));
    this.cancelButton.onClick.AddListener(new UnityAction(this.OnClickCancelButton));
  }

  private void PopulateDemandsPanel()
  {
    this.PopulateOpeningDemandInfo();
    this.UpdateDemandsPanel();
  }

  private void PopulateOpeningDemandInfo()
  {
    if (this.HasConcern)
    {
      if (this.WantsToLeaveClub)
        this.UpdatePlayerFeedbackText(Translation.GetText("playerdemand-criticalconcern-salary"));
      else
        this.UpdatePlayerFeedbackText(Translation.GetText("playerdemand-criticalconcerns"));
    }
    else
      this.UpdatePlayerFeedbackText(Translation.GetText("contract-player-opening-demands"));
  }

  private void UpdateDemandsPanel()
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Number",
        this.contractInfo.ContractLength.ToString()
      }
    };
    this.desiredContractLength.text = Translation.TemplateReplace(Translation.GetText("num-years"), replacements);
    this.desiredSquadStatus.text = PlayerSquadStatus.GetStatusString(this.playerPatience.DesiredSquadStatus);
    this.desiredWages.text = MonetaryHelpers.GetLongValueText(this.contractInfo.GetNegotiationWageForUserManager(this.playerData));
  }

  private void PopulateOptionsPanel()
  {
    this.PopulateSquadStatus();
    this.PopulateContractLength();
    this.PopulateWeeklyWages();
  }

  private void PopulateSquadStatus()
  {
    this.squadStatusDropdown.Init(PlayerSquadStatus.GetContractOfferSquadStatuses(this.playerData, this.mode), this.contractInfo.SquadStatus, new Action<ePlayerSquadStatus>(this.SetSquadStatus));
    this.SetSquadStatus(this.contractInfo.SquadStatus);
  }

  private void SetSquadStatus(ePlayerSquadStatus newStatus)
  {
    this.playerPatience.OnSquadStatusChanged(newStatus);
    this.contractInfo.SquadStatus = newStatus;
    this.UpdatePlayerPatienceUI();
  }

  private void PopulateContractLength()
  {
    for (int contractOfferLength = this.playerData.MinimumContractOfferLength; contractOfferLength <= this.playerData.MaximumContractOfferLength; ++contractOfferLength)
    {
      this.contractLengthDropdown.options.Add(new TMP_Dropdown.OptionData(contractOfferLength.ToString()));
      if (contractOfferLength == (int) this.contractInfo.ContractLength)
        this.contractLengthDropdown.value = contractOfferLength;
    }
    this.contractLengthDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnContractLengthValueChanged));
  }

  private void OnContractLengthValueChanged(int value)
  {
    int result;
    if (!int.TryParse(this.contractLengthDropdown.options[value].text, out result))
      return;
    this.OnValueChangedContractLength((float) result);
    this.playerPatience.OnContractLengthChanged((float) result);
    this.UpdatePlayerPatienceUI();
  }

  private void PopulateWeeklyWages()
  {
    this.currentWageDemand.SetText(MonetaryHelpers.GetLongValueText(this.offeredWage));
    this.signingOnFee.SetText(MonetaryHelpers.GetLongValueText((double) this.contractInfo.SigningFee));
  }

  private void OnValueChangedContractLength(float offeredContractLength)
  {
    this.contractInfo.ContractLength = (byte) offeredContractLength;
    this.contractInfo.DemandedWages = this.playerData.GenerateNewContractWages((byte) offeredContractLength);
    this.UpdateDemandsPanel();
    this.UpdatePlayerPatienceUI();
  }

  private void OnValueChangedNumPad(double value)
  {
    this.offeredWage = value;
    this.currentWageDemand.text = MonetaryHelpers.GetLongValueText(value);
    this.playerPatience.OnWageOfferChanged(value);
    this.submitButton.interactable = value > 0.0;
    this.UpdatePlayerPatienceUI();
  }

  private void OnClickSubmitOfferButton()
  {
    this.SubmitContractOffer();
    this.playerInfoAnimation.Play();
  }

  private void OnClickCancelButton()
  {
    if (this.mode == PlayerSquadStatus.Mode.OwnPlayer)
      ModalController.Instance().CloseModal();
    else
      this.RefuseContract();
  }

  private void SubmitContractOffer()
  {
    this.playerPatience.CalculatePatience();
    this.UpdatePlayerPatienceUI();
    this.ProcessContractResult(TransfersController.instance.ConfirmContractOffer(new Negotiation(this.playerData, this.contractInfo, this.offeredWage)).TryAcceptContractOffer());
  }

  private void ProcessContractResult(eContractRejectReason contractResult)
  {
    if (contractResult != eContractRejectReason.Accepted && this.playerPatience.PatienceHasRunOut)
      contractResult = eContractRejectReason.Insulted;
    if (contractResult != eContractRejectReason.Insulted)
    {
      if (contractResult != eContractRejectReason.Accepted)
        return;
      this.AcceptContract();
    }
    else
      this.RefuseContract();
  }

  private void AcceptContract()
  {
    if (this.mode == PlayerSquadStatus.Mode.TransferBid)
      Save.SaveData();
    Messages.DeleteContractMessagesForPlayer(this.playerData.Id);
    Messages.RefreshMessages();
    System.Action contractOfferPlaced = OfferContractModal.OnContractOfferPlaced;
    if (contractOfferPlaced != null)
      contractOfferPlaced();
    ModalController.Instance().ShowContractResultModal(this.playerData, true);
  }

  private void RefuseContract()
  {
    Messages.DeleteContractMessagesForPlayer(this.playerData.Id);
    Messages.RefreshMessages();
    TransfersController.instance.TransferBidManager.RemoveBidFromClub(Game.GetCurrentUserClubID(), this.playerData.Id);
    System.Action contractOfferPlaced = OfferContractModal.OnContractOfferPlaced;
    if (contractOfferPlaced != null)
      contractOfferPlaced();
    ModalController.Instance().ShowContractResultModal(this.playerData, false);
  }

  private void UpdatePlayerPatienceUI()
  {
    this.overallPatienceSprite.sprite = global::UI.GetInstance().GetPatienceSprite(this.playerPatience.CurrentPatience);
    this.squadStatusPatienceSprite.sprite = global::UI.GetInstance().GetPatienceSprite(this.playerPatience.SquadStatusPatience);
    this.contractLengthPatienceSprite.sprite = global::UI.GetInstance().GetPatienceSprite(this.playerPatience.ContractLengthPatience);
    this.wagePatienceSprite.sprite = global::UI.GetInstance().GetPatienceSprite(this.playerPatience.WagePatience);
  }

  private void UpdatePlayerFeedbackText(string text)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.Name
      },
      {
        "PlayerName",
        this.playerData.Name
      }
    };
    this.feedbackText.text = Translation.TemplateReplace(text, replacements);
  }
}
