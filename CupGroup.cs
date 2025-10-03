// Decompiled with JetBrains decompiler
// Type: CupGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class CupGroup
{
  public int GroupNumber { get; set; }

  public int NumClubs { get; set; }

  public List<Turn> Turns { get; set; } = new List<Turn>();

  public bool Finished { get; set; }

  public List<short> TeamIDs { get; set; } = new List<short>();

  public List<byte> ClubIndex { get; set; } = new List<byte>();

  public List<byte> GamesPlayed { get; set; } = new List<byte>();

  public List<byte> GamesWon { get; set; } = new List<byte>();

  public List<byte> GamesDrawn { get; set; } = new List<byte>();

  public List<short> GoalsFor { get; set; } = new List<short>();

  public List<short> GoalsAgainst { get; set; } = new List<short>();

  public List<string> Form { get; set; } = new List<string>();

  public CupGroup()
  {
    for (int index = 0; index < 4; ++index)
      this.Form.Add(string.Empty);
    for (int index = 0; index < 6; ++index)
      this.Turns.Add(new Turn(Translation.GetText("group-stage")));
  }

  public static void Init(
    CupGroup group,
    CompetitionID compID,
    int groupNum,
    int numrounds,
    byte numteams,
    DateTime startdate)
  {
    if ((int) numteams % 2 != 0)
      DebugSM.LogError($"CUPGROUP_init() - ERROR - Group :{groupNum.ToString()} has {numteams.ToString()} teams!!");
    List<byte> shuffledRangedList = Helpers.CreateShuffledRangedList(numteams);
    group.ClubIndex = new List<byte>((IEnumerable<byte>) shuffledRangedList);
    group.NumClubs = (int) numteams;
    List<short> shortList = new List<short>((int) numteams);
    for (int index = 0; index < (int) numteams; ++index)
      shortList.Add((short) 0);
    for (int index = 0; index < (int) numteams; ++index)
      shortList[(int) group.ClubIndex[index]] = group.TeamIDs[index];
    int[][][] fixtureArray = FixtureData.GetFixtureArray((int) numteams, numrounds);
    int num1 = ((int) numteams - 1) * numrounds;
    int num2 = (int) numteams / 2;
    DateTime dateTime1 = startdate;
    Competition gCompetition = Game.instance.g_competitions[compID];
    bool flag = gCompetition.GroupStageConfig.Count > 0;
    if (!flag)
      dateTime1 = startdate.AddHours(20.0);
    for (int index1 = 0; index1 < num1; ++index1)
    {
      if (flag)
      {
        dateTime1 = Schedule.GetFutureYearDate(gCompetition.GroupStageConfig[0].FixtureWeekNums[index1], Game.instance.CurrentDate);
        dateTime1 = dateTime1.AddHours(20.0);
        group.Turns[index1].Date = dateTime1;
      }
      else
        group.Turns[index1].Date = dateTime1;
      group.Turns[index1].Fixture = new List<Fixture>();
      for (int index2 = 0; index2 < num2; ++index2)
      {
        group.Turns[index1].Fixture.Add(new Fixture()
        {
          competitiontype = eCompetitionType.Continental,
          CompetitionID = compID,
          StageName = nameof (group),
          Group = group.GroupNumber
        });
        group.Turns[index1].Fixture[index2].SetTeamsAndStadium(shortList[fixtureArray[index1][index2][0]], shortList[fixtureArray[index1][index2][1]]);
        group.Turns[index1].Fixture[index2].Time = !flag ? (index2 != 0 ? dateTime1.AddDays(2.0) : dateTime1) : dateTime1;
        group.Turns[index1].Fixture[index2].stadiumid = Club.GetStadiumDataID(group.Turns[index1].Fixture[index2].HomeTeamID);
        Game.instance.g_season.Schedule.AddCupFixture(group.Turns[index1].Fixture[index2], group.Turns[index1].Fixture[index2].Time);
      }
      DateTime dateTime2;
      DateTime dateTime3;
      if (!flag)
      {
        switch (index1)
        {
          case 0:
            dateTime2 = dateTime1;
            dateTime3 = TimeDateHelpers.GetNthDayOfMonth(4, DayOfWeek.Wednesday, dateTime2.Month, dateTime2.Year);
            dateTime3 = dateTime3.AddHours(20.0);
            dateTime1 = dateTime3.AddDays(-1.0);
            continue;
          case 1:
            dateTime2 = dateTime1.AddMonths(1);
            dateTime3 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, dateTime2.Month, dateTime2.Year);
            dateTime3 = dateTime3.AddHours(20.0);
            dateTime1 = dateTime3.AddDays(-1.0);
            continue;
          default:
            if (index1 % 2 == 0)
            {
              dateTime2 = dateTime1;
              dateTime3 = TimeDateHelpers.GetNthDayOfMonth(4, DayOfWeek.Wednesday, dateTime2.Month, dateTime2.Year);
              dateTime3 = dateTime3.AddHours(20.0);
              dateTime1 = dateTime3.AddDays(-1.0);
              continue;
            }
            goto case 1;
        }
      }
    }
    group.GroupNumber = groupNum;
  }
}
