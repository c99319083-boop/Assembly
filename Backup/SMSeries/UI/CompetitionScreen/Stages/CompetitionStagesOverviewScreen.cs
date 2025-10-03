// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionStagesOverviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Schedule;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class CompetitionStagesOverviewScreen : CompetitionStagesSubScreen
{
  [SerializeField]
  private CompetitionStagesTitleHeader titleHeader;
  [SerializeField]
  private GameObject roundRow;
  [SerializeField]
  private GameObject teamRow;
  [Header("Row Highlight Colours")]
  [SerializeField]
  private Color greenHighlight;
  [SerializeField]
  private Color yellowHighlight;
  [SerializeField]
  private Color redHighlight;
  [SerializeField]
  private Color blackHighlight;
  private Transform parent;
  private List<GameObject> rows = new List<GameObject>();
  private Competition competition;

  public override void Populate(Competition competition)
  {
    this.competition = competition;
    this.gameObject.SetActive(true);
    this.parent = this.roundRow.transform.parent;
    this.parent.DisableAllChildren();
    this.DestroyDrawnRows();
    this.DrawRounds();
    this.DrawTeams();
  }

  private void DrawRounds()
  {
    this.DrawRoundsTitle();
    this.DrawRounds(this.competition.QualifiersConfig);
    this.DrawRounds(this.competition.GroupStageConfig);
    this.DrawRounds(this.competition.LeaguePhaseConfig);
    this.DrawRounds(this.competition.KnockoutConfig);
  }

  private void DrawRoundsTitle() => this.DrawTitle(Translation.GetText("stages"));

  private void DrawRounds(List<ContinentalRound> rounds)
  {
    if (rounds.Count <= 0)
      return;
    foreach (ContinentalRound round in rounds)
    {
      Transform transform = Object.Instantiate<GameObject>(this.roundRow, this.parent).transform;
      this.rows.Add(transform.gameObject);
      transform.GetComponent<CompetitionStagesRoundInfoRow>().Populate(round, this.competition.StartDate);
    }
  }

  private void DrawTeams()
  {
    this.DrawQualificationTeams();
    this.DrawLeaguePhaseTeams();
    this.DrawGroupStageTeams();
  }

  private void DrawGroupStageTeams()
  {
    if (this.competition.Groups.Count <= 0)
      return;
    this.DrawTitle(Translation.GetText("group-stage-teams"));
    this.DrawGroupStageTeamsList();
  }

  private void DrawGroupStageTeamsList()
  {
    foreach (CupGroup group in this.competition.Groups)
      this.DrawList(group.TeamIDs, this.blackHighlight);
  }

  private void DrawLeaguePhaseTeams()
  {
    if (!this.competition.HasLeaguePhaseStage)
      return;
    this.DrawTitle(Translation.GetText("league-phase-teams"));
    if (this.competition.LeaguePhase.Teams.Count > 0)
      this.DrawLeaguePhaseTeamsList();
    else
      this.DrawList(this.competition.ClubIDs, this.blackHighlight);
  }

  private void DrawLeaguePhaseTeamsList()
  {
    this.DrawList(this.competition.LeaguePhase.GetTeamsByRank(0, 8), this.greenHighlight);
    this.DrawList(this.competition.LeaguePhase.GetTeamsByRank(8, 16 /*0x10*/), this.yellowHighlight);
    this.DrawList(this.competition.LeaguePhase.GetTeamsByRank(24, 12), this.redHighlight);
  }

  private void DrawQualificationTeams()
  {
    this.DrawQualificationRoundTeamsTitle();
    this.DrawQualificationRoundTeams();
  }

  private void DrawQualificationRoundTeamsTitle()
  {
    if (this.competition.Qualifiers.Turn.Count <= 0)
      return;
    this.DrawTitle(Translation.GetText("qualification-round-teams"));
  }

  private void DrawQualificationRoundTeams()
  {
    this.DrawList(this.competition.Qualifiers.InCup, this.greenHighlight);
    this.DrawList(this.competition.QualifierFirstRoundDropdownClubs, this.redHighlight);
    this.DrawList(this.competition.QualifierSecondRoundDropdownClubs, this.redHighlight);
  }

  private void DrawList(List<short> teams, Color colour)
  {
    foreach (short team in teams)
    {
      Transform transform = Object.Instantiate<GameObject>(this.teamRow, this.parent).transform;
      this.rows.Add(transform.gameObject);
      if (this.competition.IsClubMode)
        transform.GetComponent<CompetitionStagesTeamRow>().Populate(team, colour);
      else
        transform.GetComponent<CompetitionStagesTeamRow>().PopulateInternationalRow(team, colour);
    }
  }

  private void DrawTitle(string text)
  {
    Transform transform = Object.Instantiate<CompetitionStagesTitleHeader>(this.titleHeader, this.parent).transform;
    this.rows.Add(transform.gameObject);
    transform.GetComponent<CompetitionStagesTitleHeader>().Populate(text);
  }

  private void DestroyDrawnRows()
  {
    foreach (Object row in this.rows)
      Object.Destroy(row);
    this.rows.Clear();
  }
}
