// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesLeaguePhaseRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesLeaguePhaseRow : CompetitionTablesRow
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
  [Header("Row Highlight Colours")]
  [SerializeField]
  private Color greenHighlight;
  [SerializeField]
  private Color yellowHighlight;
  [SerializeField]
  private Color redHighlight;

  public override void Populate(List<TeamStatistic> statistics, int rowIndex)
  {
    base.Populate(statistics, rowIndex);
    this.SetPositionColour(rowIndex);
    TeamStatistic statistic = statistics[rowIndex];
    this.playedText.SetText("{0}", (float) statistic.GamesPlayed);
    this.wonText.SetText("{0}", (float) statistic.GamesWon);
    this.drawnText.SetText("{0}", (float) statistic.GamesDrawn);
    this.lostText.SetText("{0}", (float) statistic.GamesLost);
    this.goalsForText.SetText("{0}", (float) statistic.GoalsFor);
    this.goalsAgainstText.SetText("{0}", (float) statistic.GoalsAgainst);
    this.goalDifferenceText.SetText("{0}", (float) statistic.GoalDifference);
    this.pointsText.SetText("{0}", (float) statistic.Points);
  }

  public override void SetPositionColour(int rowIndex)
  {
    if (rowIndex < 8)
      this.positionHighlightImage.color = this.greenHighlight;
    else if (rowIndex >= 8 && rowIndex < 24)
      this.positionHighlightImage.color = this.yellowHighlight;
    else
      this.positionHighlightImage.color = this.redHighlight;
  }
}
