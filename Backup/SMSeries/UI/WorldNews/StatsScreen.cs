// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.WorldNews.StatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TeamScreen.Stats;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.WorldNews;

public class StatsScreen : MonoBehaviour
{
  [Header("Goals")]
  [SerializeField]
  private List<StatsPlayerRow> goalRows;
  [SerializeField]
  private GameObject noGoalsData;
  [Header("Assists")]
  [SerializeField]
  private List<StatsPlayerRow> assistRows;
  [SerializeField]
  private GameObject noAssistsData;
  private List<StatsScreen.PlayerStatData> topGoalScorers = new List<StatsScreen.PlayerStatData>();
  private List<StatsScreen.PlayerStatData> topAssistPlayers = new List<StatsScreen.PlayerStatData>();

  private void Awake()
  {
    this.LoadStatisticsData();
    this.DrawStats(this.topGoalScorers, this.goalRows, this.noGoalsData);
    this.DrawStats(this.topAssistPlayers, this.assistRows, this.noAssistsData);
  }

  private void DrawStats(
    List<StatsScreen.PlayerStatData> players,
    List<StatsPlayerRow> rows,
    GameObject noData)
  {
    List<int> intList1 = new List<int>();
    for (int index = 0; index < rows.Count && index < players.Count; ++index)
    {
      List<int> intList2 = intList1;
      StatsScreen.PlayerStatData player = players[index];
      int playerId1 = player.PlayerID;
      if (!intList2.Contains(playerId1))
      {
        player = players[index];
        PlayerData playerData1 = Game.playerData(player.PlayerID);
        List<int> intList3 = intList1;
        player = players[index];
        int playerId2 = player.PlayerID;
        intList3.Add(playerId2);
        StatsPlayerRow row = rows[index];
        PlayerData playerData2 = playerData1;
        player = players[index];
        StatContainer statContainer = player.StatContainer;
        row.Populate(playerData2, statContainer);
        rows[index].gameObject.SetActive(true);
      }
    }
    noData.SetActive(intList1.Count <= 0);
  }

  private void LoadStatisticsData()
  {
    List<PlayerData> forManagedLeague = PlayerList.GetPlayersListForManagedLeague();
    forManagedLeague.AddRange((IEnumerable<PlayerData>) PlayerList.GetPlayersListForTopLoadedDivisions());
    foreach (PlayerData playerData in forManagedLeague)
    {
      int id = playerData.Id;
      StatContainer seasonStatsForClub = playerData.CareerStats.GetCurrentSeasonStatsForClub(playerData.ClubId);
      if (seasonStatsForClub.GetStat(StatType.Goal) > 0)
        this.topGoalScorers.Add(new StatsScreen.PlayerStatData(id, seasonStatsForClub));
      if (seasonStatsForClub.GetStat(StatType.Assist) > 0)
        this.topAssistPlayers.Add(new StatsScreen.PlayerStatData(id, seasonStatsForClub));
    }
    this.topGoalScorers.Sort((Comparison<StatsScreen.PlayerStatData>) ((a, b) =>
    {
      int num = b.StatContainer.GetStat(StatType.Goal).CompareTo(a.StatContainer.GetStat(StatType.Goal));
      if (num == 0)
        num = a.StatContainer.GetStat(StatType.MinutesPlayed).CompareTo(b.StatContainer.GetStat(StatType.MinutesPlayed));
      return num;
    }));
    this.topAssistPlayers.Sort((Comparison<StatsScreen.PlayerStatData>) ((a, b) =>
    {
      int num = b.StatContainer.GetStat(StatType.Assist).CompareTo(a.StatContainer.GetStat(StatType.Assist));
      if (num == 0)
        num = a.StatContainer.GetStat(StatType.MinutesPlayed).CompareTo(b.StatContainer.GetStat(StatType.MinutesPlayed));
      return num;
    }));
  }

  private struct PlayerStatData(int playerID, StatContainer statContainer)
  {
    public int PlayerID { get; private set; } = playerID;

    public StatContainer StatContainer { get; private set; } = statContainer;
  }
}
