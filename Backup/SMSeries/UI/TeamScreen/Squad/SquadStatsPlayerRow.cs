// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadStatsPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public class SquadStatsPlayerRow : SquadPlayerRow
{
  [SerializeField]
  private TMP_Text appearances;
  [SerializeField]
  private TMP_Text goals;
  [SerializeField]
  private TMP_Text assists;
  [SerializeField]
  private TMP_Text manOfTheMatch;
  [SerializeField]
  private TMP_Text averagePerformance;
  [SerializeField]
  private TMP_Text yellowCards;
  [SerializeField]
  private TMP_Text redCards;

  public override void Populate(PlayerData playerData, int clubID)
  {
    base.Populate(playerData, clubID);
    StatContainer seasonStatsForClub = playerData.CareerStats.GetCurrentSeasonStatsForClub(playerData.ClubId);
    this.appearances.text = seasonStatsForClub.TotalAppearances.ToString();
    this.goals.text = seasonStatsForClub.GetStat(StatType.Goal).ToString();
    this.assists.text = seasonStatsForClub.GetStat(StatType.Assist).ToString();
    this.manOfTheMatch.text = seasonStatsForClub.GetStat(StatType.ManOfTheMatch).ToString();
    this.averagePerformance.text = seasonStatsForClub.GetAveragePerformance().ToString("0.0");
    this.yellowCards.text = seasonStatsForClub.GetStat(StatType.Yellows).ToString();
    this.redCards.text = seasonStatsForClub.GetStat(StatType.Reds).ToString();
  }
}
