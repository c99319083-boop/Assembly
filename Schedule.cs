// Decompiled with JetBrains decompiler
// Type: Schedule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
[Serializable]
public class Schedule
{
  public FixtureSetList schedule = new FixtureSetList();

  public void AddCupFixture(Fixture fixture, DateTime desiredTime)
  {
    if (fixture.Time == DateTime.MinValue)
      fixture.Time = desiredTime;
    this.RescheduleLeagueFixturesIfRequired(fixture);
    this.AddFixture(fixture, desiredTime, false);
  }

  public DateTime UnplayedScheduleDate { get; set; } = DateTime.MinValue;

  public DateTime UnplayedScheduleDateForDisplay { get; set; } = DateTime.MinValue;

  public DateTime UnplayedScheduleDateForCustomer { get; set; } = DateTime.MinValue;

  public bool IsFixtureForDisplay(Fixture fixture)
  {
    if (fixture.IsInternationalMode || fixture.countryid == Game.instance.ManagedClubCountryId || fixture.competitiontype == eCompetitionType.PreSeasonComp)
      return true;
    if (fixture.competitiontype != eCompetitionType.Continental)
      return false;
    if (fixture.CompetitionID != CompetitionID.ScottishLeagueCup)
      return true;
    return fixture.CompetitionID == CompetitionID.ScottishLeagueCup && Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland;
  }

  public int GetUnplayedScheduleIndex()
  {
    int unplayedScheduleIndex = 0;
    for (int index = 0; index < this.schedule.List.Count; ++index)
    {
      foreach (Fixture fixture in this.schedule.List[index].Fixtures)
      {
        if (!fixture.IsPlayed && this.IsFixtureForDisplay(fixture))
          return index;
      }
    }
    return unplayedScheduleIndex;
  }

  public void RemoveFixturesForCountry(CountryAssociationID countryId)
  {
    for (int index = 0; index < this.schedule.Count(); ++index)
      this.schedule[index].Fixtures.RemoveAll((Predicate<Fixture>) (fix => fix.countryid == countryId));
    this.schedule.List.RemoveAll((Predicate<FixtureSet>) (set => set.Fixtures.Count == 0));
  }

  public void RemoveFixturesForInternationalCompetition(CompetitionID competitionID)
  {
    for (int index = 0; index < this.schedule.Count(); ++index)
      this.schedule[index].Fixtures.RemoveAll((Predicate<Fixture>) (i => i.CompetitionID == competitionID && i.competitiontype == eCompetitionType.International));
    this.schedule.List.RemoveAll((Predicate<FixtureSet>) (set => set.Fixtures.Count == 0));
  }

  public void RemoveAllFixtures() => this.schedule.List.Clear();

  public void RemoveFixturesForClubs()
  {
    for (int index = 0; index < this.schedule.Count(); ++index)
      this.schedule[index].Fixtures.RemoveAll((Predicate<Fixture>) (fixture => fixture.MatchType == 0));
    this.schedule.List.RemoveAll((Predicate<FixtureSet>) (set => set.Fixtures.Count == 0));
  }

  public void PersistPlayedFixtures()
  {
    for (int index = 0; index < this.schedule.Count(); ++index)
    {
      foreach (Fixture fixture in this.schedule.List[index].Fixtures)
        fixture.PersistSQL();
    }
  }

  public void ClearPlayedFixtures()
  {
    for (int index = 0; index < this.schedule.Count(); ++index)
    {
      foreach (Fixture fixture in this.schedule.List[index].Fixtures)
        fixture.ClearSQL();
    }
  }

  public int GetPlayedScheduleIndex()
  {
    int playedScheduleIndex = 0;
    for (int index1 = this.schedule.List.Count - 1; index1 >= 0; --index1)
    {
      for (int index2 = 0; index2 < this.schedule.List[index1].Fixtures.Count; ++index2)
      {
        Fixture fixture = this.schedule.List[index1].Fixtures[index2];
        if (this.IsFixtureForDisplay(fixture) && fixture.IsPlayed)
          return index1;
      }
    }
    return playedScheduleIndex;
  }

  public bool UnplayedMatchExists()
  {
    return this.UnplayedScheduleDate != DateTime.MinValue && Game.instance.CurrentDate >= this.UnplayedScheduleDate;
  }

  public bool UnplayedMatchExistsForDisplay()
  {
    return this.UnplayedScheduleDateForDisplay != DateTime.MinValue && Game.instance.CurrentDate >= this.UnplayedScheduleDateForDisplay;
  }

