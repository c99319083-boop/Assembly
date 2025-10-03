// Decompiled with JetBrains decompiler
// Type: PlayerPerformanceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerPerformanceManager
{
  public Dictionary<int, PlayerPerformanceList> RecentPerformanceList { get; set; } = new Dictionary<int, PlayerPerformanceList>();

  internal float RecentAveragePerformance(int playerId, DateTime sinceDate, bool competitiveOnly)
  {
    PlayerPerformanceList playerPerformanceList;
    return this.RecentPerformanceList.TryGetValue(playerId, out playerPerformanceList) ? playerPerformanceList.AveragePerformance(sinceDate, competitiveOnly) : 0.0f;
  }

  internal float PerformanceInLastMatch(int playerID)
  {
    Fixture lastFixture = Game.CurrentUserClubData.LastFixture;
    return lastFixture != (Fixture) null ? this.RecentAveragePerformance(playerID, lastFixture.Time, false) : -1f;
  }

  internal int RecentMinutesPlayed(int playerId, DateTime sinceDate, bool competitiveOnly)
  {
    PlayerPerformanceList playerPerformanceList;
    return this.RecentPerformanceList.TryGetValue(playerId, out playerPerformanceList) ? playerPerformanceList.TotalMinutes(sinceDate, competitiveOnly) : 0;
  }

  internal int GoalsFromLastNAppearances(
    int playerId,
    int numberOfAppearances,
    bool competitiveOnly = true)
  {
    PlayerPerformanceList playerPerformanceList;
    return this.RecentPerformanceList.TryGetValue(playerId, out playerPerformanceList) ? playerPerformanceList.NumberOfGoals(numberOfAppearances, competitiveOnly) : 0;
  }

  public void AddPlayerPerformance(int playerId, PlayerPerformanceItem playerPerformanceItem)
  {
    if (!this.RecentPerformanceList.ContainsKey(playerId))
      this.RecentPerformanceList.Add(playerId, new PlayerPerformanceList());
    this.RecentPerformanceList[playerId].Update(playerPerformanceItem);
  }

  public void RemovePlayer(int playerId) => this.RecentPerformanceList.Remove(playerId);

  public void Reset() => this.RecentPerformanceList.Clear();
}
