// Decompiled with JetBrains decompiler
// Type: ManagerOfTheMonth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
internal class ManagerOfTheMonth
{
  internal int NumTeamsInLeague { get; set; }

  internal int NumMatchesPlayed { get; set; }

  internal ManagerPerformance ManagerPerformance { get; set; } = new ManagerPerformance();

  internal ManagerOfTheMonth()
  {
  }

  internal void Reset()
  {
    this.ManagerPerformance.Reset();
    this.NumMatchesPlayed = 0;
  }

  internal float GetManagerScore(int managerId)
  {
    return this.ManagerPerformance.GetManagerScore(managerId);
  }

  internal bool IsAwardValid => this.NumMatchesPlayed >= this.NumTeamsInLeague;

  internal List<int> GetTopManagers(int numManagers)
  {
    return this.ManagerPerformance.GetTopManagers(numManagers);
  }

  internal void AddResult(
    ManagerOfTheMonth.MatchTeam homeTeam,
    ManagerOfTheMonth.MatchTeam awayTeam)
  {
    if (homeTeam.ManagerId != -1)
    {
      float matchScore = this.CalculateMatchScore(homeTeam, awayTeam, false);
      this.AddScore(homeTeam.ManagerId, matchScore);
    }
    if (awayTeam.ManagerId != -1)
    {
      float matchScore = this.CalculateMatchScore(awayTeam, homeTeam, true);
      this.AddScore(awayTeam.ManagerId, matchScore);
    }
    ++this.NumMatchesPlayed;
  }

  private float CalculateMatchScore(
    ManagerOfTheMonth.MatchTeam team,
    ManagerOfTheMonth.MatchTeam opponent,
    bool isAway)
  {
    MatchResult matchResult = this.GetMatchResult(team.GoalsScored, opponent.GoalsScored);
    int num1;
    switch (matchResult)
    {
      case MatchResult.Won:
        num1 = 10;
        break;
      case MatchResult.Draw:
        num1 = 5;
        break;
      case MatchResult.Lose:
        num1 = -5;
        break;
      default:
        num1 = 0;
        break;
    }
    float num2 = (float) num1;
    if (isAway)
      num2 *= matchResult == MatchResult.Lose ? 0.8f : 1.2f;
    return num2 * (matchResult == MatchResult.Lose ? (float) Math.Pow((double) team.Rating / (double) opponent.Rating, 3.0) : (float) Math.Pow((double) opponent.Rating / (double) team.Rating, 3.0));
  }

  private MatchResult GetMatchResult(int score, int opponentScore)
  {
    int num = score - opponentScore;
    return num < 0 ? MatchResult.Lose : (num > 0 ? MatchResult.Won : MatchResult.Draw);
  }

  private void AddScore(int managerId, float score)
  {
    this.ManagerPerformance.UpdateManagerScore(managerId, score);
  }

  internal readonly struct MatchTeam
  {
    public readonly int ManagerId;
    public readonly int Rating;
    public readonly int GoalsScored;

    internal MatchTeam(int managerId, int rating, int goalsScored)
    {
      this.ManagerId = managerId;
      this.Rating = rating;
      this.GoalsScored = goalsScored;
    }
  }
}
