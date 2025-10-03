// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Transfers.LoanToBuyRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Transfers;

public class LoanToBuyRow : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [Header("Info")]
  [SerializeField]
  private Image clubImage;
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private TMP_Text transferFee;
  [SerializeField]
  private TMP_Text wages;
  [SerializeField]
  private GameObject insufficientFundsPanel;
  [Header("Buttons")]
  [SerializeField]
  private Button acceptButton;
  [SerializeField]
  private Button declineButton;
  private LoanReturn loanBid;

  public static System.Action OnDealConcluded { get; set; }

  public int PlayerId => this.loanBid.PlayerId;

  private void Awake()
  {
    this.acceptButton.onClick.AddListener(new UnityAction(this.OnClickAcceptButton));
    this.declineButton.onClick.AddListener(new UnityAction(this.OnClickDeclineButton));
  }

  private void OnEnable()
  {
    ManagedClub.OnCashBalanceChanged += new System.Action(this.ToggleInsufficientFundsPanel);
  }

  private void OnDisable()
  {
    ManagedClub.OnCashBalanceChanged -= new System.Action(this.ToggleInsufficientFundsPanel);
  }

  public void Populate(LoanReturn loanBid)
  {
    this.loanBid = loanBid;
    this.playerCard.Populate(loanBid.playerData);
    this.clubName.SetText(loanBid.ClubBidToData.Name);
    ImageController.GetInstance().LoadImage((int) loanBid.ClubBidToId, this.clubImage, ImageType.Club);
    this.value.SetText(MonetaryHelpers.GetValueText((double) loanBid.playerData.Value));
    this.wages.SetText(MonetaryHelpers.GetValueText((double) loanBid.playerData.Contract.Wage));
    this.transferFee.SetText(MonetaryHelpers.GetValueText((double) loanBid.Amount));
    this.ToggleInsufficientFundsPanel();
  }

  private void ToggleInsufficientFundsPanel()
  {
    this.insufficientFundsPanel.SetActive((double) this.loanBid.playerData.LoanOptionToBuyFee > Game.instance.CurrentManagedClub.Balance);
  }

  private void OnClickAcceptButton()
  {
    if ((double) this.loanBid.playerData.LoanOptionToBuyFee < Game.instance.CurrentManagedClub.Balance)
    {
      TransfersController.instance.CreateLoanToBuyTransfer((TransferBase) this.loanBid);
      this.ConcludeDeal(this.loanBid);
    }
    else if (CustomerDataController.Instance.CashTokenBalance > 0)
      ModalController.Instance().ShowConsumeCashTokenModal();
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Cash, this.loanBid.playerData.LoanOptionToBuyFee);
  }

  private void OnClickDeclineButton() => this.ConcludeDeal(this.loanBid);

  private void ConcludeDeal(LoanReturn loanBid)
  {
    Game.CurrentUserClub.LoanToBuyDeadlineManager.Remove(loanBid.playerData);
    this.gameObject.SetActive(false);
    System.Action onDealConcluded = LoanToBuyRow.OnDealConcluded;
    if (onDealConcluded == null)
      return;
    onDealConcluded();
  }
}
