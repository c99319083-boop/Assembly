// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.ManagerRecordPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class ManagerRecordPanel : MonoBehaviour
{
  [SerializeField]
  private ProgressionBar winPercentage;
  [SerializeField]
  private ProgressionBar drawPercentage;
  [SerializeField]
  private TMP_Text ratingName;
  [SerializeField]
  private Image ratingIcon;
  [SerializeField]
  private TMP_Text matchesPlayed;
  [SerializeField]
  private TMP_Text matchesWon;
  [SerializeField]
  private TMP_Text matchesDrawn;
  [SerializeField]
  private TMP_Text matchesLost;
  [SerializeField]
  private TMP_Text trophies;

  public void Populate(
    SeasonHistory currentSeasonHistory,
    string ratingString,
    Sprite ratingSprite)
  {
    this.ratingName.text = ratingString;
    this.ratingIcon.sprite = ratingSprite;
    this.winPercentage.Populate(0.0f, (float) currentSeasonHistory.Wins, (float) currentSeasonHistory.GamesPlayed);
    this.drawPercentage.Populate(0.0f, (float) ((int) currentSeasonHistory.Wins + (int) currentSeasonHistory.Draws), (float) currentSeasonHistory.GamesPlayed);
    this.matchesPlayed.text = currentSeasonHistory.GamesPlayed.ToString();
    this.matchesWon.text = currentSeasonHistory.Wins.ToString();
    this.matchesDrawn.text = currentSeasonHistory.Draws.ToString();
    this.matchesLost.text = currentSeasonHistory.Loses.ToString();
    this.trophies.text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(Game.instance.ManagedClubProfile.CurrentClubID, Game.instance.ManagedClubProfile.CurrentSeasonID).ToString();
  }
}