  public void AddFixture(Fixture fixture, DateTime desiredTime, bool forceInsert)
  {
    if (desiredTime.Hour == 0)
      DebugSM.LogError($"ERROR: Schedule::AddFixture() - adding fixture {Club.GetName(fixture.HomeTeamID)} v {Club.GetName(fixture.AwayTeamID)} at midnight ({desiredTime.ToString()})");
    DateTime time = desiredTime;
    FixtureSet fixtureSetForDate1 = this.getFixtureSetForDate(desiredTime, true);
    switch (fixture.competitiontype)
    {
      case eCompetitionType.Cup:
      case eCompetitionType.Continental:
        for (int index = 0; index < fixtureSetForDate1.Fixtures.Count; ++index)
        {
          Fixture fixture1 = fixtureSetForDate1.Fixtures[index];
          if (fixture1.competitiontype != fixture.competitiontype && (fixture1.competitiontype == eCompetitionType.Continental || fixture1.countryid == fixture.countryid) && (fixture1.IsForSpecificTeam(fixture.HomeTeamID) || fixture1.IsForSpecificTeam(fixture.AwayTeamID)))
          {
            $"Adding {$"{Helpers.GetCompetitionTypeName(fixture.competitiontype)} ({fixture.CompetitionID.ToString()})"} fixture between {Club.GetName(fixture.HomeTeamID, true)} and {Club.GetName(fixture.AwayTeamID, true)}, but found clashing {$"{Helpers.GetCompetitionTypeName(fixture1.competitiontype)} ({fixture1.CompetitionID.ToString()})"} fixture between {Club.GetName(fixture1.HomeTeamID, true)} and {Club.GetName(fixture1.AwayTeamID, true)} on date {fixture.Time.ToLongDateString()}";
            time = time.AddDays(-1.0);
            break;
          }
        }
        break;
    }
    FixtureSet fixtureSetForDate2 = this.getFixtureSetForDate(time, true);
    fixtureSetForDate2.Fixtures.Add(fixture);
    fixture.Time = time;
    if (fixture.HomeTeamID != (short) -1 && fixture.AwayTeamID != (short) -1 && fixture.IsClubMode)
    {
      Club club1 = Game.clubData(fixture.HomeTeamID);
      DateTime date1 = fixture.Time.Date;
      DateTime dateTime1 = fixture.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateEnd1 = dateTime1.AddDays(1.0);
      int num1 = club1.NumClubFixturesBetween(date1, dateEnd1);
      Club club2 = Game.clubData(fixture.AwayTeamID);
      DateTime dateTime2 = fixture.Time;
      DateTime date2 = dateTime2.Date;
      dateTime2 = fixture.Time;
      dateTime2 = dateTime2.Date;
      DateTime dateEnd2 = dateTime2.AddDays(1.0);
      int num2 = club2.NumClubFixturesBetween(date2, dateEnd2);
      if (num1 > 1 || num2 > 1)
      {
        fixtureSetForDate2.Fixtures.Remove(fixture);
        dateTime2 = desiredTime.Date;
        DateTime dateTime3 = dateTime2.AddDays(1.0);
        DateTime desiredTime1 = dateTime3.AddHours((double) Schedule.GetKickOffTimeForDay(dateTime3.DayOfWeek));
        this.AddFixture(fixture, desiredTime1, forceInsert);
        return;
      }
    }
    this.UpdateUnplayedFixtureDate(fixture);
  }

