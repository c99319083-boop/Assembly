// Decompiled with JetBrains decompiler
// Type: StatContainerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class StatContainerList
{
  public List<StatContainer> AllStats { get; set; } = new List<StatContainer>();

  public StatContainer TotalStats
  {
    get
    {
      StatContainer totalStats = new StatContainer();
      foreach (StatContainer allStat in this.AllStats)
        totalStats.AddAllStats(allStat);
      return totalStats;
    }
  }

  public void Persist(int playerId, int seasonId)
  {
    CareerItemRec _Record = new CareerItemRec()
    {
      PlayerId = playerId
    };
    foreach (StatContainer allStat in this.AllStats)
    {
      _Record.Add(allStat, seasonId);
      Game.instance.sqLiteService.careerTbl.AddItem(_Record);
    }
    this.AllStats.Clear();
  }

  public float AveragePerformance(int minAppearances = 1)
  {
    int num1 = 0;
    int num2 = 0;
    foreach (StatContainer allStat in this.AllStats)
    {
      num1 += allStat.Stats[6];
      num2 += allStat.TotalAppearances;
    }
    return num2 >= minAppearances ? (float) num1 / (float) num2 : 0.0f;
  }

  public StatContainer TotalStatsForLeague(eLeagueDataId compId = eLeagueDataId.NoLeague)
  {
    StatContainer statContainer = (StatContainer) null;
    foreach (StatContainer allStat in this.AllStats)
    {
      if (allStat.CompetitionStatsInfo.Type == eCompetitionType.League && (compId == eLeagueDataId.NoLeague || allStat.CompetitionStatsInfo.Id == (CompetitionID) compId))
        statContainer = allStat;
    }
    return statContainer;
  }

  public StatContainer TotalStatsForClubLeague(short clubId, eLeagueDataId compId = eLeagueDataId.NoLeague)
  {
    StatContainer statContainer = (StatContainer) null;
    foreach (StatContainer allStat in this.AllStats)
    {
      if ((int) allStat.ClubId == (int) clubId && allStat.CompetitionStatsInfo.Type == eCompetitionType.League && (compId == eLeagueDataId.NoLeague || allStat.CompetitionStatsInfo.Id == (CompetitionID) compId))
      {
        statContainer = allStat;
        break;
      }
    }
    return statContainer;
  }

  public StatContainer TotalStatsForCup(CompetitionID compid)
  {
    StatContainer statContainer = new StatContainer();
    foreach (StatContainer allStat in this.AllStats)
    {
      if (allStat.CompetitionStatsInfo.Type == eCompetitionType.Cup && allStat.CompetitionStatsInfo.Id == compid)
        statContainer.AddAllStats(allStat);
    }
    return statContainer;
  }

  public StatContainer TotalStatsForContinentalStats(CompetitionID compId)
  {
    StatContainer statContainer = new StatContainer();
    foreach (StatContainer allStat in this.AllStats)
    {
      if (allStat.CompetitionStatsInfo.Type == eCompetitionType.Continental && allStat.CompetitionStatsInfo.Id == compId)
        statContainer.AddAllStats(allStat);
    }
    return statContainer;
  }

  public StatContainer TotalStatsForCompetitionStats(CompetitionID compId)
  {
    StatContainer statContainer = new StatContainer();
    foreach (StatContainer allStat in this.AllStats)
    {
      if (allStat.CompetitionStatsInfo.Id == compId)
        statContainer.AddAllStats(allStat);
    }
    return statContainer;
  }

  public StatContainer TotalStatsForClub(short clubId)
  {
    StatContainer statContainer = new StatContainer();
    foreach (StatContainer allStat in this.AllStats)
    {
      if ((int) allStat.ClubId == (int) clubId)
        statContainer.AddAllStats(allStat);
    }
    return statContainer;
  }

  public void IncStat(short clubId, CompetitionStatsInfo competitionInfo, StatType statType)
  {
    this.FindContainer(clubId, competitionInfo).IncStat(statType);
  }

  public void UpdateFromMatch(
    short teamId,
    CompetitionStatsInfo competitionInfo,
    StatsFromMatch matchStats)
  {
    this.FindContainer(teamId, competitionInfo).UpdateFromMatch(matchStats);
  }

  public void AddStats(
    short clubId,
    CompetitionStatsInfo competitionInfo,
    int performance,
    int minsPlayed,
    bool isSub = false)
  {
    this.FindContainer(clubId, competitionInfo).AddMatch(performance, minsPlayed, isSub);
  }

  public StatContainer FindContainer(short clubId, CompetitionStatsInfo competitionInfo)
  {
    StatContainer container = (StatContainer) null;
    foreach (StatContainer allStat in this.AllStats)
    {
      if ((int) clubId == (int) allStat.ClubId && allStat.CompetitionStatsInfo.Type == competitionInfo.Type && allStat.CompetitionStatsInfo.Id == competitionInfo.Id)
      {
        container = allStat;
        break;
      }
    }
    if (container == null)
    {
      container = new StatContainer()
      {
        ClubId = clubId,
        CompetitionStatsInfo = new CompetitionStatsInfo(competitionInfo)
      };
      this.AllStats.Add(container);
    }
    return container;
  }
}
