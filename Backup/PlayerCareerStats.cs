// Decompiled with JetBrains decompiler
// Type: PlayerCareerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PlayerCareerStats : IPlayerCareerStats
{
  internal List<StatContainer> AllStats() => this.SeasonStats.AllStats;

  private List<StatContainer> ClubStats(short ClubId)
  {
    List<StatContainer> statContainerList = new List<StatContainer>();
    foreach (StatContainer allStat in this.SeasonStats.AllStats)
    {
      if ((int) ClubId == (int) allStat.ClubId)
        statContainerList.Add(allStat);
    }
    return statContainerList;
  }

  private List<StatContainer> CompetitionStats(CompetitionStatsInfo competitionStatsInfo)
  {
    List<StatContainer> statContainerList = new List<StatContainer>();
    foreach (StatContainer allStat in this.SeasonStats.AllStats)
    {
      if (competitionStatsInfo == allStat.CompetitionStatsInfo)
        statContainerList.Add(allStat);
    }
    return statContainerList;
  }

  internal List<StatContainer> CompetitionTypeStats(
    eCompetitionType competitionType,
    int playerId,
    int seasonId = 0)
  {
    List<StatContainer> statContainerList1 = seasonId != Game.instance.g_season.FindCurrentSeasonID() ? Game.instance.sqLiteService.careerTbl.SeasonCareerStatsForPlayerId(playerId, seasonId) : this.SeasonStats.AllStats;
    List<StatContainer> statContainerList2 = new List<StatContainer>();
    foreach (StatContainer statContainer in statContainerList1)
    {
      if (competitionType == statContainer.CompetitionStatsInfo.Type)
        statContainerList2.Add(statContainer);
    }
    return statContainerList2;
  }

  internal List<StatContainer> CompetitionTypeStatsForClub(
    eCompetitionType competitionType,
    short clubID)
  {
    List<StatContainer> statContainerList = new List<StatContainer>();
    foreach (StatContainer allStat in this.SeasonStats.AllStats)
    {
      if (competitionType == allStat.CompetitionStatsInfo.Type && (int) allStat.ClubId == (int) clubID)
        statContainerList.Add(allStat);
    }
    return statContainerList;
  }

  private List<StatContainer> ClubCompetitionStats(
    short ClubId,
    CompetitionStatsInfo competitionStatsInfo)
  {
    List<StatContainer> statContainerList = new List<StatContainer>();
    foreach (StatContainer allStat in this.SeasonStats.AllStats)
    {
      if ((int) ClubId == (int) allStat.ClubId && competitionStatsInfo == allStat.CompetitionStatsInfo)
        statContainerList.Add(allStat);
    }
    return statContainerList;
  }

  private StatContainer AllStatsTotal()
  {
    StatContainer statContainer = new StatContainer();
    statContainer.AddStatContainers(this.AllStats());
    return statContainer;
  }

  internal StatContainer CompetitionStatsTotal(CompetitionStatsInfo competitionStatsInfo)
  {
    StatContainer statContainer = new StatContainer();
    statContainer.AddStatContainers(this.CompetitionStats(competitionStatsInfo));
    return statContainer;
  }

  private StatContainer ClubStatsTotal(short ClubId)
  {
    StatContainer statContainer = new StatContainer();
    statContainer.AddStatContainers(this.ClubStats(ClubId));
    return statContainer;
  }

  private StatContainer ClubCompetitionStatsTotal(
    short ClubId,
    CompetitionStatsInfo competitionStatsInfo)
  {
    StatContainer statContainer = new StatContainer();
    statContainer.AddStatContainers(this.ClubCompetitionStats(ClubId, competitionStatsInfo));
    return statContainer;
  }

  public StatContainerList SeasonStats { get; set; } = new StatContainerList();

  public StatContainerList LatestMonthStats { get; set; } = new StatContainerList();

  public PlayerRecentMatchRatings RecentMatchRatings { get; set; } = new PlayerRecentMatchRatings();

  public void IncStat(short clubId, CompetitionStatsInfo competitionInfo, StatType statType)
  {
    this.SeasonStats.IncStat(clubId, competitionInfo, statType);
    this.LatestMonthStats.IncStat(clubId, competitionInfo, statType);
  }

  public void UpdateFromMatch(
    short teamId,
    CompetitionStatsInfo competitionStatsInfo,
    StatsFromMatch matchStats)
  {
    this.SeasonStats.UpdateFromMatch(teamId, competitionStatsInfo, matchStats);
    this.LatestMonthStats.UpdateFromMatch(teamId, competitionStatsInfo, matchStats);
  }

  public void AddToStats(
    int performance,
    int minsPlayed,
    short clubId,
    CompetitionStatsInfo competitionStatsInfo,
    bool isSub = false)
  {
    this.RecentMatchRatings.list.Enqueue(performance);
    this.SeasonStats.AddStats(clubId, competitionStatsInfo, performance, minsPlayed, isSub);
    this.LatestMonthStats.AddStats(clubId, competitionStatsInfo, performance, minsPlayed, isSub);
  }

  public int[] RecentForm => this.RecentMatchRatings.list.ToArray();

  public void IncrementCleanSheets(short clubId, CompetitionStatsInfo competitionStatsInfo)
  {
    this.SeasonStats.IncStat(clubId, competitionStatsInfo, StatType.CleanSheets);
    this.LatestMonthStats.IncStat(clubId, competitionStatsInfo, StatType.CleanSheets);
  }

  public StatContainer CurrentSeasonStats => this.SeasonStats.TotalStats;

  public StatContainer GetCurrentSeasonStatsForClub(short clubId)
  {
    return this.SeasonStats.TotalStatsForClub(clubId);
  }

  public StatContainer CurrentLeagueStats(eLeagueDataId compId = eLeagueDataId.NoLeague)
  {
    return this.SeasonStats.TotalStatsForLeague(compId);
  }

  public StatContainer GetCurrentCupStats(CompetitionID compId)
  {
    return this.SeasonStats.TotalStatsForCup(compId);
  }

  public StatContainer GetCurrentContinentalStats(CompetitionID compId)
  {
    return this.SeasonStats.TotalStatsForContinentalStats(compId);
  }

  public StatContainer GetCurrentCompetitionStats(CompetitionID compId)
  {
    return this.SeasonStats.TotalStatsForCompetitionStats(compId);
  }

  public StatContainer GetCurrentLeagueStatsThisMonth(eLeagueDataId compId)
  {
    return this.LatestMonthStats.TotalStatsForLeague(compId);
  }

  public StatContainer GetCurrentStatsThisMonth(short clubId)
  {
    return this.LatestMonthStats.TotalStatsForClub(clubId);
  }

  public static void PersistSeasonStats()
  {
    int currentSeasonId = Game.instance.g_season.FindCurrentSeasonID();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsRetired)
        playerData.CareerStats.SeasonStats.Persist(playerData.Id, currentSeasonId);
    }
  }

  public static void ResetLatestMonthObject()
  {
    PlayerConcernsScheduler.Instance.ForceFullConcernsCheckNow(ConcernType.PlayerForm);
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsRetired)
        playerData.CareerStats.LatestMonthStats.AllStats.Clear();
    }
  }

  public float AveragePerformanceCurrentSeason() => this.SeasonStats.AveragePerformance();
}
