// Decompiled with JetBrains decompiler
// Type: PlayerPerformanceList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerPerformanceList
{
  private const int NumberMatchesToStore = 5;

  public Queue<PlayerPerformanceItem> MatchPerformances { get; set; } = new Queue<PlayerPerformanceItem>();

  internal void Update(PlayerPerformanceItem playerPerformanceItem)
  {
    this.MatchPerformances.Enqueue(playerPerformanceItem);
    if (this.MatchPerformances.Count <= 5)
      return;
    this.MatchPerformances.Dequeue();
  }

  internal float AveragePerformance(DateTime sinceDate, bool competitiveOnly)
  {
    float num1 = 0.0f;
    int num2 = 0;
    foreach (PlayerPerformanceItem matchPerformance in this.MatchPerformances)
    {
      if (this.ValidPerformance(matchPerformance, sinceDate, competitiveOnly))
      {
        num1 += (float) matchPerformance.Performance;
        ++num2;
      }
    }
    if (num2 > 0)
      num1 /= (float) num2;
    return num1;
  }

  internal int TotalMinutes(DateTime sinceDate, bool competitiveOnly)
  {
    int num = 0;
    foreach (PlayerPerformanceItem matchPerformance in this.MatchPerformances)
    {
      if (this.ValidPerformance(matchPerformance, sinceDate, competitiveOnly))
        num += matchPerformance.MinutesPlayed;
    }
    return num;
  }

  internal int GoalsScored()
  {
    int num = 0;
    foreach (PlayerPerformanceItem matchPerformance in this.MatchPerformances)
      num += matchPerformance.GoalsScored;
    return num;
  }

  internal int NumberOfGoals(int numberOfMatches, bool competitiveOnly)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = Math.Max(this.MatchPerformances.Count - numberOfMatches, 0);
    foreach (PlayerPerformanceItem matchPerformance in this.MatchPerformances)
    {
      if (num2++ >= num3 && this.ValidPerformance(matchPerformance, DateTime.MinValue, competitiveOnly))
        num1 += matchPerformance.GoalsScored;
    }
    return num1;
  }

  private bool ValidPerformance(
    PlayerPerformanceItem performance,
    DateTime sinceDate,
    bool competitiveOnly)
  {
    int num = performance.Date >= sinceDate ? 1 : 0;
    bool flag = performance.CompetitionType != eCompetitionType.Friendly;
    if (num == 0)
      return false;
    return flag || !competitiveOnly;
  }
}
