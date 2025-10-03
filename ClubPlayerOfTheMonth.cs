// Decompiled with JetBrains decompiler
// Type: ClubPlayerOfTheMonth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubPlayerOfTheMonth
{
  internal static void Calculate()
  {
    short id = Game.CurrentUserClubData.ID;
    Dictionary<int, float> source = new Dictionary<int, float>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      StatContainer statContainer = player.CareerStats.LatestMonthStats.TotalStatsForClubLeague(id);
      if (statContainer != null && statContainer.TotalAppearances >= 3)
        source.Add(player.Id, statContainer.GetAveragePerformance(player.PrimaryRole));
    }
    if (source.Count <= 2)
      return;
    List<int> list = source.OrderByDescending<KeyValuePair<int, float>, float>((Func<KeyValuePair<int, float>, float>) (x => x.Value)).Select<KeyValuePair<int, float>, int>((Func<KeyValuePair<int, float>, int>) (x => x.Key)).ToList<int>();
    int num1 = list[0];
    double num2 = (double) source[num1];
    Game.instance.sqLiteService.playerAwardTbl.AddSeasonAward(num1, AwardType.ClubPlayerMonth, eCompetitionType.InternationalFriendly, CompetitionID.UefaChampionsLeague, source[num1], (short) 0, (short) 0);
    MessageManager.ClubPlayerMonth(new List<int>()
    {
      num1,
      list[1],
      list[2]
    });
  }
}
