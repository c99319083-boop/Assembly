// Decompiled with JetBrains decompiler
// Type: InternationalCareerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalCareerStats : IPlayerCareerStats
{
  public StatContainerList SeasonStats { get; set; } = new StatContainerList();

  public void IncStat(short teamId, CompetitionStatsInfo competitionInfo, StatType statType)
  {
    this.SeasonStats.IncStat(teamId, competitionInfo, statType);
  }

  public void AddToStats(
    int performance,
    int minsPlayed,
    short teamId,
    CompetitionStatsInfo competitionStatsInfo,
    bool isSub = false)
  {
    this.SeasonStats.AddStats(teamId, competitionStatsInfo, performance, minsPlayed, isSub);
  }

  public void IncrementCleanSheets(short clubId, CompetitionStatsInfo competitionStatsInfo)
  {
    this.SeasonStats.IncStat(clubId, competitionStatsInfo, StatType.CleanSheets);
  }

  public void UpdateFromMatch(
    short teamId,
    CompetitionStatsInfo competitionStatsInfo,
    StatsFromMatch matchStats)
  {
    this.SeasonStats.UpdateFromMatch(teamId, competitionStatsInfo, matchStats);
  }
}
