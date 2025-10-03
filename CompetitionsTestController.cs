// Decompiled with JetBrains decompiler
// Type: CompetitionsTestController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

#nullable disable
public class CompetitionsTestController : MonoBehaviour
{
  public TextMeshProUGUI instructionsText;
  public TextMeshProUGUI outputText;
  public GameObject scrollView;
  private const string LogFilter = "CompetitionTesting.";
  private List<eLeagueDataId> europeLeagues = new List<eLeagueDataId>()
  {
    eLeagueDataId.BEL_FIRST_DIVISION_A,
    eLeagueDataId.CRO_1_HNL,
    eLeagueDataId.CZE_1_LIGA,
    eLeagueDataId.DEN_SUPERLIGA,
    eLeagueDataId.ENG_PREMIER_LEAGUE,
    eLeagueDataId.ENG_CHAMPIONSHIP,
    eLeagueDataId.ENG_LEAGUE_ONE,
    eLeagueDataId.ENG_LEAGUE_TWO,
    eLeagueDataId.ENG_NATIONAL_LEAGUE,
    eLeagueDataId.FRA_LIGUE_1,
    eLeagueDataId.FRA_LIGUE_2,
    eLeagueDataId.FRA_NATIONAL,
    eLeagueDataId.GER_BUNDESLIGA,
    eLeagueDataId.GER_2_BUNDESLIGA,
    eLeagueDataId.GER_3_LIGA,
    eLeagueDataId.GRE_SUPERLEAGUE,
    eLeagueDataId.ITA_SERIE_A,
    eLeagueDataId.ITA_SERIE_B,
    eLeagueDataId.NED_EREDIVISIE,
    eLeagueDataId.NED_EERSTE_DIVISIE,
    eLeagueDataId.NOR_ELITESERIEN,
    eLeagueDataId.POL_EKSTRAKLASA,
    eLeagueDataId.POR_PRIMEIRA_LIGA,
    eLeagueDataId.POR_SEGUNDA_LIGA,
    eLeagueDataId.IRL_LG1,
    eLeagueDataId.ROM_LIGA_I,
    eLeagueDataId.RUS_PREMIER_LIGA,
    eLeagueDataId.SCO_PREMIERSHIP,
    eLeagueDataId.SCO_CHAMPIONSHIP,
    eLeagueDataId.SCO_LEAGUE_ONE,
    eLeagueDataId.SCO_LEAGUE_TWO,
    eLeagueDataId.SCG_SUPERLIGA,
    eLeagueDataId.SPA_LA_LIGA,
    eLeagueDataId.SPA_LA_LIGA_2,
    eLeagueDataId.SWE_ALLSVENSKAN,
    eLeagueDataId.SUI_SUPER_LEAGUE,
    eLeagueDataId.TUR_SUPER_LIG,
    eLeagueDataId.TUR_1_LIG,
    eLeagueDataId.UKR_PREMIER_LIHA,
    eLeagueDataId.IRL_LG2
  };

  public void Start()
  {
    UnityEngine.Debug.LogError((object) "Ensure that COMPETITION_TESTING scripting symbol is active first!");
  }

  private void TestIfClashesBetweenClubFixturesAndInternationalFixtures()
  {
    foreach (DateTime dateTime in this.GetAllMatchdaysForAllInternationalCompetitionsThisYearAndNextYear(2024).Intersect<DateTime>((IEnumerable<DateTime>) this.GetAllClubModeFixtureDates()).ToList<DateTime>())
      this.LogError("Clash between international on date: " + dateTime.ToShortDateString());
  }

  private void LogLeagueFixtures(eLeagueDataId leagueID)
  {
    foreach (Fixture fixture in this.GetFixturesForLeague(leagueID))
      this.DebugLogFixture(fixture);
  }

  private void TestReschedulingForAddingContinentalFixtures()
  {
    List<Fixture> list = this.GetAllFixtures().Where<Fixture>((Func<Fixture, bool>) (x => x.competitiontype == eCompetitionType.League)).ToList<Fixture>();
    int index = new System.Random().Next(0, list.Count - 1);
    Fixture fixture1 = list[index];
    Fixture fixture2 = new Fixture();
    short homeTeamId = fixture1.HomeTeamID;
    short awayTeamID = (short) ((int) fixture1.HomeTeamID + 1);
    fixture2.SetTeamsAndStadium(homeTeamId, awayTeamID);
    fixture2.competitiontype = eCompetitionType.Continental;
    fixture2.CompetitionID = CompetitionID.UefaEuropaLeague;
    fixture2.stadiumid = Club.GetStadiumDataID(fixture2.HomeTeamID);
    fixture2.Time = fixture1.Time;
    Game.instance.g_season.Schedule.AddCupFixture(fixture2, fixture2.Time);
  }

