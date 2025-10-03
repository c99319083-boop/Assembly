// Decompiled with JetBrains decompiler
// Type: ClubPlayerOfYear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ClubPlayerOfYear
{
  public static PlayerData clubPlayerOfYearData { get; set; }

  internal static void Calculate()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    short playedThisSeason = currentUserClubData.NumberOfGamesPlayedThisSeason;
    List<(int, float)> valueTupleList = new List<(int, float)>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      StatContainer seasonStatsForClub = player.CareerStats.GetCurrentSeasonStatsForClub(currentUserClubData.ID);
      if (seasonStatsForClub != null && seasonStatsForClub.TotalAppearances > 0)
      {
        int num = 0;
        switch (player.PrimaryRole)
        {
          case ePlayerPosition.Goalkeeper:
            if (seasonStatsForClub.GetStat(StatType.CleanSheets) > (int) playedThisSeason / 2)
            {
              num = 2;
              break;
            }
            break;
          case ePlayerPosition.Midfielder:
            if (seasonStatsForClub.GetStat(StatType.Goal) > 10)
            {
              num = 2;
              break;
            }
            break;
          case ePlayerPosition.Attacker:
            if (seasonStatsForClub.GetStat(StatType.Goal) > (int) playedThisSeason / 2)
              num = 2;
            if ((double) seasonStatsForClub.GetStat(StatType.Goal) > (double) playedThisSeason * 0.75)
            {
              num = 3;
              break;
            }
            break;
        }
        float averagePerformance = seasonStatsForClub.GetAveragePerformance(player.PrimaryRole);
        if ((double) seasonStatsForClub.TotalAppearances < 0.66 * (double) playedThisSeason)
          averagePerformance /= 2f;
        valueTupleList.Add((player.Id, averagePerformance + (float) num));
      }
    }
    if (valueTupleList.Count <= 0)
      return;
    valueTupleList.Sort((Comparison<(int, float)>) ((a, b) => b.Performance.CompareTo(a.Performance)));
    ClubPlayerOfYear.clubPlayerOfYearData = Game.playerData(valueTupleList[0].Item1);
    ClubPlayerOfYear.clubPlayerOfYearData.AddAward(AwardType.ClubPlayerYear, eCompetitionType.InternationalFriendly, CompetitionID.UefaChampionsLeague);
    if (valueTupleList.Count >= 3)
      MessageManager.ClubPlayerYear(new List<int>()
      {
        ClubPlayerOfYear.clubPlayerOfYearData.Id,
        valueTupleList[1].Item1,
        valueTupleList[2].Item1
      });
    Game.instance.CurrentManagedClub.PlayerOfTheYearId = ClubPlayerOfYear.clubPlayerOfYearData.Id;
  }
}
