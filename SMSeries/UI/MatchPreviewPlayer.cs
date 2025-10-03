// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchPreviewPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class MatchPreviewPlayer : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private RatingIcon ratingIcon;
  private PlayerData playerData;

  public void Populate(int playerID)
  {
    this.playerData = Game.playerData(playerID);
    this.playerName.text = this.playerData.Surname;
    ImageController.GetInstance().LoadImage(playerID, this.playerImage, ImageType.Player);
    this.ratingIcon.Populate(this.GetRating(playerID));
  }

  private float GetRating(int playerID)
  {
    MatchdayBoostPlayer boostPlayer;
    return App.instance.matchdayBoost != null && App.instance.matchdayBoost.GetBoostedPlayer(playerID, out boostPlayer) ? (float) boostPlayer.NewRating : (float) this.playerData.DisplayRating;
  }
}
