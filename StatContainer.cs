// Decompiled with JetBrains decompiler
// Type: StatContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class StatContainer
{
  private const int StatGoal = 0;
  private const int StatAssist = 1;
  private const int StatAppearances = 2;
  private const int StatSubstituteAppearances = 3;
  private const int StatYellows = 4;
  private const int StatReds = 5;
  private const int StatTotalPerformance = 6;
  private const int StatManOfTheMatch = 7;
  private const int StatMinutesPlayed = 8;
  private const int StatCleanSheets = 9;
  private const int StatOwnGoals = 10;
  private const int StatNotAvail = 11;
  private const int StatMax = 35;
  private const int StatAveragePerformance = 12;
  private const int StatTacklesMade = 13;
  private const int StatPassesMade = 14;
  private const int StatPassesReceived = 15;
  private const int StatCrosses = 16 /*0x10*/;
  private const int StatIntercepts = 17;
  private const int StatShotsOnGoal = 18;
  private const int StatClearances = 19;
  private const int StatChallengesWon = 20;
  private const int StatChallengesLost = 21;
  private const int StatSmothers = 22;
  private const int StatFailedPasses = 23;
  private const int StatPenaltiesTaken = 24;
  private const int StatPenaltiesFaced = 25;
  private const int StatWarnings = 26;
  private const int StatInjuries = 27;
  private const int StatInjured = 28;
  private const int StatFoulsWon = 29;
  private const int StatFoulsConceded = 30;
  private const int StatSprints = 31 /*0x1F*/;
  private const int StatDribbles = 32 /*0x20*/;
  private const int StatDistanceDribbled = 33;
  private const int StatGoalsConceded = 34;

  public int[] Stats { get; set; }

  public CompetitionStatsInfo CompetitionStatsInfo { get; set; } = new CompetitionStatsInfo();

  public short ClubId { get; set; }

  public StatContainer() => this.Stats = new int[35];

  public void ChangeStat(StatType type, int value) => this.Stats[(int) type] += value;

  public void IncStat(StatType type) => ++this.Stats[(int) type];

  internal void AddMatch(int performance, int minsPlayed, bool isSub = false)
  {
    this.Stats[6] += performance;
    this.Stats[8] += minsPlayed;
    if (isSub)
      ++this.Stats[3];
    else
      ++this.Stats[2];
  }

  public void AddAllStats(StatContainer statsToAdd)
  {
    int num = 0;
    foreach (int stat in statsToAdd.Stats)
      this.Stats[num++] += stat;
  }

  internal void AddStats(int performance, int minsPlayed, bool isSub)
  {
    if (performance == 0 || minsPlayed <= 0)
      return;
    this.ChangeStat(StatType.Appearances, 1);
    this.ChangeStat(StatType.TotalPerformance, performance);
    this.ChangeStat(StatType.MinutesPlayed, 1);
  }

  public int GetStat(StatType type)
  {
    switch (type)
    {
      case StatType.TotalPerformance:
        int num = (int) ((double) this.TotalAppearances * 0.7);
        return num > 0 ? this.Stats[6] / num : 0;
      case StatType.AveragePerformance:
        return (int) this.GetAveragePerformance();
      default:
        return this.Stats[(int) type];
    }
  }

  public float GetStatFloat(StatType type)
  {
    switch (type)
    {
      case StatType.TotalPerformance:
        float num = (float) this.TotalAppearances * 0.7f;
        return (double) num > 0.0 ? (float) this.Stats[6] / num : 0.0f;
      case StatType.AveragePerformance:
        return this.GetAveragePerformance();
      default:
        return (float) this.Stats[(int) type];
    }
  }

  public int GetStatAverage(StatType type)
  {
    int num = (int) ((double) this.TotalAppearances * 0.7);
    return num > 0 ? this.Stats[(int) type] / num : 0;
  }

  public string DisplayCompetition() => "" + Competition.GetName(this.CompetitionStatsInfo.Id);

  public string DisplayStats()
  {
    string str = "";
    for (int index = 0; index < this.Stats.Length; ++index)
      str = $"{str}{((StatType) index).ToString()} {this.Stats[index].ToString()} | ";
    return str;
  }

  public int TotalAppearances => this.Stats[2] + this.Stats[3];

  public float GetAveragePerformance(int minimumAppearances = 0)
  {
    return this.TotalAppearances > minimumAppearances ? (float) this.Stats[6] / (float) this.TotalAppearances : 0.0f;
  }

  public int GetAverageGameTime()
  {
    int averageGameTime = 0;
    if (this.TotalAppearances > 0)
      averageGameTime = (90 * this.Stats[11] + this.Stats[8]) / (this.TotalAppearances + this.Stats[11]);
    return averageGameTime;
  }

  public float GetAveragePerformance(ePlayerPosition primaryRole)
  {
    int num = this.Stats[2] + this.Stats[3];
    if (num <= 0)
      return 0.0f;
    float averagePerformance = (float) this.Stats[6] / (float) num;
    switch (primaryRole)
    {
      case ePlayerPosition.Goalkeeper:
        if (this.Stats[9] > num / 3)
        {
          ++averagePerformance;
          break;
        }
        break;
      case ePlayerPosition.Defender:
        if (this.Stats[9] > num / 2)
        {
          ++averagePerformance;
          break;
        }
        break;
      case ePlayerPosition.Midfielder:
        if (this.Stats[0] > num / 4)
        {
          ++averagePerformance;
          break;
        }
        break;
      case ePlayerPosition.Attacker:
        if (this.Stats[0] > num / 2)
        {
          ++averagePerformance;
          break;
        }
        break;
    }
    if (this.Stats[7] > num / 3)
      ++averagePerformance;
    if (this.Stats[10] > num / 6)
      --averagePerformance;
    if (this.Stats[5] > num / 4)
      --averagePerformance;
    return averagePerformance;
  }

  internal void AddStatContainer(StatContainer statContainer)
  {
    for (int index = 0; index < 35; ++index)
      this.Stats[index] += statContainer.Stats[index];
  }

  internal void AddStatContainers(List<StatContainer> statContainers)
  {
    foreach (StatContainer statContainer in statContainers)
      this.AddStatContainer(statContainer);
  }

  public void UpdateFromMatch(StatsFromMatch matchStats)
  {
    this.Stats[13] += matchStats.tacklesMade;
    this.Stats[14] += matchStats.passesMade;
    this.Stats[15] += matchStats.passesRecived;
    this.Stats[16 /*0x10*/] += matchStats.crosses;
    this.Stats[17] += matchStats.intercepts;
    this.Stats[18] += matchStats.shotsOnGoal;
    this.Stats[19] += matchStats.clearances;
    this.Stats[20] += matchStats.challengesWon;
    this.Stats[21] += matchStats.challengesLost;
    this.Stats[22] += matchStats.smothers;
    this.Stats[23] += matchStats.failedPasses;
    this.Stats[24] += matchStats.penaltiesTaken;
    this.Stats[25] += matchStats.penaltiesFaced;
    this.Stats[26] += matchStats.warnings;
    this.Stats[27] += matchStats.injuries;
    this.Stats[28] += matchStats.injured;
    this.Stats[29] += matchStats.foulsWon;
    this.Stats[30] += matchStats.foulsConceded;
    this.Stats[31 /*0x1F*/] += matchStats.sprints;
    this.Stats[32 /*0x20*/] += matchStats.dribbleCount;
    this.Stats[33] += (int) matchStats.distanceDribbled;
    this.Stats[34] += matchStats.goalsConceded;
  }
}
