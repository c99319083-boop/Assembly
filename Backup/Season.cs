// Decompiled with JetBrains decompiler
// Type: Season
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
[Serializable]
public class Season
{
  internal SeasonIDStringManager seasonIdStringManager = new SeasonIDStringManager();

  public string SeasonID { get; set; } = "NOT_INITIALISED";

  public List<ChosenLeague> Leagues { get; set; } = new List<ChosenLeague>();

  public List<Cup> Cups { get; set; } = new List<Cup>();

  public bool Finished { get; set; }

  public Schedule Schedule { get; set; } = new Schedule();

  public List<CountryAssociationID> CountriesBetweenSeasons { get; set; } = new List<CountryAssociationID>();

  public List<CountryAssociationID> CountriesLeaguesComplete { get; set; } = new List<CountryAssociationID>();

  public static int DaysTilSeasonEnd
  {
    get => (Season.GetSeasonEndDate() - Game.instance.CurrentDate).Days;
  }

  public static DateTime GetSeasonEndDate()
  {
    List<FixtureScheduleInfo> schedule = Game.clubData(Game.instance.CurrentManagedClubId).Schedule;
    if (schedule.Count <= 0)
      return DateTime.MinValue;
    List<FixtureScheduleInfo> fixtureScheduleInfoList = schedule;
    return fixtureScheduleInfoList[fixtureScheduleInfoList.Count - 1].Date.AddDays(-7.0);
  }

  public static DateTime NextSeasonStartDate
  {
    get
    {
      int currentSeasonId = Game.instance.g_season.FindCurrentSeasonID();
      return Game.CurrentUserClubAssociation.GetSeasonStartDate(Season.GetNextSeasonID(Game.instance.g_season.seasonIdStringManager.FindStr(currentSeasonId)));
    }
  }

  public Cup GetCupFromID(CompetitionID compid)
  {
    Cup cupFromId = (Cup) null;
    foreach (Cup cup in this.Cups)
    {
      if ((CompetitionID) cup.CupDataID == compid)
      {
        cupFromId = cup;
        break;
      }
    }
    return cupFromId;
  }

  public Cup GetCupFromOrderIx(CountryAssociationID countryId, int orderIx)
  {
    Cup cupFromOrderIx = (Cup) null;
    foreach (Cup cup in this.Cups)
    {
      if (cup.AssocID == countryId && cup.CupOrderIndex == orderIx)
      {
        cupFromOrderIx = cup;
        break;
      }
    }
    return cupFromOrderIx;
  }

  internal int FindCurrentSeasonID() => this.FindSeasonID(this.SeasonID);

  internal int FindSeasonID(string seasonId) => this.seasonIdStringManager.FindID(seasonId);

  private void CreateSeasonID(string seasonId)
  {
    this.SeasonID = seasonId;
    this.seasonIdStringManager.AddEntry(this.SeasonID);
  }

  public static bool IsFirstSeason(string currentSeasonId = null, CountryAssociationID assocId = CountryAssociationID.NoAssociation)
  {
    if (assocId == CountryAssociationID.NoAssociation)
      assocId = Game.CurrentUserClubAssociationID;
    if (currentSeasonId == null)
      currentSeasonId = Game.instance.g_season.SeasonID;
    string seasonId = Game.instance.g_association[assocId].GetFirstSeasonDetails().SeasonID;
    return currentSeasonId == seasonId;
  }

  public static string GetNextSeasonID(string seasonId)
  {
    string str = "";
    string nextSeasonId;
    if (seasonId.IndexOf("/") == -1)
    {
      int num = int.Parse(seasonId) + 1;
      nextSeasonId = str + num.ToString();
    }
    else
    {
      int num1 = int.Parse(seasonId.Substring(0, seasonId.IndexOf("/")));
      int num2 = int.Parse(seasonId.Substring(seasonId.IndexOf("/") + 1));
      int num3 = num1 + 1;
      int num4 = num2 + 1;
      nextSeasonId = $"{str}{num3.ToString()}/{num4.ToString()}";
    }
    return nextSeasonId;
  }

  public static DateTime GetNextSeasonStartDate(int seasonId)
  {
    return Game.CurrentUserClubAssociation.GetSeasonStartDate(Season.GetNextSeasonID(Game.instance.g_season.seasonIdStringManager.FindStr(seasonId)));
  }

  public static string GetCurrentSeasonID()
  {
    List<string> seasonIdsForDate = Game.CurrentUserClubAssociation.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    return seasonIdsForDate[seasonIdsForDate.Count - 1];
  }

