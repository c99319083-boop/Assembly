// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesAwayViewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesAwayViewRow : CompetitionTablesRow
{
  [SerializeField]
  private TMP_Text playedText;
  [SerializeField]
  private TMP_Text wonText;
  [SerializeField]
  private TMP_Text drawnText;
  [SerializeField]
  private TMP_Text lostText;
  [SerializeField]
  private TMP_Text goalsForText;
  [SerializeField]
  private TMP_Text goalsAgainstText;
  [SerializeField]
  private TMP_Text goalDifferenceText;
  [SerializeField]
  private TMP_Text pointsText;

  public override void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    base.Populate(chosenLeague, rowIndex);
    LeagueTableItem leagueTableItem = chosenLeague.LeagueTable.AwayItemForClub(this.TeamID);
    this.playedText.SetText("{0}", (float) leagueTableItem.GamesPld);
    this.wonText.SetText("{0}", (float) leagueTableItem.GamesWon);
    this.drawnText.SetText("{0}", (float) leagueTableItem.GamesDrawn);
    this.lostText.SetText("{0}", (float) leagueTableItem.GamesLost);
    this.goalsForText.SetText("{0}", (float) leagueTableItem.GoalsFor);
    this.goalsAgainstText.SetText("{0}", (float) leagueTableItem.GoalsAgainst);
    this.goalDifferenceText.SetText("{0}", (float) leagueTableItem.GoalDifference);
    this.pointsText.SetText("{0}", (float) leagueTableItem.Points);
  }

  public override void SetPositionColour(int rowIndex)
  {
    this.positionHighlightImage.gameObject.SetActive(false);
  }
}
