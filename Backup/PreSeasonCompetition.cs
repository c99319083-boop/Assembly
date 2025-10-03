// Decompiled with JetBrains decompiler
// Type: PreSeasonCompetition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PreSeasonCompetition
{
  private const int OverallTournamentDuration = 13;
  private const int AllTournamentLeagueGames = 6;
  private const int WinPoints = 3;
  private const int DrawPoints = 1;
  public bool isPremium;

  private List<Fixture> tournamentFixturesForManagedClub { get; set; } = new List<Fixture>();

  public List<Fixture> tournamentFixtures { get; set; } = new List<Fixture>();

  public List<Fixture> TournamentFixturesForManagedClub => this.tournamentFixturesForManagedClub;

  public Dictionary<short, int> tournamentLeagueTable { get; set; } = new Dictionary<short, int>();

  public List<short> tournamentTeamsList { get; set; } = new List<short>();

  public DateTime startDateTime { get; set; }

  public DateTime finalMatchDateTime { get; set; }

  public bool isPlayingFinalMatch { get; set; }

  public double rewardMoneyPrize { get; set; }

  public CountryAssociationID hostCountryId { get; set; } = CountryAssociationID.NoAssociation;

  public int hostTeamStadium { get; set; }

  public int tournamentMatchCounter { get; set; }

  public string competitionName { get; set; } = "PreSeason Tournament";

  public bool isTournamentActive { get; set; }

  public PreSeasonCompFactory.PreSeasonCompType competitionType { get; set; } = PreSeasonCompFactory.PreSeasonCompType.TournamentTierTwo;

  public int sponsorID { get; set; }

  public bool IsUserKnockedOutOfTournament
  {
    get
    {
      if (!this.isPlayingFinalMatch)
        return false;
      List<Fixture> tournamentFixtures = this.tournamentFixtures;
      return !tournamentFixtures[tournamentFixtures.Count - 1].IsForSpecificTeam(Game.instance.CurrentManagedClubId);
    }
  }

  public bool IsCompetitionOver => this.finalMatchDateTime < Game.instance.CurrentDate;

  public void InitialiseTournamentValues(List<short> tournamentTeamsList, bool isPremium)
  {
    this.tournamentTeamsList = tournamentTeamsList;
    this.isPremium = isPremium;
    this.CalculateMoneyRewardForEvent();
    this.SetupTeamTable();
  }

  public void SetTournamentFixtures(List<Fixture> tournamentFixtures, DateTime startDate)
  {
    this.tournamentFixtures = tournamentFixtures;
    this.startDateTime = startDate;
    this.finalMatchDateTime = this.competitionType == PreSeasonCompFactory.PreSeasonCompType.Tours ? this.startDateTime.AddDays(6.0) : this.startDateTime.AddDays(13.0);
  }

  public void SetTournamentLocation(
    CountryAssociationID hostCountry,
    int clubIDWithHostStadium,
    PreSeasonCompFactory.PreSeasonCompType competitionType)
  {
    this.hostCountryId = hostCountry;
    short clubId;
    Game.instance.WikiIDToClubID.TryGetValue((short) clubIDWithHostStadium, out clubId);
    Club club = Game.clubData(clubId);
    if (club != null)
      this.hostTeamStadium = clubIDWithHostStadium == 0 ? 0 : (int) club.StadiumDataId;
    this.competitionType = competitionType;
    if (this.isPremium)
      this.LoadRandomSponsoredCompetitionNameFromJSON();
    else
      this.SetDefaultLocation();
  }

  private void LoadRandomSponsoredCompetitionNameFromJSON()
  {
    if (this.hostTeamStadium == 0)
      this.SetDefaultLocation();
    PreSeasonSponsorsCollection sponsorsCollection = new PreSeasonSponsorLoader().LoadSponsors();
    int rand = Game.instance.Random.GetRand(0, ((IEnumerable<PreSeasonSponsor>) sponsorsCollection.Sponsors).Count<PreSeasonSponsor>() - 1);
    PreSeasonSponsor sponsor = sponsorsCollection.Sponsors[rand];
    this.sponsorID = sponsor.imageID;
    this.competitionName = sponsor.PreSeasonSponsorName;
  }

  private void SetDefaultLocation()
  {
    this.hostTeamStadium = (int) Game.clubData(this.GetHighestRatingTeamInComp()).StadiumDataId;
    this.hostCountryId = Game.instance.g_StadiumData[this.hostTeamStadium].CountryDataID;
    string nationality = Game.instance.g_CountryData[(int) this.hostCountryId].Nationality;
    this.competitionName = this.competitionType != PreSeasonCompFactory.PreSeasonCompType.Tours ? nationality + " Tournament" : nationality + " Tour";
  }

  private short GetHighestRatingTeamInComp()
  {
    short clubId1 = 0;
    short clubId2 = Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID;
    foreach (short tournamentTeams in this.tournamentTeamsList)
    {
      if ((int) tournamentTeams != (int) clubId2 || Game.clubData(clubId2).AssociationId == this.hostCountryId)
      {
        if (clubId1 == (short) 0)
          clubId1 = tournamentTeams;
        else if (Game.clubData(tournamentTeams).Top15AverageDisplayRating() > Game.clubData(clubId1).Top15AverageDisplayRating())
          clubId1 = tournamentTeams;
      }
    }
    return clubId1;
  }

  private void FinalMatchSetup()
  {
    if (this.competitionType != PreSeasonCompFactory.PreSeasonCompType.Tours)
    {
      this.SortTournamentTableScore();
      Fixture fixture = this.ScheduleFinalFixtureWithTopTeams();
      if (this.IsFixturePlayedByCurrentManagedClub(fixture))
        this.tournamentFixturesForManagedClub.Add(fixture);
      this.isPlayingFinalMatch = true;
      this.UpdateUIForFinalMatch();
    }
    else
      this.EndPreSeasonTournament();
  }

  private void SortTournamentTableScore()
  {
    this.tournamentLeagueTable = this.tournamentLeagueTable.OrderByDescending<KeyValuePair<short, int>, int>((Func<KeyValuePair<short, int>, int>) (x => x.Value)).ToDictionary<KeyValuePair<short, int>, short, int>((Func<KeyValuePair<short, int>, short>) (x => x.Key), (Func<KeyValuePair<short, int>, int>) (x => x.Value));
  }

  private Fixture ScheduleFinalFixtureWithTopTeams()
  {
    Fixture tournamentFixture = PreSeason.CreateTournamentFixture(this.hostCountryId, this.hostTeamStadium, this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(0).Key, this.GetRunnerUpID(), this.finalMatchDateTime);
    tournamentFixture.finalCompetitionFixture = true;
    this.tournamentFixtures.Add(tournamentFixture);
    Game.instance.g_season.Schedule.AddCupFixture(tournamentFixture, this.finalMatchDateTime);
    return tournamentFixture;
  }

  private short GetRunnerUpID()
  {
    short key1 = this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(1).Key;
    short key2 = this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(2).Key;
    KeyValuePair<short, int> keyValuePair = this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(1);
    int num1 = keyValuePair.Value;
    keyValuePair = this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(2);
    int num2 = keyValuePair.Value;
    short runnerUpId = num1 != num2 ? this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(1).Key : this.DecideSecondFinalist(key1, key2);
    if ((int) runnerUpId == (int) key2)
      this.MoveOriginalRunnerUpToThirdPlace();
    return runnerUpId;
  }

  private void MoveOriginalRunnerUpToThirdPlace()
  {
    List<KeyValuePair<short, int>> list = this.tournamentLeagueTable.ToList<KeyValuePair<short, int>>();
    KeyValuePair<short, int> keyValuePair = list[1];
    list.Remove(list[1]);
    list.Insert(2, keyValuePair);
    this.tournamentLeagueTable = list.ToDictionary<KeyValuePair<short, int>, short, int>((Func<KeyValuePair<short, int>, short>) (x => x.Key), (Func<KeyValuePair<short, int>, int>) (x => x.Value));
  }

  private short DecideSecondFinalist(short teamRankedTwo, short teamRankedThree)
  {
    int tournamentForClub = this.GetTotalGoalDifferenceInTournamentForClub(teamRankedTwo);
    if (this.GetTotalGoalDifferenceInTournamentForClub(teamRankedThree) == tournamentForClub)
    {
      if (this.GetTotalGoalInTournamentForClub(teamRankedTwo) == this.GetTotalGoalInTournamentForClub(teamRankedThree))
        return this.CheckMatchResultBetweenTeams(teamRankedTwo, teamRankedThree);
      return tournamentForClub <= (int) teamRankedThree ? teamRankedThree : teamRankedTwo;
    }
    return tournamentForClub <= (int) teamRankedThree ? teamRankedThree : teamRankedTwo;
  }

  private int GetTotalGoalInTournamentForClub(short clubID)
  {
    int tournamentForClub = 0;
    foreach (Fixture tournamentFixture in this.tournamentFixtures)
    {
      if (tournamentFixture.isPlayed && tournamentFixture.IsForSpecificTeam(clubID))
        tournamentForClub += tournamentFixture.GetGoalsForClub(clubID);
    }
    return tournamentForClub;
  }

  private int GetTotalGoalDifferenceInTournamentForClub(short clubID)
  {
    int tournamentForClub = 0;
    foreach (Fixture tournamentFixture in this.tournamentFixtures)
    {
      if (tournamentFixture.isPlayed && tournamentFixture.IsForSpecificTeam(clubID))
        tournamentForClub += tournamentFixture.GetGoalDifferenceForClub(clubID);
    }
    return tournamentForClub;
  }

  private short CheckMatchResultBetweenTeams(short teamRankedTwo, short teamRankedThree)
  {
    Fixture tournamentBetweenClubs = this.GetFixtureInTournamentBetweenClubs(teamRankedTwo, teamRankedThree);
    switch (tournamentBetweenClubs.GetFixtureResult())
    {
      case Fixture.FixtureResult.HomeWin:
        return tournamentBetweenClubs.HomeTeamID;
      case Fixture.FixtureResult.AwayWin:
        return tournamentBetweenClubs.AwayTeamID;
      default:
        return !PreSeason.RandomiseHomeAwayTeam() ? tournamentBetweenClubs.AwayTeamID : tournamentBetweenClubs.HomeTeamID;
    }
  }

  private Fixture GetFixtureInTournamentBetweenClubs(short teamRankedTwo, short teamRankedThree)
  {
    for (int index = 0; index < this.tournamentFixtures.Count; ++index)
    {
      if (this.tournamentFixtures[index].IsForSpecificTeam(teamRankedTwo) && this.tournamentFixtures[index].IsForSpecificTeam(teamRankedThree))
        return this.tournamentFixtures[index];
    }
    return (Fixture) null;
  }

  private void UpdateUIForFinalMatch()
  {
    Game.instance.g_season.Schedule.UpdateUnplayedFixtureDateForDisplayAndCustomer(Game.instance.CurrentDate);
  }

  private void SetupTeamTable()
  {
    foreach (short tournamentTeams in this.tournamentTeamsList)
      this.tournamentLeagueTable.Add(tournamentTeams, 0);
  }

  private void DebugLeagueTable()
  {
    foreach (KeyValuePair<short, int> keyValuePair in this.tournamentLeagueTable)
      ;
  }

  private void IsLeagueLastMatch(Fixture fixture)
  {
    if (!fixture.isPlayed || this.tournamentMatchCounter != 6)
      return;
    this.FinalMatchSetup();
  }

  public void UpdateTableWithMatchResult(Fixture fixture)
  {
    this.AddPointsBasedOnResult(fixture);
    if (this.competitionType != PreSeasonCompFactory.PreSeasonCompType.Tours)
    {
      if (this.isPlayingFinalMatch && fixture.isPlayed)
      {
        PreSeason.isPreseasonTournamentActive = false;
        this.TournamentWinner(fixture);
      }
      if (this.isPlayingFinalMatch)
        return;
      this.ProgressTournament(fixture);
    }
    else
      this.EndTourIfAllMatchesArePlayed();
  }

  private void EndTourIfAllMatchesArePlayed()
  {
    bool flag = true;
    foreach (Fixture tournamentFixture in this.tournamentFixtures)
    {
      if (!tournamentFixture.IsPlayed)
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.EndPreSeasonTournament();
  }

  private void AddPointsBasedOnResult(Fixture fixture)
  {
    switch (fixture.GetFixtureResult())
    {
      case Fixture.FixtureResult.HomeWin:
        this.AddPointsToTeamLeague(fixture.HomeTeamID, 3);
        break;
      case Fixture.FixtureResult.AwayWin:
        this.AddPointsToTeamLeague(fixture.AwayTeamID, 3);
        break;
      case Fixture.FixtureResult.Draw:
        this.AddPointsToTeamLeague(fixture.HomeTeamID, 1);
        this.AddPointsToTeamLeague(fixture.AwayTeamID, 1);
        break;
    }
    this.SortTournamentTableScore();
  }

  private void ProgressTournament(Fixture fixture)
  {
    ++this.tournamentMatchCounter;
    this.IsLeagueLastMatch(fixture);
  }

  private void AddPointsToTeamLeague(short clubID, int points)
  {
    this.tournamentLeagueTable[clubID] += points;
  }

  private void TournamentWinner(Fixture fixture)
  {
    short winnerClubID = (int) fixture.homeActualScore + (int) fixture.homePenalties > (int) fixture.awayActualScore + (int) fixture.awayPenalties ? fixture.HomeTeamID : fixture.AwayTeamID;
    this.SendInboxMessageWithResult(fixture, winnerClubID);
    this.EndPreSeasonTournament();
  }

  private void EndPreSeasonTournament()
  {
    PreSeason.preSeasonCompetitionList.Clear();
    PreSeason.isPreseasonTournamentActive = false;
    this.isTournamentActive = false;
  }

  private void ApplyPrizeMoneyReward()
  {
    Economy.AwardSpecificMoneyReward((int) this.rewardMoneyPrize, "PreseasonReward");
  }

  private void SendInboxMessageWithResult(Fixture fixture, short winnerClubID)
  {
    if (this.IsFixturePlayedByCurrentManagedClub(fixture))
    {
      MessageId ID = MessageId.Cup_Final_Lost;
      if ((int) winnerClubID == (int) Game.instance.CurrentManagedClubId)
      {
        EventManager.Instance.Trigger<OnPreSeasonCompetitionWonEvent>(new OnPreSeasonCompetitionWonEvent());
        ModalController.Instance().ShowCompetitionWinnersModal(eCompetitionType.PreSeasonComp, (int) this.rewardMoneyPrize);
        AnalyticsController.TrackCupWonEvent("PreSeasonComp");
        this.ApplyPrizeMoneyReward();
        ID = MessageId.Cup_Final_Won;
      }
      MessageFactory.Create(Messages.GetTemplate(ID), new MatchMessage()
      {
        FixtureMessage = new FixtureMessage(fixture),
        PrizeMoney = (int) this.rewardMoneyPrize
      });
    }
    else
      this.SetupMessageForFinalWithoutManagedClub(fixture);
  }

  private void SetupMessageForFinalWithoutManagedClub(Fixture fixture)
  {
    Message msg = MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Final_Result), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
    msg.Type = eMessageType.Both;
    msg.title = $"{Game.clubData(fixture.GetFixtureResult() == Fixture.FixtureResult.HomeWin ? fixture.HomeTeamID : fixture.AwayTeamID).GetName()} won the Pre-season Tournament {this.competitionName}";
    Messages.AddMessage(msg);
  }

  private void CalculateMoneyRewardForEvent()
  {
    this.rewardMoneyPrize = this.RoundToSignificantDigits(10000000.0 * Math.Pow((this.GetEventAverageRating() + 1.0) / 100.0, 14.0), 2);
    if (!this.isPremium)
      return;
    this.rewardMoneyPrize *= 2.0;
  }

  private double RoundToSignificantDigits(double valueToRound, int digits)
  {
    if (valueToRound == 0.0)
      return 0.0;
    double num = Math.Pow(10.0, Math.Floor(Math.Log10(Math.Abs(valueToRound))) + 1.0);
    return num * Math.Round(valueToRound / num, digits);
  }

  private double GetEventAverageRating()
  {
    double num = 0.0;
    foreach (short tournamentTeams in this.tournamentTeamsList)
      num += ShopHelpers.AverageTeamRatingForShopPricesOfClub(tournamentTeams);
    return this.tournamentTeamsList.Count != 0 ? num / (double) this.tournamentTeamsList.Count : (double) Game.clubData(Game.instance.CurrentManagedClubId).Top15AverageDisplayRating();
  }

  public void ScheduleTournamentFixtures()
  {
    this.isTournamentActive = true;
    this.CancelParticipantsFriendlies();
    if (this.competitionType == PreSeasonCompFactory.PreSeasonCompType.Tours)
    {
      this.ApplyPrizeMoneyReward();
      this.isTournamentActive = false;
    }
    PreSeason.isPreseasonTournamentActive = true;
    this.AddFixturesToSchedule();
  }

  private void AddFixturesToSchedule()
  {
    for (int index = 0; index < this.tournamentFixtures.Count; ++index)
    {
      if (!this.tournamentFixtures[index].isPlayed)
        Game.instance.g_season.Schedule.AddCupFixture(this.tournamentFixtures[index], this.tournamentFixtures[index].Time);
      if (this.IsFixturePlayedByCurrentManagedClub(this.tournamentFixtures[index]))
        this.tournamentFixturesForManagedClub.Add(this.tournamentFixtures[index]);
    }
  }

  private bool IsFixturePlayedByCurrentManagedClub(Fixture fixture)
  {
    return (int) Game.instance.CurrentManagedClubId == (int) fixture.HomeTeamID || (int) Game.instance.CurrentManagedClubId == (int) fixture.AwayTeamID;
  }

  private void CancelParticipantsFriendlies()
  {
    foreach (short tournamentTeams in this.tournamentTeamsList)
      this.CancelPreSeasonFriendlies(tournamentTeams);
  }

  private void CancelPreSeasonFriendlies(short clubToCancel)
  {
    Association association = Game.clubData(clubToCancel).Association;
    for (DateTime time = association.GetSeasonStartDate(association.GetCurrentSeasonID()); time < this.finalMatchDateTime; time = time.AddDays(1.0))
      this.CheckForClubFixturesInSet(Game.instance.g_season.Schedule.GetFixtureSetsForDateDay(time), clubToCancel);
  }

  private void CheckForClubFixturesInSet(List<FixtureSet> fixtureSetsList, short clubToCancel)
  {
    foreach (FixtureSet fixtureSets in fixtureSetsList)
    {
      for (int index = 0; index < fixtureSets.Fixtures.Count; ++index)
      {
        if (((int) fixtureSets.Fixtures[index].HomeTeamID == (int) clubToCancel || (int) fixtureSets.Fixtures[index].AwayTeamID == (int) clubToCancel) && !fixtureSets.Fixtures[index].isPlayed && fixtureSets.Fixtures[index].competitiontype == eCompetitionType.Friendly)
          Game.instance.g_season.Schedule.RemoveFixture(fixtureSets.Fixtures[index]);
      }
    }
  }

  public void LoadTournamentFixtureReferences()
  {
    this.tournamentFixturesForManagedClub.Clear();
    List<Fixture> fixtureList = new List<Fixture>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (fixture.competitiontype == eCompetitionType.PreSeasonComp && !fixture.IsPlayed)
          fixtureList.Add(fixture);
      }
    }
    foreach (Fixture fixture in fixtureList)
      Game.instance.g_season.Schedule.RemoveFixture(fixture, fixture.Time);
    this.AddFixturesToSchedule();
  }
}
