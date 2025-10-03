// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.PlayerStatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class PlayerStatsScreen : MonoBehaviour
{
  [SerializeField]
  private PlayerStatsRow homeHelperRow;
  [SerializeField]
  private PlayerStatsRow awayHelperRow;
  private List<PlayerStatsRow> rows = new List<PlayerStatsRow>();
  private Fixture fixture;

  public void Populate(Fixture fixture)
  {
    this.fixture = fixture;
    this.PopulateHomeTeam();
    this.PopulateAwayTeam();
    this.PopulateSubs();
    this.PopulateGoals();
    this.PopulateAssists();
    this.PopulateInjuries();
    this.PopulateYellowCards();
    this.PopulateRedCards();
    this.PopulateRows();
    this.homeHelperRow.gameObject.SetActive(false);
    this.awayHelperRow.gameObject.SetActive(false);
  }

  private void PopulateHomeTeam()
  {
    for (int index = 0; index < this.fixture.tm1.Length; ++index)
      this.CreateRow(this.fixture.tm1[index], true);
  }

  private void PopulateAwayTeam()
  {
    for (int index = 0; index < this.fixture.tm2.Length; ++index)
      this.CreateRow(this.fixture.tm2[index], false);
  }

  private void PopulateSubs()
  {
    for (int index = 0; index < this.fixture.sub.Count; ++index)
    {
      Sub sub = this.fixture.sub[index];
      this.GetRow(sub.playeroffid).SetTimeSubbedOff(sub.time);
      this.GetRow(sub.playeronid).SetTimeSubbedOn(sub.time);
    }
  }

  private void PopulateGoals()
  {
    for (int index = 0; index < this.fixture.goal.Count; ++index)
    {
      Goal goal = this.fixture.goal[index];
      if (goal.type != 4)
        this.GetRow(goal.playerid).IncrementGoalsScored();
      else
        this.GetRow(goal.playerid).GetComponent<PlayerStatsRow>().IncrementOwnGoalsScored();
    }
  }

  private void PopulateAssists()
  {
    for (int index = 0; index < this.fixture.assist.Count; ++index)
      this.GetRow(this.fixture.assist[index].playerid).IncrementAssists();
  }

  private void PopulateInjuries()
  {
    for (int index = 0; index < this.fixture.injury.Count; ++index)
      this.GetRow(this.fixture.injury[index].playerid).SetWasInjured();
  }

  private void PopulateYellowCards()
  {
    for (int index = 0; index < this.fixture.yellow.Count; ++index)
      this.GetRow(this.fixture.yellow[index].playerid).SetGotYellowCard();
  }

  private void PopulateRedCards()
  {
    for (int index = 0; index < this.fixture.red.Count; ++index)
      this.GetRow(this.fixture.red[index].playerid).SetGotRedCard();
  }

  private PlayerStatsRow GetRow(int playerID)
  {
    for (int index = 0; index < this.rows.Count; ++index)
    {
      if (this.rows[index].PlayerID == playerID)
        return this.rows[index];
    }
    return (PlayerStatsRow) null;
  }

  private void CreateRow(FixturePlayer fixturePlayer, bool isHomeTeam)
  {
    PlayerStatsRow original = isHomeTeam ? this.homeHelperRow : this.awayHelperRow;
    PlayerStatsRow playerStatsRow = Object.Instantiate<PlayerStatsRow>(original, original.transform.parent);
    playerStatsRow.PopulateBasicInfo(fixturePlayer.Id, (int) fixturePlayer.performance);
    this.rows.Add(playerStatsRow);
  }

  private void PopulateRows()
  {
    for (int index = 0; index < this.rows.Count; ++index)
      this.rows[index].Populate();
  }
}
