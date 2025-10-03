// Decompiled with JetBrains decompiler
// Type: BestTeam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class BestTeam
{
  internal BestTeamDictionary BestTeamDict { get; set; } = new BestTeamDictionary();

  internal BestPlayers BestPlayers { get; set; } = new BestPlayers();

  internal BestPlayers BestU23Players { get; set; } = new BestPlayers();

  internal BestPlayers BestGoalkeepers { get; set; } = new BestPlayers();

  private Dictionary<short, int> ClubPlayerCount { get; set; } = new Dictionary<short, int>();

  private Dictionary<int, float> PlayersAvgPerformance { get; set; } = new Dictionary<int, float>();

  private int PlayerCounter { get; set; }

  private Dictionary<int, float> SortedPlayers { get; set; }

  internal void Create(
    whichStats statsType,
    List<PlayerData> allPlayers,
    int appsRequired,
    CompetitionID compId = CompetitionID.None)
  {
    this.BuildAveragePerformanceList(statsType, allPlayers, appsRequired, compId);
    if (this.PlayersAvgPerformance.Count <= 0)
      return;
    this.SortedPlayers = this.PlayersAvgPerformance.OrderByDescending<KeyValuePair<int, float>, float>((Func<KeyValuePair<int, float>, float>) (x => x.Value)).ToDictionary<KeyValuePair<int, float>, int, float>((Func<KeyValuePair<int, float>, int>) (x => x.Key), (Func<KeyValuePair<int, float>, float>) (y => y.Value));
    this.PlayerCounter = 0;
    foreach (int key1 in this.SortedPlayers.Keys)
    {
      PlayerData playerData = Game.playerData(key1);
      if (playerData.YearsToRetirement > 1)
      {
        int num = 0;
        this.ClubPlayerCount.TryGetValue(playerData.ClubId, out num);
        if (num < 4)
        {
          int playerPreferredMask = this.GetPlayerPreferredMask(playerData.FavouredPosition());
          if (playerPreferredMask == 4 || playerPreferredMask == Constants.MidfieldCentreMask || playerPreferredMask == Constants.ForwardCentreMask)
          {
            if (this.AddIfMaskIsNotPresent(playerData, playerPreferredMask) is bool flag && !flag && this.BestTeamDict[playerPreferredMask].Count() < 2)
              this.AddPlayer(playerData, playerPreferredMask);
          }
          else
            this.AddIfMaskIsNotPresent(playerData, playerPreferredMask);
        }
      }
      if (this.PlayerCounter == 11)
      {
        foreach (int key2 in this.SortedPlayers.Keys)
        {
          if (this.BestGoalkeepers.Count != 3)
          {
            if (this.GetPlayerPreferredMask(Game.playerData(key2).FavouredPosition()) == 1)
              this.BestGoalkeepers.Add(key2, this.SortedPlayers[key1]);
          }
          else
            break;
        }
        foreach (int key3 in this.SortedPlayers.Keys)
        {
          if (Game.playerData(key3).Age < 23)
          {
            this.BestU23Players.Add(key3, this.SortedPlayers[key1]);
            if (this.BestU23Players.Count == 3)
              break;
          }
        }
      }
    }
    if (this.PlayerCounter >= 11)
      return;
    this.BestTeamDict = (BestTeamDictionary) null;
  }

  private object AddIfMaskIsNotPresent(PlayerData playerData, int prefMask)
  {
    if (this.BestTeamDict.ContainsKey(prefMask))
      return (object) false;
    this.BestTeamDict.Add(prefMask, new PlayerForBestTeamList());
    this.AddPlayer(playerData, prefMask);
    return (object) true;
  }

  private void AddPlayer(PlayerData playerData, int prefMask)
  {
    this.BestTeamDict[prefMask].Add(new PlayerForBestTeam()
    {
      playerId = playerData.Id,
      clubId = playerData.ClubId,
      playerAvg = this.SortedPlayers[playerData.Id]
    });
    ++this.PlayerCounter;
    this.PlayerAdded(playerData, prefMask, this.SortedPlayers[playerData.Id]);
  }

  private void BuildAveragePerformanceList(
    whichStats statsType,
    List<PlayerData> allPlayers,
    int appsRequired,
    CompetitionID compId)
  {
    foreach (PlayerData allPlayer in allPlayers)
    {
      StatContainer statContainer1;
      switch (statsType)
      {
        case whichStats.eLeagueMonth:
          statContainer1 = allPlayer.CareerStats.LatestMonthStats.TotalStatsForLeague((eLeagueDataId) compId);
          break;
        case whichStats.eLeagueSeason:
          statContainer1 = allPlayer.CareerStats.CurrentLeagueStats();
          break;
        case whichStats.eContinentalSeason:
          statContainer1 = allPlayer.CareerStats.GetCurrentContinentalStats(compId);
          break;
        default:
          // ISSUE: reference to a compiler-generated method
          \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) statsType);
          break;
      }
      StatContainer statContainer2 = statContainer1;
      if (statContainer2 != null && statContainer2.TotalAppearances >= appsRequired && !this.PlayersAvgPerformance.ContainsKey(allPlayer.Id))
        this.PlayersAvgPerformance.Add(allPlayer.Id, statContainer2.GetAveragePerformance());
    }
  }

  private void PlayerAdded(PlayerData playerData, int prefMask, float avgPerm)
  {
    this.ClubPlayerCount.TryAdd(playerData.ClubId, 0);
    this.ClubPlayerCount[playerData.ClubId]++;
    if (prefMask == 1)
    {
      if (this.BestGoalkeepers.Count < 3)
        this.BestGoalkeepers.Add(playerData.Id, avgPerm);
    }
    else if (this.BestPlayers.Count < 3)
      this.BestPlayers.Add(playerData.Id, avgPerm);
    if (playerData.Age >= 23)
      return;
    this.BestU23Players.Add(playerData.Id, avgPerm);
  }

  private int GetPlayerPreferredMask(int preferredPos)
  {
    if ((preferredPos & 1) != 0)
      return 1;
    if ((preferredPos & Constants.DefenceRightMask) != 0)
      return Constants.DefenceRightMask;
    if ((preferredPos & 4) != 0)
      return 4;
    if ((preferredPos & Constants.DefenceLeftMask) != 0)
      return Constants.DefenceLeftMask;
    if ((preferredPos & Constants.MidfieldRightMask) != 0)
      return Constants.MidfieldRightMask;
    if ((preferredPos & Constants.MidfieldCentreMask) != 0)
      return Constants.MidfieldCentreMask;
    if ((preferredPos & Constants.MidfieldLeftMask) != 0)
      return Constants.MidfieldLeftMask;
    return (preferredPos & Constants.ForwardCentreMask) != 0 ? Constants.ForwardCentreMask : 0;
  }
}
