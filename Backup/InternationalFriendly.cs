// Decompiled with JetBrains decompiler
// Type: InternationalFriendly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalFriendly
{
  private const int DaysBeforeFriendlyForSquadSelection = 7;

  public static void ProcessDaily() => InternationalFriendly.OneWeekBeforeFriendly();

  private static void OneWeekBeforeFriendly()
  {
    foreach (Fixture friendliesInXday in InternationalFriendly.GetFriendliesInXDays(7))
      InternationalFriendly.ProcessFriendlySquadSelection(friendliesInXday);
  }

  private static void ProcessFriendlySquadSelection(Fixture fixture)
  {
    for (int index = 0; index < 2; ++index)
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam((int) fixture.TeamIDs[index]);
      if (!internationalTeam.IsSquadSelectionLocked)
      {
        if (internationalTeam.AssociationID == Game.CurrentUserManagedAssociation.AssociationID)
          InternationalController.Instance.RequestSquadConfirmation();
        else
          internationalTeam.BuildSquad();
      }
      internationalTeam.SquadSelectionLockedEnd = fixture.Time.AddDays(1.0);
    }
  }

  private static List<Fixture> GetFriendliesInXDays(int numberOfDays)
  {
    return Game.instance.g_season.Schedule.GetFixtureSetsForDateDay(Game.instance.CurrentDate.AddDays((double) numberOfDays)).SelectMany<FixtureSet, Fixture>((Func<FixtureSet, IEnumerable<Fixture>>) (x => (IEnumerable<Fixture>) x.Fixtures)).Where<Fixture>((Func<Fixture, bool>) (x => x.competitiontype == eCompetitionType.InternationalFriendly)).ToList<Fixture>();
  }

  public static void AutoCreateInternationalFriendlies()
  {
    foreach (DateTime friendlyPossibleDate in InternationalFriendly.GetAutoFriendlyPossibleDates())
    {
      List<InternationalTeam> list = Game.instance.g_InternationalTeam.Values.ToList<InternationalTeam>();
      list.Shuffle<InternationalTeam>();
      int num = list.Count % 2 == 0 ? list.Count : list.Count - 1;
      for (int index = 0; index < num; index += 2)
      {
        InternationalTeam internationalTeam1 = list[index];
        InternationalTeam internationalTeam2 = list[index + 1];
        CountryAssociationID teamOneID = internationalTeam1.AssociationID;
        CountryAssociationID associationId = internationalTeam2.AssociationID;
        Fixture fixture = new Fixture();
        fixture.MatchType = 1;
        fixture.competitiontype = eCompetitionType.InternationalFriendly;
        fixture.countryid = teamOneID;
        fixture.SetTeams((short) teamOneID, (short) associationId);
        fixture.stadiumid = Game.instance.g_StadiumData.Values.Where<StadiumData>((Func<StadiumData, bool>) (i => i.CountryDataID == teamOneID)).OrderByDescending<StadiumData, int>((Func<StadiumData, int>) (i => i.Size)).Take<StadiumData>(1).Select<StadiumData, int>((Func<StadiumData, int>) (x => x.StadiumID)).First<int>();
        fixture.Time = friendlyPossibleDate;
        Game.instance.g_season.Schedule.AddCupFixture(fixture, fixture.Time);
      }
    }
  }

  private static List<DateTime> GetAutoFriendlyPossibleDates()
  {
    DateTime dateTime1 = Game.instance.CurrentDate.AddMonths(11);
    List<DateTime> source = new List<DateTime>();
    for (int index = 0; index < Game.instance.g_season.Schedule.schedule.List.Count - 1; ++index)
    {
      DateTime date1 = Game.instance.g_season.Schedule.schedule.List[index].Date;
      DateTime dateTime2 = date1.Date;
      date1 = Game.instance.g_season.Schedule.schedule.List[index + 1].Date;
      DateTime date2 = date1.Date;
      if (!(dateTime2 > dateTime1) && !(date2 > dateTime1))
      {
        if ((date2 - dateTime2).TotalDays > 4.0)
        {
          while (dateTime2 <= date2)
          {
            dateTime2 = dateTime2.AddDays(1.0);
            if (dateTime2 > Game.instance.CurrentDate)
            {
              DateTime dateTime3 = dateTime2.AddHours(12.0);
              source.Add(dateTime3);
              break;
            }
          }
        }
      }
      else
        break;
    }
    List<DateTime> friendlyPossibleDates = new List<DateTime>();
    if (source.Count > 5)
    {
      friendlyPossibleDates.Add(source.First<DateTime>());
      friendlyPossibleDates.Add(source[source.Count / 2]);
      List<DateTime> dateTimeList1 = friendlyPossibleDates;
      List<DateTime> dateTimeList2 = source;
      DateTime dateTime4 = dateTimeList2[dateTimeList2.Count - 1];
      dateTimeList1.Add(dateTime4);
    }
    return friendlyPossibleDates;
  }
}
