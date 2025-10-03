// Decompiled with JetBrains decompiler
// Type: PreSeasonCompFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PreSeasonCompFactory
{
  private PreSeasonCompFactory.PreSeasonCompType preSeasonTypeChosen;
  private const int NumOfOpponentsTournament = 3;
  private const int NumberOfMinimumOpponentsToGenerate = 5;
  private const int AcceptableAverageRatingDifference = 5;
  private const int DefaultStadiumNumber = 0;
  private const int FriendlyDateInterval = 3;
  private const int LowerTeamRatingBarrier = 60;
  private List<short> topClubsInContinent = new List<short>();
  private short managedClubId;
  private CountryAssociationID managedAssocId;
  private Continent managedClubContinentID;

  private void SetCurrentManagedClubVariables()
  {
    this.managedClubId = Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID;
    this.managedAssocId = Game.clubData(this.managedClubId).AssociationId;
    this.managedClubContinentID = Game.instance.ManagedClubCountry.ContinentId;
    PreSeason.preSeasonCompetitionList.Clear();
  }

  public void GenerateTourFriendlies(List<short> topClubsInContinentList)
  {
    this.topClubsInContinent = topClubsInContinentList;
    this.SetCurrentManagedClubVariables();
    this.SetupOptionOpponents(true, false);
    this.SetupOptionOpponents(false, false);
    this.SetupOptionOpponents(true, true);
  }

  private void SetupOptionOpponents(bool isTournament, bool isPremium)
  {
    bool isPlayingNonDomestic = this.IsPlayingNonDomesticCounty();
    bool isPlayingTierOne = this.IsPlayingTierOneCounty();
    this.preSeasonTypeChosen = this.DetermineCompetitionType(isPlayingTierOne, isPlayingNonDomestic, isTournament);
    if (Game.clubData(this.managedClubId).Top15AverageDisplayRating() < 60 && !this.topClubsInContinent.Contains(this.managedClubId))
      this.GenerateLowerTeamRatingTournament(isPlayingNonDomestic, isPremium);
    else
      this.GenerateHigherTeamRatingTournament(isPlayingNonDomestic, isPlayingTierOne, isPremium);
  }

  private PreSeasonCompFactory.PreSeasonCompType DetermineCompetitionType(
    bool isPlayingTierOne,
    bool isPlayingNonDomestic,
    bool isTournament)
  {
    if (!isTournament)
      return PreSeasonCompFactory.PreSeasonCompType.Tours;
    return isTournament & isPlayingTierOne & isPlayingNonDomestic ? PreSeasonCompFactory.PreSeasonCompType.TournamentTierOne : PreSeasonCompFactory.PreSeasonCompType.TournamentTierTwo;
  }

  private void GenerateLowerTeamRatingTournament(bool isPlayingNonDomestic, bool isPremium)
  {
    if (isPlayingNonDomestic)
    {
      CountryAssociationID countryInCountryTable = this.GetRandomCountryInCountryTable(Game.instance.sqLiteDataService.preseasonTournamentTierTbl.ReadForCountriesInContinent(this.managedClubContinentID));
      List<short> associationClubList = this.GetAssociationClubList(countryInCountryTable, this.managedAssocId == countryInCountryTable, false);
      this.GenerateTournament(countryInCountryTable, 0, associationClubList, isPremium);
    }
    else
      this.GenerateLocalTournament(isPremium);
  }

  private List<short> GetAssociationClubList(
    CountryAssociationID associationId,
    bool isManagedAssociation,
    bool withManagedClub)
  {
    List<short> clubIdList = Game.instance.g_association[associationId].GetClubIdList();
    clubIdList.Shuffle<short>();
    if (isManagedAssociation & withManagedClub)
    {
      clubIdList.Remove(this.managedClubId);
      clubIdList.Insert(0, this.managedClubId);
    }
    else if (isManagedAssociation && !withManagedClub)
      clubIdList.Remove(this.managedClubId);
    return clubIdList;
  }

  private void GenerateHigherTeamRatingTournament(
    bool isPlayingNonDomestic,
    bool isPlayingTierOne,
    bool isPremium)
  {
    int hostTeamStadiumID = 0;
    List<short> shortList = new List<short>();
    if (isPlayingNonDomestic & isPlayingTierOne)
    {
      CountryAssociationID countryInCountryTable = this.GetRandomCountryInCountryTable(Game.instance.sqLiteDataService.preseasonTournamentTierTbl.ReadForCountriesInTier(1));
      int stadiumInCountry = this.GetRandomStadiumInCountry(countryInCountryTable);
      List<short> allOpponentClubs = this.GetListOfAllOpponentClubs();
      this.GenerateTournament(countryInCountryTable, stadiumInCountry, allOpponentClubs, isPremium);
    }
    else if (isPlayingNonDomestic)
    {
      CountryAssociationID countryInCountryTable = this.GetRandomCountryInCountryTable(Game.instance.sqLiteDataService.preseasonTournamentTierTbl.ReadForCountriesInContinent(this.managedClubContinentID));
      List<short> clubIdList = Game.instance.g_association[countryInCountryTable].GetClubIdList();
      this.GenerateTournament(countryInCountryTable, hostTeamStadiumID, clubIdList, isPremium);
    }
    else
      this.GenerateLocalTournament(isPremium);
  }

  private void GenerateLocalTournament(bool isPremium)
  {
    CountryAssociationID managedAssocId = this.managedAssocId;
    this.GenerateTournamentFriendlies(this.GetRandomAcceptedOpponents(this.GetListOfSimilarRatingOpponents(5, this.GetAssociationClubList(managedAssocId, true, false))), managedAssocId, 0, isPremium);
  }

  private void GenerateTournament(
    CountryAssociationID hostCountryID,
    int hostTeamStadiumID,
    List<short> potentialOpponentsList,
    bool isPremium)
  {
    this.GenerateTournamentFriendlies(this.GetRandomAcceptedOpponents(this.GetListOfSimilarRatingOpponents(5, potentialOpponentsList)), hostCountryID, hostTeamStadiumID, isPremium);
  }

  private CountryAssociationID GetRandomCountryInCountryTable(
    IEnumerable<PreSeasonTournamentTierRec> preSeasonTournamentTierRecs)
  {
    int rand = Game.instance.Random.GetRand(0, preSeasonTournamentTierRecs.Count<PreSeasonTournamentTierRec>() - 1);
    return (CountryAssociationID) preSeasonTournamentTierRecs.ElementAt<PreSeasonTournamentTierRec>(rand).CountryID;
  }

  private int GetRandomStadiumInCountry(CountryAssociationID countryID)
  {
    List<int> stadiumsInCountry = Game.instance.sqLiteDataService.preseasonTournamentTierTbl.GetListOfAllAvailableStadiumsInCountry(countryID);
    int rand = Game.instance.Random.GetRand(0, stadiumsInCountry.Count<int>() - 1);
    return stadiumsInCountry[rand];
  }

  private bool IsPlayingTierOneCounty()
  {
    float num = (float) Math.Pow(((double) Game.clubData(this.managedClubId).Top15AverageDisplayRating() * 1.2000000476837158 - 30.0) / 70.0, 3.0);
    return Game.instance.Random.GetRand(0.0, 1.0) <= (double) num;
  }

  private bool IsPlayingNonDomesticCounty()
  {
    float num = (float) Math.Pow(((double) Game.clubData(this.managedClubId).Top15AverageDisplayRating() * 1.2000000476837158 - 30.0) / 70.0, 1.5);
    return Game.instance.Random.GetRand(0.0, 1.0) <= (double) num;
  }

  private List<short> GetListOfAllOpponentClubs()
  {
    List<short> allOpponentClubs = new List<short>();
    List<CountryAssociationID> chosenCountries = Game.instance.ChosenCountries;
    foreach (CountryAssociationID associationId in chosenCountries)
    {
      bool isManagedAssociation = associationId == this.managedAssocId;
      allOpponentClubs.AddRange((IEnumerable<short>) this.GetAssociationClubList(associationId, isManagedAssociation, false));
    }
    return allOpponentClubs;
  }

  private List<short> GetListOfSimilarRatingOpponents(
    int acceptedRatingRange,
    List<short> potentialOpponentsList)
  {
    List<short> similarRatingOpponents = new List<short>();
    int top15AverageRating1 = Game.clubData(this.managedClubId).squad.Top15AverageRating;
    int num1 = top15AverageRating1 + acceptedRatingRange;
    int num2 = top15AverageRating1 - acceptedRatingRange;
    int num3 = 20;
    do
    {
      foreach (short potentialOpponents in potentialOpponentsList)
      {
        int top15AverageRating2 = Game.clubData(potentialOpponents).squad.Top15AverageRating;
        if (top15AverageRating2 <= num1 && top15AverageRating2 >= num2 && (int) potentialOpponents != (int) this.managedClubId && !similarRatingOpponents.Contains(potentialOpponents))
          similarRatingOpponents.Add(potentialOpponents);
      }
      num1 += 2;
      num2 -= 2;
      if (similarRatingOpponents.Count >= 15)
        return similarRatingOpponents;
      --num3;
    }
    while (num3 != 0 && similarRatingOpponents.Count < 3);
    for (int index = 0; similarRatingOpponents.Count < 3 && index < potentialOpponentsList.Count; ++index)
    {
      if (!similarRatingOpponents.Contains(potentialOpponentsList[index]))
        similarRatingOpponents.Add(potentialOpponentsList[index]);
    }
    return similarRatingOpponents;
  }

  private List<short> GetRandomAcceptedOpponents(List<short> allAcceptedOpponents)
  {
    allAcceptedOpponents.Shuffle<short>();
    if (allAcceptedOpponents.Contains(this.managedClubId))
      allAcceptedOpponents.Remove(this.managedClubId);
    int index = 0;
    List<short> acceptedOpponents = new List<short>();
    while (true)
    {
      if (!acceptedOpponents.Contains(allAcceptedOpponents[index]))
        acceptedOpponents.Add(allAcceptedOpponents[index]);
      if (acceptedOpponents.Count != 3)
        ++index;
      else
        break;
    }
    return acceptedOpponents;
  }

  private DateTime GetPreSeasonEventStartDate()
  {
    Association association = Game.instance.g_association[this.managedAssocId];
    return association.GetSeasonStartDate(association.GetCurrentSeasonID()).AddHours(20.0);
  }

  private void GenerateTournamentFriendlies(
    List<short> allTourneyTeams,
    CountryAssociationID hostCountryID,
    int clubIDWithHostStadium,
    bool isPremium)
  {
    DateTime friendlyDate = this.GetPreSeasonEventStartDate();
    friendlyDate = friendlyDate.AddDays(4.0);
    PreSeasonCompetition preSeasonTournament = new PreSeasonCompetition();
    allTourneyTeams.Insert(0, this.managedClubId);
    preSeasonTournament.InitialiseTournamentValues(allTourneyTeams, isPremium);
    preSeasonTournament.SetTournamentLocation(hostCountryID, clubIDWithHostStadium, this.preSeasonTypeChosen);
    List<Fixture> tournamentFixtureList = this.CreateTournamentFixtureList(preSeasonTournament, allTourneyTeams, friendlyDate);
    preSeasonTournament.SetTournamentFixtures(tournamentFixtureList, tournamentFixtureList[0].Time);
    PreSeason.preSeasonCompetitionList.Add(preSeasonTournament);
  }

  private List<Fixture> CreateTournamentFixtureList(
    PreSeasonCompetition preSeasonTournament,
    List<short> allTourneyTeams,
    DateTime friendlyDate)
  {
    List<Fixture> tournamentFixtureList = new List<Fixture>();
    for (int index = 0; index < 3; ++index)
    {
      short allTourneyTeam = allTourneyTeams[index + 1];
      tournamentFixtureList.Add(PreSeason.CreateTournamentFixture(preSeasonTournament.hostCountryId, preSeasonTournament.hostTeamStadium, allTourneyTeams[0], allTourneyTeam, friendlyDate));
      if (index == 0)
        tournamentFixtureList.Add(PreSeason.CreateTournamentFixture(preSeasonTournament.hostCountryId, preSeasonTournament.hostTeamStadium, allTourneyTeams[2], allTourneyTeams[3], friendlyDate));
      else if (index == 1)
        tournamentFixtureList.Add(PreSeason.CreateTournamentFixture(preSeasonTournament.hostCountryId, preSeasonTournament.hostTeamStadium, allTourneyTeams[1], allTourneyTeams[3], friendlyDate));
      else if (index == 2)
        tournamentFixtureList.Add(PreSeason.CreateTournamentFixture(preSeasonTournament.hostCountryId, preSeasonTournament.hostTeamStadium, allTourneyTeams[1], allTourneyTeams[2], friendlyDate));
      friendlyDate = friendlyDate.AddDays(3.0);
    }
    return tournamentFixtureList;
  }

  public enum PreSeasonCompType
  {
    Tours,
    TournamentTierOne,
    TournamentTierTwo,
  }
}
