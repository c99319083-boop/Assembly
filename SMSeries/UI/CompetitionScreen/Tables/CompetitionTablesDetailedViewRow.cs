// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesDetailedViewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesDetailedViewRow : CompetitionTablesRow
{
  [SerializeField]
  private TMP_Text playedText;
  [SerializeField]
  private TMP_Text pointsText;
  [SerializeField]
  private TMP_Text overallWinsText;
  [SerializeField]
  private TMP_Text overallDrawsText;
  [SerializeField]
  private TMP_Text overallLossesText;
  [SerializeField]
  private TMP_Text overallGoalsForText;
  [SerializeField]
  private TMP_Text overallGoalsAgainstText;
  [SerializeField]
  private TMP_Text overallGoalDifferenceText;
  [SerializeField]
  private TMP_Text homeWinsText;
  [SerializeField]
  private TMP_Text homeDrawsText;
  [SerializeField]
  private TMP_Text homeLossesText;
  [SerializeField]
  private TMP_Text homeGoalsForText;
  [SerializeField]
  private TMP_Text homeGoalsAgainstText;
  [SerializeField]
  private TMP_Text awayWinsText;
  [SerializeField]
  private TMP_Text awayDrawsText;
  [SerializeField]
  private TMP_Text awayLossesText;
  [SerializeField]
  private TMP_Text awayGoalsForText;
  [SerializeField]
  private TMP_Text awayGoalsAgainstText;

  public override void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    base.Populate(chosenLeague, rowIndex);
    LeagueTableItem leagueTableItem1 = chosenLeague.LeagueTable.LeagueTableItems[rowIndex];
    this.playedText.SetText("{0}", (float) leagueTableItem1.GamesPld);
    this.overallWinsText.SetText("{0}", (float) leagueTableItem1.GamesWon);
    this.overallDrawsText.SetText("{0}", (float) leagueTableItem1.GamesDrawn);
    this.overallLossesText.SetText("{0}", (float) leagueTableItem1.GamesLost);
    this.overallGoalsForText.SetText("{0}", (float) leagueTableItem1.GoalsFor);
    this.overallGoalsAgainstText.SetText("{0}", (float) leagueTableItem1.GoalsAgainst);
    this.overallGoalDifferenceText.SetText("{0}", (float) leagueTableItem1.GoalDifference);
    this.pointsText.SetText("{0}", (float) leagueTableItem1.Points);
    LeagueTableItem leagueTableItem2 = chosenLeague.LeagueTable.HomeItemForClub(this.TeamID);
    this.homeWinsText.SetText("{0}", (float) leagueTableItem2.GamesWon);
    this.homeDrawsText.SetText("{0}", (float) leagueTableItem2.GamesDrawn);
    this.homeLossesText.SetText("{0}", (float) leagueTableItem2.GamesLost);
    this.homeGoalsForText.SetText("{0}", (float) leagueTableItem2.GoalsFor);
    this.homeGoalsAgainstText.SetText("{0}", (float) leagueTableItem2.GoalsAgainst);
    LeagueTableItem leagueTableItem3 = chosenLeague.LeagueTable.AwayItemForClub(this.TeamID);
    this.awayWinsText.SetText("{0}", (float) leagueTableItem3.GamesWon);
    this.awayDrawsText.SetText("{0}", (float) leagueTableItem3.GamesDrawn);
    this.awayLossesText.SetText("{0}", (float) leagueTableItem3.GamesLost);
    this.awayGoalsForText.SetText("{0}", (float) leagueTableItem3.GoalsFor);
    this.awayGoalsAgainstText.SetText("{0}", (float) leagueTableItem3.GoalsAgainst);
  }
}
