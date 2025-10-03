// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Club.TransferRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Club;

public class TransferRow : MonoBehaviour, ISortablePlayer
{
  [Header("Player & Club Info")]
  [SerializeField]
  private SMSeries.UI.PlayerPosition playerPosition;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private RatingIcon rating;
  [Header("Transfer Info")]
  [SerializeField]
  private TMP_Text date;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private TMP_Text fee;
  [Header("Row Options")]
  [Tooltip("Enable this to use the 'ClubBidTo' Data of the Transfer. Otherwise 'ClubBidFrom' Data will be used.")]
  [SerializeField]
  private bool displayClubTo;
  [SerializeField]
  private bool isLoanTransfer;
  private PlayerData playerData;

  public PlayerSortInfo SortInfo { get; set; }

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPlayerRow));
  }

  public void Populate(Transfer transfer)
  {
    this.playerData = transfer.playerData;
    this.SortInfo = (PlayerSortInfo) new TransferSortInfo(this.playerData, transfer);
    this.playerPosition.Populate(this.playerData.FavouredPosition());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(this.playerData.CountryData().Code);
    this.playerName.SetText(this.playerData.FullName);
    this.rating.Populate((float) this.playerData.DisplayRating);
    if (this.displayClubTo)
      this.teamName.SetText(transfer.ClubBidToData != null ? transfer.ClubBidToName : Translation.GetText("free-agent"));
    else
      this.teamName.SetText(transfer.ClubBidFromData != null ? transfer.ClubBidFromName : Translation.GetText("free-agent"));
    this.age.SetText(this.playerData.Age.ToString());
    if (this.isLoanTransfer)
    {
      this.date.SetText(transfer.IsLoanActive ? this.playerData.LoanReturnDate.DateMonthYear() : Translation.GetText("completed"));
    }
    else
    {
      this.date.SetText(transfer.Date.DateMonthYear());
      this.value.SetText(MonetaryHelpers.GetValueText((double) this.playerData.Value));
      this.fee.SetText(MonetaryHelpers.GetValueText((double) transfer.Amount));
    }
    this.gameObject.SetActive(true);
  }

  private void OnClickPlayerRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }

  Transform ISortablePlayer.get_transform() => this.transform;
}