  private void PopulateEuropeanLeagueFixtures()
  {
    foreach (eLeagueDataId europeLeague in this.europeLeagues)
      ChosenLeague.GetOrCreateChosenLeague(europeLeague).InitialiseWithScheduleDatasource();
    new ValidateGameState().ValidateFixtures();
  }

  private void TestChampionsLeagueFirstSeason()
  {
    Competition championsLeague = this.CreateChampionsLeague(true, "2023/2024");
    this.TestSetupIsValid(championsLeague);
    this.TestQualificationFixturesForChampionsLeague(championsLeague);
    this.TestDrawingOfSecondQualificationRoundForChampionsLeague(championsLeague);
    this.TestLeaguePhase(championsLeague);
    this.TestDrawPlayOffRoundPostLeaguePhase(championsLeague);
  }

  private void TestChampionsLeagueSecondSeason()
  {
    Competition championsLeague = this.CreateChampionsLeague(false, "2024/2025");
    this.TestSetupIsValid(championsLeague);
    this.TestQualificationFixturesForChampionsLeague(championsLeague);
    this.TestDrawingOfSecondQualificationRoundForChampionsLeague(championsLeague);
    this.TestLeaguePhase(championsLeague);
    this.TestDrawPlayOffRoundPostLeaguePhase(championsLeague);
    Competition.DrawNextRound(championsLeague.ID, 1);
  }

  private void TestEuropaLeagueSecondSeason()
  {
    this.TestSetupIsValid(this.CreateEuropaLeague(false, "2024/2025"));
  }

  public Competition CreateChampionsLeague(bool firstSeason, string seasonID)
  {
    this.AddLastYearWinnersIfFutureSeason(firstSeason, seasonID);
    Competition gCompetition = Game.instance.g_competitions[CompetitionID.UefaChampionsLeague];
    gCompetition.UseDatapackData = firstSeason;
    this.ResetIfFutureSeason(gCompetition);
    gCompetition.ReadContinentalStructure();
    gCompetition.SeasonID = seasonID;
    gCompetition.PopulateLeaguePhaseClubsForChampionsLeague();
    gCompetition.PopulateQualifiersForChampionsLeague();
    gCompetition.CreateQualifierRoundsForEuropeanContinentalCompetition();
    return gCompetition;
  }

  public Competition CreateEuropaLeague(bool firstSeason, string seasonID)
  {
    this.AddLastYearWinnersIfFutureSeason(firstSeason, seasonID);
    Competition gCompetition = Game.instance.g_competitions[CompetitionID.UefaEuropaLeague];
    gCompetition.UseDatapackData = firstSeason;
    this.ResetIfFutureSeason(gCompetition);
    gCompetition.ReadContinentalStructure();
    gCompetition.SeasonID = seasonID;
    gCompetition.PopulateLeaguePhaseClubsForEuropaLeague();
    return gCompetition;
  }

  private void AddLastYearWinnersIfFutureSeason(bool firstSeason, string seasonID)
  {
    if (firstSeason)
      return;
    Competition gCompetition1 = Game.instance.g_competitions[CompetitionID.UefaChampionsLeague];
    gCompetition1.SeasonID = seasonID;
    ContinentalSeasonLogDictionary seasonLogDictionary1 = new ContinentalSeasonLogDictionary();
    seasonLogDictionary1.Add("2023/2024", gCompetition1.GetClubFromLastYearsLeaguePosition(CountryAssociationID.England, 1));
    Game.instance.g_continental_seasonlog[(int) gCompetition1.ID] = seasonLogDictionary1;
    Competition gCompetition2 = Game.instance.g_competitions[CompetitionID.UefaEuropaLeague];
    gCompetition2.SeasonID = seasonID;
    ContinentalSeasonLogDictionary seasonLogDictionary2 = new ContinentalSeasonLogDictionary();
    seasonLogDictionary2.Add("2023/2024", gCompetition2.GetClubFromLastYearsLeaguePosition(CountryAssociationID.England, 11));
    Game.instance.g_continental_seasonlog[(int) gCompetition2.ID] = seasonLogDictionary2;
    Competition gCompetition3 = Game.instance.g_competitions[CompetitionID.UefaConferenceLeague];
    gCompetition3.SeasonID = seasonID;
    ContinentalSeasonLogDictionary seasonLogDictionary3 = new ContinentalSeasonLogDictionary();
    seasonLogDictionary3.Add("2023/2024", gCompetition3.GetClubFromLastYearsLeaguePosition(CountryAssociationID.Portugal, 6));
    Game.instance.g_continental_seasonlog[(int) gCompetition3.ID] = seasonLogDictionary3;
  }

