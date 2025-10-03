// Decompiled with JetBrains decompiler
// Type: AssistantManagerReport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public static class AssistantManagerReport
{
  public static Dictionary<int, List<string>> CreateReport(int playerId)
  {
    Dictionary<int, List<string>> report = new Dictionary<int, List<string>>();
    short currentUserClubId = Game.GetCurrentUserClubID();
    PlayerData playerData = Game.playerData(playerId);
    bool flag = (int) playerData.ClubId == (int) currentUserClubId;
    SortableClubPlayerList sortableListStatic = Game.CurrentUserClubData.squad.GetPlayersAsSortableListStatic();
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    int count = sortableListStatic.Count;
    int num1 = 0;
    if (count > 0)
    {
      for (int key = 0; key < count; ++key)
      {
        int ratingQuick = (int) sortableListStatic[key].RatingQuick;
        num1 += ratingQuick;
      }
      num1 /= count;
    }
    int ratingQuick1 = (int) playerData.RatingQuick;
    int age = playerData.Age;
    int num2 = playerData.FavouredPosition();
    List<string> stringList1 = new List<string>();
    if (num1 > ratingQuick1 + 5 && age > 25)
      stringList1.Add(Translation.GetText("asst-way-below-average"));
    else if (num1 > ratingQuick1 && age > 25)
      stringList1.Add(Translation.GetText("asst-below-average"));
    if (ratingQuick1 > 90)
    {
      if (age < 24)
        stringList1.Add(Translation.GetText("asst-best-young"));
      else
        stringList1.Add(Translation.GetText("asst-best"));
    }
    else if (ratingQuick1 > 87)
    {
      if (age < 24)
        stringList1.Add(Translation.GetText("asst-vg-young"));
      else
        stringList1.Add(Translation.GetText("asst-vg"));
    }
    if (stringList1.Count == 0)
    {
      if (age >= 30)
        stringList1.Add(Translation.GetText("asst-past-best"));
      else
        stringList1.Add(Translation.GetText("asst-no-op-player"));
    }
    List<string> stringList2 = new List<string>();
    if (age > 33)
    {
      if (num2 == 1)
      {
        if (age > 35)
          stringList2.Add(Translation.GetText("player-report-old-past-peak"));
        else
          stringList2.Add(Translation.GetText("player-report-at-peak"));
      }
      else
        stringList2.Add(Translation.GetText("player-report-old-retire-soon"));
    }
    else if (age > 30)
    {
      if (num2 == 1)
        stringList2.Add(Translation.GetText("player-report-at-peak"));
      else
        stringList2.Add(Translation.GetText("player-report-old-past-peak"));
    }
    else if (age > 25)
    {
      if (num2 != 1)
        stringList2.Add(Translation.GetText("player-report-at-peak"));
      else if (age > 27)
        stringList2.Add(Translation.GetText("player-report-at-close-peak"));
      else if (ratingQuick1 > 90)
        stringList2.Add(Translation.GetText("player-report-vhigh-rated-young-gk"));
      else if (ratingQuick1 > 87)
        stringList2.Add(Translation.GetText("player-report-high-rated-young-gk"));
      else if (ratingQuick1 > 82)
        stringList2.Add(Translation.GetText("player-report-average-young-gk"));
      else
        stringList2.Add(Translation.GetText("player-report-poor-young-gk"));
    }
    else if (age > 22)
    {
      if (ratingQuick1 > 90)
        stringList2.Add(Translation.GetText("player-report-vhigh-rated-young"));
      else if (ratingQuick1 > 87)
        stringList2.Add(Translation.GetText("player-report-high-rated-young"));
      else if (ratingQuick1 > 82)
        stringList2.Add(Translation.GetText("player-report-average-young"));
      else
        stringList2.Add(Translation.GetText("player-report-poor-young"));
    }
    else if (age > 21)
    {
      if (ratingQuick1 > 90)
        stringList2.Add(Translation.GetText("player-report-vhigh-rated-vyoung"));
      else if (ratingQuick1 > 87)
        stringList2.Add(Translation.GetText("player-report-high-rated-vyoung"));
      else if (ratingQuick1 > 82)
        stringList2.Add(Translation.GetText("player-report-good-rated-vyoung"));
      else
        stringList2.Add(Translation.GetText("player-report-poor-vyoung"));
    }
    else if (ratingQuick1 > 90)
      stringList2.Add(Translation.GetText("player-report-vhigh-rated-vyoung"));
    else if (ratingQuick1 > 87)
      stringList2.Add(Translation.GetText("player-report-high-rated-vvyoung"));
    else if (ratingQuick1 > 80 /*0x50*/)
      stringList2.Add(Translation.GetText("player-report-good-rated-vvyoung"));
    else
      stringList2.Add(Translation.GetText("player-report-unknown-vvyoung"));
    if (flag)
    {
      if (ratingQuick1 >= num1 + 2)
        stringList2.Add(Translation.GetText("player-report-should-command-start"));
      else if (ratingQuick1 >= num1 - 2)
        stringList2.Add(Translation.GetText("player-report-should-contend-start"));
      else
        stringList2.Add(Translation.GetText("player-report-not-contend-team"));
    }
    else if (ratingQuick1 >= num1 + 2)
      stringList2.Add(Translation.GetText("player-report-will-command-start"));
    else if (ratingQuick1 >= num1 - 2)
      stringList2.Add(Translation.GetText("player-report-will-contend-start"));
    else
      stringList2.Add(Translation.GetText("player-report-not-contend-team"));
    report.Add(0, stringList1);
    report.Add(1, stringList2);
    return report;
  }
}
