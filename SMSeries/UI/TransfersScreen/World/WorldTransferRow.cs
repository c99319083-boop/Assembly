// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.World.WorldTransferRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.World;

public class WorldTransferRow : MonoBehaviour, ISortablePlayer
{
  [Header("Player Info")]
  [SerializeField]
  private SMSeries.UI.PlayerPosition playerPosition;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private TMP_Text playerName;
  [Header("Club Info")]
  [SerializeField]
  private Image teamFromImage;
  [SerializeField]
  private TMP_Text teamFromName;
  [SerializeField]
  private Image teamToImage;
  [SerializeField]
  private TMP_Text teamToName;
  [Header("Transfer Info")]
  [SerializeField]
  private TMP_Text fee;
  [SerializeField]
  private TMP_Text date;
  private PlayerData playerData;

  public PlayerSortInfo SortInfo { get; set; }

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickTransferRow));
  }

  public void Populate(Transfer transfer)
  {
    this.playerData = transfer.playerData;
    this.SortInfo = (PlayerSortInfo) new TransferSortInfo(this.playerData, transfer);
    this.playerPosition.Populate(this.playerData.FavouredPosition());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(this.playerData.CountryData().Code);
    this.rating.Populate((float) this.playerData.DisplayRating);
    this.playerName.SetText(this.playerData.FullName);
    this.teamFromName.SetText(transfer.ClubBidToData.Name);
    ImageController.GetInstance().LoadImage((int) transfer.ClubBidToId, this.teamFromImage, ImageType.Club);
    this.teamToName.SetText(transfer.ClubBidFromData.Name);
    ImageController.GetInstance().LoadImage((int) transfer.ClubBidFromId, this.teamToImage, ImageType.Club);
    this.fee.SetText(MonetaryHelpers.GetValueText((double) transfer.Amount));
    this.date.SetText(TimeDateHelpers.FormatShortDateForVersion(transfer.Date));
  }

  private void OnClickTransferRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }

  Transform ISortablePlayer.get_transform() => this.transform;
}
