// Decompiled with JetBrains decompiler
// Type: MLSPlayoffs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class MLSPlayoffs
{
  private const int MLSTotalDaysDuration = 44;
  private int rewardMoneyPrize = 500000;
  private int matchPerDayInterval = 2;
  private int[] losingPrizeArray;
  private Dictionary<byte, string> RoundNames;
  public Dictionary<byte, byte> LegsForRound = new Dictionary<byte, byte>();

  private ChosenLeague MLSChosenLeague { get; set; }

  private LeagueData MLSLeagueData { get; set; }

  private List<int> topSevenEasternConferenceTeamsIDs { get; set; } = new List<int>();

  private List<int> topSevenWesternConferenceTeamsIDs { get; set; } = new List<int>();

  private MLSMessages messageManager { get; set; }

  public List<int> clubsInPlayoffsList { get; set; } = new List<int>();

  public Dictionary<byte, TurnListWrapper> RoundTurnsDictionary { get; set; } = new Dictionary<byte, TurnListWrapper>();

  public Dictionary<short, short> Honours { get; set; } = new Dictionary<short, short>();

  public byte CurrentRound { get; set; }

  public byte CurrentTurnIx { get; set; }

  public bool isMLSPlayoffsActive { get; set; }

  public bool isMLSPlayoffsFinished { get; set; }

  public DateTime MLSPlayoffsEndDate { get; set; }

  public DateTime MLSPlayoffsStartDate { get; set; }

  private static MLSPlayoffs instance { get; set; }

  public static MLSPlayoffs Instance
  {
    get
    {
      if (MLSPlayoffs.instance == null)
      {
        MLSPlayoffs.instance = new MLSPlayoffs();
        MLSPlayoffs.instance.InitialiseMLS();
      }
      return MLSPlayoffs.instance;
    }
    set
    {
      MLSPlayoffs.instance = value;
      if (value == null)
        return;
      MLSPlayoffs.instance.InitialiseMLS();
    }
  }

  private void InitialiseMLS()
  {
    if (!Game.instance.ChosenCountries.Contains(CountryAssociationID.USA))
      return;
    this.losingPrizeArray = new int[5]
    {
      10000,
      25000,
      50000,
      100000,
      250000
    };
    this.RoundNames = new Dictionary<byte, string>()
    {
      [(byte) 0] = $"{Translation.GetText("conference")} {Translation.GetText("quarter-final")}",
      [(byte) 1] = $"{Translation.GetText("conference")} {Translation.GetText("semi-final")}",
      [(byte) 2] = $"{Translation.GetText("conference")} {Translation.GetText("final")}",
      [(byte) 3] = Translation.GetText("final")
    };
    this.LegsForRound = new Dictionary<byte, byte>()
    {
      [(byte) 0] = (byte) 1,
      [(byte) 1] = (byte) 2,
      [(byte) 2] = (byte) 2,
      [(byte) 3] = (byte) 1
    };
    this.messageManager = new MLSMessages();
    this.MLSChosenLeague = this.GetMLSChosenLeague();
    this.MLSLeagueData = LeagueData.GetLeagueData(this.MLSChosenLeague.LeagueDataID);
    this.Honours = this.MLSLeagueData.Honours;
  }

  public void ResetPlayoffsInstance()
  {
    this.InitialiseMLS();
    this.SetupFormatValues();
    this.RoundTurnsDictionary.Clear();
    this.clubsInPlayoffsList.Clear();
    this.topSevenWesternConferenceTeamsIDs.Clear();
    this.topSevenEasternConferenceTeamsIDs.Clear();
  }

  public void SetMLSPlayoffDatesForStartOfSeason()
  {
    this.MLSPlayoffsStartDate = Game.clubData(this.MLSChosenLeague.ClubIdAtLeaguePosition(0)).GetLastLeagueFixtureDate();
    this.MLSPlayoffsEndDate = this.MLSPlayoffsStartDate.AddDays(44.0);
  }

  private void MLSPlayoffStartDate()
  {
    this.ResetPlayoffsInstance();
    this.MLSPlayoffsStartDate = Game.instance.CurrentDate;
    this.MLSPlayoffsEndDate = Game.instance.CurrentDate.AddDays(44.0);
    this.isMLSPlayoffsActive = true;
  }

  private void SetupFormatValues()
  {
    this.CurrentRound = (byte) 0;
    this.CurrentTurnIx = (byte) 0;
    this.isMLSPlayoffsFinished = false;
    this.isMLSPlayoffsActive = false;
  }

  public void StartMLSPlayOffs()
  {
    this.MLSPlayoffStartDate();
    this.AssignTopMLSTeamsToLists();
    this.ArrangeFirstRoundKnockoutFixtures();
    if (Game.CurrentUserClubAssociationID != CountryAssociationID.USA)
      return;
    this.messageManager.MLSBeginsMessage();
  }

  private void AssignTopMLSTeamsToLists()
  {
    this.topSevenEasternConferenceTeamsIDs = this.GetListOfTeamsFromConferenceRanking(LeagueConference.Eastern, 7);
    this.topSevenWesternConferenceTeamsIDs = this.GetListOfTeamsFromConferenceRanking(LeagueConference.Western, 7);
    this.clubsInPlayoffsList.AddRange((IEnumerable<int>) this.topSevenWesternConferenceTeamsIDs);
    this.clubsInPlayoffsList.AddRange((IEnumerable<int>) this.topSevenEasternConferenceTeamsIDs);
  }

  private ChosenLeague GetMLSChosenLeague()
  {
    ChosenLeague mlsChosenLeague = (ChosenLeague) null;
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.LeagueDataID == eLeagueDataId.USA_MLS)
      {
        mlsChosenLeague = league;
        break;
      }
    }
    return mlsChosenLeague;
  }

  public List<int> GetListOfTeamsFromConferenceRanking(
    LeagueConference conference,
    int numberOfTeamsNeeded)
  {
    List<int> conferenceRanking = new List<int>();
    foreach (LeagueTableItem leagueTableItem in this.MLSChosenLeague.LeagueTable.LeagueTableItems)
    {
      if (conference == Game.clubData(leagueTableItem.ClubId).Conference)
      {
        conferenceRanking.Add((int) leagueTableItem.ClubId);
        if (conferenceRanking.Count == numberOfTeamsNeeded)
          break;
      }
    }
    return conferenceRanking;
  }

  private void ArrangeFirstRoundKnockoutFixtures()
  {
    DateTime roundDate = Game.instance.CurrentDate.AddDays(7.0);
    int index = 0;
    List<Turn> turnList = new List<Turn>() { new Turn() };
    this.RoundTurnsDictionary.Add(this.CurrentRound, new TurnListWrapper()
    {
      turnList = turnList
    });
    turnList[index].Date = roundDate;
    this.SetupFirstRoundFixturesForConference(LeagueConference.Eastern, roundDate);
    this.SetupFirstRoundFixturesForConference(LeagueConference.Western, roundDate);
  }

  private void SetupFirstRoundFixturesForConference(LeagueConference conference, DateTime roundDate)
  {
    List<int> intList = conference == LeagueConference.Eastern ? this.topSevenEasternConferenceTeamsIDs : this.topSevenWesternConferenceTeamsIDs;
    for (int index = 0; index < 3 && index + 1 < intList.Count - index; ++index)
      this.AssignFirstRoundFixtureReference(this.CreateFixtureForRound(roundDate, intList[index + 1], intList[intList.Count - (index + 1)]));
  }

  private void AssignFirstRoundFixtureReference(Fixture newRoundFixture)
  {
    this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx].Fixture.Add(newRoundFixture);
    Game.instance.g_season.Schedule.AddCupFixture(newRoundFixture, newRoundFixture.Time);
  }

  private Fixture CreateFixtureForRound(DateTime roundDate, int homeClubID, int awayClubID)
  {
    Fixture placeHolderFixture = this.CreatePlaceHolderFixture(roundDate);
    placeHolderFixture.SetTeamsAndStadium((short) homeClubID, (short) awayClubID);
    placeHolderFixture.stadiumid = this.GetStadiumIDForPlayoffsFixture(placeHolderFixture.HomeTeamID);
    if (this.clubsInPlayoffsList.Count == 2)
      placeHolderFixture.finalCompetitionFixture = true;
    return placeHolderFixture;
  }

  private Fixture CreatePlaceHolderFixture(DateTime roundDate)
  {
    return new Fixture()
    {
      countryid = CountryAssociationID.USA,
      competitiontype = eCompetitionType.PromotionPlayoff,
      CompetitionID = (CompetitionID) this.MLSLeagueData.Id,
      finalCompetitionFixture = false,
      dateoffset = 0,
      Time = roundDate
    };
  }

  public void PostFixture(Fixture fixture)
  {
    if (!this.isMLSPlayoffsActive)
      return;
    if (this.clubsInPlayoffsList.Count == 2 && fixture.finalCompetitionFixture)
    {
      this.PostFinalFixture(fixture);
    }
    else
    {
      this.PostFixtureForNormalPlayoffRound(fixture);
      this.SetCupProgressValues();
    }
  }

  private void PostFinalFixture(Fixture fixture)
  {
    int num = (int) fixture.homeActualScore > (int) fixture.awayActualScore ? 1 : 0;
    short winnerID = num != 0 ? fixture.HomeTeamID : fixture.AwayTeamID;
    short runnerUpID = num != 0 ? fixture.AwayTeamID : fixture.HomeTeamID;
    this.isMLSPlayoffsActive = false;
    this.isMLSPlayoffsFinished = true;
    this.HandleMLSWinner(winnerID, runnerUpID, fixture);
  }

  private void PostFixtureForNormalPlayoffRound(Fixture fixture)
  {
    if (this.IsRoundSecondLeg())
      this.SecondLegProgressCup(fixture);
    else if (this.RoundTurnsDictionary[this.CurrentRound].turnList.Count > 1)
      this.SetLegOneScoreForNextFixture(fixture);
    else
      this.SecondLegProgressCup(fixture);
  }

  private void SecondLegProgressCup(Fixture fixture)
  {
    short num = fixture.IsHomeAggregateScoreSecondLegWinner() ? fixture.AwayTeamID : fixture.HomeTeamID;
    this.RemoveClubFromCup(num);
    this.RoundFinishRewardsForManagedClub(num, fixture);
  }

  private void HandleMLSWinner(short winnerID, short runnerUpID, Fixture fixture)
  {
    Game.clubData(winnerID).WonLeague();
    if ((int) winnerID == (int) Game.instance.CurrentManagedClubId)
    {
      ModalController.Instance().ShowCompetitionWinnersModal(eCompetitionType.League, this.rewardMoneyPrize, fixture.CompetitionID);
      EventManager.Instance.Trigger<OnUserWonLeagueEvent>(new OnUserWonLeagueEvent(eLeagueDataId.USA_MLS));
    }
    this.RemoveClubFromCup(runnerUpID);
    this.Honours.Add((short) Season.GetEndYear(Game.instance.g_season.SeasonID), winnerID);
    this.messageManager.FinalFinishedMessage(fixture, this.rewardMoneyPrize);
    short currentUserClubId = Game.GetCurrentUserClubID();
    if ((int) winnerID == (int) currentUserClubId || (int) runnerUpID == (int) currentUserClubId)
      this.ApplyMoneyRewardsForMLSProgression((int) this.CurrentRound, (int) winnerID == (int) currentUserClubId);
    this.EndOfMLSSeason();
  }

  private void EndOfMLSSeason()
  {
    Season.ProcessEndOfSeason(CountryAssociationID.USA);
    Season.EndOfSeasonMessaging(CountryAssociationID.USA, Game.instance.g_season.SeasonID);
    Season.ProcessLeaguePlayoffs(CountryAssociationID.USA);
    Awards.CalculateAnnualLeagueAwards(CountryAssociationID.USA);
  }

  private void RoundFinishRewardsForManagedClub(short roundLoser, Fixture fixture)
  {
    this.MLSRoundMoneyReward(roundLoser);
    int losingPrize = this.losingPrizeArray[(int) this.CurrentRound];
    if ((int) this.CurrentRound == this.RoundNames.Count - 1)
      this.messageManager.FinalQualificationMessage(fixture, this.MLSPlayoffsEndDate, losingPrize);
    else
      this.messageManager.MLSNextRoundMessage(fixture);
  }

  private void MLSRoundMoneyReward(short roundLoser)
  {
    if ((int) roundLoser != (int) Game.instance.CurrentManagedClubId)
      return;
    this.ApplyMoneyRewardsForMLSProgression((int) this.CurrentRound, false);
  }

  private void SetCupProgressValues()
  {
    if (!this.AreAllMatchesInCurrentMLSPlayoffTurnPlayed())
      return;
    ++this.CurrentTurnIx;
    if ((int) this.CurrentTurnIx < this.RoundTurnsDictionary[this.CurrentRound].turnList.Count)
      return;
    this.NextRoundSetup();
    if (this.CurrentRound != (byte) 1)
      return;
    this.messageManager.FirstRoundEndedMessage();
  }

  private void RemoveClubFromCup(short clubID)
  {
    if (!this.clubsInPlayoffsList.Contains((int) clubID))
      return;
    this.clubsInPlayoffsList.Remove((int) clubID);
  }

  private void SetLegOneScoreForNextFixture(Fixture fixture)
  {
    foreach (Fixture fixture1 in this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx + 1].Fixture)
    {
      if (fixture1.IsForSpecificTeam(fixture.HomeTeamID) || fixture1.IsForSpecificTeam(fixture.AwayTeamID))
        fixture1.setleg1Score((sbyte) fixture.homeScore, (sbyte) fixture.awayScore);
    }
  }

  private void NextRoundSetup()
  {
    byte ofLegsInNextRound = this.GetNumberOfLegsInNextRound();
    this.SetupNextRoundValues(ofLegsInNextRound);
    this.ArrangeNextRoundLegFixtures((int) ofLegsInNextRound);
  }

  private void SetupNextRoundValues(byte numberOfLegs)
  {
    ++this.CurrentRound;
    this.CurrentTurnIx = (byte) 0;
    List<Turn> turnList = new List<Turn>();
    for (int index = 0; index < (int) numberOfLegs; ++index)
    {
      DateTime dateTime = index == 0 ? Game.instance.CurrentDate : Game.instance.CurrentDate.AddDays(7.0);
      turnList.Add(new Turn() { Date = dateTime });
    }
    this.RoundTurnsDictionary.Add(this.CurrentRound, new TurnListWrapper()
    {
      turnList = turnList
    });
  }

  private byte GetNumberOfLegsInNextRound()
  {
    byte key = (byte) ((uint) this.CurrentRound + 1U);
    return this.LegsForRound.ContainsKey(key) ? this.LegsForRound[key] : (byte) 1;
  }

  private void ArrangeNextRoundLegFixtures(int numberOfLegs)
  {
    for (int index1 = 0; index1 < numberOfLegs; ++index1)
    {
      int clubIndexCounter = 0;
      DateTime currentRoundDate = this.GetNextRoundDate(index1);
      for (int index2 = 0; index2 < this.clubsInPlayoffsList.Count / 2; ++index2)
      {
        Fixture betweenTeamsForLeg = this.CreateFixtureBetweenTeamsForLeg(index1, clubIndexCounter, currentRoundDate);
        if (index2 % this.matchPerDayInterval == 0)
          currentRoundDate = currentRoundDate.AddDays(1.0);
        this.RoundTurnsDictionary[this.CurrentRound].turnList[index1].Fixture.Add(betweenTeamsForLeg);
        Game.instance.g_season.Schedule.AddCupFixture(betweenTeamsForLeg, betweenTeamsForLeg.Time);
        clubIndexCounter += 2;
      }
    }
  }

  private Fixture CreateFixtureBetweenTeamsForLeg(
    int legIx,
    int clubIndexCounter,
    DateTime currentRoundDate)
  {
    return legIx != 0 ? this.CreateFixtureForRound(currentRoundDate, (int) (short) this.clubsInPlayoffsList[clubIndexCounter + 1], (int) (short) this.clubsInPlayoffsList[clubIndexCounter]) : this.CreateFixtureForRound(currentRoundDate, (int) (short) this.clubsInPlayoffsList[clubIndexCounter], (int) (short) this.clubsInPlayoffsList[clubIndexCounter + 1]);
  }

  private DateTime GetNextRoundDate(int turnIndex)
  {
    DateTime currentDate = Game.instance.CurrentDate;
    DateTime dateTime;
    if (this.clubsInPlayoffsList.Count == 2)
    {
      dateTime = this.MLSPlayoffsEndDate;
    }
    else
    {
      int num = 7 - this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx].Fixture.Count / 2;
      dateTime = turnIndex == 0 ? currentDate.AddDays((double) num) : currentDate.AddDays((double) (num + 7));
    }
    return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 12, 0, 0);
  }

  private int GetStadiumIDForPlayoffsFixture(short homeClubID)
  {
    return this.clubsInPlayoffsList.Count == 2 ? this.GetBiggestStadiumForMLSFinal() : (int) Game.instance.g_ClubData[(int) homeClubID].StadiumDataId;
  }

  private bool AreAllMatchesInCurrentMLSPlayoffTurnPlayed()
  {
    bool flag = true;
    List<Fixture> fixture = this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx].Fixture;
    int numFixtures = this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx].NumFixtures;
    for (int index = 0; index < numFixtures; ++index)
    {
      if (!fixture[index].IsPlayed)
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  private bool IsRoundSecondLeg()
  {
    return this.LegsForRound[this.CurrentRound] > (byte) 1 && this.CurrentTurnIx == (byte) 1;
  }

  private int GetBiggestStadiumForMLSFinal()
  {
    int stadiumForMlsFinal = 0;
    int num = 0;
    foreach (int key in Game.instance.g_StadiumData.Keys)
    {
      if (StadiumData.GetCountryDataID(key) == CountryAssociationID.USA)
      {
        int size = StadiumData.GetSize(key);
        if (stadiumForMlsFinal == 0 || num < size)
        {
          stadiumForMlsFinal = key;
          num = size;
        }
      }
    }
    return stadiumForMlsFinal;
  }

  public bool DidTakePartInPlayoffs(short teamID)
  {
    if (this.topSevenEasternConferenceTeamsIDs.Count == 0 || this.topSevenWesternConferenceTeamsIDs.Count == 0)
    {
      this.topSevenEasternConferenceTeamsIDs = this.GetListOfTeamsFromConferenceRanking(LeagueConference.Eastern, 7);
      this.topSevenWesternConferenceTeamsIDs = this.GetListOfTeamsFromConferenceRanking(LeagueConference.Western, 7);
    }
    return this.topSevenEasternConferenceTeamsIDs.Contains((int) teamID) || this.topSevenWesternConferenceTeamsIDs.Contains((int) teamID);
  }

  private void ApplyMoneyRewardsForMLSProgression(int currentRound, bool isCompetitionWinner)
  {
    if (isCompetitionWinner)
      Economy.AwardSpecificMoneyReward(this.rewardMoneyPrize, "MLSWinner");
    else
      Economy.AwardSpecificMoneyReward(this.losingPrizeArray[currentRound], "MLSLoser");
  }

  public List<Fixture> GetLegsPlayedFixture(short homeID, short awayID)
  {
    List<Fixture> legsPlayedFixture = new List<Fixture>();
    for (int index = 0; index < 2 && index < this.RoundTurnsDictionary[this.CurrentRound].turnList.Count; ++index)
    {
      foreach (Fixture fixture in this.RoundTurnsDictionary[this.CurrentRound].turnList[index].Fixture)
      {
        if (fixture.IsForSpecificTeam(homeID) && fixture.IsForSpecificTeam(awayID))
          legsPlayedFixture.Add(fixture);
      }
    }
    return legsPlayedFixture;
  }

  public string GetNextRoundDate()
  {
    return this.RoundTurnsDictionary[this.CurrentRound].turnList[(int) this.CurrentTurnIx].Fixture[0].Time.AddDays(7.0).DateMonthAbbrv();
  }

  public void LoadMLSFixtureReferences()
  {
    this.RemovePreviousObseleteFixturehReferencesFromSchedule();
    this.LoadNewFixtureReferencesInSchedule();
  }

  private void RemovePreviousObseleteFixturehReferencesFromSchedule()
  {
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      for (int index = fixtureSet.Fixtures.Count - 1; index >= 0; --index)
      {
        Fixture fixture = fixtureSet.Fixtures[index];
        if (fixture.competitiontype == eCompetitionType.PromotionPlayoff && fixture.countryid == CountryAssociationID.USA && !fixture.IsPlayed)
          fixtureSet.Fixtures.Remove(fixture);
      }
    }
  }

  private void LoadNewFixtureReferencesInSchedule()
  {
    foreach (KeyValuePair<byte, TurnListWrapper> roundTurns in this.RoundTurnsDictionary)
    {
      foreach (Turn turn in roundTurns.Value.turnList)
      {
        foreach (Fixture fixture in turn.Fixture)
        {
          if (!fixture.IsPlayed)
            Game.instance.g_season.Schedule.AddCupFixture(fixture, fixture.Time);
        }
      }
    }
  }

  public List<FixtureScheduleInfo> GetPlaceholderFixtures()
  {
    List<FixtureScheduleInfo> placeholderFixtures = new List<FixtureScheduleInfo>();
    DateTime fixtureDateForTurn = this.MLSPlayoffsStartDate;
    for (int roundIndex = 0; roundIndex < this.GetNumberOfRounds(); ++roundIndex)
    {
      fixtureDateForTurn.AddDays(7.0);
      fixtureDateForTurn = !this.IsRoundArranged(roundIndex) ? this.InitialisePlaceholderFixturesForRound(fixtureDateForTurn, roundIndex, placeholderFixtures) : this.GetPlaceHolderIntialisationStartDate(fixtureDateForTurn, roundIndex);
    }
    return placeholderFixtures;
  }

  private DateTime InitialisePlaceholderFixturesForRound(
    DateTime fixtureDateForTurn,
    int roundIndex,
    List<FixtureScheduleInfo> placeholderFixtures)
  {
    string roundNameByIndex = this.GetRoundNameByIndex(roundIndex);
    fixtureDateForTurn = fixtureDateForTurn.AddDays(7.0);
    if (this.LegsForRound[(byte) roundIndex] > (byte) 1)
    {
      placeholderFixtures.Add(this.AssignPlaceHolderAsClubScheduleInfo(this.CreatePlaceHolderFixture(fixtureDateForTurn), roundNameByIndex));
      fixtureDateForTurn = fixtureDateForTurn.AddDays(7.0);
      placeholderFixtures.Add(this.AssignPlaceHolderAsClubScheduleInfo(this.CreatePlaceHolderFixture(fixtureDateForTurn), roundNameByIndex));
    }
    else
      placeholderFixtures.Add(this.AssignPlaceHolderAsClubScheduleInfo(this.CreatePlaceHolderFixture(fixtureDateForTurn), roundNameByIndex));
    return fixtureDateForTurn;
  }

  private DateTime GetPlaceHolderIntialisationStartDate(DateTime fixtureDateForTurn, int roundIndex)
  {
    return this.LegsForRound[(byte) roundIndex] > (byte) 1 ? fixtureDateForTurn.AddDays(14.0) : fixtureDateForTurn.AddDays(7.0);
  }

  private bool IsRoundArranged(int roundIndex) => this.RoundTurnsDictionary.Count > roundIndex;

  private FixtureScheduleInfo AssignPlaceHolderAsClubScheduleInfo(
    Fixture placeholderFixture,
    string competitionName)
  {
    return new FixtureScheduleInfo()
    {
      isPlaceholder = true,
      Date = placeholderFixture.Time,
      Fixture = placeholderFixture,
      CompetitionName = competitionName,
      CompetitionID = placeholderFixture.CompetitionID,
      Played = false,
      OpponentID = -1
    };
  }

  public int GetNumberOfRounds() => this.LegsForRound.Count;

  public string GetCurrentRoundName() => this.RoundNames[this.CurrentRound];

  public string GetRoundNameByIndex(int roundIndex)
  {
    return roundIndex < this.RoundNames.Count ? this.RoundNames[(byte) roundIndex] : "Unknown Round Index";
  }

  public string GetRoundName(int round)
  {
    return round >= this.RoundNames.Count || round < 0 ? "Unknown round" : this.RoundNames[(byte) round];
  }

  public string GetRoundNameOfFixture(Fixture fixture)
  {
    foreach (KeyValuePair<byte, TurnListWrapper> roundTurns in this.RoundTurnsDictionary)
    {
      foreach (Turn turn in roundTurns.Value.turnList)
      {
        if (turn.Fixture.Contains(fixture))
          return this.GetRoundNameByIndex((int) roundTurns.Key);
      }
    }
    return "unknown";
  }
}
