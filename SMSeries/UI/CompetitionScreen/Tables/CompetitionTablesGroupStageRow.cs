// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesGroupStageRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesGroupStageRow : CompetitionTablesRow
{
  [SerializeField]
  private Color topTeamHighlight;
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

  public override void Populate(CupGroup group, int rowIndex, int groupIndex)
  {
    base.Populate(group, rowIndex, groupIndex);
    this.SetPositionColour(rowIndex);
    this.PopulateNumbersForGroupTeam(group, groupIndex);
  }

  public override void PopulateInternational(CupGroup group, int rowIndex, int groupIndex)
  {
    base.PopulateInternational(group, rowIndex, groupIndex);
    this.SetPositionColour(rowIndex);
    this.PopulateNumbersForGroupTeam(group, groupIndex);
  }

  private void PopulateNumbersForGroupTeam(CupGroup group, int groupIndex)
  {
    if (group.GamesPlayed.Count <= 0)
      return;
    this.playedText.SetText("{0}", (float) group.GamesPlayed[groupIndex]);
    this.wonText.SetText("{0}", (float) group.GamesWon[groupIndex]);
    this.drawnText.SetText("{0}", (float) group.GamesDrawn[groupIndex]);
    this.lostText.SetText("{0}", (float) ((int) group.GamesPlayed[groupIndex] - (int) group.GamesWon[groupIndex] - (int) group.GamesDrawn[groupIndex]));
    this.goalsForText.SetText("{0}", (float) group.GoalsFor[groupIndex]);
    this.goalsAgainstText.SetText("{0}", (float) group.GoalsAgainst[groupIndex]);
    this.goalDifferenceText.SetText("{0}", (float) ((int) group.GoalsFor[groupIndex] - (int) group.GoalsAgainst[groupIndex]));
    this.pointsText.SetText("{0}", (float) ((int) group.GamesWon[groupIndex] * 3 + (int) group.GamesDrawn[groupIndex]));
  }

  public override void SetPositionColour(int rowIndex)
  {
    if (rowIndex < 2)
      this.positionHighlightImage.color = this.topTeamHighlight;
    else
      this.positionHighlightImage.gameObject.SetActive(false);
  }
}
