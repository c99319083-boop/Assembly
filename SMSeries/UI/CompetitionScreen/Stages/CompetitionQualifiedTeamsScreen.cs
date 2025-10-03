// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionQualifiedTeamsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Schedule;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class CompetitionQualifiedTeamsScreen : CompetitionStagesSubScreen
{
  [SerializeField]
  private GameObject roundRow;
  [SerializeField]
  private GameObject fixtureRow;
  private Transform parent;
  private Competition competition;

  public override void Populate(Competition competition)
  {
    this.competition = competition;
    this.parent = this.fixtureRow.transform.parent;
    this.parent.DisableAllChildren();
    this.DrawQualificationTeams();
  }

  private void DrawQualificationTeams()
  {
    if (this.competition.Qualifiers.Turn.Count <= 1)
      return;
    this.DrawTitle($"{Translation.GetText("qualification-round")} {1}");
    this.DrawMatchupFixtures(this.competition.Qualifiers.Turn[1]);
    if (this.competition.Qualifiers.Turn.Count <= 3)
      return;
    this.DrawTitle($"{Translation.GetText("qualification-round")} {2}");
    this.DrawMatchupFixtures(this.competition.Qualifiers.Turn[3]);
  }

  private void DrawMatchupFixtures(Turn turn)
  {
    foreach (Fixture fixture in turn.Fixture)
      Object.Instantiate<GameObject>(this.fixtureRow, this.parent).transform.GetComponent<CompetitionStagesBasicFixtureRow>().Populate(fixture);
  }

  private void DrawTitle(string text)
  {
    Object.Instantiate<GameObject>(this.roundRow, this.parent).transform.GetComponent<CompetitionStagesTitleHeader>().Populate(text);
  }
}
