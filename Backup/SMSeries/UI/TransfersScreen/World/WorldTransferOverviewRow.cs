// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.World.WorldTransferOverviewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.World;

public class WorldTransferOverviewRow : MonoBehaviour
{
  [Header("Player Info")]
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
  private PlayerData playerData;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
  }

  public void Populate(Transfer transfer)
  {
    this.playerData = transfer.playerData;
    this.playerName.text = this.playerData.ShortName;
    this.teamToName.text = transfer.ClubBidFromData.ShortName;
    ImageController.GetInstance().LoadImage((int) transfer.ClubBidFromId, this.teamToImage, ImageType.Club);
    this.fee.text = MonetaryHelpers.GetValueText((double) transfer.Amount);
  }

  private void OnClickRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }
}
