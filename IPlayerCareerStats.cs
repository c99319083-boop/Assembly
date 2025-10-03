// Decompiled with JetBrains decompiler
// Type: IPlayerCareerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public interface IPlayerCareerStats
{
  void IncStat(short teamId, CompetitionStatsInfo competitionInfo, StatType statType);

  void AddToStats(
    int performance,
    int minsPlayed,
    short teamId,
    CompetitionStatsInfo competitionStatsInfo,
    bool isSub = false);

  void IncrementCleanSheets(short clubId, CompetitionStatsInfo competitionStatsInfo);

  void UpdateFromMatch(
    short teamId,
    CompetitionStatsInfo competitionStatsInfo,
    StatsFromMatch matchStats);
}
