// Decompiled with JetBrains decompiler
// Type: Matchday
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using SMBotPlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
public class Matchday
{
  public static Action<Fixture> OnProcessPostMatch;

  public FlowPosition FlowPosition { get; set; }

  public int SaveSeed { get; set; }

  internal void UpdateAfterProcessFlowPos()
  {
    if (this.FlowPosition == FlowPosition.Off)
      this.FlowPosition = FlowPosition.Fixtures;
    if (this.FlowPosition != FlowPosition.Breakout)
      return;
    this.FlowPosition = FlowPosition.Off;
  }

  public bool IsInMatchDay
  {
    get
    {
      bool isInMatchDay;
      switch (this.FlowPosition)
      {
        case FlowPosition.Off:
          isInMatchDay = false;
          break;
        case FlowPosition.Fixtures:
          isInMatchDay = false;
          break;
        case FlowPosition.Tactics:
          isInMatchDay = false;
          break;
        default:
          isInMatchDay = true;
          break;
      }
      return isInMatchDay;
    }
  }

  public bool BuildUpProcess()
  {
    Fixture fixture = Game.instance.ClubHasUnplayedMatchOnDate();
    Matchday.CreatePreviewMatchMessageIfMatchToday();
    if (fixture != (Fixture) null)
    {
      global::UI.SwitchMode(GameMode.Club);
      EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.PreMatch);
    }
    return false;
  }

  private static void CreatePreviewMatchMessageIfMatchToday()
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.GetCurrentUserClubID());
    if (nextFixtureForTeam == null)
      return;
    double totalHours = (nextFixtureForTeam.fixture.Time - Game.instance.CurrentDate).TotalHours;
    if (totalHours < 0.0 || totalHours >= 12.0)
      return;
    Matchday.CreatePreviewMatchMessage(nextFixtureForTeam.fixture);
  }

  private static void CreatePreviewMatchMessage(Fixture nextFix)
  {
    short id = (int) nextFix.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? nextFix.AwayTeamID : nextFix.HomeTeamID;
    if (id == (short) -1)
      return;
    MessageManager.ScoutNextOpposition(nextFix, Game.instance.g_ClubData[(int) id].TeamFormation);
  }

  public bool Process()
  {
    switch (this.FlowPosition)
    {
      case FlowPosition.Off:
        if (Game.instance.g_season.Schedule.UnplayedMatchExistsForDisplay())
        {
          Fixture fixture = Game.instance.CustomerHasUnplayedMatchToday();
          bool fixtureNow = fixture != (Fixture) null && fixture.Time == Game.instance.CurrentDate;
          if (fixture != (Fixture) null && fixtureNow)
            Game.instance.g_matchday_nextfix = fixture;
          GameLoopController.Instance.PauseMatchDay(fixtureNow);
          return true;
        }
        Game.instance.g_season.Schedule.EnsureUpToDate();
        return false;
      case FlowPosition.Fixtures:
        if (App.instance.ui.g_currentscreen != 19)
        {
          GameLoopController.Instance.PauseGameLoopForMatchdayFixturesScreen();
          return true;
        }
        if (Game.instance.g_matchday_nextfix == (Fixture) null)
        {
          Fixture fixture = Game.instance.CustomerHasUnplayedMatchToday();
          if (fixture != (Fixture) null && fixture.Time == Game.instance.CurrentDate)
            Game.instance.g_matchday_nextfix = fixture;
        }
        if (Game.instance.g_matchday_nextfix != (Fixture) null)
        {
          if (Game.instance.g_matchday_nextfix.competitiontype == eCompetitionType.Friendly)
          {
            this.FlowPosition = FlowPosition.Tactics;
            this.Process();
            break;
          }
          this.FlowPosition = FlowPosition.Tactics;
          goto case FlowPosition.Tactics;
        }
        this.FlowPosition = FlowPosition.BringUptodate;
        this.Process();
        return true;
      case FlowPosition.Tactics:
        if (App.instance.matchdayBoost != null && App.instance.matchdayBoost.ReshowBoost && CustomerDataController.Instance.BoostsBalance > 0)
        {
          this.FlowPosition = Matchday.ProcessBoost();
          break;
        }
        Fixture fixture1 = Game.instance.CustomerHasUnplayedMatchToday();
        if (fixture1 != (Fixture) null && fixture1.Time == Game.instance.CurrentDate)
        {
          Game.instance.g_matchday_nextfix = fixture1;
          byte screenID = 14;
          if (Game.instance.g_matchday_nextfix != (Fixture) null)
            screenID = Game.instance.g_matchday_nextfix.IsClubMode ? (byte) 14 : (byte) 209;
          if (App.instance.ui.g_currentscreen != (int) screenID)
          {
            GameLoopController.Instance.PauseGameLoop((int) screenID);
            return true;
          }
          Matchday.TacticsValid tacticsResults = this.GetTacticsResults();
          if (tacticsResults.reason == "squad-number-not-set" && !tacticsResults.success && !App.instance.DEBUG_TOOLS_PROCESSING)
          {
            GameLoopController.Instance.PauseGameLoopForMatchdaySquadNumberModal();
            break;
          }
          if (tacticsResults.success || App.instance.DEBUG_TOOLS_PROCESSING)
          {
            this.FlowPosition = FlowPosition.MatchDay;
            if (Game.instance.CurrentManagedClub.MatchdayType != MatchdayType.EngineQuick)
            {
              if (App.instance.matchdayBoost == null | (App.instance.matchdayBoost != null && App.instance.matchdayBoost.ReshowBoost && CustomerDataController.Instance.BoostsBalance > 0))
              {
                this.FlowPosition = Matchday.ProcessBoost();
                break;
              }
              this.FlowPosition = FlowPosition.TypeSelectA;
              goto case FlowPosition.TypeSelectA;
            }
            goto case FlowPosition.TypeSelectA;
          }
          if (!App.instance.DEBUG_TOOLS_PROCESSING)
            Helpers.ShowToast(tacticsResults.reason);
          GameLoopController.Instance.PauseGameLoop((int) screenID);
          break;
        }
        this.FlowPosition = FlowPosition.BringUptodate;
        this.Process();
        return true;
      case FlowPosition.MatchDay:
        TacticsScreen tacticsScreen = global::UI.GetInstance().TacticsScreen;
        if (Game.instance.g_matchday_nextfix != (Fixture) null)
          tacticsScreen = Game.instance.g_matchday_nextfix.IsClubMode ? global::UI.GetInstance().TacticsScreen : global::UI.GetInstance().InternationalTacticsScreen;
        if ((UnityEngine.Object) tacticsScreen == (UnityEngine.Object) null && !App.instance.DEBUG_TOOLS_PROCESSING)
        {
          this.FlowPosition = FlowPosition.Tactics;
          goto case FlowPosition.Tactics;
        }
        this.FlowMatchDay();
        break;
      case FlowPosition.Play:
        Game.instance.g_bringUpToDate = false;
        if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick)
          return false;
        break;
      case FlowPosition.TypeSelectA:
        Matchday.RegrabFixture();
        short num = Game.instance.g_matchday_nextfix.IsInternationalMode ? (short) Game.CurrentUserManagedAssociation.AssociationID : Game.GetCurrentUserClubID();
        if (!this.GetTacticsResults().success && !App.instance.DEBUG_TOOLS_PROCESSING)
        {
          this.FlowPosition = FlowPosition.Tactics;
          goto case FlowPosition.Tactics;
        }
        if ((int) TacticsController.CurrentTeamID != (int) num && !App.instance.DEBUG_TOOLS_PROCESSING)
        {
          this.FlowPosition = FlowPosition.Tactics;
          goto case FlowPosition.Tactics;
        }
        if (App.instance.ui.g_currentscreen != 34)
        {
          Game.instance.EnsureCareerEntry();
          Game.instance.g_matchday_nextfix.PreFixture(Game.instance.CurrentDate);
          GameLoopController.Instance.PauseGameLoopForMatchdayPreviewScreen();
          return true;
        }
        this.SaveSeed = Game.instance.Random.GetSeed();
        Game.instance.g_fixtureTime = Game.instance.CurrentDate;
        this.FlowPosition = FlowPosition.MatchDay;
        goto case FlowPosition.MatchDay;
      case FlowPosition.BringUptodate:
        this.FlowBringUptodate();
        return true;
      case FlowPosition.Finish:
        this.FlowFinish();
        return true;
    }
    return true;
  }

  private Matchday.TacticsValid GetTacticsResults()
  {
    return Game.instance.g_matchday_nextfix.IsInternationalMode ? Matchday.ValidateTactics((short) Game.instance.CurrentManagedAssociationId, GameMode.International, Game.CurrentUserManagedAssociation.CurrentTactics.lineUp) : Matchday.ValidateTactics(Game.instance.CurrentManagedClubId, GameMode.Club, Game.instance.CurrentManagedClub.currentTactics.lineUp);
  }

  private void FlowMatchDay()
  {
    ImageController.GetInstance().ClearCachedImages();
    Game.instance.CurrentManagedClub.MatchdayType.ToString();
    Fixture fixture = Game.instance.CustomerHasUnplayedMatchToday();
    bool flag1 = fixture != (Fixture) null && fixture.Time == Game.instance.CurrentDate;
    if (fixture != (Fixture) null & flag1)
      Game.instance.g_matchday_nextfix = fixture;
    else if (fixture == (Fixture) null)
    {
      DebugSM.LogError("Matchday.Process(). Detected that the current game time is equal to or earlier than a fixtureset that has already been played out");
      Game.SetTodayFixtureSetToUnplayed((int) Game.instance.CurrentManagedClubId);
      fixture = Game.instance.CustomerHasUnplayedMatchToday();
      bool flag2 = fixture != (Fixture) null && fixture.Time == Game.instance.CurrentDate;
      if (fixture != (Fixture) null & flag2)
        Game.instance.g_matchday_nextfix = fixture;
      else
        this.FlowPosition = FlowPosition.BringUptodate;
    }
    if (this.FlowPosition != FlowPosition.MatchDay)
      return;
    CrashReportLogging.Log($"Loading {Game.instance.g_matchday_nextfix.CompetitionName} {Game.instance.g_matchday_nextfix.StageName} ({Game.instance.g_matchday_nextfix.competitiontype}) Match: {Game.instance.g_matchday_nextfix.GetHomeTeamName()} vs {Game.instance.g_matchday_nextfix.GetAwayTeamName()}");
    this.SaveSeed = Game.instance.Random.GetSeed();
    Game.instance.g_fixtureTime = Game.instance.CurrentDate;
    Matchday.SetLiveScoreDataForMatchDay(fixture);
    Game.instance.g_matchday_nextfix.PreFixture(Game.instance.CurrentDate);
    bool flag3 = true;
    if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick || !flag3)
    {
      EngineQuick.PlayFixture(Game.instance.g_matchday_nextfix, Game.instance.CurrentDate);
      if (SMBot.Instance == null)
        this.ProcessAfterMatchDay();
      else
        this.FlowPosition = FlowPosition.Play;
      ++App.instance.NumGamesPlayedThisSession;
    }
    else
      this.PlayFullMatchEngine();
  }

  private void FlowBringUptodate()
  {
    Game.instance.g_season.Schedule.BringUpToDate();
    Matchday.RunMissedFixtures();
    Game.instance.CurrentDate = Game.instance.CurrentDate.AddHours(2.0);
    this.FlowPosition = FlowPosition.Finish;
    Matchday.ScheduleNextMatchReminders();
    if (!(Game.instance.g_matchday_nextfix != (Fixture) null))
      return;
    Game.instance.g_matchday_nextfix = (Fixture) null;
    Matchday.CheckManagedPlayerAvailability((NextFixtureInfo) null);
  }

  private static void ScheduleNextMatchReminders()
  {
  }

  private void FlowFinish()
  {
    Game.instance.g_bringUpToDate = false;
    this.FlowPosition = FlowPosition.Breakout;
  }

  private static bool RegrabFixture()
  {
    Fixture fixture = Game.instance.CustomerHasUnplayedMatchToday();
    bool flag = fixture != (Fixture) null && fixture.Time == Game.instance.CurrentDate;
    if (fixture != (Fixture) null & flag)
      Game.instance.g_matchday_nextfix = fixture;
    return flag;
  }

  public static void InitLiveScores()
  {
    if (!Constants.LIVE_SCORES_ENABLED)
      return;
    App.instance.ClearLiveScores();
    if (!(Game.instance.g_matchday_nextfix != (Fixture) null))
      return;
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    if (gMatchdayNextfix.competitiontype == eCompetitionType.Continental)
    {
      if (Game.instance.g_competitions[Game.instance.g_matchday_nextfix.CompetitionID].Stage != CompetitionStage.GroupStage)
        return;
      Matchday.SetUpLiveTable(true);
    }
    else
    {
      if (gMatchdayNextfix.competitiontype != eCompetitionType.League)
        return;
      Matchday.SetUpLiveTable();
    }
  }

  private static void SetLiveScoreDataForMatchDay(Fixture fixture)
  {
    Game.instance.g_season.Schedule.UpdateUnplayedFixtureDate(fixture);
    Game.instance.g_season.Schedule.BringUpToDate();
    if (App.instance.g_LiveScores != null)
      App.instance.g_LiveScores = App.instance.g_LiveScores.OrderBy<LiveScoresOutput, int>((Func<LiveScoresOutput, int>) (value => value.eventTime)).ToList<LiveScoresOutput>();
    else
      App.instance.g_LiveScores = new List<LiveScoresOutput>();
  }

  private static FlowPosition ProcessBoost()
  {
    MatchdayBoost matchdayBoost;
    bool flag;
    if (object.Equals((object) App.instance.matchdayBoost, (object) null))
    {
      matchdayBoost = new MatchdayBoost();
      App.instance.matchdayBoost = matchdayBoost;
      flag = matchdayBoost.FillPlayerOptions();
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.GiveYouthAChance, out trait))
      {
        for (int index = 0; index < Game.instance.CurrentManagedClub.currentTactics.lineUp.Length; ++index)
        {
          PlayerData playerData = Game.playerData(Game.instance.CurrentManagedClub.currentTactics.lineUp[index]);
          if (playerData.IsYouthPlayer && !matchdayBoost.TryGetPlayer(playerData.Id, out MatchdayBoostPlayer _))
            matchdayBoost.AddPlayer(playerData, (byte) trait.CurrentLevelData.AffectAmount);
        }
      }
    }
    else
    {
      matchdayBoost = App.instance.matchdayBoost;
      flag = true;
    }
    if (!(matchdayBoost.MatchdayBoostingValid & flag))
      return FlowPosition.TypeSelectA;
    GameLoopController.Instance.PauseGameLoopForPreMatchBoostModal();
    return FlowPosition.Tactics;
  }

  private void PlayFullMatchEngine()
  {
    CrashReportLogging.LogToConsole("SM25-987 - Calling PlayFullMatchEngine");
    MatchDayLoaderSMSeries dayLoaderSmSeries = new MatchDayLoaderSMSeries();
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    FixtureInformation fixtureInfo = new FixtureInformation();
    FixtureInformation.TeamData teamData1;
    FixtureInformation.TeamData teamData2;
    if (gMatchdayNextfix.IsInternationalMode)
    {
      teamData1 = new InternationalMatchdayTeamFactory(Game.GetInternationalTeam((int) Game.instance.g_tm[0].teamID), Game.instance.g_tm[0]).Create(Game.instance.g_tm[0], gMatchdayNextfix);
      teamData2 = new InternationalMatchdayTeamFactory(Game.GetInternationalTeam((int) Game.instance.g_tm[1].teamID), Game.instance.g_tm[1]).Create(Game.instance.g_tm[1], gMatchdayNextfix);
    }
    else
    {
      teamData1 = new ClubMatchdayTeamFactory(Game.clubData(Game.instance.g_tm[0].teamID)).Create(Game.instance.g_tm[0], gMatchdayNextfix);
      teamData2 = new ClubMatchdayTeamFactory(Game.clubData(Game.instance.g_tm[1].teamID)).Create(Game.instance.g_tm[1], gMatchdayNextfix);
    }
    fixtureInfo.Data.isInternationalMode = gMatchdayNextfix.IsInternationalMode;
    fixtureInfo.SetTeam(teamData1, TeamID.HOME);
    fixtureInfo.SetTeam(teamData2, TeamID.AWAY);
    fixtureInfo.Data.stadium = StadiumData.GetName(gMatchdayNextfix.stadiumid);
    fixtureInfo.Data.capacity = StadiumData.GetSize(gMatchdayNextfix.stadiumid);
    fixtureInfo.Data.attendance = gMatchdayNextfix.attendance;
    dayLoaderSmSeries.RegisterMatchdayEvents();
    dayLoaderSmSeries.LoadMatchdayData(fixtureInfo, Game.instance.g_fixtureTime, Game.instance.Matchday.SaveSeed, teamData1, teamData2);
    this.TrackMatchStarted(gMatchdayNextfix);
    App.instance.ReturningFromMatchday = true;
    string name = SceneManager.GetActiveScene().name;
    if (!(name != "Match") || !(name != "MatchNight"))
      return;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) App.instance);
    DontDestroySingleton<SceneController>.Instance.LoadMatchScene();
  }

  private void TrackMatchStarted(Fixture fixture)
  {
    AnalyticsController.LogEvent("matchStart", new Dictionary<string, string>()
    {
      {
        "teamName",
        FirebaseEventParam.GetTeamNameParamValue()
      },
      {
        "gameMode",
        $"{FirebaseEventParam.GetGameModeParamValue()}-{fixture.competitiontype.ToString()}"
      },
      {
        "ratingDifference",
        fixture.GetMatchRatingDiffFromManagedClub().ToString()
      },
      {
        "gameType",
        FirebaseEventParam.GetGameTypeParamValue()
      }
    }, (SKAdNetworkController.Instance.IsAbleToTrack() ? 1 : 0) != 0);
  }

  public static void RunMissedFixtures()
  {
    Fixture fixture = Game.instance.CustomerHasUnplayedMatchToday();
    if (fixture != (Fixture) null && fixture.Time != DateTime.MinValue && fixture.Time <= Game.instance.CurrentDate.AddHours(2.0))
    {
      if (!(fixture.Time > Game.instance.CurrentDate.AddHours(1.0)))
        return;
      Game.instance.CurrentDate = Game.instance.CurrentDate.AddHours(1.0);
    }
    else
    {
      DateTime scheduleDateForDisplay = Game.instance.g_season.Schedule.UnplayedScheduleDateForDisplay;
      if (!(Game.instance.g_season.Schedule.UnplayedScheduleDateForDisplay != DateTime.MinValue) || !(Game.instance.CurrentDate.AddHours(2.0) >= Game.instance.g_season.Schedule.UnplayedScheduleDateForDisplay))
        return;
      Game.instance.CurrentDate = Game.instance.CurrentDate.AddHours(1.0);
      Game.instance.g_season.Schedule.BringUpToDate();
      Matchday.RunMissedFixtures();
    }
  }

  public static LiveTableOutput AddLiveTableRow(LiveTable row)
  {
    LiveTableOutput liveTableOutput = new LiveTableOutput()
    {
      clubID = row.clubID,
      clubName = row.clubName,
      StartPosition = row.StartPosition,
      StartingGD = row.goalDifference,
      leagueID = row.leagueID,
      played = row.played,
      startingPoints = row.points
    };
    liveTableOutput.currentPoints = liveTableOutput.startingPoints;
    liveTableOutput.currentPosition = liveTableOutput.StartPosition;
    liveTableOutput.currentGoalDifference = liveTableOutput.StartingGD;
    return liveTableOutput;
  }

  public static void SetUpLiveTable(bool groupStages = true)
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    Competition gCompetition = Game.instance.g_competitions[gMatchdayNextfix.CompetitionID];
    LiveTable row = new LiveTable();
    List<CupGroup> groups = gCompetition.Groups;
    int index1 = 0;
    for (int index2 = 0; index2 < gCompetition.NumClubs; ++index2)
    {
      for (int index3 = 0; index3 < groups[index1].NumClubs; ++index3)
      {
        int index4 = (int) groups[index1].ClubIndex[index3];
        row.clubID = groups[index1].TeamIDs[index4];
        if ((int) currentManagedClubId == (int) row.clubID)
          break;
      }
      if ((int) currentManagedClubId != (int) row.clubID)
        ++index1;
      else
        break;
    }
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    for (int index5 = 0; index5 < groups[index1].NumClubs; ++index5)
    {
      int index6 = (int) groups[index1].ClubIndex[index5];
      row.clubID = groups[index1].TeamIDs[index6];
      row.clubName = !gMatchdayNextfix.IsInternationalMode ? Club.GetName(row.clubID) : Game.GetInternationalTeam((int) row.clubID).Name;
      row.StartPosition = index5 + 1;
      if (groups[index1].GamesPlayed.Count != 0)
      {
        num1 = (int) groups[index1].GoalsFor[index6];
        num2 = (int) groups[index1].GoalsAgainst[index6];
        num3 = (int) groups[index1].GamesPlayed[index6];
        num4 = (int) groups[index1].GamesWon[index6] * 3 + (int) groups[index1].GamesDrawn[index6];
      }
      row.goalDifference = num1 - num2;
      row.played = num3;
      row.points = num4;
      App.instance.g_LiveTable.Add(Matchday.AddLiveTableRow(row));
    }
  }

  public static void SetUpLiveTable()
  {
    eLeagueDataId leagueDataId = Club.GetLeagueDataId(Game.instance.CurrentManagedClubId);
    LiveTable row = new LiveTable()
    {
      leagueID = leagueDataId
    };
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(leagueDataId);
    List<short> clubIdList = leagueFromSeason.ClubIdList;
    for (int index = 0; index < (int) leagueFromSeason.NumClubs; ++index)
    {
      row.StartPosition = index + 1;
      row.clubID = clubIdList[index];
      LeagueTableItem leagueTableItem = leagueFromSeason.LeagueTable.ItemForClub(row.clubID);
      row.clubName = Club.GetName(row.clubID);
      row.goalDifference = leagueTableItem.GoalDifference;
      row.played = (int) leagueTableItem.GamesPld;
      row.points = leagueTableItem.Points;
      App.instance.g_LiveTable.Add(Matchday.AddLiveTableRow(row));
    }
  }

  public static LiveScoresOutput AddEvent(LiveScores Event)
  {
    LiveScoresOutput liveScoresOutput = new LiveScoresOutput();
    liveScoresOutput.homeScore = Event.homeScore;
    liveScoresOutput.awayScore = Event.awayScore;
    liveScoresOutput.awayClubID = Event.awayClubID;
    liveScoresOutput.awayClubName = Event.awayClubName;
    liveScoresOutput.homeClubID = Event.homeClubID;
    liveScoresOutput.homeClubName = Event.homeClubName;
    liveScoresOutput.competitionID = Event.competitionID;
    liveScoresOutput.HomeEvent = Event.isAtHome;
    liveScoresOutput.redCard = Event.redCard;
    liveScoresOutput.goalEvent = Event.goalEvent;
    if (!liveScoresOutput.redCard)
    {
      liveScoresOutput.playerID = Event.playerID;
      liveScoresOutput.playerName = Event.playerName;
      liveScoresOutput.eventTime = Event.eventTime;
      liveScoresOutput.type = Event.type;
    }
    else
    {
      liveScoresOutput.playerID = Event.playerID;
      liveScoresOutput.playerName = Event.playerName;
      liveScoresOutput.eventTime = Event.eventTime;
      liveScoresOutput.cardTime = Event.cardTime;
    }
    return liveScoresOutput;
  }

  public static LiveScores SetTodaysFixturesLiveScores(Fixture fixture, Fixture playerNextFixture)
  {
    LiveScores Event = new LiveScores();
    if (fixture.CompetitionID == playerNextFixture.CompetitionID && fixture.competitiontype == playerNextFixture.competitiontype)
    {
      if (playerNextFixture.competitiontype == eCompetitionType.Friendly)
      {
        short currentUserClubId = Game.GetCurrentUserClubID();
        if (Club.GetLeagueDataId(currentUserClubId) != Club.GetLeagueDataId(fixture.HomeTeamID) && Club.GetLeagueDataId(currentUserClubId) != Club.GetLeagueDataId(fixture.AwayTeamID))
          return Event;
      }
      Event.homeClubID = fixture.HomeTeamID;
      Event.awayClubID = fixture.AwayTeamID;
      Event.homeClubName = fixture.GetHomeTeamName();
      Event.awayClubName = fixture.GetAwayTeamName();
      Event.competitionID = fixture.CompetitionID;
      fixture.red = fixture.red.OrderBy<FixtureEvent, int>((Func<FixtureEvent, int>) (x => x.time)).ToList<FixtureEvent>();
      for (int index1 = 0; index1 < fixture.red.Count; ++index1)
      {
        Event.redCard = true;
        Event.eventTime = fixture.red[index1].time;
        Event.cardTime = fixture.red[index1].time;
        Event.playerID = fixture.red[index1].playerid;
        PlayerData playerData = Game.playerData(Event.playerID);
        Event.playerName = playerData.ShortName;
        for (int index2 = 0; index2 < fixture.goal.Count; ++index2)
        {
          if (fixture.goal[index2].time < fixture.red[index1].time)
          {
            if ((int) Event.homeClubID == (int) Game.playerData(fixture.goal[index2].playerid).ClubId)
              ++Event.homeScore;
            else
              ++Event.awayScore;
          }
        }
        Event.goalEvent = false;
        Event.isAtHome = (int) Event.homeClubID == (int) playerData.ClubId;
        Matchday.AddToLiveScores(Matchday.AddEvent(Event));
      }
      Event.homeScore = 0;
      Event.awayScore = 0;
      fixture.goal.Sort((Comparison<Goal>) ((a, b) => a.time.CompareTo(b.time)));
      for (int index = 0; index < fixture.goal.Count; ++index)
      {
        Event.eventTime = fixture.goal[index].time;
        Event.playerID = fixture.goal[index].playerid;
        PlayerData playerData = Game.playerData(Event.playerID);
        Event.playerName = playerData.ShortName;
        Event.goalEvent = true;
        if ((int) Event.homeClubID == (int) playerData.ClubId)
        {
          ++Event.homeScore;
          Event.isAtHome = true;
        }
        else
        {
          ++Event.awayScore;
          Event.isAtHome = false;
        }
        Event.type = fixture.goal[index].type;
        Matchday.AddToLiveScores(Matchday.AddEvent(Event));
      }
      Matchday.AddToAllGames(Matchday.AddEvent(Event));
    }
    return Event;
  }

  private static void AddToLiveScores(LiveScoresOutput item) => App.instance.g_LiveScores.Add(item);

  private static void AddToAllGames(LiveScoresOutput item) => App.instance.g_allGames.Add(item);

  public void ProcessAfterMatchDay()
  {
    Save.saveInProgress = false;
    Game.instance.g_matchday_nextfix.PostMatch(Game.instance.CurrentDate);
    Game.instance.Random.SetSeed(this.SaveSeed);
    this.FlowPosition = FlowPosition.BringUptodate;
    Save.saveInProgress = false;
    ModalController.Instance().ShowMatchReportModal(Game.instance.g_matchday_nextfix, false);
    global::UI.GetInstance().ClearStack();
    TacticsController.IsMatchTactics = false;
    App.instance.matchdayBoost = (MatchdayBoost) null;
    if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick && !App.instance.DEBUG_TOOLS_PROCESSING)
    {
      global::UI.GetInstance().CheckForAndCreateScreenIfNeeded(34);
      GameObject screen = global::UI.screens[34];
      if ((UnityEngine.Object) screen != (UnityEngine.Object) null)
        screen.transform.Find("TopPanel/PlayMatch").GetComponent<Button>().interactable = true;
    }
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    Action<Fixture> processPostMatch = Matchday.OnProcessPostMatch;
    if (processPostMatch != null)
      processPostMatch(gMatchdayNextfix);
    short userTeamId = Game.instance.GetUserTeamId(gMatchdayNextfix);
    short usersClubID = userTeamId;
    short oppClubID = (int) gMatchdayNextfix.HomeTeamID != (int) userTeamId ? gMatchdayNextfix.HomeTeamID : gMatchdayNextfix.AwayTeamID;
    Fixture.FixtureResult fixtureResultForTeam = gMatchdayNextfix.GetFixtureResultForTeam(userTeamId);
    if (gMatchdayNextfix.IsCompetitiveFixture)
    {
      Matchday.MatchResult result = Matchday.MatchResult.Lose;
      switch (fixtureResultForTeam)
      {
        case Fixture.FixtureResult.Draw:
          result = Matchday.MatchResult.Draw;
          break;
        case Fixture.FixtureResult.Win:
          result = Matchday.MatchResult.Win;
          break;
      }
      Matchday.UpdateManagerProfile(usersClubID, oppClubID, result, gMatchdayNextfix);
    }
    if ((int) gMatchdayNextfix.HomeTeamID == (int) userTeamId && gMatchdayNextfix.stadiumid == Club.GetStadiumDataID(userTeamId))
    {
      if (gMatchdayNextfix.IsInternationalMode)
        Game.instance.ManagedInternationalTeamProfile.PlayedHomeMatch(gMatchdayNextfix);
      else
        Game.instance.ManagedClubProfile.PlayedHomeMatch(gMatchdayNextfix);
    }
    EventManager.Instance.Trigger<OnPostMatchEvent>(new OnPostMatchEvent(gMatchdayNextfix));
    UserManagerProfileController.ManagerXPController.UpdateManagerXP(Game.instance.g_matchday_nextfix);
  }

  private static void UpdateManagerProfile(
    short usersClubID,
    short oppClubID,
    Matchday.MatchResult result,
    Fixture fixture)
  {
    if (fixture.IsInternationalMode)
      Game.instance.ManagedInternationalTeamProfile.PostMatch(result, usersClubID, oppClubID);
    else
      Game.instance.ManagedClubProfile.PostMatch(result, usersClubID, oppClubID);
  }

  public static void AddFixtureClubMessages(Fixture fixture, DateTime fixturetime)
  {
    if (!(fixture != (Fixture) null) || !(fixturetime == DateTime.MinValue) && (Game.instance.CurrentDate - fixturetime).Days > 14)
      return;
    List<Message> messages = Game.instance.CurrentManagedClub.messages;
    int count = messages.Count;
    for (int index = 0; index < count; ++index)
    {
      if (messages[index].Type == eMessageType.MatchResultIn)
        return;
    }
    if (fixture.competitiontype != eCompetitionType.League)
      return;
    int index1 = 0;
    int index2 = 1;
    if ((int) fixture.AwayTeamID == (int) Game.instance.CurrentManagedClubId)
    {
      index1 = 1;
      index2 = 0;
    }
    int leaguePosition1 = LeagueList.GetLeaguePosition(fixture.TeamID(index1));
    int leaguePosition2 = LeagueList.GetLeaguePosition(fixture.TeamID(index2));
    if (Math.Abs(leaguePosition1 - leaguePosition2) <= 7)
      return;
    if (leaguePosition1 < leaguePosition2 && (int) fixture.score[index1] < (int) fixture.score[index2])
    {
      MessageManager.BoardUnhappyWithResult(fixture);
    }
    else
    {
      if (leaguePosition1 <= leaguePosition2 || (int) fixture.score[index1] <= (int) fixture.score[index2])
        return;
      MessageManager.BoardHappyWithResult(fixture);
    }
  }

  public static Matchday.TacticsValid ValidateTactics(short teamID, GameMode mode, int[] lineUp)
  {
    bool flag1 = true;
    string str = "";
    bool flag2 = false;
    eCompetitionType competitionType = eCompetitionType.None;
    CompetitionID competitionID = CompetitionID.None;
    if (Game.instance.managedClub.Length != 0)
    {
      NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(teamID, mode);
      if (nextFixtureForTeam != null)
      {
        competitionType = nextFixtureForTeam.fixture.competitiontype;
        competitionID = nextFixtureForTeam.fixture.CompetitionID;
      }
    }
    for (int index = 0; index < lineUp.Length; ++index)
    {
      PlayerData playerData = Game.playerData(lineUp[index]);
      if (!playerData.IsRetired)
      {
        if (playerData.SquadNo == (byte) 0 && mode != GameMode.International)
          flag2 = true;
        bool flag3 = mode == GameMode.Club && playerData.IsOnInternationalDuty;
        if (((playerData.IsInjured ? 1 : (mode != GameMode.Club ? 0 : (playerData.IsAbsentFromSquad ? 1 : 0))) | (flag3 ? 1 : 0)) != 0 || playerData.IsSuspended(playerData.AssociationID, competitionType, competitionID))
        {
          flag1 = false;
          str = Translation.GetText("tact-submit-unavailable-err");
          break;
        }
      }
      else
      {
        TacticsController.Instance?.AutoPickTeam();
        flag1 = false;
        str = Translation.GetText("invalid-lineup");
        break;
      }
    }
    if (flag2)
    {
      str = "squad-number-not-set";
      flag1 = false;
    }
    return new Matchday.TacticsValid()
    {
      success = flag1,
      reason = str
    };
  }

  public static void CheckManagedPlayerAvailability(NextFixtureInfo nextFix)
  {
    PlayerSquad players = Club.GetPlayers(Game.instance.CurrentManagedClubId);
    int count = players.Count;
    int num1 = 0;
    int num2 = 0;
    eCompetitionType competitionType = eCompetitionType.None;
    CompetitionID competitionID = CompetitionID.None;
    if (nextFix != null)
    {
      competitionType = nextFix.fixture.competitiontype;
      competitionID = nextFix.fixture.CompetitionID;
    }
    for (int key = 0; key < count; ++key)
    {
      PlayerData playerData = players[key];
      bool flag = true;
      if (playerData.IsInjured || playerData.IsAbsentFromSquad || playerData.IsOnInternationalDuty)
        flag = false;
      else if (nextFix != null && playerData.IsSuspended(Game.instance.CurrentManagedClub.AssociationID, competitionType, competitionID))
        flag = false;
      if (flag)
      {
        if (playerData.IsGoalKeeper)
          ++num2;
        else
          ++num1;
      }
    }
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((Game.instance.Seed + Game.instance.CurrentDate.GetEpochSeconds()) % 32768 /*0x8000*/);
    bool flag1;
    for (flag1 = true; flag1 && num2 == 0; ++num2)
      flag1 = PlayerRespawnController.GiveRespawnToManagedClub(Game.instance.CurrentManagedClubId, 1) > 0;
    for (; flag1 && num1 < 18; ++num1)
    {
      do
        ;
      while (Player.GetRandomPosition() == 1);
      flag1 = PlayerRespawnController.GiveRespawnToManagedClub(Game.instance.CurrentManagedClubId) > 0;
    }
    Game.instance.Random.SetSeed(seed);
  }

  public static string GetMatchOutcome(
    int homeScore,
    int awayScore,
    int homePenScore,
    int awayPenScore,
    int homeAway)
  {
    return homeScore <= awayScore ? (awayScore <= homeScore ? (homePenScore <= 0 && awayPenScore <= 0 || homePenScore <= awayPenScore ? (homePenScore <= 0 && awayPenScore <= 0 || homePenScore >= awayPenScore ? "d" : (homeAway != 0 ? "wp" : "lp")) : (homeAway != 0 ? "lp" : "wp")) : (homeAway != 0 ? "w" : "l")) : (homeAway != 0 ? "l" : "w");
  }

  internal enum MatchResult
  {
    Win,
    Lose,
    Draw,
  }

  public class TacticsValid
  {
    public bool success;
    public string reason;
  }
}
