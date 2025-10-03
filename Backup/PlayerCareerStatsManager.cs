// Decompiled with JetBrains decompiler
// Type: PlayerCareerStatsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public abstract class PlayerCareerStatsManager
{
  public CompetitionStatsInfo competitionStatsInfo { get; } = new CompetitionStatsInfo();

  protected Fixture fixture { get; set; }

  public abstract void RecordAllPlayerStats(Fixture fix);

  protected abstract IPlayerCareerStats GetPlayerCareerStats(int playerId);

  protected abstract short GetPlayerTeamId(int playerId);

  protected void RecordAllPlayerStats()
  {
    if (!this.fixture.IsPlayed || this.fixture.competitiontype == eCompetitionType.Friendly || this.fixture.competitiontype == eCompetitionType.PreSeasonComp || this.fixture.competitiontype == eCompetitionType.InternationalFriendly)
      return;
    this.competitionStatsInfo.Id = this.fixture.CompetitionID;
    this.competitionStatsInfo.Type = this.fixture.competitiontype;
    switch (this.competitionStatsInfo.Type)
    {
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        this.competitionStatsInfo.Type = eCompetitionType.League;
        break;
    }
    this.RecordGeneralStats(this.fixture.fixtureClubs[0], (int) this.fixture.awayScore);
    this.RecordGeneralStats(this.fixture.fixtureClubs[1], (int) this.fixture.homeScore);
    short playerTeamId = this.GetPlayerTeamId(this.fixture.manofmatch);
    this.GetPlayerCareerStats(this.fixture.manofmatch).IncStat(playerTeamId, this.competitionStatsInfo, StatType.ManOfTheMatch);
    this.ProcessGoals();
    this.ProcessAssists();
    this.ProcessYellowCards();
    this.ProcessRedCards();
    if (!this.fixture.IsPlayed || !this.fixture.IsUserTeamInvolved)
      return;
    this.ProcessAdditionalStats();
  }

  private void ProcessGoals()
  {
    foreach (Goal goal in this.fixture.goal)
    {
      short playerTeamId = this.GetPlayerTeamId(goal.playerid);
      IPlayerCareerStats playerCareerStats = this.GetPlayerCareerStats(goal.playerid);
      if (goal.type == 4)
        playerCareerStats.IncStat(playerTeamId, this.competitionStatsInfo, StatType.OwnGoals);
      else
        playerCareerStats.IncStat(playerTeamId, this.competitionStatsInfo, StatType.Goal);
    }
  }

  private void ProcessAdditionalStats()
  {
    if (!GlobalStats.Instance.hasFromCurrentMatch)
      return;
    foreach (KeyValuePair<int, StatsFromMatch> keyValuePair in GlobalStats.Instance.statsFromMatch)
    {
      short playerTeamId = this.GetPlayerTeamId(keyValuePair.Key);
      this.GetPlayerCareerStats(keyValuePair.Key).UpdateFromMatch(playerTeamId, this.competitionStatsInfo, keyValuePair.Value);
    }
  }

  private void ProcessAssists()
  {
    foreach (Assist assist in this.fixture.assist)
    {
      short playerTeamId = this.GetPlayerTeamId(assist.playerid);
      this.GetPlayerCareerStats(assist.playerid).IncStat(playerTeamId, this.competitionStatsInfo, StatType.Assist);
    }
  }

  private void ProcessYellowCards()
  {
    foreach (FixtureEvent fixtureEvent in this.fixture.yellow)
    {
      short playerTeamId = this.GetPlayerTeamId(fixtureEvent.playerid);
      this.GetPlayerCareerStats(fixtureEvent.playerid).IncStat(playerTeamId, this.competitionStatsInfo, StatType.Yellows);
    }
  }

  private void ProcessRedCards()
  {
    foreach (FixtureEvent fixtureEvent in this.fixture.red)
    {
      short playerTeamId = this.GetPlayerTeamId(fixtureEvent.playerid);
      this.GetPlayerCareerStats(fixtureEvent.playerid).IncStat(playerTeamId, this.competitionStatsInfo, StatType.Reds);
    }
  }

  private void RecordGeneralStats(FixtureClub club, int oppScore)
  {
    for (int index = 0; index < 18; ++index)
    {
      FixturePlayer fixturePlayer = club.playerFixtureData[index];
      if (fixturePlayer.performance != (byte) 0)
      {
        IPlayerCareerStats playerCareerStats = this.GetPlayerCareerStats(fixturePlayer.Id);
        if (fixturePlayer.TimePlayed > (short) 0 && fixturePlayer.timeStarted != (short) 0)
          playerCareerStats.AddToStats((int) fixturePlayer.performance, (int) fixturePlayer.TimePlayed, club.clubId, this.competitionStatsInfo, true);
        else
          playerCareerStats.AddToStats((int) fixturePlayer.performance, (int) fixturePlayer.TimePlayed, club.clubId, this.competitionStatsInfo);
        if (Game.playerData(fixturePlayer.Id).IsGoalKeeper && oppScore == 0)
          playerCareerStats.IncrementCleanSheets(club.clubId, this.competitionStatsInfo);
      }
    }
  }
}
