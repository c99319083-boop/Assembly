// Decompiled with JetBrains decompiler
// Type: PreSeason
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PreSeason
{
  public const int PremiumTournamentCost = 100;
  private const int MaxAverageRatingDifference = 10;
  private const int NumDomesticFixturesForTopClubs = 1;
  private const int NumNonDomesticFixturesForTopClubs = 2;

  public static bool isPreseasonTournamentActive { get; set; } = false;

  public static bool isPreseasonModalShownThisSeason { get; set; } = false;

  public static List<PreSeasonCompetition> preSeasonCompetitionList { get; set; } = new List<PreSeasonCompetition>();

  public static PreSeasonCompetition preSeasonSelectedEvent { get; set; } = (PreSeasonCompetition) null;

  public static List<short> topClubsInContinent { get; set; } = new List<short>();

  private static List<string> topClubsUsedForFriendlyWeek { get; set; } = new List<string>();

  public static bool RandomiseHomeAwayTeam() => Game.Rand.Next(0, 2) == 1;

  public static void ResetPreseasonStaticValues()
  {
    PreSeason.isPreseasonTournamentActive = false;
    PreSeason.isPreseasonModalShownThisSeason = false;
    PreSeason.preSeasonCompetitionList.Clear();
    PreSeason.preSeasonSelectedEvent = (PreSeasonCompetition) null;
    PreSeason.topClubsInContinent.Clear();
    PreSeason.topClubsUsedForFriendlyWeek.Clear();
  }

  public static Fixture CreateTournamentFixture(
    CountryAssociationID hostCountry,
    int hostTeamStadium,
    short clubOneId,
    short clubTwoId,
    DateTime friendlyDate)
  {
    int num = PreSeason.RandomiseHomeAwayTeam() ? 1 : 0;
    short homeTeamID = num != 0 ? clubOneId : clubTwoId;
    short awayTeamID = num != 0 ? clubTwoId : clubOneId;
    Fixture tournamentFixture = new Fixture();
    tournamentFixture.finalCompetitionFixture = false;
    tournamentFixture.countryid = hostCountry;
    tournamentFixture.stadiumid = hostTeamStadium;
    tournamentFixture.competitiontype = eCompetitionType.PreSeasonComp;
    tournamentFixture.SetTeamsAndStadium(homeTeamID, awayTeamID);
    tournamentFixture.Time = friendlyDate;
    return tournamentFixture;
  }

  public static void GenerateFriendlies()
  {
    short num = Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID;
    CountryAssociationID associationId = Game.clubData(num).AssociationId;
    PreSeason.ResetPreseasonStaticValues();
    PreSeason.topClubsInContinent = PreSeason.GetTopClubsForContinent();
    List<CountryAssociationID> chosenCountries = Game.instance.ChosenCountries;
    chosenCountries.Remove(associationId);
    chosenCountries.Insert(0, associationId);
    for (int index = 0; index < chosenCountries.Count; ++index)
    {
      Association association = Game.instance.g_association[Game.instance.ChosenCountries[index]];
      if (association.ID != CountryAssociationID.Scotland)
      {
        bool isManagedAssociation = association.ID == associationId;
        string currentSeasonId = association.GetCurrentSeasonID();
        DateTime seasonStartDate = association.GetSeasonStartDate(currentSeasonId);
        List<short> associationClubList = PreSeason.GetAssociationClubList(association, num, isManagedAssociation);
        Dictionary<short, List<short>> opponentsForTopClubs = PreSeason.GetNonDomesticOpponentsForTopClubs(associationClubList, PreSeason.topClubsInContinent);
        List<short> domesticFriendliesList = PreSeason.GetManagedClubDomesticFriendliesList(isManagedAssociation, num, associationClubList, opponentsForTopClubs);
        Dictionary<short, List<short>> clubFriendliesMap = PreSeason.CreateClubFriendliesMap(associationClubList, num, opponentsForTopClubs);
        PreSeason.GenerateFriendlyFixtures(clubFriendliesMap, seasonStartDate, num, association.ID, opponentsForTopClubs, domesticFriendliesList, associationClubList);
        PreSeason.CreateFriendlyFixtureForClubsWithNone(clubFriendliesMap, association.ID, seasonStartDate);
      }
    }
    PreSeason.isPreseasonModalShownThisSeason = false;
    new PreSeasonCompFactory().GenerateTourFriendlies(PreSeason.topClubsInContinent);
    PreSeason.topClubsUsedForFriendlyWeek.Clear();
    PreSeason.topClubsInContinent.Clear();
  }

  public static void GeneratePreSeasonCompetitionOptions()
  {
    if (PreSeason.topClubsInContinent.Count < 1)
      PreSeason.topClubsInContinent = PreSeason.GetTopClubsForContinent();
    PreSeason.preSeasonCompetitionList.Clear();
    new PreSeasonCompFactory().GenerateTourFriendlies(PreSeason.topClubsInContinent);
  }

  private static List<short> GetTopClubsForContinent()
  {
    PreSeason.topClubsUsedForFriendlyWeek = new List<string>();
    List<short> list = new List<short>();
    switch (Game.instance.ManagedClubCountry.ContinentId)
    {
      case Continent.Europe:
        list = LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.ENG_PREMIER_LEAGUE, 10);
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.SPA_LA_LIGA, 6));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.ITA_SERIE_A, 6));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.FRA_LIGUE_1, 6));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.GER_BUNDESLIGA, 6));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.POR_PRIMEIRA_LIGA, 4));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.RUS_PREMIER_LIGA, 4));
        break;
      case Continent.SouthAmerica:
      case Continent.NorthAmerica:
        list = LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.BRA_SERIE_A, 4);
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.ARG_SUPERLIGA, 4));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.CHI_PRIMERA_DIVISION, 2));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.COL_CATEGORIA_PRIMERA_A, 2));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.URU_PRIMERA_DIVISION, 2));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.USA_MLS, 4));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.MEX_LIGA_MX, 4));
        break;
      case Continent.Asia:
      case Continent.Australia:
        list = LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.CHN_SUPER_LEAGUE, 4);
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.JPN_JL_LEAGUE, 2));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.KOR_K_LEAGUE_CLASSIC, 2));
        list.AddRange((IEnumerable<short>) LeagueData.GetTopRatedClubsForLeague(eLeagueDataId.AUS_A_LEAGUE, 2));
        break;
    }
    list.Shuffle<short>();
    return list;
  }

  private static List<short> GetAssociationClubList(
    Association association,
    short managedClubId,
    bool isManagedAssociation)
  {
    List<short> clubIdList = association.GetClubIdList();
    clubIdList.Shuffle<short>();
    if (isManagedAssociation)
    {
      clubIdList.Remove(managedClubId);
      clubIdList.Insert(0, managedClubId);
    }
    return clubIdList;
  }

  private static List<short> GetManagedClubDomesticFriendliesList(
    bool isManagedAssociation,
    short managedClubId,
    List<short> clubs,
    Dictionary<short, List<short>> nonDomesticOpponentDictionary)
  {
    List<short> domesticFriendliesList = new List<short>();
    if (isManagedAssociation)
    {
      List<short> shortList1 = new List<short>((IEnumerable<short>) clubs);
      foreach (KeyValuePair<short, List<short>> domesticOpponent in nonDomesticOpponentDictionary)
      {
        if ((int) domesticOpponent.Key != (int) managedClubId)
          shortList1.Remove(domesticOpponent.Key);
      }
      List<short> shortList2 = new List<short>();
      int num1 = 0;
      if (nonDomesticOpponentDictionary.ContainsKey(managedClubId))
      {
        num1 = nonDomesticOpponentDictionary[managedClubId].Count;
        List<short> domesticOpponent = nonDomesticOpponentDictionary[managedClubId];
      }
      eLeagueDataId leagueDataId = Club.GetLeagueDataId(managedClubId);
      int num2 = num1 == 2 ? 1 : 3;
      Dictionary<short, byte> dictionary = shortList1.ToDictionary<short, short, byte>((Func<short, short>) (x => x), (Func<short, byte>) (x => Game.clubData(x).AverageRating));
      int num3 = (int) dictionary[managedClubId];
      for (int index1 = 0; index1 < num2; ++index1)
      {
        int num4 = num3 - 10;
        int num5 = num3 + 10;
        if (index1 == 0)
        {
          num5 = num4 + 5;
          num4 -= 10;
        }
        int index2 = -1;
        int index3 = -1;
        short num6 = -1;
        shortList1.Shuffle<short>();
        int count = shortList1.Count;
        for (int index4 = 0; index4 < count; ++index4)
        {
          short num7 = shortList1[index4];
          int num8 = (int) dictionary[num7];
          if ((int) num7 != (int) managedClubId && domesticFriendliesList.IndexOf(num7) == -1)
          {
            if (num8 >= num4 && num8 <= num5)
            {
              if (index1 == num2 - 1)
              {
                if (leagueDataId != Club.GetLeagueDataId(num7))
                {
                  domesticFriendliesList.Add(num7);
                  break;
                }
                num6 = num7;
              }
              else
              {
                domesticFriendliesList.Add(num7);
                break;
              }
            }
            else if (num8 < num3)
            {
              if (index2 == -1 || num8 > (int) dictionary[shortList1[index2]])
                index2 = index4;
            }
            else if (num8 > num3 && (index3 == -1 || num8 < (int) dictionary[shortList1[index3]]))
              index3 = index4;
          }
        }
        if (domesticFriendliesList.Count <= index1)
        {
          if (num6 != (short) -1)
            domesticFriendliesList.Add(num6);
          else if (index2 == -1)
            domesticFriendliesList.Add(shortList1[index3]);
          else if (index3 == -1)
          {
            domesticFriendliesList.Add(shortList1[index2]);
          }
          else
          {
            int index5 = Game.instance.Random.GetRand() % 2 == 0 ? index2 : index3;
            domesticFriendliesList.Add(shortList1[index5]);
          }
        }
      }
    }
    return domesticFriendliesList;
  }

  private static Dictionary<short, List<short>> CreateClubFriendliesMap(
    List<short> associationClubIDs,
    short managedClubId,
    Dictionary<short, List<short>> nonDomesticOpponents)
  {
    Dictionary<short, List<short>> clubFriendliesMap = new Dictionary<short, List<short>>();
    for (int index = 0; index < associationClubIDs.Count; ++index)
      clubFriendliesMap[associationClubIDs[index]] = new List<short>();
    foreach (KeyValuePair<short, List<short>> domesticOpponent in nonDomesticOpponents)
      clubFriendliesMap[domesticOpponent.Key] = new List<short>();
    return clubFriendliesMap;
  }

  private static Dictionary<short, List<short>> GetNonDomesticOpponentsForTopClubs(
    List<short> associationClubIDs,
    List<short> topClubs)
  {
    Dictionary<short, List<short>> opponentsForTopClubs = new Dictionary<short, List<short>>();
    for (int index = 0; index < associationClubIDs.Count; ++index)
    {
      short associationClubId = associationClubIDs[index];
      List<short> differentAssociation = PreSeason.GetRandomTopOpponentsFromDifferentAssociation(associationClubId, 2, topClubs);
      if (differentAssociation.Count > 0)
        opponentsForTopClubs.Add(associationClubId, differentAssociation);
    }
    return opponentsForTopClubs;
  }

  private static void GenerateFriendlyFixtures(
    Dictionary<short, List<short>> friendlyMap,
    DateTime seasonStartDate,
    short managedClubId,
    CountryAssociationID associationId,
    Dictionary<short, List<short>> nonDomesticOpponents,
    List<short> managedClubDomesticsList,
    List<short> associationClubIDs)
  {
    DateTime friendlyDate = seasonStartDate.AddHours(15.0);
    List<short> list = new List<short>(associationClubIDs.Count);
    int count = associationClubIDs.Count;
    for (int index1 = 5; index1 >= 0; --index1)
    {
      bool flag;
      if (index1 % 2 == 1)
      {
        list.Clear();
        list.AddRange((IEnumerable<short>) associationClubIDs);
        flag = true;
      }
      else
        flag = false;
      foreach (KeyValuePair<short, List<short>> domesticOpponent in nonDomesticOpponents)
      {
        if (domesticOpponent.Value.Count > index1)
        {
          short clubTwoId = domesticOpponent.Value[index1];
          list.Remove(domesticOpponent.Key);
          PreSeason.CreateGeneratedFixture(associationId, domesticOpponent.Key, clubTwoId, friendlyDate, (int) managedClubId);
          list.Remove(domesticOpponent.Key);
          list.Remove(clubTwoId);
          friendlyMap[domesticOpponent.Key].Add(clubTwoId);
        }
      }
      list.Shuffle<short>();
      if (managedClubDomesticsList.Count > 0)
      {
        short num = managedClubDomesticsList.Pop<short>();
        list.Remove(managedClubId);
        list.Remove(num);
        list.Insert(0, num);
        list.Insert(0, managedClubId);
      }
      for (int index2 = list.Count - 1; index2 >= 0 && list.Count >= 2 && (!flag || index2 >= count / 2); --index2)
      {
        short num1 = list.Pop<short>();
        short num2 = list.Pop<short>();
        if (friendlyMap[num1].IndexOf(num2) == -1)
        {
          PreSeason.CreateGeneratedFixture(associationId, num1, num2, friendlyDate, (int) managedClubId);
          friendlyMap[num1].Add(num2);
          friendlyMap[num2].Add(num1);
        }
      }
      friendlyDate = friendlyDate.DayOfWeek == DayOfWeek.Saturday ? friendlyDate.AddDays(4.0) : friendlyDate.AddDays(3.0);
    }
  }

  private static void CreateGeneratedFixture(
    CountryAssociationID associationID,
    short clubOneId,
    short clubTwoId,
    DateTime friendlyDate,
    int managedClubID)
  {
    if (((managedClubID == (int) clubOneId ? 1 : (managedClubID == (int) clubTwoId ? 1 : 0)) == 0 ? 0 : (friendlyDate.DayOfWeek == DayOfWeek.Wednesday ? 1 : 0)) != 0)
      return;
    PreSeason.CreateFixture(associationID, clubOneId, clubTwoId, friendlyDate);
  }

  public static Fixture CreateFixture(
    CountryAssociationID associationID,
    short clubOneId,
    short clubTwoId,
    DateTime friendlyDate)
  {
    Fixture fixture = new Fixture()
    {
      competitiontype = eCompetitionType.Friendly,
      countryid = associationID,
      Time = friendlyDate
    };
    int num = PreSeason.RandomiseHomeAwayTeam() ? 1 : 0;
    short homeTeamID = num != 0 ? clubOneId : clubTwoId;
    short awayTeamID = num != 0 ? clubTwoId : clubOneId;
    fixture.SetTeamsAndStadium(homeTeamID, awayTeamID);
    Game.instance.g_season.Schedule.AddFixture(fixture, fixture.Time, true);
    return fixture;
  }

  public static bool CancelFixture(Fixture fixture)
  {
    DateTime time = fixture.Time;
    if (!(time.Date > Game.instance.CurrentDate.Date))
      return false;
    Game.instance.g_season.Schedule.RemoveFixture(fixture, time);
    return true;
  }

  private static void CreateFriendlyFixtureForClubsWithNone(
    Dictionary<short, List<short>> clubFriendlyMap,
    CountryAssociationID assocID,
    DateTime seasonStartDate)
  {
    DateTime dateTime = seasonStartDate.AddHours(15.0);
    for (int index1 = 0; index1 < 3; ++index1)
    {
      List<short> shortList = new List<short>();
      foreach (short key in clubFriendlyMap.Keys)
      {
        if (clubFriendlyMap[key].Count == index1)
          shortList.Add(key);
      }
      if (shortList.Count > 0)
      {
        for (int index2 = 0; index2 < shortList.Count - 1; index2 += 2)
        {
          short clubOneId = shortList[index2];
          short clubTwoId = shortList[index2 + 1];
          DateTime friendlyDate = dateTime.AddDays((double) (index1 * 7));
          PreSeason.CreateFixture(assocID, clubOneId, clubTwoId, friendlyDate);
        }
      }
    }
  }

  private static List<short> GetRandomTopOpponentsFromDifferentAssociation(
    short clubId,
    int countRequired,
    List<short> topClubs)
  {
    List<short> differentAssociation = new List<short>();
    CountryAssociationID associationId1 = Game.clubData(clubId).AssociationId;
    int num;
    if (topClubs.Contains(clubId))
    {
      for (int index1 = 0; index1 < topClubs.Count; index1 = num + 1)
      {
        List<short> shortList = topClubs;
        int index2 = index1;
        num = index2 + 1;
        short clubId1 = shortList[index2];
        CountryAssociationID associationId2 = Game.clubData(clubId1).AssociationId;
        if ((int) clubId1 != (int) clubId && associationId1 != associationId2)
        {
          int count = differentAssociation.Count;
          string str1 = $"{count}-{clubId1}";
          string str2 = $"{count}-{clubId}";
          if (!PreSeason.topClubsUsedForFriendlyWeek.Contains(str1) && !PreSeason.topClubsUsedForFriendlyWeek.Contains(str2))
          {
            if (differentAssociation.Count > 0)
            {
              if (Game.clubData(differentAssociation[differentAssociation.Count - 1]).AssociationId != associationId2)
              {
                PreSeason.topClubsUsedForFriendlyWeek.Add(str1);
                PreSeason.topClubsUsedForFriendlyWeek.Add(str2);
                differentAssociation.Add(clubId1);
              }
            }
            else
            {
              PreSeason.topClubsUsedForFriendlyWeek.Add(str1);
              PreSeason.topClubsUsedForFriendlyWeek.Add(str2);
              differentAssociation.Add(clubId1);
            }
            if (differentAssociation.Count == countRequired)
              break;
          }
        }
      }
    }
    return differentAssociation;
  }

  public static void CancelFriendliesNearCompetitiveMatches(
    List<short> clubList,
    DateTime competitiveDate)
  {
    DateTime cancelAfterDate = competitiveDate.AddDays(-3.0);
    for (int index = 0; index < clubList.Count; ++index)
      PreSeason.CancelFriendlyAfterCompetitiveMatch(clubList[index], cancelAfterDate);
  }

  private static void CancelFriendlyAfterCompetitiveMatch(short clubID, DateTime cancelAfterDate)
  {
    List<FixtureScheduleInfo> schedule = Game.clubData(clubID).Schedule;
    for (int index = 0; index < schedule.Count; ++index)
    {
      Fixture fixture = schedule[index].Fixture;
      if (fixture.competitiontype == eCompetitionType.Friendly && fixture.Time > cancelAfterDate)
      {
        Game.instance.g_season.Schedule.RemoveFixture(fixture, fixture.Time);
        break;
      }
    }
  }

  public static void LaunchPreSeasonIfRequired()
  {
    Association association = Game.clubData(Game.instance.CurrentManagedClubId).Association;
    DateTime dateTime1 = association.GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays(1.0);
    DateTime dateTime2 = association.GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays(6.0);
    if (!(Game.instance.CurrentDate > dateTime1) || !(Game.instance.CurrentDate <= dateTime2) || PreSeason.isPreseasonModalShownThisSeason)
      return;
    GameLoopController.Instance.PauseGameLoopForPreseasonComp();
  }
}
