// Decompiled with JetBrains decompiler
// Type: LeaguePhase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class LeaguePhase
{
  public List<short> Teams { get; set; } = new List<short>();

  public Dictionary<short, TeamStatistic> TeamStatistics { get; set; } = new Dictionary<short, TeamStatistic>();

  public Dictionary<DateTime, Turn> Turns { get; set; } = new Dictionary<DateTime, Turn>();

  public bool Finished => this.TotalFixturesPlayed == this.TotalFixturesNeededToFinish;

  public int TotalFixturesPlayed { get; set; }

  public int TotalFixturesNeededToFinish { get; set; }

  public void Initialise(List<short> teamIDs, int numTeams, int numMatchweeks)
  {
    this.Teams = teamIDs;
    this.TotalFixturesNeededToFinish = numTeams * numMatchweeks / 2;
    this.Turns = new Dictionary<DateTime, Turn>();
    this.TeamStatistics = new Dictionary<short, TeamStatistic>();
    foreach (short teamId in teamIDs)
      this.TeamStatistics.Add(teamId, new TeamStatistic(teamId));
  }

  public List<TeamStatistic> GetTeamsOrderedByRank()
  {
    List<TeamStatistic> list = this.TeamStatistics.Values.ToList<TeamStatistic>();
    list.Sort((Comparison<TeamStatistic>) ((x, y) =>
    {
      int teamsOrderedByRank = (int) y.Points - (int) x.Points;
      if (teamsOrderedByRank == 0)
      {
        teamsOrderedByRank = y.GoalDifference - x.GoalDifference;
        if (teamsOrderedByRank == 0)
        {
          teamsOrderedByRank = (int) y.GoalsFor - (int) x.GoalsFor;
          if (teamsOrderedByRank == 0)
            teamsOrderedByRank = (int) y.GamesWon - (int) x.GamesWon;
        }
      }
      return teamsOrderedByRank;
    }));
    return list;
  }

  public List<short> GetTeamsByRank(int startPosition, int count)
  {
    int num = startPosition + count;
    List<TeamStatistic> teamsOrderedByRank = this.GetTeamsOrderedByRank();
    List<short> teamsByRank = new List<short>();
    for (int index = startPosition; index < num; ++index)
      teamsByRank.Add(teamsOrderedByRank[index].TeamID);
    return teamsByRank;
  }

  private int GetTeamRank(short teamID)
  {
    int teamRank = 0;
    List<TeamStatistic> teamsOrderedByRank = this.GetTeamsOrderedByRank();
    for (int index = 0; index < teamsOrderedByRank.Count; ++index)
    {
      if ((int) teamsOrderedByRank[index].TeamID == (int) teamID)
      {
        teamRank = index + 1;
        break;
      }
    }
    return teamRank;
  }

  public void UpdateAfterFixturePlayed(Fixture fixture)
  {
    ++this.TotalFixturesPlayed;
    this.UpdateTeamStats(fixture, fixture.HomeTeamID);
    this.UpdateTeamStats(fixture, fixture.AwayTeamID);
  }

  public void AddFixture(Fixture fixture, int matchweek)
  {
    this.GetTurn(fixture, matchweek).Fixture.Add(fixture);
  }

  private void UpdateTeamStats(Fixture fixture, short teamID)
  {
    int num1 = (int) fixture.HomeTeamID == (int) teamID ? 1 : 0;
    byte num2 = num1 != 0 ? fixture.homeScore : fixture.awayScore;
    byte num3 = num1 != 0 ? fixture.awayScore : fixture.homeScore;
    ++this.TeamStatistics[teamID].GamesPlayed;
    this.TeamStatistics[teamID].GoalsFor += (short) num2;
    this.TeamStatistics[teamID].GoalsAgainst += (short) num3;
    this.TeamStatistics[teamID].GamesDrawn += (int) num2 == (int) num3 ? (short) 1 : (short) 0;
    this.TeamStatistics[teamID].GamesWon += (int) num2 > (int) num3 ? (short) 1 : (short) 0;
    this.TeamStatistics[teamID].GamesLost += (int) num2 < (int) num3 ? (short) 1 : (short) 0;
    this.TeamStatistics[teamID].Points += (int) num2 == (int) num3 ? (short) 1 : (short) 0;
    this.TeamStatistics[teamID].Points += (int) num2 > (int) num3 ? (short) 3 : (short) 0;
  }

  private Turn GetTurn(Fixture fixture, int matchweek)
  {
    if (!this.Turns.ContainsKey(fixture.Time))
      this.Turns.Add(fixture.Time, new Turn($"{Translation.GetText("league-stage")} - {Translation.SingularReplace("match-week", matchweek.ToString())}")
      {
        Date = fixture.Time
      });
    return this.Turns[fixture.Time];
  }

  public void ProcessLeaguePhaseFinishedPrizes(CompetitionID competitionID)
  {
    int teamRank = this.GetTeamRank(Game.GetCurrentUserClubID());
    if (teamRank <= 0)
      return;
    int phaseFinishedPrize = this.GetLeaguePhaseFinishedPrize(competitionID, teamRank);
    Economy.ApplyPrizeMoneyToClubForContinentalCompetition(competitionID, phaseFinishedPrize);
  }

  public int GetLeaguePhaseFinishedPrize(CompetitionID competitionID, int teamRank)
  {
    int num1 = 0;
    if (teamRank <= 8)
      num1 = num1 + Economy.GetPrizeMoneyAmountForCompetition(competitionID, PrizeType.LeaguePhaseTopTierRanked) + Economy.GetPrizeMoneyAmountForCompetition(competitionID, PrizeType.RoundOf16);
    else if (teamRank > 8 && teamRank <= 24)
      num1 += Economy.GetPrizeMoneyAmountForCompetition(competitionID, PrizeType.LeaguePhaseMidTierRanked);
    int num2 = Economy.GetPrizeMoneyAmountForCompetition(competitionID, PrizeType.LeaguePhaseFinishedRankShareAmount) * (36 - teamRank + 1);
    return num1 + num2;
  }
}