  private void TestSetupIsValid(Competition competition)
  {
    string message = string.Empty;
    for (int index = 0; index < competition.ClubIDs.Count; ++index)
    {
      short clubId = competition.ClubIDs[index];
      string name = Club.GetName(clubId);
      message = $"{message}\n[{index.ToString()}]. {name}({clubId.ToString()})";
    }
    this.Log(message);
  }

  private void TestQualificationFixturesForChampionsLeague(Competition competition)
  {
    this.LogTest("TestQualificationFixtureForChampionsLeague");
    int num = 0;
    for (int index = 0; index < Game.instance.g_season.Schedule.schedule.List.Count; ++index)
    {
      FixtureSet set = Game.instance.g_season.Schedule.schedule.List[index];
      num += this.PlayFixtureSetFixturesForCompetition(set, competition, CompetitionStage.Qualifiers);
    }
    this.Log("Matches played: " + num.ToString());
    this.Log("Stage: " + competition.Stage.ToString());
  }

  private void TestDrawingOfSecondQualificationRoundForChampionsLeague(Competition competition)
  {
    this.LogTest(nameof (TestDrawingOfSecondQualificationRoundForChampionsLeague));
    competition.DrawSecondQualificationRound();
    int num = 0;
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    for (int index = 0; index < count; ++index)
    {
      FixtureSet set = Game.instance.g_season.Schedule.schedule.List[index];
      num += this.PlayFixtureSetFixturesForCompetition(set, competition, CompetitionStage.QualifierPlayOffs);
    }
    this.Log("Matches played: " + num.ToString());
    this.Log("Stage: " + competition.Stage.ToString());
  }

  private void TestLeaguePhase(Competition competition)
  {
    this.LogTest(nameof (TestLeaguePhase));
    this.Log("League Phase clubs count: " + competition.ClubIDs.Count.ToString());
    int num1 = 0;
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    for (int index = 0; index < count; ++index)
    {
      FixtureSet set = Game.instance.g_season.Schedule.schedule.List[index];
      num1 += this.PlayFixtureSetFixturesForCompetition(set, competition, CompetitionStage.LeaguePhase);
    }
    this.Log("League Phase Matches played: " + num1.ToString());
    List<Fixture> leaguePhaseFixtures = this.GetLeaguePhaseFixtures(competition);
    int num2 = 0;
    foreach (Fixture fixture in leaguePhaseFixtures)
    {
      if (Club.GetAssociationID(fixture.HomeTeamID) == Club.GetAssociationID(fixture.AwayTeamID))
        ++num2;
    }
    this.Log("Country clashes found in the league phase was: " + num2.ToString());
    foreach (short clubId in competition.ClubIDs)
    {
      short clubID = clubId;
      leaguePhaseFixtures.Where<Fixture>((Func<Fixture, bool>) (x => (int) x.HomeTeamID == (int) clubID || (int) x.AwayTeamID == (int) clubID)).ToList<Fixture>();
      List<Fixture> list1 = leaguePhaseFixtures.Where<Fixture>((Func<Fixture, bool>) (x => (int) x.HomeTeamID == (int) clubID)).ToList<Fixture>();
      List<Fixture> list2 = leaguePhaseFixtures.Where<Fixture>((Func<Fixture, bool>) (x => (int) x.AwayTeamID == (int) clubID)).ToList<Fixture>();
      list1.Select<Fixture, short>((Func<Fixture, short>) (x => x.AwayTeamID)).ToList<short>().AddRange((IEnumerable<short>) list2.Select<Fixture, short>((Func<Fixture, short>) (x => x.HomeTeamID)).ToList<short>());
    }
    List<TeamStatistic> list = competition.LeaguePhase.TeamStatistics.Values.ToList<TeamStatistic>().OrderByDescending<TeamStatistic, short>((Func<TeamStatistic, short>) (x => x.Points)).ThenByDescending<TeamStatistic, short>((Func<TeamStatistic, short>) (x => x.GamesWon)).ToList<TeamStatistic>();
    string message = "League Phase standings\n";
    for (int index = 0; index < list.Count; ++index)
    {
      TeamStatistic teamStatistic = list[index];
      message += $"\n[{index + 1}] {Club.GetName(teamStatistic.TeamID)}. PTS:{teamStatistic.Points}, W:{teamStatistic.GamesWon}, L:{teamStatistic.GamesLost}, D:{teamStatistic.GamesDrawn}";
    }
    this.Log(message);
  }

