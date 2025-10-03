// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.KnockoutTeamsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Schedule;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class KnockoutTeamsScreen : CompetitionStagesSubScreen
{
  [SerializeField]
  private GameObject roundRow;
  [SerializeField]
  private GameObject fixtureRow;
  private Transform parent;
  private Competition competition;
  private List<Turn> schedule;

  public override void Populate(Competition competition)
  {
    this.competition = competition;
    this.schedule = competition.Cup.Turn;
    this.parent = this.fixtureRow.transform.parent;
    this.parent.DisableAllChildren();
    this.roundRow.SetActive(false);
    this.DrawKnockoutTeams();
  }

  private void DrawKnockoutTeams()
  {
    List<DateTime> dateTimeList = new List<DateTime>();
    foreach (Turn turn in this.schedule)
    {
      this.DrawTurn(turn);
      dateTimeList.Add(turn.Date.Date);
    }
    foreach (ContinentalRound round in this.competition.KnockoutConfig)
    {
      DateTime futureYearDate = global::Schedule.GetFutureYearDate(round.FixtureWeekNums[0], this.competition.StartDate);
      if (!dateTimeList.Contains(futureYearDate.Date))
      {
        dateTimeList.Add(futureYearDate.Date);
        UnityEngine.Object.Instantiate<GameObject>(this.roundRow, this.parent).transform.GetComponent<CompetitionStagesRoundInfoRow>().Populate(round, this.competition.StartDate);
      }
    }
  }

  private void DrawTurn(Turn turn)
  {
    UnityEngine.Object.Instantiate<GameObject>(this.roundRow, this.parent).transform.GetComponent<CompetitionStagesRoundInfoRow>().Populate(turn);
    foreach (Fixture fixture in turn.Fixture)
      this.DrawScheduleRow(fixture);
  }

  private void DrawScheduleRow(Fixture fixture)
  {
    UnityEngine.Object.Instantiate<GameObject>(this.fixtureRow, this.parent).transform.GetComponent<CompetitionStagesBasicFixtureRow>().Populate(fixture);
  }
}
