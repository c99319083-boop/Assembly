// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesSimpleViewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesSimpleViewRow : CompetitionTablesRow
{
  [SerializeField]
  private TMP_Text playedText;
  [SerializeField]
  private TMP_Text goalDifferenceText;
  [SerializeField]
  private TMP_Text pointsText;

  public override void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    base.Populate(chosenLeague, rowIndex);
    this.teamNameText.SetText(Game.clubData(this.TeamID).ShortName);
    LeagueTableItem leagueTableItem = chosenLeague.LeagueTable.LeagueTableItems[rowIndex];
    this.playedText.SetText("{0}", (float) leagueTableItem.GamesPld);
    this.goalDifferenceText.SetText("{0}", (float) leagueTableItem.GoalDifference);
    this.pointsText.SetText("{0}", (float) leagueTableItem.Points);
  }

  public override void PopulatePreSeason(short teamId, int teamPoints, int rowIndex)
  {
    base.PopulatePreSeason(teamId, teamPoints, rowIndex);
    this.pointsText.SetText("{0}", (float) teamPoints);
  }

  public void PopulatePreSeasonFull(short teamId, int teamPoints, int rowIndex)
  {
    this.PopulatePreSeason(teamId, teamPoints, rowIndex);
    this.teamNameText.SetText(Club.GetName(teamId));
  }
}