  private void TestDrawPlayOffRoundPostLeaguePhase(Competition competition)
  {
    competition.DrawPlayOffRoundPostLeaguePhase();
    this.LogTest(nameof (TestDrawPlayOffRoundPostLeaguePhase));
    this.Log("Knockout Playoff clubs count: " + competition.Cup.InCup.Count.ToString());
    int num = 0;
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    for (int index = 0; index < count; ++index)
    {
      FixtureSet set = Game.instance.g_season.Schedule.schedule.List[index];
      num += this.PlayFixtureSetFixturesForCompetition(set, competition, CompetitionStage.PostLeaguePhasePlayoffs);
    }
    this.Log("Knockout Phase Matches played: " + num.ToString());
  }

  private void TestClashesBetweenAllLeagueAndContinentalFixtures()
  {
    this.LogTest(nameof (TestClashesBetweenAllLeagueAndContinentalFixtures));
    foreach (eLeagueDataId europeLeague in this.europeLeagues)
      this.TestClashesBetweenLeagueAndContinentalFixtures(europeLeague);
  }

  private void TestClashesBetweenLeagueAndContinentalFixtures(eLeagueDataId leagueID)
  {
    List<DateTime> continentalFixtureDates = this.GetAllContinentalFixtureDates();
    List<Fixture> fixturesForLeague = this.GetFixturesForLeague(leagueID);
    foreach (DateTime dateTime1 in continentalFixtureDates)
    {
      DateTime continentalDate = dateTime1;
      int num = fixturesForLeague.Where<Fixture>((Func<Fixture, bool>) (x =>
      {
        DateTime dateTime2 = x.Time;
        dateTime2 = dateTime2.Date;
        return dateTime2.Equals(continentalDate);
      })).Count<Fixture>();
      if (num > 0)
        this.LogError($"Clash between League {(int) leagueID} and continental competitions. Date: {continentalDate.ToShortDateString()}. League Fixtures count: {num}");
    }
  }

  private List<Fixture> GetLeaguePhaseFixtures(Competition competition)
  {
    List<Fixture> leaguePhaseFixtures = new List<Fixture>();
    List<Turn> list = competition.LeaguePhase.Turns.Values.ToList<Turn>();
    for (int index = 0; index < list.Count; ++index)
    {
      foreach (Fixture fixture in list[index].Fixture)
        leaguePhaseFixtures.Add(fixture);
    }
    return leaguePhaseFixtures;
  }

  private List<Fixture> GetAllFixtures()
  {
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    List<Fixture> allFixtures = new List<Fixture>();
    for (int index = 0; index < count; ++index)
    {
      FixtureSet fixtureSet = Game.instance.g_season.Schedule.schedule.List[index];
      allFixtures.AddRange((IEnumerable<Fixture>) fixtureSet.Fixtures);
    }
    return allFixtures;
  }

