// Decompiled with JetBrains decompiler
// Type: PreSeasonTournament
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PreSeasonTournament : MonoBehaviour
{
  private const int OverallTournamentDuration = 13;
  private const int AllTournamentLeagueGames = 6;
  private const int WinPoints = 3;
  private const int DrawPoints = 1;
  private List<short> tournamentTeamsList = new List<short>();
  private List<Fixture> tournamentFixtures = new List<Fixture>();
  private List<Fixture> tournamentFixturesForManagedClub = new List<Fixture>();
  private PreSeasonCompFactory.PreSeasonCompType competitionType;
  private Dictionary<short, int> tournamentLeagueTable = new Dictionary<short, int>();
  private DateTime startDateTime;
  private DateTime finalMatchDateTime;
  private bool isPlayingFinalMatch;
  private bool isPremium;
  private double rewardMoneyPrize;
  private CountryAssociationID hostCountry;
  private int hostTeamStadium;
  private int tournamentMatchCounter;
  private string competitionName = "PreSeason Tournament";
  public Image TrophyImage;

  public List<short> TournamentTeamsList => this.tournamentTeamsList;

  public CountryAssociationID HostCountry => this.hostCountry;

  public int HostTeamStadium => this.hostTeamStadium;

  public double RewardMoneyPrize => this.rewardMoneyPrize;

  public DateTime StartDate => this.startDateTime;

  public DateTime EndDate => this.finalMatchDateTime;

  public List<Fixture> TournamentFixturesForManagedClub => this.tournamentFixturesForManagedClub;

  public Dictionary<short, int> TournamentLeagueTable => this.tournamentLeagueTable;

  public bool IsPlayingFinalMatch => this.isPlayingFinalMatch;

  public string CompetitionName => this.competitionName;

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
    this.finalMatchDateTime = this.startDateTime.AddDays(13.0);
  }

  public void SetTournamentLocation(
    CountryAssociationID hostCountry,
    int clubIDWithHostStadium,
    PreSeasonCompFactory.PreSeasonCompType competitionType)
  {
    this.hostCountry = hostCountry;
    short clubId;
    Game.instance.WikiIDToClubID.TryGetValue((short) clubIDWithHostStadium, out clubId);
    this.hostTeamStadium = clubIDWithHostStadium == 0 ? 0 : (int) Game.clubData(clubId).StadiumDataId;
    this.competitionType = competitionType;
    this.LoadRandomSponsoredCompetitionNameFromJSON();
    if (competitionType == PreSeasonCompFactory.PreSeasonCompType.TournamentTierOne)
      return;
    this.SetDefaultLocation();
  }

  private void LoadRandomSponsoredCompetitionNameFromJSON()
  {
    PreSeasonSponsorsCollection sponsorsCollection = new PreSeasonSponsorLoader().LoadSponsors();
    int rand = Game.instance.Random.GetRand(0, ((IEnumerable<PreSeasonSponsor>) sponsorsCollection.Sponsors).Count<PreSeasonSponsor>() - 1);
    this.competitionName = sponsorsCollection.Sponsors[rand].PreSeasonSponsorName;
  }

  private void SetDefaultLocation()
  {
    this.hostTeamStadium = (int) Game.clubData(this.GetHighestRatingTeamInComp()).StadiumDataId;
    this.hostCountry = Game.instance.g_StadiumData[this.hostTeamStadium].CountryDataID;
    if (this.competitionType != PreSeasonCompFactory.PreSeasonCompType.Tours)
      return;
    this.competitionName = Game.instance.g_CountryData[(int) this.hostCountry].Nationality + " Tour";
  }

  private short GetHighestRatingTeamInComp()
  {
    short clubId1 = 0;
    short clubId2 = Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID;
    foreach (short tournamentTeams in this.tournamentTeamsList)
    {
      if ((int) tournamentTeams != (int) clubId2 || Game.clubData(clubId2).AssociationId == this.hostCountry)
      {
        if (clubId1 == (short) 0)
          clubId1 = tournamentTeams;
        if (Game.clubData(tournamentTeams).Top15AverageDisplayRating() > Game.clubData(clubId1).Top15AverageDisplayRating())
          clubId1 = tournamentTeams;
      }
    }
    return clubId1;
  }

  private void FinalMatchSetup()
  {
    if (this.competitionType == PreSeasonCompFactory.PreSeasonCompType.Tours)
      return;
    this.SortTournamentTableScore();
    Fixture fixture = this.ScheduleFinalFixtureWithTopTeams();
    if (fixture.IsForSpecificTeam(Game.instance.CurrentManagedClubId))
    {
      this.tournamentFixturesForManagedClub.Add(fixture);
    }
    else
    {
      List<Fixture> fixturesForManagedClub = this.TournamentFixturesForManagedClub;
      MessageManager.CupKnockedOut(fixturesForManagedClub[fixturesForManagedClub.Count - 1]);
    }
    this.isPlayingFinalMatch = true;
    this.UpdateUIForFinalMatch();
  }

  private void SortTournamentTableScore()
  {
    this.tournamentLeagueTable = this.tournamentLeagueTable.OrderByDescending<KeyValuePair<short, int>, int>((Func<KeyValuePair<short, int>, int>) (x => x.Value)).ToDictionary<KeyValuePair<short, int>, short, int>((Func<KeyValuePair<short, int>, short>) (x => x.Key), (Func<KeyValuePair<short, int>, int>) (x => x.Value));
  }

  private Fixture ScheduleFinalFixtureWithTopTeams()
  {
    Fixture tournamentFixture = PreSeason.CreateTournamentFixture(this.hostCountry, this.hostTeamStadium, this.tournamentLeagueTable.ElementAt<KeyValuePair<short, int>>(0).Key, this.GetRunnerUpID(), this.finalMatchDateTime);
    tournamentFixture.finalCompetitionFixture = true;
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
        return tournamentBetweenClubs.HomeTeamID;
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
    if (this.isPlayingFinalMatch && fixture.isPlayed)
    {
      PreSeason.isPreseasonTournamentActive = false;
      this.TournamentWinner(fixture);
    }
    this.AddPointsBasedOnFixtureResult(fixture);
    if (this.IsPlayingFinalMatch)
      return;
    this.SortTournamentTableScore();
    ++this.tournamentMatchCounter;
    this.IsLeagueLastMatch(fixture);
  }

  private void AddPointsBasedOnFixtureResult(Fixture fixture)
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
  }

  private void AddPointsToTeamLeague(short clubID, int points)
  {
    this.tournamentLeagueTable[clubID] += points;
  }

  private void TournamentWinner(Fixture fixture)
  {
    short winnerClubID = (int) fixture.homeScore + (int) fixture.homePenalties > (int) fixture.awayScore + (int) fixture.awayPenalties ? fixture.HomeTeamID : fixture.AwayTeamID;
    this.SendInboxMessageWithResult(fixture, winnerClubID);
  }

  private void ApplyPrizeMoneyReward()
  {
    Economy.AwardSpecificMoneyReward((int) this.rewardMoneyPrize, "PreseasonReward");
  }

  private void SendInboxMessageWithResult(Fixture fixture, short winnerClubID)
  {
    MessageId ID;
    if ((int) winnerClubID == (int) Game.instance.CurrentManagedClubId)
    {
      ModalController.Instance().ShowCompetitionWinnersModal(eCompetitionType.PreSeasonComp, (int) this.rewardMoneyPrize);
      AnalyticsController.TrackCupWonEvent("PreSeasonComp");
      this.ApplyPrizeMoneyReward();
      ID = MessageId.Cup_Final_Won;
    }
    else if (this.IsFixturePlayedByCurrentManagedClub(fixture))
    {
      ID = MessageId.Cup_Final_Lost;
    }
    else
    {
      this.SetupMessageForFinalWithoutManagedClub(fixture);
      return;
    }
    MessageFactory.Create(Messages.GetTemplate(ID), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      PrizeMoney = (int) this.rewardMoneyPrize
    });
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
    this.CancelParticipantsFriendlies();
    if (this.competitionType == PreSeasonCompFactory.PreSeasonCompType.Tours)
    {
      this.ApplyPrizeMoneyReward();
      PreSeason.isPreseasonTournamentActive = false;
    }
    else
      PreSeason.isPreseasonTournamentActive = true;
    for (int index = 0; index < this.tournamentFixtures.Count; ++index)
    {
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
    Association association = Game.instance.g_association[Game.clubData(clubToCancel).AssociationId];
    DateTime time = association.GetSeasonStartDate(association.GetCurrentSeasonID());
    for (int index = 0; index < 3; ++index)
    {
      this.CheckForClubFixturesInSet(Game.instance.g_season.Schedule.GetFixtureSetsForDateDay(time), clubToCancel);
      time = time.AddDays(7.0);
    }
  }

  private void CheckForClubFixturesInSet(List<FixtureSet> fixtureSetsList, short clubToCancel)
  {
    foreach (FixtureSet fixtureSets in fixtureSetsList)
    {
      for (int index = 0; index < fixtureSets.Fixtures.Count; ++index)
      {
        if ((int) fixtureSets.Fixtures[index].HomeTeamID == (int) clubToCancel || (int) fixtureSets.Fixtures[index].AwayTeamID == (int) clubToCancel)
          Game.instance.g_season.Schedule.RemoveFixture(fixtureSets.Fixtures[index]);
      }
    }
  }
}
