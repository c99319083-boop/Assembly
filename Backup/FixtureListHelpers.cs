// Decompiled with JetBrains decompiler
// Type: FixtureListHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
internal class FixtureListHelpers
{
  public static List<NextFixtureInfo> GetNextClubFixtureMultiple(int amount, short clubid)
  {
    List<NextFixtureInfo> clubFixtureMultiple = new List<NextFixtureInfo>();
    DateTime currentDate = Game.instance.CurrentDate;
    FixtureSetList schedule = Game.instance.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      if (schedule[index1].Date >= currentDate)
      {
        int count = schedule[index1].Fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          if (!schedule[index1].Fixtures[index2].IsInternationalMode && ((int) schedule[index1].Fixtures[index2].HomeTeamID == (int) clubid || (int) schedule[index1].Fixtures[index2].AwayTeamID == (int) clubid))
          {
            if (clubFixtureMultiple.Count >= amount)
              return clubFixtureMultiple;
            clubFixtureMultiple.Add(new NextFixtureInfo()
            {
              date = schedule[index1].Date,
              fixture = schedule[index1].Fixtures[index2]
            });
          }
        }
      }
    }
    return clubFixtureMultiple;
  }

  public static NextFixtureInfo GetNextFixtureForTeam(short teamID, GameMode mode = GameMode.Club)
  {
    if (teamID == (short) -1)
      return (NextFixtureInfo) null;
    DateTime currentDate = Game.instance.CurrentDate;
    FixtureSetList schedule = Game.instance.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      if (schedule[index1].Date >= currentDate)
      {
        int count = schedule[index1].Fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          if ((GameMode) schedule[index1].Fixtures[index2].MatchType == mode && ((IEnumerable<short>) schedule[index1].Fixtures[index2].TeamIDs).Contains<short>(teamID))
            return new NextFixtureInfo()
            {
              date = schedule[index1].Date,
              fixture = schedule[index1].Fixtures[index2]
            };
        }
      }
    }
    return (NextFixtureInfo) null;
  }

  public static NextFixtureInfo GetLastFixture(short clubid, eCompetitionType comptype = eCompetitionType.None)
  {
    NextFixtureInfo lastFixture = (NextFixtureInfo) null;
    DateTime currentDate = Game.instance.CurrentDate;
    FixtureSetList schedule = Game.instance.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      if (schedule[index1].Date < currentDate)
      {
        int count = schedule[index1].Fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          if (((int) schedule[index1].Fixtures[index2].HomeTeamID == (int) clubid || (int) schedule[index1].Fixtures[index2].AwayTeamID == (int) clubid) && (comptype == eCompetitionType.None || schedule[index1].Fixtures[index2].competitiontype == comptype))
            lastFixture = new NextFixtureInfo()
            {
              date = schedule[index1].Date,
              fixture = schedule[index1].Fixtures[index2]
            };
        }
      }
    }
    return lastFixture;
  }
}