  private List<DateTime> GetAllContinentalFixtureDates()
  {
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    List<DateTime> continentalFixtureDates = new List<DateTime>();
    for (int index = 0; index < count; ++index)
    {
      FixtureSet fixtureSet = Game.instance.g_season.Schedule.schedule.List[index];
      if (fixtureSet.Fixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.competitiontype == eCompetitionType.Continental)).Count<Fixture>() > 0)
        continentalFixtureDates.Add(fixtureSet.Date.Date);
    }
    return continentalFixtureDates;
  }

  private List<DateTime> GetAllClubModeFixtureDates()
  {
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    List<DateTime> modeFixtureDates = new List<DateTime>();
    for (int index = 0; index < count; ++index)
    {
      FixtureSet fixtureSet = Game.instance.g_season.Schedule.schedule.List[index];
      if (fixtureSet.Fixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.IsClubMode)).Count<Fixture>() > 0)
        modeFixtureDates.Add(fixtureSet.Date.Date);
    }
    return modeFixtureDates;
  }

  private List<Fixture> GetFixturesForLeague(eLeagueDataId leagueID)
  {
    int count = Game.instance.g_season.Schedule.schedule.List.Count;
    List<Fixture> fixturesForLeague = new List<Fixture>();
    for (int index = 0; index < count; ++index)
    {
      FixtureSet fixtureSet = Game.instance.g_season.Schedule.schedule.List[index];
      fixturesForLeague.AddRange(fixtureSet.Fixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.CompetitionID == (CompetitionID) leagueID && x.competitiontype == eCompetitionType.League)));
    }
    return fixturesForLeague;
  }

  private int PlayFixtureSetFixturesForCompetition(
    FixtureSet set,
    Competition competition,
    CompetitionStage stage)
  {
    int num = 0;
    foreach (Fixture fixture in set.Fixtures)
    {
      if (fixture.competitiontype == eCompetitionType.Continental && fixture.CompetitionID == competition.ID && !fixture.isPlayed && competition.Stage == stage)
      {
        fixture.PreFixture(set.Date);
        EngineQuick.PlayFixture(fixture, set.Date);
        fixture.PostMatch(set.Date);
        this.DebugLogFixture(fixture);
        ++num;
      }
    }
    return num;
  }

  private void ResetIfFutureSeason(Competition competition)
  {
    if (competition.UseDatapackData)
      return;
    competition.Reset();
  }

  private List<DateTime> GetAllMatchdaysForAllInternationalCompetitionsThisYearAndNextYear(
    int yearOfCompetition)
  {
    List<DateTime> thisYearAndNextYear = new List<DateTime>();
    for (int index = 0; index < 2; ++index)
    {
      thisYearAndNextYear.AddRange((IEnumerable<DateTime>) this.GetAllMatchdaysForInternationalCompetition("worldcup", yearOfCompetition));
      thisYearAndNextYear.AddRange((IEnumerable<DateTime>) this.GetAllMatchdaysForInternationalCompetition("euros", yearOfCompetition));
      ++yearOfCompetition;
    }
    return thisYearAndNextYear;
  }

  private List<DateTime> GetAllMatchdaysForInternationalCompetition(
    string sourceFilename,
    int yearOfCompetition)
  {
    List<DateTime> internationalCompetition = new List<DateTime>();
    InternationalConfig internationalConfig = new InternationalConfig(sourceFilename);
    DateTime dateTime1 = new DateTime(yearOfCompetition, internationalConfig.Data.Config.StartMonth, internationalConfig.Data.Config.TargetStartDay);
    foreach (InternationalConfig.Turn turn in internationalConfig.Data.Turns)
    {
      DateTime dateTime2 = dateTime1.AddDays((double) turn.DayOfTournament);
      internationalCompetition.Add(dateTime2);
      this.Log($"{sourceFilename} matchday: {turn.DayOfTournament.ToString()}, date: {dateTime2.ToShortDateString()}");
    }
    return internationalCompetition;
  }

  private void Log(string message) => UnityEngine.Debug.Log((object) ("CompetitionTesting. " + message));

  private void LogError(string message)
  {
    UnityEngine.Debug.LogError((object) ("CompetitionTesting. Error. " + message));
  }

  private void LogTest(string testName)
  {
    UnityEngine.Debug.Log((object) $"<color=#00FF00>CompetitionTesting. Running test: {testName}</color>");
  }

  private void DebugLogFixture(Fixture fixture)
  {
    this.Log($"{fixture.GetHomeTeamName()}({fixture.HomeTeamID}) v {fixture.GetAwayTeamName()}({fixture.AwayTeamID}), Date:{fixture.Time.ToShortDateString()}, competitionType:{fixture.competitiontype}, competitionID:{fixture.CompetitionID}. Score:{fixture.homeActualScore}-{fixture.awayActualScore}");
  }

  public void OnEnable()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogCallback);
  }

  public void OnDisable()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.LogCallback);
  }

  private void LogCallback(string logString, string stackTrace, LogType type)
  {
    if (!logString.Contains("CompetitionTesting."))
      return;
    logString = logString.Replace("CompetitionTesting.", string.Empty);
    TextMeshProUGUI outputText = this.outputText;
    outputText.text = $"{outputText.text}\n{logString}";
  }

  private bool HasDuplicates(List<short> numbers)
  {
    HashSet<short> shortSet = new HashSet<short>();
    foreach (short number in numbers)
    {
      if (shortSet.Contains(number))
        return true;
      shortSet.Add(number);
    }
    return false;
  }
}
