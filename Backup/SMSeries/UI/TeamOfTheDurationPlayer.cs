// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamOfTheDurationPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TeamOfTheDurationPlayer : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private Image clubImage;
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private RatingIcon averageRating;
  private PlayerData playerData;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPlayer));
  }

  public void Populate(PlayerForBestTeam data)
  {
    this.playerData = Game.playerData(data.playerId);
    this.playerName.SetText(this.playerData.ShortName);
    ImageController.GetInstance().LoadImage(data.playerId, this.playerImage, ImageType.Player);
    this.averageRating.PopulatePerformance((int) data.playerAvg);
    this.clubName.SetText(Club.GetName(data.clubId));
    ImageController.GetInstance().LoadImage((int) data.clubId, this.clubImage, ImageType.Club);
  }

  private void OnClickPlayer()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }
}