  private void AssertCrossModeFixtureClash(Fixture newFixture)
  {
    DateTime dateTime = newFixture.Time;
    DateTime date = dateTime.Date;
    dateTime = newFixture.Time;
    dateTime = dateTime.Date;
    DateTime endDate = dateTime.AddDays(1.0);
    foreach (FixtureSet fixtureSet in this.GetFixtureSetsInDateRange(date, endDate))
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
        ;
    }
  }

  private string GetFixtureClashDetails(Fixture fixture, int teamId)
  {
    List<Fixture> fixtureList;
    DateTime dateTime1;
    if (fixture.IsClubMode)
    {
      Club club = Game.clubData((short) teamId);
      DateTime date = fixture.Time.Date;
      DateTime dateTime2 = fixture.Time;
      dateTime2 = dateTime2.Date;
      DateTime dateEnd = dateTime2.AddDays(1.0);
      fixtureList = club.GetClubFixturesBetween(date, dateEnd);
    }
    else
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam(teamId);
      dateTime1 = fixture.Time;
      DateTime date = dateTime1.Date;
      dateTime1 = fixture.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateEnd = dateTime1.AddDays(1.0);
      fixtureList = internationalTeam.GetFixturesBetween(date, dateEnd);
    }
    object[] objArray1 = new object[7]
    {
      (object) fixture.GetHomeTeamName(),
      (object) fixture.HomeTeamID,
      (object) fixture.GetAwayTeamName(),
      (object) fixture.AwayTeamID,
      null,
      null,
      null
    };
    dateTime1 = fixture.Time;
    objArray1[4] = (object) dateTime1.ToShortDateString();
    objArray1[5] = (object) fixture.competitiontype;
    objArray1[6] = (object) fixture.CompetitionID;
    string fixtureClashDetails = string.Format("{0}({1}) v {2}({3}). Fixture Clash, Date: {4}, competitionType:{5}, competitionID:{6}", objArray1);
    for (int index = 0; index < fixtureList.Count; ++index)
    {
      string str1 = fixtureClashDetails;
      object[] objArray2 = new object[5];
      dateTime1 = fixtureList[index].Time;
      objArray2[0] = (object) dateTime1.ToShortDateString();
      objArray2[1] = (object) fixtureList[index].competitiontype;
      objArray2[2] = (object) fixtureList[index].CompetitionID;
      objArray2[3] = (object) fixtureList[index].GetHomeTeamName();
      objArray2[4] = (object) fixtureList[index].GetAwayTeamName();
      string str2 = string.Format("\nClashed with {0}, competitionType: {1}, competitionID: {2}, teams: {3} v {4}", objArray2);
      fixtureClashDetails = str1 + str2;
    }
    return fixtureClashDetails;
  }

  public void UpdateAssociationForArrangedFriendlies(
    int managedClubID,
    CountryAssociationID countryID)
  {
    if (this.schedule == null)
      return;
    bool flag = false;
    int num = this.schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      for (int index2 = 0; index2 < this.schedule[index1].Fixtures.Count; ++index2)
      {
        Fixture fixture1 = this.schedule[index1].Fixtures[index2];
        if ((int) fixture1.HomeTeamID == managedClubID || (int) fixture1.AwayTeamID == managedClubID)
        {
          if (fixture1.competitiontype == eCompetitionType.Friendly && !fixture1.IsPlayed)
          {
            Fixture fixture2 = new Fixture()
            {
              countryid = countryID,
              competitiontype = eCompetitionType.Friendly
            };
            fixture2.SetTeamsAndStadium(fixture1.HomeTeamID, fixture1.AwayTeamID);
            fixture2.Time = fixture1.Time;
            this.RemoveFixture(fixture1);
            this.AddCupFixture(fixture2, fixture2.Time);
          }
          else if (fixture1.competitiontype == eCompetitionType.League)
          {
            flag = true;
            break;
          }
        }
      }
      if (flag)
        break;
    }
  }

  public void UpdateUnplayedFixtureDate(Fixture fixture)
  {
    if (this.UnplayedScheduleDate == DateTime.MinValue || fixture.Time < this.UnplayedScheduleDate)
      this.UnplayedScheduleDate = fixture.Time;
    if (!this.IsFixtureForDisplay(fixture) || !(this.UnplayedScheduleDateForDisplay == DateTime.MinValue) && !(fixture.Time < this.UnplayedScheduleDateForDisplay))
      return;
    this.UnplayedScheduleDateForDisplay = fixture.Time;
  }

  public void UpdateUnplayedFixtureDateForDisplayAndCustomer(DateTime startingAt)
  {
    DateTime dateTime1 = DateTime.MinValue;
    DateTime dateTime2 = DateTime.MinValue;
    short currentUserClubId = Game.GetCurrentUserClubID();
    CountryAssociationID managedAssociationId = Game.instance.CurrentManagedAssociationId;
    foreach (Fixture fixture in new ScheduleIterator(this.schedule, startingAt).GetNextFixture())
    {
      if (!fixture.IsPlayed)
      {
        if (dateTime1 == DateTime.MinValue && this.IsFixtureForDisplay(fixture))
          dateTime1 = fixture.Time;
        if (fixture.IsClubMode && dateTime2 == DateTime.MinValue && fixture.IsForSpecificTeam(currentUserClubId))
          dateTime2 = fixture.Time;
        else if (fixture.IsInternationalMode && dateTime2 == DateTime.MinValue && fixture.IsForSpecificTeam((short) managedAssociationId))
          dateTime2 = fixture.Time;
      }
      if (dateTime1 != DateTime.MinValue)
      {
        if (dateTime2 != DateTime.MinValue)
          break;
      }
    }
    this.UnplayedScheduleDateForDisplay = dateTime1;
    this.UnplayedScheduleDateForCustomer = dateTime2;
  }

  public void UpdateUnplayedFixtureDateForManagedClub(Fixture fixture)
  {
    if ((!fixture.IsClubMode || !fixture.IsForSpecificTeam(Game.GetCurrentUserClubID())) && (!fixture.IsInternationalMode || !fixture.IsForSpecificTeam((short) Game.instance.CurrentManagedAssociationId)) || !(this.UnplayedScheduleDateForCustomer == DateTime.MinValue) && !(fixture.Time < this.UnplayedScheduleDateForCustomer))
      return;
    this.UnplayedScheduleDateForCustomer = fixture.Time;
  }

  public List<FixtureSet> GetFixtureSetsInDateRange(DateTime startDate, DateTime endDate)
  {
    List<FixtureSet> fixtureSetsInDateRange = new List<FixtureSet>();
    for (int index = 0; index < this.schedule.List.Count; ++index)
    {
      if (this.schedule.List[index].Date >= startDate && this.schedule.List[index].Date <= endDate)
      {
        fixtureSetsInDateRange.Add(this.schedule.List[index]);
        break;
      }
      if (this.schedule.List[index].Date > endDate)
        break;
    }
    return fixtureSetsInDateRange;
  }

  public void RemoveFixture(Fixture fixture) => this.RemoveFixture(fixture, DateTime.MinValue);

  public void RemoveFixture(Fixture fixture, DateTime dateTime)
  {
    bool flag = false;
    FixtureSet fixtureSet1 = (FixtureSet) null;
    if (dateTime != DateTime.MinValue)
      fixtureSet1 = this.getFixtureSetForDate(dateTime, false);
    if (fixtureSet1 != null && fixtureSet1.Fixtures.Contains(fixture))
    {
      fixtureSet1.Fixtures.Remove(fixture);
      flag = true;
    }
    if (!flag)
    {
      for (int index = 0; index < this.schedule.List.Count; ++index)
      {
        FixtureSet fixtureSet2 = this.schedule.List[index];
        if (fixtureSet2.Fixtures.Contains(fixture))
        {
          fixtureSet2.Fixtures.Remove(fixture);
          break;
        }
      }
    }
    int num = flag ? 1 : 0;
  }

  private FixtureSet getFixtureSetForDate(DateTime time, bool createFixtureSet)
  {
    FixtureSet fixtureSetForDate = (FixtureSet) null;
    int i = -1;
    for (int index = 0; index < this.schedule.List.Count; ++index)
    {
      if (this.schedule.List[index].Date > time)
      {
        i = index;
        break;
      }
      if (this.schedule.List[index].Date == time)
      {
        fixtureSetForDate = this.schedule.List[index];
        break;
      }
    }
    if (fixtureSetForDate == null & createFixtureSet)
    {
      fixtureSetForDate = new FixtureSet() { Date = time };
      if (i != -1)
        this.schedule.Insert(i, fixtureSetForDate);
      else
        this.schedule.Add(fixtureSetForDate);
    }
    return fixtureSetForDate;
  }

  public Fixture GetFixtureForClubOnDate(DateTime date, short clubId)
  {
    List<FixtureSet> fixtureSetsForDateDay = this.GetFixtureSetsForDateDay(date);
    for (int index1 = 0; index1 < fixtureSetsForDateDay.Count; ++index1)
    {
      for (int index2 = 0; index2 < fixtureSetsForDateDay[index1].Fixtures.Count; ++index2)
      {
        if (fixtureSetsForDateDay[index1].Fixtures[index2].IsForSpecificTeam(clubId) && fixtureSetsForDateDay[index1].Fixtures[index2].IsClubMode)
          return fixtureSetsForDateDay[index1].Fixtures[index2];
      }
    }
    return (Fixture) null;
  }

  public void DebugFixtureClashes()
  {
    List<short> shortList = new List<short>();
    List<short> collection = new List<short>();
    DateTime dateTime1 = this.schedule.List[0].Date;
    foreach (FixtureSet fixtureSet in this.schedule.List)
    {
      DateTime dateTime2;
      while (true)
      {
        dateTime2 = fixtureSet.Date;
        if (dateTime2.Date > dateTime1.Date)
        {
          shortList.Clear();
          shortList.AddRange((IEnumerable<short>) collection);
          collection.Clear();
          dateTime1 = dateTime1.AddDays(1.0);
        }
        else
          break;
      }
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (fixture.IsClubMode && fixture.competitiontype != eCompetitionType.Friendly)
        {
          foreach (short teamId in fixture.TeamIDs)
          {
            if (teamId != (short) -1 && shortList.Contains(teamId))
            {
              string str1 = $"Club {Game.clubData(teamId).Name} ({teamId}) ";
              dateTime2 = fixtureSet.Date;
              dateTime2 = dateTime2.AddDays(-1.0);
              // ISSUE: variable of a boxed type
              __Boxed<DateTime> date1 = (ValueType) dateTime2.Date;
              dateTime2 = fixtureSet.Date;
              // ISSUE: variable of a boxed type
              __Boxed<DateTime> date2 = (ValueType) dateTime2.Date;
              string str2 = $"had fixture on {date1} and {date2}";
              UnityEngine.Debug.LogError((object) (str1 + str2));
            }
          }
          collection.AddRange((IEnumerable<short>) fixture.TeamIDs);
        }
      }
    }
  }

  public List<FixtureSet> GetFixtureSetsForDateDay(DateTime time)
  {
    List<FixtureSet> fixtureSetsForDateDay = new List<FixtureSet>();
    for (int index = 0; index < this.schedule.List.Count && !(this.schedule.List[index].Date.Date > time.Date); ++index)
    {
      if (this.schedule.List[index].Date.Date == time.Date)
        fixtureSetsForDateDay.Add(this.schedule.List[index]);
    }
    return fixtureSetsForDateDay;
  }

  private bool IsClubAvailableOnDateRange(DateTime date, short clubId)
  {
    return this.GetFixtureForClubOnDate(date.AddDays(-1.0), clubId) == (Fixture) null && this.GetFixtureForClubOnDate(date, clubId) == (Fixture) null && this.GetFixtureForClubOnDate(date.AddDays(1.0), clubId) == (Fixture) null;
  }

  private bool AreBothClubsAvailable(DateTime date, Fixture fixture)
  {
    return this.IsClubAvailableOnDateRange(date, fixture.HomeTeamID) && this.IsClubAvailableOnDateRange(date, fixture.AwayTeamID);
  }

  private DateTime GetNextDateToCheck(DateTime date)
  {
    date = date.AddDays(1.0);
    if (this.IsChristmas(date))
      date = date.AddDays(1.0);
    return date;
  }

  private bool IsChristmas(DateTime date) => date.Month == 12 && date.Day == 25;

  private DateTime GetInitialDateToTry(Fixture fixture)
  {
    DateTime dateTime1 = Game.instance.CurrentDate.AddDays(2.0);
    DateTime dateTime2 = fixture.Time.AddDays(-10.0);
    DateTime matchDateForCountry = this.GetFirstLeagueMatchDateForCountry(fixture.countryid);
    DateTime dateTime3 = dateTime2 < dateTime1 ? dateTime1 : dateTime2;
    return !(matchDateForCountry > dateTime3) ? dateTime3 : matchDateForCountry;
  }

  private void MoveLeagueFixtureToNextAvailableDate(Fixture fixture, DateTime dateToAvoid)
  {
    if (fixture.competitiontype != eCompetitionType.League)
      return;
    DateTime date = this.GetInitialDateToTry(fixture);
    for (int index = 0; index < 100; index += 2)
    {
      if (date.Date != dateToAvoid.Date.AddDays(-1.0) && date.Date != dateToAvoid.Date && date.Date != dateToAvoid.Date.AddDays(1.0) && this.AreBothClubsAvailable(date, fixture))
      {
        this.RemoveFixture(fixture, fixture.Time);
        fixture.Time = new DateTime(date.Year, date.Month, date.Day);
        fixture.Time = fixture.Time.AddHours((double) Schedule.GetKickOffTimeForDay(date.DayOfWeek));
        this.AddFixture(fixture, fixture.Time, true);
        break;
      }
      date = this.GetNextDateToCheck(date);
    }
  }

  private void RescheduleLeagueFixtureForClubIfRequired(
    Fixture fixtureThatWillBeAdded,
    short clubID)
  {
    if (!(fixtureThatWillBeAdded.Time != DateTime.MinValue) || !fixtureThatWillBeAdded.IsClubMode)
      return;
    DateTime time = fixtureThatWillBeAdded.Time;
    Fixture fixtureForClubOnDate1 = this.GetFixtureForClubOnDate(time.AddDays(-1.0), clubID);
    Fixture fixtureForClubOnDate2 = this.GetFixtureForClubOnDate(fixtureThatWillBeAdded.Time, clubID);
    time = fixtureThatWillBeAdded.Time;
    Fixture fixtureForClubOnDate3 = this.GetFixtureForClubOnDate(time.AddDays(1.0), clubID);
    if (fixtureForClubOnDate1 != (Fixture) null)
      this.MoveLeagueFixtureToNextAvailableDate(fixtureForClubOnDate1, fixtureThatWillBeAdded.Time);
    if (fixtureForClubOnDate2 != (Fixture) null)
      this.MoveLeagueFixtureToNextAvailableDate(fixtureForClubOnDate2, fixtureThatWillBeAdded.Time);
    if (!(fixtureForClubOnDate3 != (Fixture) null))
      return;
    this.MoveLeagueFixtureToNextAvailableDate(fixtureForClubOnDate3, fixtureThatWillBeAdded.Time);
  }

  public void RescheduleLeagueFixturesIfRequired(Fixture fixtureThatWillBeAdded)
  {
    this.RescheduleLeagueFixtureForClubIfRequired(fixtureThatWillBeAdded, fixtureThatWillBeAdded.HomeTeamID);
    this.RescheduleLeagueFixtureForClubIfRequired(fixtureThatWillBeAdded, fixtureThatWillBeAdded.AwayTeamID);
  }

  public static int GetKickOffTimeForDay(DayOfWeek dayOfWeek)
  {
    if (dayOfWeek == DayOfWeek.Saturday)
      return 15;
    return dayOfWeek == DayOfWeek.Sunday ? 16 /*0x10*/ : 20;
  }

  public static DateTime GetFutureYearDate(DateTime date, DateTime currentDate)
  {
    while (currentDate > date)
      date = date.AddYears(1);
    return date;
  }

  public static List<RoundData> GetDomesticAndContinentalRoundsDataForManagedClub(
    bool placeholdersForClubOnly)
  {
    List<RoundData> dataForManagedClub = Schedule.GetAllDomesticCupRoundsDataForManagedClub(placeholdersForClubOnly);
    dataForManagedClub.AddRange((IEnumerable<RoundData>) Schedule.GetContinentalCompetitionRoundsDataForManagedClub(placeholdersForClubOnly));
    return dataForManagedClub;
  }

  public static List<RoundData> GetContinentalCompetitionRoundsDataForManagedClub(
    bool placeholdersForClubOnly)
  {
    DateTime seasonStartDate = Game.CurrentUserClubAssociation.GetSeasonStartDate(Game.instance.g_season.SeasonID);
    List<RoundData> dataForManagedClub = new List<RoundData>();
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if ((competition.ID != CompetitionID.ScottishLeagueCup || Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland) && (placeholdersForClubOnly && competition.ClubIDs.Contains(Game.instance.CurrentManagedClubId) || !placeholdersForClubOnly))
        dataForManagedClub.AddRange((IEnumerable<RoundData>) Game.instance.sqLiteDataService.continentalCompScheduleTbl.GetSchedule(competition.ID, seasonStartDate));
    }
    return dataForManagedClub;
  }

  public static List<RoundData> GetContinentalCompetitionRoundsDataForManagedClub(
    CompetitionID competitionID)
  {
    DateTime seasonStartDate = Game.CurrentUserClubAssociation.GetSeasonStartDate(Game.instance.g_season.SeasonID);
    return Game.instance.sqLiteDataService.continentalCompScheduleTbl.GetSchedule(competitionID, seasonStartDate);
  }

  public static List<RoundData> GetAllDomesticCupRoundsDataForManagedClub(
    bool placeholdersForClubOnly)
  {
    Association userClubAssociation = Game.CurrentUserClubAssociation;
    return Schedule.GetDomesticCupRoundsDataForCups(userClubAssociation.CupList, userClubAssociation.GetSeasonStartDate(Game.instance.g_season.SeasonID), placeholdersForClubOnly);
  }

  public static List<RoundData> GetDomesticCupRoundsDataForManagedClub(int cupID)
  {
    DateTime seasonStartDate = Game.CurrentUserClubAssociation.GetSeasonStartDate(Game.instance.g_season.SeasonID);
    List<Cup> cups = new List<Cup>();
    for (int index = 0; index < Game.instance.g_season.Cups.Count; ++index)
    {
      if (Game.instance.g_season.Cups[index].CupDataID == cupID)
      {
        cups.Add(Game.instance.g_season.Cups[index]);
        break;
      }
    }
    return Schedule.GetDomesticCupRoundsDataForCups(cups, seasonStartDate, false);
  }

  public static List<RoundData> GetDomesticCupRoundsDataForCups(
    List<Cup> cups,
    DateTime seasonStartDate,
    bool placeholdersForClubOnly)
  {
    List<RoundData> roundsDataForCups = new List<RoundData>();
    for (int index = 0; index < cups.Count<Cup>(); ++index)
    {
      Cup cup = cups[index];
      CupData cupData = Game.instance.g_CupData[cup.CupDataID];
      if (placeholdersForClubOnly && cupData.Entrants.Contains(Game.instance.CurrentManagedClubId) || !placeholdersForClubOnly)
      {
        if (cupData.SubType == CupTypeID.CommunityShield && cup.NumRounds == (byte) 1 && cup.Turn.Count == 1)
        {
          RoundData roundData = new RoundData()
          {
            CompetitionID = (CompetitionID) cup.CupDataID,
            CompetitionType = eCompetitionType.Cup,
            Dates = new List<DateTime>()
            {
              cup.Turn[0].Date
            },
            RoundName = "final"
          };
          roundsDataForCups.Add(roundData);
        }
        else
          roundsDataForCups.AddRange((IEnumerable<RoundData>) Game.instance.sqLiteDataService.cupScheduleTbl.GetSchedule(cups[index].CupDataID, seasonStartDate));
      }
    }
    return roundsDataForCups;
  }

  internal void EnsureUpToDate()
  {
    if (!(this.UnplayedScheduleDate != DateTime.MinValue) || !(this.UnplayedScheduleDate <= Game.instance.CurrentDate.AddHours(-2.0)))
      return;
    this.BringUpToDate();
  }

  public void BringUpToDate()
  {
    DateTime currentDate = Game.instance.CurrentDate;
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    short managedAssociationId = (short) Game.instance.CurrentManagedAssociationId;
    for (int index1 = 0; index1 < this.schedule.List.Count; ++index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      if (fixtureSet.Date >= this.UnplayedScheduleDate && fixtureSet.Date <= currentDate)
      {
        if (index1 + 1 < this.schedule.List.Count)
        {
          this.UnplayedScheduleDate = this.schedule.List[index1 + 1].Date;
          this.UpdateUnplayedFixtureDateForDisplayAndCustomer(this.schedule.List[index1 + 1].Date);
        }
        else
          this.ClearUnplayedDates();
        Matchday.InitLiveScores();
        for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
        {
          Fixture fixture = fixtureSet.Fixtures[index2];
          if (!fixture.IsPlayed && (!(fixture.Time >= Game.instance.CurrentDate) || (!fixture.IsInternationalMode || !fixture.IsForSpecificTeam(managedAssociationId)) && (!fixture.IsClubMode || !fixture.IsForClub(currentUserClubId))) && fixture.CheckClubsAreValid)
          {
            int competitiontype = (int) fixture.competitiontype;
            int num = Game.instance.Seed + fixtureSet.Date.GetEpochSeconds() + (int) fixture.HomeTeamID + (int) fixture.AwayTeamID;
            int seed = Game.instance.Random.GetSeed();
            Game.instance.Random.SetSeed(num % 32768 /*0x8000*/);
            fixture.PreFixture(fixtureSet.Date);
            EngineQuick.PlayFixture(fixture, fixtureSet.Date);
            fixture.PostMatch(fixtureSet.Date);
            this.AddToLiveScores(fixture);
            Game.instance.Random.SetSeed(seed);
          }
        }
      }
    }
    ChosenLeague.SortAllLeagueTables();
    this.EndOfSeasonChecks();
  }

  private void EndOfSeasonChecks()
  {
    ObjectivesController.Instance.UpdateObjectivesAfterContinentals();
    List<CountryAssociationID> countryAssociationIdList1 = new List<CountryAssociationID>((IEnumerable<CountryAssociationID>) Game.instance.ChosenCountries);
    List<CountryAssociationID> countryAssociationIdList2 = new List<CountryAssociationID>((IEnumerable<CountryAssociationID>) Game.instance.ChosenCountries);
    foreach (CountryAssociationID countriesBetweenSeason in Game.instance.g_season.CountriesBetweenSeasons)
    {
      countryAssociationIdList1.Remove(countriesBetweenSeason);
      countryAssociationIdList2.Remove(countriesBetweenSeason);
    }
    foreach (CountryAssociationID countryAssociationId in Game.instance.g_season.CountriesLeaguesComplete)
      countryAssociationIdList2.Remove(countryAssociationId);
    List<Cup> cups = Game.instance.g_season.Cups;
    for (int index = 0; index < cups.Count; ++index)
    {
      if (cups[index].InCup.Count > 1)
        countryAssociationIdList1.Remove(cups[index].AssocID);
    }
    for (int index1 = this.schedule.List.Count - 1; index1 >= 0 && countryAssociationIdList1.Count > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count && countryAssociationIdList1.Count > 0; ++index2)
      {
        if (!fixtureSet.Fixtures[index2].IsPlayed && countryAssociationIdList1.Contains(fixtureSet.Fixtures[index2].countryid) && fixtureSet.Fixtures[index2].HomeTeamID != (short) -1)
          countryAssociationIdList1.Remove(fixtureSet.Fixtures[index2].countryid);
      }
    }
    if (countryAssociationIdList1.Count > 0)
    {
      for (int index = 0; index < countryAssociationIdList1.Count; ++index)
        Season.ProcessEndOfSeason(countryAssociationIdList1[index]);
    }
    for (int index3 = this.schedule.List.Count - 1; index3 >= 0 && countryAssociationIdList2.Count > 0; --index3)
    {
      FixtureSet fixtureSet = this.schedule.List[index3];
      for (int index4 = 0; index4 < fixtureSet.Fixtures.Count && countryAssociationIdList2.Count > 0; ++index4)
      {
        if (!fixtureSet.Fixtures[index4].IsPlayed && countryAssociationIdList2.Contains(fixtureSet.Fixtures[index4].countryid) && fixtureSet.Fixtures[index4].HomeTeamID != (short) -1 && fixtureSet.Fixtures[index4].competitiontype == eCompetitionType.League)
          countryAssociationIdList2.Remove(fixtureSet.Fixtures[index4].countryid);
      }
    }
    if (countryAssociationIdList2.Count <= 0)
      return;
    for (int index = 0; index < countryAssociationIdList2.Count; ++index)
    {
      if (countryAssociationIdList2[index] != CountryAssociationID.USA)
      {
        Season.ProcessLeaguePlayoffs(countryAssociationIdList2[index]);
        Awards.CalculateAnnualLeagueAwards(countryAssociationIdList2[index]);
      }
    }
  }

  private void AddToLiveScores(Fixture fix)
  {
    if (!Constants.LIVE_SCORES_ENABLED || !(Game.instance.g_matchday_nextfix != (Fixture) null))
      return;
    Matchday.SetTodaysFixturesLiveScores(fix, Game.instance.g_matchday_nextfix);
  }

  private void ClearUnplayedDates()
  {
    this.UnplayedScheduleDate = DateTime.MinValue;
    this.UnplayedScheduleDateForDisplay = DateTime.MinValue;
    this.UnplayedScheduleDateForCustomer = DateTime.MinValue;
  }

  public DateTime GetFirstMatchDateForCountry(CountryAssociationID countryID)
  {
    for (int index1 = 0; index1 < this.schedule.List.Count; ++index1)
    {
      for (int index2 = 0; index2 < this.schedule.List[index1].Fixtures.Count; ++index2)
      {
        if (this.schedule.List[index1].Fixtures[index2].countryid == countryID)
          return this.schedule.List[index1].Date;
      }
    }
    return DateTime.MinValue;
  }

  public DateTime GetFirstLeagueMatchDateForCountry(CountryAssociationID associationId)
  {
    for (int index1 = 0; index1 < this.schedule.List.Count; ++index1)
    {
      for (int index2 = 0; index2 < this.schedule.List[index1].Fixtures.Count; ++index2)
      {
        if (this.schedule.List[index1].Fixtures[index2].countryid == associationId && this.schedule.List[index1].Fixtures[index2].competitiontype == eCompetitionType.League)
          return this.schedule.List[index1].Date;
      }
    }
    return DateTime.MinValue;
  }

  public List<Fixture> GetPromotionPlayoffUnplayedFixtures(eLeagueDataId leagueID)
  {
    List<Fixture> unplayedFixtures = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        if (fixtureSet.Date > Game.instance.CurrentDate && fixtureSet.Fixtures[index2].competitiontype == eCompetitionType.PromotionPlayoff && fixtureSet.Fixtures[index2].CompetitionID == (CompetitionID) leagueID && !fixtureSet.Fixtures[index2].IsPlayed)
          unplayedFixtures.Add(fixtureSet.Fixtures[index2]);
      }
    }
    return unplayedFixtures;
  }

  public List<Fixture> GetAllPromotionPlayoffUnplayedFixtures(eLeagueDataId leagueID)
  {
    List<Fixture> unplayedFixtures = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        Fixture fixture = fixtureSet.Fixtures[index2];
        if (fixture.competitiontype == eCompetitionType.PromotionPlayoff && fixture.CompetitionID == (CompetitionID) leagueID && !fixture.IsPlayed)
          unplayedFixtures.Add(fixture);
      }
    }
    return unplayedFixtures;
  }

  public List<Fixture> GetRelegationPlayoffUnplayedFixtures(eLeagueDataId leagueID)
  {
    List<Fixture> unplayedFixtures = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        Fixture fixture = fixtureSet.Fixtures[index2];
        if (fixtureSet.Date > Game.instance.CurrentDate && fixture.competitiontype == eCompetitionType.RelegationPlayoff && fixture.CompetitionID == (CompetitionID) leagueID && !fixture.IsPlayed)
          unplayedFixtures.Add(fixture);
      }
    }
    return unplayedFixtures;
  }

  public List<Fixture> GetPromotionPlayoffPlayedLegs(eLeagueDataId leagueID, short clubid)
  {
    List<Fixture> playoffPlayedLegs = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        Fixture fixture = fixtureSet.Fixtures[index2];
        if (fixture.competitiontype == eCompetitionType.PromotionPlayoff && fixture.CompetitionID == (CompetitionID) leagueID && fixture.IsPlayed && ((int) fixture.HomeTeamID == (int) clubid || (int) fixture.AwayTeamID == (int) clubid))
          playoffPlayedLegs.Add(fixtureSet.Fixtures[index2]);
      }
    }
    playoffPlayedLegs.Reverse();
    return playoffPlayedLegs;
  }

  public List<Fixture> GetRelegationPlayoffPlayedLegs(eLeagueDataId leagueID, short clubid)
  {
    List<Fixture> playoffPlayedLegs = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        Fixture fixture = fixtureSet.Fixtures[index2];
        if (fixture.competitiontype == eCompetitionType.RelegationPlayoff && fixture.CompetitionID == (CompetitionID) leagueID && fixture.IsPlayed && ((int) fixture.HomeTeamID == (int) clubid || (int) fixture.AwayTeamID == (int) clubid))
          playoffPlayedLegs.Add(fixtureSet.Fixtures[index2]);
      }
    }
    playoffPlayedLegs.Reverse();
    return playoffPlayedLegs;
  }

  public List<Fixture> GetRelegationPlayoffFixturesForLeague(eLeagueDataId leagueID)
  {
    List<Fixture> fixturesForLeague = new List<Fixture>();
    for (int index1 = this.schedule.List.Count - 1; index1 > 0; --index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
      {
        Fixture fixture = fixtureSet.Fixtures[index2];
        if (fixture.competitiontype == eCompetitionType.RelegationPlayoff && fixture.CompetitionID == (CompetitionID) leagueID && !fixture.IsPlayed && (fixture.HomeTeamID == (short) -1 || fixtureSet.Fixtures[index2].AwayTeamID == (short) -1))
          fixturesForLeague.Add(fixtureSet.Fixtures[index2]);
      }
    }
    return fixturesForLeague;
  }

  public List<Fixture> GetPreSeasonCompetitionFixtures(DateTime finalDate)
  {
    List<Fixture> competitionFixtures = new List<Fixture>();
    foreach (FixtureSet fixtureSet in this.schedule.List)
    {
      if (!(fixtureSet.Date > finalDate))
      {
        for (int index = 0; index < fixtureSet.Fixtures.Count; ++index)
        {
          if (fixtureSet.Fixtures[index].competitiontype == eCompetitionType.PreSeasonComp)
            competitionFixtures.Add(fixtureSet.Fixtures[index]);
        }
      }
      else
        break;
    }
    return competitionFixtures;
  }

  public List<Fixture> GetAllPlayedFixturesForLeague(eLeagueDataId leagueID)
  {
    List<Fixture> fixturesForLeague = new List<Fixture>();
    for (int index1 = 0; index1 < this.schedule.List.Count; ++index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      if (!(this.UnplayedScheduleDate != DateTime.MinValue) || !(fixtureSet.Date >= this.UnplayedScheduleDate))
      {
        for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
        {
          Fixture fixture = fixtureSet.Fixtures[index2];
          if (fixture.competitiontype == eCompetitionType.League && fixture.CompetitionID == (CompetitionID) leagueID && fixture.IsPlayed)
            fixturesForLeague.Add(fixtureSet.Fixtures[index2]);
        }
      }
      else
        break;
    }
    return fixturesForLeague;
  }

  public DateTime GetLastMatchDateForCountry(CountryAssociationID countryID)
  {
    for (int index1 = this.schedule.List.Count - 1; index1 >= 0; --index1)
    {
      for (int index2 = 0; index2 < this.schedule.List[index1].Fixtures.Count; ++index2)
      {
        if (this.schedule.List[index1].Fixtures[index2].countryid == countryID)
          return this.schedule.List[index1].Date;
      }
    }
    return DateTime.MinValue;
  }

  public int DEBUG_GetScheduledGamesCount()
  {
    int scheduledGamesCount = 0;
    for (int index = 0; index < this.schedule.List.Count; ++index)
      scheduledGamesCount += this.schedule.List[index].Fixtures.Count;
    return scheduledGamesCount;
  }

  public int DEBUG_GetUnplayedGamesCount()
  {
    int unplayedGamesCount = 0;
    for (int index1 = 0; index1 < this.schedule.List.Count; ++index1)
    {
      FixtureSet fixtureSet = this.schedule.List[index1];
      if (fixtureSet.Date >= this.UnplayedScheduleDate)
      {
        for (int index2 = 0; index2 < fixtureSet.Fixtures.Count; ++index2)
        {
          if (!fixtureSet.Fixtures[index2].IsPlayed)
            ++unplayedGamesCount;
        }
      }
    }
    return unplayedGamesCount;
  }

  public void RemoveUnplayedCupGames()
  {
    foreach (FixtureSet fixtureSet in this.schedule.List)
    {
      eCompetitionType internationalType = eCompetitionType.International;
      eCompetitionType continentalType = eCompetitionType.Continental;
      eCompetitionType cupType = eCompetitionType.Cup;
      fixtureSet.Fixtures.RemoveAll((Predicate<Fixture>) (item => (item.competitiontype == internationalType || item.competitiontype == continentalType || item.competitiontype == cupType) && !item.IsPlayed));
    }
  }

  public Fixture GetNextFixtureForInternationalTeam(CountryAssociationID teamID)
  {
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (Game.instance.CurrentDate <= fixture.Time && fixture.IsInternationalMode && ((CountryAssociationID) fixture.HomeTeamID == teamID || (CountryAssociationID) fixture.AwayTeamID == teamID))
          return fixture;
      }
    }
    return (Fixture) null;
  }

  public List<Fixture> GetFixturesForInternationalTeam(
    CountryAssociationID teamID,
    bool includePastFixtures = false)
  {
    List<Fixture> internationalTeam = new List<Fixture>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if ((includePastFixtures || Game.instance.CurrentDate <= fixture.Time) && fixture.IsInternationalMode && (fixture.InternationalHomeTeamID == teamID || fixture.InternationalAwayTeamID == teamID) && !internationalTeam.Contains(fixture))
          internationalTeam.Add(fixture);
      }
    }
    return internationalTeam;
  }

  public List<FixtureScheduleInfo> GetInternationalScheduleInfo(
    CountryAssociationID teamID,
    bool includePastFixtures = false)
  {
    List<FixtureScheduleInfo> internationalScheduleInfo1 = new List<FixtureScheduleInfo>();
    foreach (Fixture fixture in this.GetFixturesForInternationalTeam(teamID, includePastFixtures))
    {
      FixtureScheduleInfo internationalScheduleInfo2 = this.CreateInternationalScheduleInfo(fixture);
      internationalScheduleInfo1.Add(internationalScheduleInfo2);
    }
    return internationalScheduleInfo1;
  }

  private FixtureScheduleInfo CreateInternationalScheduleInfo(Fixture fixture)
  {
    FixtureScheduleInfo internationalScheduleInfo = new FixtureScheduleInfo()
    {
      CompetitionID = fixture.CompetitionID,
      CompetitionName = fixture.CompetitionName,
      Date = fixture.Time,
      Fixture = fixture,
      HomeScore = (short) fixture.homeScore,
      AwayScore = (short) fixture.awayScore
    };
    internationalScheduleInfo.OpponentID = (int) fixture.HomeTeamID != (int) (short) Game.instance.CurrentManagedAssociationId ? fixture.HomeTeamID : fixture.AwayTeamID;
    return internationalScheduleInfo;
  }

  public bool ClubHasInternationalFixtureOnDate(CountryAssociationID teamID, DateTime dateToCheck)
  {
    List<Fixture> fixtureList = new List<Fixture>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (fixture.IsInternationalMode && (fixture.InternationalHomeTeamID == teamID || fixture.InternationalAwayTeamID == teamID) && dateToCheck == fixture.Time.Date)
          return true;
      }
    }
    return false;
  }

  public bool HasSecondInternationalFriendlyBeenPlayed()
  {
    List<FixtureSet> list = Game.instance.g_season.Schedule.schedule.List;
    int num = 0;
    foreach (FixtureSet fixtureSet in list)
    {
      for (int index = 0; index < fixtureSet.Fixtures.Count; ++index)
      {
        Fixture fixture = fixtureSet.Fixtures[index];
        if (fixture.competitiontype == eCompetitionType.InternationalFriendly)
        {
          DateTime dateTime1 = Game.instance.CurrentDate;
          DateTime date1 = dateTime1.Date;
          dateTime1 = fixture.Time;
          dateTime1 = dateTime1.Date;
          DateTime dateTime2 = dateTime1.AddDays(1.0);
          if (date1 >= dateTime2)
            ++num;
          if (num == 2)
          {
            dateTime1 = Game.instance.CurrentDate;
            DateTime date2 = dateTime1.Date;
            dateTime1 = fixture.Time;
            dateTime1 = dateTime1.Date;
            DateTime dateTime3 = dateTime1.AddDays(1.0);
            if (date2 == dateTime3)
              return true;
          }
        }
      }
    }
    return false;
  }
}