  public FirstFixtureDetails GetFirstFixtureDetails(int clubId)
  {
    FirstFixtureDetails firstFixtureDetails = new FirstFixtureDetails();
    FixtureSetList schedule = this.Schedule.schedule;
    if (schedule != null)
    {
      int num = schedule.Count();
      for (int index1 = 0; index1 < num; ++index1)
      {
        int count = schedule[index1].Fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          Fixture fixture = schedule[index1].Fixtures[index2];
          if (fixture.competitiontype == eCompetitionType.League)
          {
            if ((int) fixture.HomeTeamID == clubId)
            {
              firstFixtureDetails.Date = schedule[index1].Date;
              firstFixtureDetails.Opponent = fixture.AwayTeamID;
              firstFixtureDetails.Venue = "home";
              firstFixtureDetails.CompetitionID = fixture.CompetitionID;
              firstFixtureDetails.CompetitionType = fixture.competitiontype;
              return firstFixtureDetails;
            }
            if ((int) fixture.AwayTeamID == clubId)
            {
              firstFixtureDetails.Date = schedule[index1].Date;
              firstFixtureDetails.Opponent = fixture.HomeTeamID;
              firstFixtureDetails.Venue = "away";
              firstFixtureDetails.CompetitionID = fixture.CompetitionID;
              firstFixtureDetails.CompetitionType = fixture.competitiontype;
              return firstFixtureDetails;
            }
          }
        }
      }
    }
    return (FirstFixtureDetails) null;
  }

  public void processNewSeasonManagedClub(
    string seasonID,
    CountryAssociationID assocId,
    DateTime? date)
  {
    if (!date.HasValue)
      date = new DateTime?(Game.instance.CurrentDate);
    ManagedClub[] managedClub = Game.instance.managedClub;
    if (managedClub == null || managedClub.Length == 0 || managedClub[Game.instance.g_currUser].ClubID == (short) -1 || managedClub[Game.instance.g_currUser].AssociationID != assocId)
      return;
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    FirstFixtureDetails firstFixtureDetails = this.GetFirstFixtureDetails((int) currentManagedClubId);
    if (firstFixtureDetails != null)
    {
      if (firstFixtureDetails.Date <= Game.instance.CurrentManagedClub.LatestFirstFixtureDate)
        return;
      Game.instance.CurrentManagedClub.NewSeason();
      Game.instance.CurrentManagedClub.LatestFirstFixtureDate = firstFixtureDetails.Date;
    }
    else
      DebugSM.LogError("SEASON_processNewSeasonManagedClub() - firstFixture was null");
    if (Game.instance.CurrentManagedClub.TvMoney >= 10000)
      MonetaryHelpers.toNearest((double) Game.instance.CurrentManagedClub.TvMoney, 10000.0);
    else
      MonetaryHelpers.toNearest((double) Game.instance.CurrentManagedClub.TvMoney, 1000.0);
    Game.instance.CurrentManagedClub.DomesticCupPrizeMoney = new Dictionary<CompetitionID, int>();
    Game.instance.CurrentManagedClub.ContinentalCupPrizeMoney = new Dictionary<CompetitionID, int>();
    List<LoanReturn> loanReturnList = TransfersController.instance.LoanManager.ReturnManager.LoanedOutByClub((int) currentManagedClubId);
    if (loanReturnList.Count<LoanReturn>() > 0)
    {
      if (App.instance.IsCreateClubSave && Game.instance.CurrentDate == Game.instance.StartDate)
        return;
      MessageManager.LoanedOutPlayers(loanReturnList);
    }
    else
      Messages.DeleteOldLoanReports();
  }

  public void SendNewSeasonFixtureMessage()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    List<FirstFixtureDetails> importantFixtures = Game.instance.GetImportantFixtures((int) currentUserClubId);
    List<FirstFixtureDetails> firstFixtureDetailsList = new List<FirstFixtureDetails>()
    {
      this.GetFirstFixtureDetails((int) currentUserClubId)
    };
    for (int index = 0; index < importantFixtures.Count; ++index)
      firstFixtureDetailsList.Add(importantFixtures[index]);
    if (firstFixtureDetailsList.Count<FirstFixtureDetails>() <= 0)
      return;
    MessageManager.FixtureListPublished(this.SeasonID, firstFixtureDetailsList);
    MessageManager.NewSeasonWorldNewsMessage(firstFixtureDetailsList[0].Date);
  }

  private static string GetImportantFixtureMessageDetails(
    List<FirstFixtureDetails> importantFixtures)
  {
    string fixtureMessageDetails = "";
    int num1 = 0;
    int num2 = 3;
    List<int> intList = new List<int>();
    for (int index = 0; index < importantFixtures.Count; ++index)
    {
      if (intList.IndexOf((int) importantFixtures[index].Opponent) == -1)
      {
        if (num1++ <= num2)
        {
          string str = fixtureMessageDetails + Club.GetLink(importantFixtures[index].Opponent);
          fixtureMessageDetails = $"{(!(importantFixtures[index].Venue == "home") ? $"{str} {Translation.GetText("away-from-home")} " : $"{str} {Translation.GetText("at-home")} ")} ({TimeDateHelpers.FormatShortDateForVersion(importantFixtures[index].Date)})" + Environment.NewLine;
          intList.Add((int) importantFixtures[index].Opponent);
        }
        else
          break;
      }
    }
    return fixtureMessageDetails;
  }

  public static string GetFirstFixtureMessageDetails(FirstFixtureDetails fixtureInfo)
  {
    string fixtureMessageDetails;
    if (fixtureInfo.Venue == "home")
      fixtureMessageDetails = Translation.TemplateReplace(Translation.GetText("msg-fixtures-published-1-2-1"), new Dictionary<string, string>()
      {
        {
          "Club Name 1",
          Club.GetName(Game.instance.CurrentManagedClubId)
        },
        {
          "Club Name 2",
          Club.GetLink(fixtureInfo.Opponent)
        },
        {
          "Date",
          TimeDateHelpers.FormatShortDateForVersion(fixtureInfo.Date)
        }
      });
    else
      fixtureMessageDetails = Translation.TemplateReplace(Translation.GetText("msg-fixtures-published-1-2-2"), new Dictionary<string, string>()
      {
        {
          "Club Name 1",
          Club.GetName(Game.instance.CurrentManagedClubId)
        },
        {
          "Club Name 2",
          Club.GetLink(fixtureInfo.Opponent)
        },
        {
          "Date",
          TimeDateHelpers.FormatShortDateForVersion(fixtureInfo.Date)
        }
      });
    return fixtureMessageDetails;
  }

  public static FixtureSet CreateFixtureSetForDate(FixtureSetList schedule, DateTime thedate)
  {
    FixtureSet fixtureSetForDate = (FixtureSet) null;
    int index1 = schedule.Count();
    if (index1 == 0)
    {
      schedule.Add(new FixtureSet() { Date = thedate });
      fixtureSetForDate = schedule[0];
    }
    else
    {
      bool flag = false;
      for (int index2 = 0; index2 < index1; ++index2)
      {
        if (schedule[index2].Date == thedate)
        {
          fixtureSetForDate = schedule[index2];
          flag = true;
          break;
        }
        if (schedule[index2].Date > thedate)
        {
          flag = true;
          schedule.Insert(index2, new FixtureSet()
          {
            Date = thedate
          });
          fixtureSetForDate = schedule[index2];
          break;
        }
      }
      if (!flag)
      {
        schedule.Add(new FixtureSet() { Date = thedate });
        fixtureSetForDate = schedule[index1];
      }
    }
    return fixtureSetForDate;
  }

  public static bool IsFirstDayOfNewSeason()
  {
    if (Game.instance.CurrentDate.Day != 1)
      return false;
    LeagueData topDivision = Game.CurrentUserClubAssociation.GetTopDivision();
    return Game.instance.CurrentDate.Month == (int) topDivision.SeasonOneStart;
  }

  public static void NewSeasonProcess()
  {
    PlayerHiddenAttributes.ProcessAnnual();
    PlayerList.NewSeasonProcess();
    ClubList.NewSeasonProcess();
    Game.instance.g_injuredPlayers.ClearSeasonHistory();
  }

  public void NewSeason(
    string seasonId,
    CountryAssociationID assocId,
    DateTime startDate,
    bool useInitialClubIDs)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + assocId + startDate.GetEpochSeconds()) % 32768 /*0x8000*/);
    this.CreateSeasonID(seasonId);
    this.CountriesBetweenSeasons.Remove(assocId);
    this.CountriesLeaguesComplete.Remove(assocId);
    Game.instance.g_season.Schedule.RemoveFixturesForCountry(assocId);
    Game.instance.g_association[assocId].NewSeason();
    Game.instance.g_injuredPlayers.Clear();
    this.processNewSeasonManagedClub(seasonId, assocId, new DateTime?(startDate));
    short clubId = Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID;
    if (assocId == Game.clubData(clubId).AssociationId)
      PreSeason.isPreseasonModalShownThisSeason = false;
    if (assocId == CountryAssociationID.USA)
      MLSPlayoffs.Instance.SetMLSPlayoffDatesForStartOfSeason();
    Game.instance.Random.SetSeed(seed);
  }

  public static FixtureSet FindFixturesForDate(FixtureSetList schedule, DateTime theDate)
  {
    FixtureSet fixturesForDate = (FixtureSet) null;
    int num = schedule.Count();
    for (int index = 0; index < num; ++index)
    {
      if (schedule[index].Date == theDate)
      {
        fixturesForDate = schedule[index];
        break;
      }
      if (schedule[index].Date > theDate)
        break;
    }
    return fixturesForDate;
  }

  public static void ProcessEndOfSeason(CountryAssociationID countryId)
  {
    Season gSeason = Game.instance.g_season;
    if (gSeason.CountriesBetweenSeasons.Contains(countryId))
      return;
    gSeason.CountriesBetweenSeasons.Add(countryId);
    ManagedClub currentUserClub = Game.CurrentUserClub;
    List<string> seasonIdsForDate = Game.instance.g_association[countryId].GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    string seasonId = seasonIdsForDate[seasonIdsForDate.Count - 1];
    bool flag = false;
    if (currentUserClub != null && countryId == Game.CurrentUserClubAssociationID)
    {
      flag = true;
      Game.instance.ManagerController.EndOfSeason();
    }
    int num1 = 0;
    int num2 = -1;
    for (int index = 0; index < gSeason.Leagues.Count; ++index)
    {
      if (gSeason.Leagues[index].AssocID == countryId)
      {
        if (num2 == -1)
          num2 = index;
        ++num1;
      }
    }
    SeasonLog seasonLog = (SeasonLog) null;
    int index1 = num2;
    int index2 = 0;
    while (index1 < num2 + num1)
    {
      ChosenLeague league1 = gSeason.Leagues[index1];
      LeagueData league2 = LeagueData.GetLeague((int) league1.Division, countryId);
      byte division = league1.Division;
      seasonLog = Season.CreateOrGetSeasonLog(countryId, seasonId);
      if (index1 == num2)
      {
        for (int pos = 0; pos < 8; ++pos)
          seasonLog.Leagues[index2].PromotedClubIds[pos] = league1.ClubIdAtLeaguePosition(pos);
      }
      seasonLog.Leagues[index2].AllLeaguePositions = new List<short>();
      for (int pos = 0; pos < (int) league1.NumClubs; ++pos)
      {
        short clubId = league1.ClubIdAtLeaguePosition(pos);
        seasonLog.Leagues[index2].AllLeaguePositions.Add(clubId);
        Club club = Game.clubData(clubId);
        int managerId = club.GetManagerId();
        if (managerId > 0)
          Game.instance.ManagerController.ManagerDataList[managerId].ProcessSeason(league1.GetPredictedLeaguePosition(clubId), league1.LeaguePositionOfClub(clubId));
        if ((int) clubId == (int) Game.instance.CurrentManagedClubId)
          Game.instance.ManagerController.UserManager.ProcessSeason(club.PredictedLeaguePosition, club.LeaguePosition);
      }
      if ((int) division + 1 <= num1)
      {
        ChosenLeague league3 = gSeason.Leagues[index1 + 1];
        byte numRelegated = league2.NumRelegated;
        short currentUserClubId = Game.GetCurrentUserClubID();
        int pos1 = (int) league1.NumClubs - (int) numRelegated;
        int pos2 = 0;
        while (pos1 < (int) league1.NumClubs)
        {
          short num3 = league1.ClubIdAtLeaguePosition(pos1);
          short num4 = league3.ClubIdAtLeaguePosition(pos2);
          seasonLog.Leagues[index2].RelegatedClubIds[pos2] = num3;
          if (flag && (int) currentUserClubId == (int) num3)
            MessageManager.CompsRelegated();
          if (seasonLog.Leagues[index2 + 1].PromotedClubIds[pos2] == (short) -1)
            seasonLog.Leagues[index2 + 1].PromotedClubIds[pos2] = num4;
          else
            num4 = seasonLog.Leagues[index2 + 1].PromotedClubIds[pos2];
          if (flag && (int) currentUserClubId == (int) num4)
            MessageManager.CompsPromoted();
          ++pos1;
          ++pos2;
        }
      }
      ++index1;
      ++index2;
    }
    int cupId = 0;
    foreach (Cup cup in gSeason.Cups)
    {
      if (cup.AssocID == countryId && cup.InCup.Count > 0)
      {
        seasonLog.CupWinnersClubIds.Add(cup.InCup[0]);
        Game.clubData(cup.InCup[0]).WonDomesticCup(cupId);
      }
      ++cupId;
    }
    HonoursHelper honoursHelper = new HonoursHelper();
    for (int index3 = 0; index3 < num1; ++index3)
    {
      LeagueData league = LeagueData.GetLeague(index3 + 1, countryId);
      if (league != null && league.Id != eLeagueDataId.USA_MLS)
      {
        honoursHelper.AddWinnerToHonours(league, seasonLog.Leagues[index3].PromotedClubIds[0], seasonId);
        Game.clubData(seasonLog.Leagues[index3].PromotedClubIds[0]).WonLeague();
      }
    }
    if (countryId == CountryAssociationID.USA && !MLSPlayoffs.Instance.isMLSPlayoffsActive && !MLSPlayoffs.Instance.isMLSPlayoffsFinished)
      MLSPlayoffs.Instance.StartMLSPlayOffs();
    if (!flag)
      return;
    int leagueDataId = (int) Club.GetLeagueDataId(Game.instance.CurrentManagedClubId);
    ObjectivesController.Instance.UpdateObjectivesPostLeague();
    MessageManager.SeasonObjectivesReview();
    if (leagueDataId == 98)
      return;
    Season.EndOfSeasonMessaging(countryId, seasonId);
  }

  public static void EndOfSeasonMessaging(CountryAssociationID countryId, string seasonId)
  {
    DateTime nextSeasonAnnouncementDate = Game.instance.g_association[countryId].GetSeasonStartDate(seasonId).AddMonths(13);
    byte leaguePosition = (byte) LeagueList.GetLeaguePosition(Game.instance.CurrentManagedClubId);
    eLeagueDataId leagueDataId = Club.GetLeagueDataId(Game.instance.CurrentManagedClubId);
    short currentTopClub = ChosenLeague.GetCurrentTopClub(leagueDataId);
    if (countryId == CountryAssociationID.USA)
    {
      MessageManager.CompsWonLeague((short) MLSPlayoffs.Instance.clubsInPlayoffsList[0], leagueDataId);
      if ((int) Game.instance.CurrentManagedClubId == (int) (short) MLSPlayoffs.Instance.clubsInPlayoffsList[0])
        Season.LeagueWinner(leagueDataId, (short) MLSPlayoffs.Instance.clubsInPlayoffsList[0]);
    }
    else if (leaguePosition == (byte) 1)
      Season.LeagueWinner(leagueDataId, currentTopClub);
    if (countryId != CountryAssociationID.USA)
    {
      int prizeMoney = Economy.AwardPrizeMoney4League((int) leaguePosition);
      MessageManager.CompsWonLeague(currentTopClub, leagueDataId);
      MessageManager.SeasonFinished(seasonId, prizeMoney, leaguePosition, nextSeasonAnnouncementDate);
    }
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.SeasonEnd);
  }

  public static void LeagueWinner(eLeagueDataId leagueId, short topClub)
  {
    AnalyticsController.LogEvent("leagueWon", new Dictionary<string, string>()
    {
      {
        "leagueName",
        FirebaseEventParam.GetLeagueNameParamValue()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
    Game.instance.ManagedClubProfile.AddLeagueTrophy(leagueId);
    Game.instance.ManagedClubProfile.CurrentClubConfidence.AwardCompetitionWinConfidence(eCompetitionType.League);
    Game.instance.ManagerController.UserManager.AdjustRating(1);
  }

  public static void ProcessLeaguePlayoffs(CountryAssociationID countryId, bool getPastFixtures = false)
  {
    Season gSeason = Game.instance.g_season;
    int num1 = 0;
    int num2 = -1;
    for (int index = 0; index < gSeason.Leagues.Count; ++index)
    {
      if (gSeason.Leagues[index].AssocID == countryId)
      {
        if (num2 == -1)
          num2 = index;
        ++num1;
      }
    }
    int index1 = num2;
    int num3 = 0;
    while (index1 < num2 + num1)
    {
      LeagueData league = LeagueData.GetLeague((int) gSeason.Leagues[index1].Division, countryId);
      if (league.NumPlayoffPromoted == (byte) 4)
      {
        List<short> promotionPlayoffTeams = ChosenLeague.GetPromotionPlayoffTeams(league.Id);
        List<Fixture> fixtureList = getPastFixtures ? gSeason.Schedule.GetAllPromotionPlayoffUnplayedFixtures(league.Id) : gSeason.Schedule.GetPromotionPlayoffUnplayedFixtures(league.Id);
        if (fixtureList.Count == 4)
        {
          fixtureList[0].SetTeamsAndStadium(promotionPlayoffTeams[0], promotionPlayoffTeams[3]);
          fixtureList[1].SetTeamsAndStadium(promotionPlayoffTeams[1], promotionPlayoffTeams[2]);
          fixtureList[2].SetTeamsAndStadium(promotionPlayoffTeams[3], promotionPlayoffTeams[0]);
          fixtureList[3].SetTeamsAndStadium(promotionPlayoffTeams[2], promotionPlayoffTeams[1]);
          Fixture fixture1 = new Fixture()
          {
            countryid = league.AssociationID,
            dateoffset = fixtureList[0].dateoffset + 1,
            competitiontype = eCompetitionType.PromotionPlayoff,
            CompetitionID = (CompetitionID) league.Id,
            Time = fixtureList[0].Time.AddDays(4.0)
          };
          fixture1.CreateEventLists();
          Fixture fixture2 = fixture1;
          DateTime dateTime1 = fixture1.Time;
          dateTime1 = dateTime1.Date;
          DateTime dateTime2 = dateTime1.AddHours((double) Schedule.GetKickOffTimeForDay(fixture1.Time.DayOfWeek));
          fixture2.Time = dateTime2;
          gSeason.Schedule.AddFixture(fixture1, fixture1.Time, true);
        }
      }
      if (league.NumPlayoffRelegated == (byte) 2)
      {
        List<short> relegationPlayoffTeams = ChosenLeague.GetRelegationPlayoffTeams(league.Id);
        List<Fixture> fixturesForLeague = gSeason.Schedule.GetRelegationPlayoffFixturesForLeague(league.Id);
        if (fixturesForLeague.Count == 2)
        {
          fixturesForLeague[0].SetTeamsAndStadium(relegationPlayoffTeams[0], relegationPlayoffTeams[1]);
          fixturesForLeague[1].SetTeamsAndStadium(relegationPlayoffTeams[1], relegationPlayoffTeams[0]);
        }
      }
      ++index1;
      ++num3;
    }
    if (gSeason.CountriesLeaguesComplete.Contains(countryId))
      return;
    gSeason.CountriesLeaguesComplete.Add(countryId);
  }

  public static void ProcessSeasonLog(CountryAssociationID countryId, SeasonLog seasonLog)
  {
    if (!Season.IsSeasonLogValid(countryId, seasonLog))
    {
      DebugSM.LogError($"ProcessSeasonLog() SeasonLog is invalid for country {countryId.ToString()}. Autofix was run");
      Season.FixBrokenSeasonLog(countryId, seasonLog);
    }
    int index1 = 0;
    int index2 = -1;
    for (int index3 = 0; index3 < Game.instance.g_season.Leagues.Count; ++index3)
    {
      if (Game.instance.g_season.Leagues[index3].AssocID == countryId)
      {
        index1 = index3;
        ++index2;
        Game.instance.g_season.Leagues[index3].LeagueData.ClearClubsList();
      }
    }
    for (; index2 > 0 && index1 > 0; --index1)
    {
      PromotionLog league1 = seasonLog.Leagues[index2];
      PromotionLog league2 = seasonLog.Leagues[index2 - 1];
      ChosenLeague league3 = Game.instance.g_season.Leagues[index1];
      ChosenLeague league4 = Game.instance.g_season.Leagues[index1 - 1];
      for (int index4 = 0; index4 < 4; ++index4)
      {
        if (league1.PromotedClubIds[index4] != (short) -1)
        {
          league3.RelegateClub(league1.PromotedClubIds[index4], league2.RelegatedClubIds[index4], league3.LeagueDataID);
          league4.PromoteClub(league1.PromotedClubIds[index4], league2.RelegatedClubIds[index4], league4.LeagueDataID);
        }
      }
      --index2;
    }
  }

  private static bool IsSeasonLogValid(CountryAssociationID countryId, SeasonLog seasonLog)
  {
    return Season.IsSeasonLogCupsValid(countryId, seasonLog) && Season.IsSeasonLogLeaguesValid(countryId, seasonLog);
  }

  private static bool IsSeasonLogCupsValid(CountryAssociationID countryID, SeasonLog seasonLog)
  {
    List<Cup> cupList = Game.instance.g_association[countryID].CupList;
    int count1 = seasonLog.CupWinnersClubIds.Where<short>((Func<short, bool>) (x => x != (short) -1)).ToList<short>().Count;
    int count2 = seasonLog.CupRunnersUpClubIds.Where<KeyValuePair<int, short>>((Func<KeyValuePair<int, short>, bool>) (x => x.Value != (short) -1)).ToList<KeyValuePair<int, short>>().Count;
    if (countryID == CountryAssociationID.Scotland)
    {
      ++count2;
      ++count1;
    }
    if (cupList.Count == count1 && cupList.Count == count2)
      return true;
    DebugSM.LogError("IsSeasonLogCupsValid false countryid: " + countryID.ToString());
    return false;
  }

  private static bool IsSeasonLogLeaguesValid(CountryAssociationID countryId, SeasonLog seasonLog)
  {
    foreach (PromotionLog league in seasonLog.Leagues)
    {
      if (league.AllLeaguePositions.Count == 0 || league.PromotedClubIds[0] == (short) -1)
      {
        DebugSM.LogError("IsSeasonLogLeaguesValid false countryid: " + countryId.ToString());
        return false;
      }
    }
    return true;
  }

  public static void ProcessContinentalSeasonLog()
  {
    if (Season.IsContinentalSeasonLogValid())
      return;
    DebugSM.LogError("ProcessContinentalSeasonLog() is invalid. Autofix was run.");
    Season.FixBrokenContinentalSeasonLog();
  }

  private static bool IsContinentalSeasonLogValid()
  {
    bool flag = true;
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      Competition gCompetition = Game.instance.g_competitions[key];
      if (!gCompetition.IsCompetitionEuropean() && gCompetition.Mode == GameMode.Club)
        flag = flag && Season.IsContinentalSeasonLogValid(key);
    }
    return flag;
  }

  private static bool IsContinentalSeasonLogValid(CompetitionID continentalCompId)
  {
    if (Season.ContinentalSeasonLogExists(continentalCompId))
    {
      List<ContinentalSeasonLogDictionary> continentalSeasonlog = Game.instance.g_continental_seasonlog;
      string previousSeasonId = Season.GetPreviousSeasonID(Season.GetCurrentSeasonID());
      if (continentalSeasonlog[(int) continentalCompId].ContainsKey(previousSeasonId) && continentalSeasonlog[(int) continentalCompId][previousSeasonId] != (short) -1)
        return true;
    }
    DebugSM.LogError("IsContinentalSeasonLogValid is not valid for comp: " + continentalCompId.ToString());
    return false;
  }

  private static bool ContinentalSeasonLogExists(CompetitionID continentalCompId)
  {
    return Game.instance.g_continental_seasonlog[(int) continentalCompId] != null;
  }

  private static void FixBrokenSeasonLog(CountryAssociationID countryID, SeasonLog seasonLog)
  {
    if (!Season.IsSeasonLogCupsValid(countryID, seasonLog))
      Season.FixBrokenSeasonLogCups(countryID, seasonLog);
    if (Season.IsSeasonLogLeaguesValid(countryID, seasonLog))
      return;
    Season.FixBrokenSeasonLogLeagues(countryID, seasonLog);
  }

  private static void FixBrokenSeasonLogCups(CountryAssociationID countryId, SeasonLog seasonLog)
  {
    Association association = Game.instance.g_association[countryId];
    List<Cup> cupList = association.CupList;
    ChosenLeague allLeague = association.GetAllLeagues()[0];
    seasonLog.CupWinnersClubIds.Clear();
    foreach (Cup cup in cupList)
    {
      seasonLog.CupWinnersClubIds.Add(allLeague.ClubIdAtLeaguePosition(0));
      seasonLog.CupRunnersUpClubIds[cup.CupDataID] = allLeague.ClubIdAtLeaguePosition(1);
    }
  }

  private static void FixBrokenSeasonLogLeagues(CountryAssociationID countryId, SeasonLog seasonLog)
  {
    List<ChosenLeague> allLeagues = Game.instance.g_association[countryId].GetAllLeagues();
    for (int index1 = 0; index1 < seasonLog.Leagues.Count; ++index1)
    {
      PromotionLog league1 = seasonLog.Leagues[index1];
      ChosenLeague chosenLeague = allLeagues[index1];
      LeagueData league2 = LeagueData.GetLeague(index1 + 1, countryId);
      int num = (int) league2.NumPromoted;
      int numRelegated = (int) league2.NumRelegated;
      if (league1.AllLeaguePositions.Count == 0)
      {
        for (int pos = 0; pos < (int) chosenLeague.NumClubs; ++pos)
          league1.AllLeaguePositions.Add(chosenLeague.ClubIdAtLeaguePosition(pos));
      }
      if (league1.PromotedClubIds[0] == (short) -1)
      {
        if (chosenLeague.Division == (byte) 1)
          num = 8;
        for (int pos = 0; pos < num; ++pos)
          league1.PromotedClubIds[pos] = chosenLeague.ClubIdAtLeaguePosition(pos);
        for (int index2 = 0; index2 < numRelegated; ++index2)
          league1.RelegatedClubIds[index2] = chosenLeague.ClubIdAtLeaguePosition((int) chosenLeague.NumClubs - 1 - index2);
      }
    }
  }

  private static void FixBrokenContinentalSeasonLog()
  {
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      if (!Season.IsContinentalSeasonLogValid(key))
        Season.FixBrokenContinentalSeasonLog(key);
    }
  }

  private static void FixBrokenContinentalSeasonLog(CompetitionID continentalCompId)
  {
    List<ContinentalSeasonLogDictionary> continentalSeasonlog = Game.instance.g_continental_seasonlog;
    string previousSeasonId = Season.GetPreviousSeasonID(Season.GetCurrentSeasonID());
    if (!Season.ContinentalSeasonLogExists(continentalCompId))
      continentalSeasonlog[(int) continentalCompId] = new ContinentalSeasonLogDictionary();
    if (!continentalSeasonlog[(int) continentalCompId].ContainsKey(previousSeasonId))
      continentalSeasonlog[(int) continentalCompId].Add(previousSeasonId, (short) 0);
    if (continentalSeasonlog[(int) continentalCompId][previousSeasonId] != (short) 0)
      return;
    ChosenLeague allLeague = Game.CurrentUserClubAssociation.GetAllLeagues()[0];
    short num1 = 0;
    List<short> continentalWinnersInSeason = Season.GetSeasonLogContinentalWinnersInSeason(previousSeasonId);
    short num2;
    do
    {
      num2 = allLeague.ClubIdAtLeaguePosition((int) num1++);
    }
    while (continentalWinnersInSeason.Contains(num2));
    continentalSeasonlog[(int) continentalCompId][previousSeasonId] = num2;
  }

  private static List<short> GetSeasonLogContinentalWinnersInSeason(string seasonId)
  {
    List<short> continentalWinnersInSeason = new List<short>();
    List<ContinentalSeasonLogDictionary> continentalSeasonlog = Game.instance.g_continental_seasonlog;
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      if (Season.ContinentalSeasonLogExists(key) && continentalSeasonlog[(int) key].ContainsKey(seasonId))
        continentalWinnersInSeason.Add(continentalSeasonlog[(int) key][seasonId]);
    }
    return continentalWinnersInSeason;
  }

  public static SeasonLog CreateOrGetSeasonLog(CountryAssociationID assocId, string seasonId)
  {
    Game.instance.g_association_seasonlog.TryAdd(assocId, new AssociationSeasonLogList());
    AssociationSeasonLogList associationSeasonLogList = Game.instance.g_association_seasonlog[assocId];
    SeasonLog list = (SeasonLog) null;
    for (int index = 0; index < associationSeasonLogList.Count(); ++index)
    {
      if (associationSeasonLogList[index].SeasonID == seasonId)
      {
        list = associationSeasonLogList[index];
        break;
      }
    }
    if (list == null)
    {
      list = new SeasonLog(assocId, seasonId);
      associationSeasonLogList.Add(list);
    }
    return list;
  }

  public static bool SeasonLogExists(CountryAssociationID assocId, string seasonId)
  {
    bool flag = false;
    Dictionary<CountryAssociationID, AssociationSeasonLogList> associationSeasonlog = Game.instance.g_association_seasonlog;
    if (associationSeasonlog.ContainsKey(assocId) && associationSeasonlog[assocId] != null)
    {
      for (int index = 0; index < associationSeasonlog[assocId].Count() && associationSeasonlog[assocId] != null; ++index)
      {
        if (associationSeasonlog[assocId][index] != null && associationSeasonlog[assocId][index].SeasonID == seasonId)
        {
          flag = true;
          break;
        }
      }
    }
    return flag;
  }

  public static SeasonLog GetSeasonLog(CountryAssociationID assocId, string seasonId)
  {
    SeasonLog seasonLog = (SeasonLog) null;
    Dictionary<CountryAssociationID, AssociationSeasonLogList> associationSeasonlog = Game.instance.g_association_seasonlog;
    if (associationSeasonlog.ContainsKey(assocId) && associationSeasonlog[assocId] != null)
    {
      for (int index = 0; index < associationSeasonlog[assocId].Count() && associationSeasonlog[assocId] != null; ++index)
      {
        if (associationSeasonlog[assocId][index] != null && associationSeasonlog[assocId][index].SeasonID == seasonId)
        {
          seasonLog = associationSeasonlog[assocId][index];
          break;
        }
      }
    }
    return seasonLog;
  }

  public static short GetContinentalWinner(CompetitionID compId, string seasonId)
  {
    return Game.instance.g_continental_seasonlog[(int) compId].ContainsKey(seasonId) ? Game.instance.g_continental_seasonlog[(int) compId][seasonId] : (short) -1;
  }

  public static int GetStartYear(string seasonId)
  {
    return seasonId.IndexOf("/") != -1 ? int.Parse(seasonId.Substring(0, seasonId.IndexOf("/"))) : int.Parse(seasonId);
  }

  public static int GetEndYear(string seasonId)
  {
    return seasonId.IndexOf("/") != -1 ? int.Parse(seasonId.Substring(seasonId.IndexOf("/") + 1)) : int.Parse(seasonId);
  }

  public static string GetPreviousSeasonID(string seasonId)
  {
    string str = "";
    string previousSeasonId;
    if (seasonId.IndexOf("/") == -1)
    {
      int num = int.Parse(seasonId) - 1;
      previousSeasonId = str + num.ToString();
    }
    else
    {
      int num1 = int.Parse(seasonId.Substring(0, seasonId.IndexOf("/")));
      int num2 = int.Parse(seasonId.Substring(seasonId.IndexOf("/") + 1));
      int num3 = num1 - 1;
      int num4 = num2 - 1;
      previousSeasonId = $"{str}{num3.ToString()}/{num4.ToString()}";
    }
    return previousSeasonId;
  }

  public static int GetYearFromSeasonMonth(string seasonId, int month, Association association)
  {
    if (Season.IsSingleYearSeason(seasonId))
      return int.Parse(seasonId);
    DateTime seasonStartDate = association.GetSeasonStartDate(seasonId);
    return month < seasonStartDate.Month ? Season.GetEndYear(seasonId) : Season.GetStartYear(seasonId);
  }

  public static bool HasRemainingFixturesThisSeason()
  {
    List<FixtureSet> list = Game.instance.g_season.Schedule.schedule.List;
    if (list.Count <= 0)
      return false;
    foreach (Fixture fixture in list[list.Count - 1].Fixtures)
    {
      if (!fixture.IsPlayed)
        return true;
    }
    return false;
  }

  public static List<Season.SeasonHonours> GetPastLeagueWinners(
    CountryAssociationID assocId,
    int division)
  {
    List<Season.SeasonHonours> pastLeagueWinners = new List<Season.SeasonHonours>();
    --division;
    DateTime currentDate = Game.instance.CurrentDate;
    List<string> seasonIdsForDate = Game.instance.g_association[assocId].GetAllSeasonIDsForDate(currentDate);
    int count = seasonIdsForDate.Count;
    for (int index = 0; index < count; ++index)
    {
      string str = seasonIdsForDate[index];
      if (Season.SeasonLogExists(assocId, str))
      {
        short promotedClubId = Season.CreateOrGetSeasonLog(assocId, str).Leagues[division].PromotedClubIds[0];
        int num = str.IndexOf("/");
        if (num != -1)
          str = str.Substring(num + 1);
        pastLeagueWinners.Add(new Season.SeasonHonours()
        {
          ClubDataID = (int) promotedClubId,
          Year = int.Parse(str)
        });
      }
    }
    return pastLeagueWinners;
  }

  public static int GetLeaguePosition(short clubId, string seasonID)
  {
    List<PromotionLog> leagues = Season.CreateOrGetSeasonLog(Game.clubData(clubId).AssociationId, seasonID).Leagues;
    for (int index = 0; index < leagues.Count; ++index)
    {
      if (leagues[index].AllLeaguePositions.Contains(clubId))
        return leagues[index].AllLeaguePositions.IndexOf(clubId) + 1;
    }
    return 0;
  }

  private static bool IsSingleYearSeason(string seasonId) => seasonId.IndexOf("/") == -1;

  public class SeasonHonours
  {
    public int ClubDataID;
    public int Year;
  }
}
