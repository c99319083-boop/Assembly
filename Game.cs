// Decompiled with JetBrains decompiler
// Type: Game
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cysharp.Threading.Tasks;
using Game_Logic.Competition;
using ManagerCreation;
using ME;
using SMSeries.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
public class Game : MonoBehaviour
{
  public static Game instance;
  public static readonly DateTime GameStartDate = new DateTime(2025, 7, 1);
  public const byte TransfersProcessedHourOfDay = 9;
  private const byte CupDrawHourOfDay = 12;
  private const byte ContinentalCupDrawHourOfDay = 20;
  private const int MaxHoursToProgress = 72;
  private const int JobOfferPercentage = 60;

  public void Awake()
  {
    if (Constants.isGameLoading)
      return;
    if ((UnityEngine.Object) Game.instance == (UnityEngine.Object) null)
    {
      Game.instance = this;
    }
    else
    {
      if (!((UnityEngine.Object) Game.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  internal void CheckForTicketPriceError()
  {
    if (this.CurrentManagedClub.TicketPrice > 1)
      return;
    this.CurrentManagedClub.TicketPrice = Economy.CalcClubTicketPrice(Game.CurrentUserClubData);
  }

  public async Task BringSeasonsUpToDate()
  {
    float loadingProgress = 0.0f;
    DateTime currentdate = this.CurrentDate;
    int currentMonth = currentdate.Month;
    currentdate = currentdate.AddHours(-2.0);
    List<CountryAssociationID> assocsToInitialise = new List<CountryAssociationID>();
    int count = this.ChosenCountries.Count;
    for (int index = 0; index < count; ++index)
    {
      CountryAssociationID chosenCountry = this.ChosenCountries[index];
      LeagueData topDivision = Game.instance.g_association[chosenCountry].GetTopDivision();
      if (topDivision != null)
      {
        byte seasonOneStart = topDivision.SeasonOneStart;
        int seasonOneEnd = (int) topDivision.SeasonOneEnd;
        if (currentMonth == (int) seasonOneStart)
          assocsToInitialise.Add(chosenCountry);
      }
    }
    int assocsToInitialiseLength = assocsToInitialise.Count;
    UniTask uniTask;
    if (assocsToInitialiseLength > 0)
    {
      global::UI.GetInstance().loadingScreen.DisplayProgress(Translation.GetText("processing-newseason"));
      LoadingProgress.Report(loadingProgress, Translation.GetText("archiving-player-career-stats"));
      await UniTask.DelayFrame(1);
      Game.instance.sqLiteService.RemoveAllSingleSeasonData();
      Game.instance.g_season.Schedule.RemoveFixturesForClubs();
      LoadingProgress.Report(loadingProgress += 10f, Translation.TemplateReplace(Translation.GetText("processing-feature"), new Dictionary<string, string>()
      {
        {
          "Feature",
          Translation.GetText("previous-season")
        }
      }));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
    }
    if (assocsToInitialiseLength > 0)
    {
      Season.ProcessContinentalSeasonLog();
      bool runOnce = true;
      for (int i = 0; i < assocsToInitialiseLength; ++i)
      {
        Association association = Game.instance.g_association[assocsToInitialise[i]];
        CountryAssociationID associd = assocsToInitialise[i];
        LoadingProgress.Report(loadingProgress += 80f / (float) assocsToInitialiseLength, Translation.TemplateReplace(Translation.GetText("initialising-feature"), new Dictionary<string, string>()
        {
          {
            "Feature",
            association.Name
          }
        }));
        uniTask = UniTask.DelayFrame(1);
        await uniTask;
        List<string> seasonIdsForDate = association.GetAllSeasonIDsForDate(currentdate);
        string seasonId = "";
        if (seasonIdsForDate.Count > 0)
        {
          seasonId = seasonIdsForDate[seasonIdsForDate.Count - 1];
          Season.ProcessSeasonLog(associd, Season.CreateOrGetSeasonLog(associd, seasonId));
        }
        string nextSeasonId = Season.GetNextSeasonID(seasonId);
        GameHealthCheck.SetSeasonSuccessState(false);
        this.g_season.NewSeason(nextSeasonId, associd, association.GetSeasonStartDate(nextSeasonId), false);
        if (associd == CountryAssociationID.USA)
          MLSPlayoffs.Instance.ResetPlayoffsInstance();
        GameHealthCheck.SetSeasonSuccessState(GameHealthCheck.CheckLeaguesInSeason(this.g_season));
        if (runOnce)
        {
          ++App.instance.NumSeasonsPlayedThisSave;
          this.LogSeasonCompleteFirebaseEvents();
          runOnce = false;
        }
        LeagueList.InitAssociationLeagueTablesForNewSeason(associd);
        association = (Association) null;
      }
      this.g_season.SendNewSeasonFixtureMessage();
      LoadingProgress.Report(loadingProgress += 10f, Translation.TemplateReplace(Translation.GetText("initialising-feature"), new Dictionary<string, string>()
      {
        {
          "Feature",
          Translation.GetText("gn-Season")
        }
      }));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      PreSeason.GenerateFriendlies();
      InternationalFriendly.AutoCreateInternationalFriendlies();
    }
    this.ProcessMonthsRetirementsAndRespawns(currentMonth);
    int num = this.ReInitialiseContinentalCompetitions(currentdate, currentMonth) ? 1 : 0;
    this.ReInitialiseCups(assocsToInitialise);
    if (num != 0)
    {
      this.ManagedClubProfile.CheckInvestorObjective();
      if (!App.instance.DEBUG_TOOLS_PROCESSING)
      {
        EndOfSeasonScreen.Data = new EndOfSeasonData(this.ManagedClubProfile, new List<ClubObjectivesData>((IEnumerable<ClubObjectivesData>) this.ManagedClubProfile.ObjectivesList.ClubObjectives), Season.GetPreviousSeasonID(Season.GetCurrentSeasonID()));
        GameLoopController.Instance.PauseGameLoopEndOfSeason();
      }
      this.InitNewSeason();
    }
    LoadingProgress.Report(100f);
    assocsToInitialise = (List<CountryAssociationID>) null;
  }

  public void InitNewSeason()
  {
    this.ManagedClubProfile.InitNewSeason();
    if (!this.ManagesInternationalTeam)
      return;
    this.ManagedInternationalTeamProfile.InitNewSeason();
  }

  private void LogSeasonCompleteFirebaseEvents()
  {
    AnalyticsController.LogEvent("seasonComplete", new Dictionary<string, string>()
    {
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "leaguePositionFinished",
        LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID()).ToString()
      },
      {
        "currentCash",
        MonetaryHelpers.GetValueTextPrecise(Game.instance.CurrentManagedClub.Balance)
      },
      {
        "currentGold",
        CustomerDataController.Instance.GoldBalance.ToString()
      },
      {
        "currentBoosts",
        CustomerDataController.Instance.BoostsBalance.ToString()
      },
      {
        "currentCashTokens",
        CustomerDataController.Instance.CashTokenBalance.ToString()
      },
      {
        "leagueName",
        Game.CurrentUserClubData.League.Name
      },
      {
        "teamName",
        Game.CurrentUserClubData.Name
      },
      {
        "averageRating",
        Game.CurrentUserClubData.AverageRating.ToString()
      }
    }, (SKAdNetworkController.Instance.IsAbleToTrack() ? 1 : 0) != 0);
  }

  public void sendUserProgressMessage()
  {
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    Club club = Game.clubData((short) currentUserClubId);
    int leaguePosition = LeagueList.GetLeaguePosition((short) currentUserClubId);
    byte numClubs = club.League.NumClubs;
    string str = (string) null;
    int stringIndex = 0;
    if (leaguePosition < (int) numClubs / 2)
    {
      if (club.Division == (byte) 0)
      {
        if (club.Country.ContinentId == Continent.Europe)
        {
          str = Translation.GetText("msg-progress-top-half-top-table-europe");
          stringIndex = 0;
        }
      }
      else if (leaguePosition <= 5)
      {
        str = Translation.GetText("msg-progress-top-5-january-window");
        stringIndex = 1;
      }
      else
      {
        str = Translation.GetText("msg-progress-promotion-place-not-top-league");
        stringIndex = 2;
      }
    }
    else
    {
      str = Translation.GetText("msg-progress-relegation-zone");
      stringIndex = 3;
    }
    if (str == null)
      return;
    MessageManager.BoardStatement(stringIndex);
  }

  public void ProcessMonthsRetirementsAndRespawns(int currentMonth)
  {
    this.g_player_respawnprofile.FillRespawnProfile();
    List<CountryAssociationID> countryAssociationIdList = new List<CountryAssociationID>();
    foreach (eLeagueDataId key in this.g_LeagueData.Keys)
    {
      LeagueData leagueData = this.g_LeagueData[key];
      CountryAssociationID associationId = leagueData.AssociationID;
      string currentSeasonId = this.CurrentManagedClub.Association.GetCurrentSeasonID();
      if (leagueData.Division == (byte) 1)
      {
        DateTime seasonStartDate = Game.instance.g_association[associationId].GetSeasonStartDate(currentSeasonId);
        if (currentMonth == seasonStartDate.Month)
          countryAssociationIdList.Add(leagueData.AssociationID);
      }
    }
    if (currentMonth == 6)
    {
      foreach (LeagueData leagueData in this.g_UnplayableLeagueData.Values)
      {
        if (leagueData.Association.GetTopDivision() == null && !countryAssociationIdList.Contains(leagueData.AssociationID))
          countryAssociationIdList.Add(leagueData.AssociationID);
      }
      TransfersController.instance.FreeAgentManager.CheckForPlayersToRetire();
    }
    int seed = Game.instance.Random.GetSeed();
    for (int index = 0; index < countryAssociationIdList.Count; ++index)
      Game.instance.g_association[countryAssociationIdList[index]].CheckForPlayersToRetire();
    Game.instance.Random.SetSeed(seed);
    foreach (InternationalTeam internationalTeam in Game.instance.g_InternationalTeam.Values)
      internationalTeam.BuildSquadIfNeeded();
  }

  public void SetStartDate(eLeagueDataId LeagueDataID)
  {
    this.StartDate = DateTime.MinValue;
    this.StartDate = this.g_LeagueData[LeagueDataID].Association.GetFirstSeasonDetails().StartDate;
    this.StartDate = this.StartDate.AddDays(-1.0);
    DateTime startDate = this.StartDate;
    int year = startDate.Year;
    startDate = this.StartDate;
    int month = startDate.Month;
    startDate = this.StartDate;
    int day = startDate.Day;
    this.StartDate = new DateTime(year, month, day, 14, 0, 0);
    this.CurrentDate = this.StartDate;
  }

  public bool ReInitialiseContinentalCompetitions(DateTime currentdate, int currentMonth)
  {
    bool flag1 = true;
    bool flag2 = false;
    foreach (global::Competition competition1 in this.g_competitions.Values)
    {
      if (competition1 != null && competition1.ID != CompetitionID.ClubWorldCup && competition1.Mode == GameMode.Club)
      {
        int num = 1;
        if (competition1.IsCompetitionEuropean())
          num = 2;
        if (competition1.StartMonth == currentMonth + num && competition1.ID != CompetitionID.CopaSudamerica)
        {
          Continent continent = competition1.Continents[0];
          foreach (CountryData countryData in this.g_CountryData.Values)
          {
            if (countryData != null && countryData.Popular && countryData.ContinentId == continent)
            {
              List<string> seasonIdsForDate = Game.instance.g_association[countryData.ID].GetAllSeasonIDsForDate(currentdate.AddMonths(1));
              if (seasonIdsForDate.Count > 0)
              {
                string seasonID = seasonIdsForDate[seasonIdsForDate.Count - 1];
                if (competition1.SeasonID != seasonID)
                {
                  if (flag1)
                  {
                    foreach (global::Competition competition2 in this.g_competitions.Values)
                    {
                      if (competition2.Mode == GameMode.Club)
                        competition2.Reset();
                    }
                    flag2 = true;
                    flag1 = false;
                  }
                  competition1.CreateCompetition(seasonID);
                  break;
                }
                break;
              }
            }
          }
        }
      }
    }
    return flag2;
  }

  public int GetCompetitionGroupCount(CompetitionID competitionID)
  {
    int competitionGroupCount = 0;
    if (this.g_competitions.ContainsKey(competitionID) && this.g_competitions[competitionID].Groups.Count > 0)
      competitionGroupCount = this.g_competitions[competitionID].Groups[0].NumClubs;
    return competitionGroupCount;
  }

  public int GetCompetitionStatus(CompetitionID competitionID)
  {
    int competitionStatus = -1;
    if (this.g_competitions.ContainsKey(competitionID) && this.g_competitions[competitionID].Stage > CompetitionStage.NotInitialised)
      competitionStatus = (int) this.g_competitions[competitionID].Stage;
    return competitionStatus;
  }

  public short GetUserTeamId(Fixture fixture)
  {
    return fixture.IsInternationalMode ? (short) this.CurrentManagedAssociationId : this.CurrentManagedClubId;
  }

  public Fixture CustomerHasUnplayedMatchToday()
  {
    Fixture fixture1 = this.ClubHasUnplayedMatchOnDate();
    Fixture fixture2 = this.InternationalHasUnplayedMatchOnDate();
    Fixture fixture3 = (Fixture) null;
    if (fixture1 != (Fixture) null && fixture2 == (Fixture) null)
    {
      fixture3 = fixture1;
      global::UI.SwitchMode(GameMode.Club);
    }
    if (fixture2 != (Fixture) null && fixture1 == (Fixture) null)
    {
      fixture3 = fixture2;
      global::UI.SwitchMode(GameMode.International);
    }
    if (fixture1 != (Fixture) null && fixture2 != (Fixture) null)
    {
      if (fixture2.Time < fixture1.Time)
      {
        fixture3 = fixture2;
        global::UI.SwitchMode(GameMode.International);
      }
      else
      {
        fixture3 = fixture1;
        global::UI.SwitchMode(GameMode.Club);
      }
    }
    return fixture3;
  }

  public static void SetTodayFixtureSetToUnplayed(int clubid)
  {
    DateTime date = Game.instance.CurrentDate.Date;
    DateTime dateTime = date.AddDays(1.0);
    FixtureSetList schedule = Game.instance.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num && !(schedule[index1].Date >= dateTime); ++index1)
    {
      if (schedule[index1].Date >= date && schedule[index1].Date <= dateTime)
      {
        List<Fixture> fixtures = schedule[index1].Fixtures;
        int count = fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          Fixture fixture = fixtures[index2];
          if ((int) fixture.HomeTeamID == clubid || (int) fixture.AwayTeamID == clubid)
          {
            for (int index3 = 0; index3 < count; ++index3)
              fixtures[index3].isPlayed = false;
            break;
          }
        }
      }
    }
  }

  public Fixture InternationalHasUnplayedMatchOnDate()
  {
    if (Game.instance.CurrentManagedAssociationId == CountryAssociationID.NoAssociation)
      return (Fixture) null;
    DateTime date = Game.instance.CurrentDate.Date;
    DateTime dateTime = date.AddDays(1.0);
    FixtureSetList schedule = this.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      if (schedule[index1].Date >= dateTime)
        return (Fixture) null;
      if (schedule[index1].Date >= date && schedule[index1].Date <= dateTime)
      {
        List<Fixture> fixtures = schedule[index1].Fixtures;
        int count = fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          Fixture fixture = fixtures[index2];
          if (fixture.IsInternationalMode && !fixture.IsPlayed && ((IEnumerable<short>) fixture.TeamIDs).Contains<short>((short) this.CurrentManagedAssociationId))
            return fixture;
        }
      }
    }
    return (Fixture) null;
  }

  public Fixture ClubHasUnplayedMatchOnDate()
  {
    if (Game.instance.CurrentManagedClubId == (short) -1)
      return (Fixture) null;
    DateTime date = Game.instance.CurrentDate.Date;
    DateTime dateTime = date.AddDays(1.0);
    FixtureSetList schedule = this.g_season.Schedule.schedule;
    int num = schedule.Count();
    for (int index1 = 0; index1 < num; ++index1)
    {
      if (schedule[index1].Date >= dateTime)
        return (Fixture) null;
      if (schedule[index1].Date >= date && schedule[index1].Date <= dateTime)
      {
        List<Fixture> fixtures = schedule[index1].Fixtures;
        int count = fixtures.Count;
        for (int index2 = 0; index2 < count; ++index2)
        {
          Fixture fixture = fixtures[index2];
          if (fixture.IsClubMode && !fixture.IsPlayed && ((IEnumerable<short>) fixture.TeamIDs).Contains<short>(this.CurrentManagedClubId))
            return fixture;
        }
      }
    }
    return (Fixture) null;
  }

  public List<FirstFixtureDetails> GetImportantFixtures(int clubid)
  {
    List<FirstFixtureDetails> importantFixtures = new List<FirstFixtureDetails>();
    Schedule schedule = this.g_season.Schedule;
    int num = schedule.schedule.Count();
    for (int index1 = 5; index1 < num; ++index1)
    {
      int count = schedule.schedule[index1].Fixtures.Count;
      for (int index2 = 0; index2 < count; ++index2)
      {
        Fixture fixture = schedule.schedule[index1].Fixtures[index2];
        if (fixture.competitiontype == eCompetitionType.League && ((int) fixture.HomeTeamID == clubid || (int) fixture.AwayTeamID == clubid) && Club.AreRivals(fixture.HomeTeamID, fixture.AwayTeamID))
        {
          if ((int) fixture.HomeTeamID == clubid)
          {
            importantFixtures.Add(new FirstFixtureDetails()
            {
              Date = schedule.schedule[index1].Date,
              Opponent = fixture.AwayTeamID,
              Venue = "home",
              CompetitionID = fixture.CompetitionID,
              CompetitionType = fixture.competitiontype
            });
            break;
          }
          importantFixtures.Add(new FirstFixtureDetails()
          {
            Date = schedule.schedule[index1].Date,
            Opponent = fixture.HomeTeamID,
            Venue = "away",
            CompetitionID = fixture.CompetitionID,
            CompetitionType = fixture.competitiontype
          });
          break;
        }
      }
    }
    return importantFixtures;
  }

  public void TakeClubJobOffer(short newClubId)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    ModalController.Instance().CloseAllModals();
    this.eventSystemController.PooledEvents.Clear();
    this.ResetMessages();
    Club club = Game.clubData(newClubId);
    if (club.ManagerId != -1)
      this.ManagerController.ManagerDataList[club.ManagerId].LeaveClub();
    TransfersController.instance.TakeJobOffer(newClubId);
    this.CurrentManagedClub.PlayerShortlist.Clear();
    if (!this.g_ClubFacilities.ContainsKey((int) newClubId))
    {
      this.g_ClubFacilities.Add((int) newClubId, new ClubFacilitites());
      this.g_ClubFacilities[(int) newClubId].Init();
    }
    this.ManagerController.HiringScheduler.RemoveClubLookingForManager(newClubId);
    this.ManagedClubCountryId = club.AssociationId;
    this.CurrentManagedClub.Init(newClubId, takeover: true);
    this.ManagedClubProfile.TakeJobOffer(newClubId);
    this.ManagerController.UserManagerHired(currentUserClubId, newClubId);
    Facilities.ResetFacilities();
    YouthAcademy.ClearYouthAcademy();
    Game.instance.g_trainingManager.Reset();
    App.instance.TasklistTasks.Clear();
    this.CurrentManagedClub.ResetForNewManager();
    TasklistManager.CreateStartingTasks();
    Stadium.SetupStadium(forceRegen: true);
    PreSeason.isPreseasonModalShownThisSeason = true;
    global::UI.GetInstance().SetupClubOverviewScreenForNewJob();
    Save.SaveData();
  }

  private void ResetMessages()
  {
    Messages.DeleteAllMessages();
    Messages.DeleteAllWorldNewsMessages();
  }

  public void SeasonLogHealthCheck()
  {
    Season gSeason = Game.instance.g_season;
    if (gSeason.CountriesBetweenSeasons.Count <= 0)
      return;
    for (int index = 0; index < gSeason.CountriesBetweenSeasons.Count; ++index)
    {
      CountryAssociationID countriesBetweenSeason = gSeason.CountriesBetweenSeasons[index];
      List<string> seasonIdsForDate = Game.instance.g_association[countriesBetweenSeason].GetAllSeasonIDsForDate(Game.instance.CurrentDate);
      string seasonId = seasonIdsForDate[seasonIdsForDate.Count - 1];
      if (!Season.SeasonLogExists(countriesBetweenSeason, seasonId))
      {
        gSeason.CountriesBetweenSeasons.Remove(countriesBetweenSeason);
        Season.ProcessEndOfSeason(countriesBetweenSeason);
      }
    }
  }

  public void EnsureCareerEntry()
  {
    if (this.ManagedClubProfile.CareerHistory.ContainsKey(Game.GetCurrentUserClubID()))
      return;
    this.ManagedClubProfile.AddNewCareerEntry(Game.GetCurrentUserClubID());
  }

  public void InformUserOfInternationalAbsences(DateTime returnDate)
  {
    this.CurrentManagedClub.TryGenerateInternationalDutyMessage(returnDate);
  }

  public static ManagerData managerData(int managerId)
  {
    return Game.instance.ManagerController.ManagerDataList[managerId];
  }

  public ManagedClub CurrentManagedClub => this.managedClub[Game.instance.g_currUser];

  public InternationalTeam CurrentManagedInternationalTeam
  {
    get => Game.GetInternationalTeam(this.CurrentManagedAssociationId);
  }

  public bool ManagesInternationalTeam
  {
    get => this.CurrentManagedAssociationId != CountryAssociationID.NoAssociation;
  }

  public short CurrentManagedClubId => this.managedClub[Game.instance.g_currUser].ClubID;

  public CountryAssociationID CurrentManagedAssociationId
  {
    get => InternationalController.Instance.CurrentManagedAssociationId;
  }

  public Association CurrentManagedAssociation
  {
    get => this.g_association[InternationalController.Instance.CurrentManagedAssociationId];
  }

  public eLeagueDataId CurrentManagedLeagueId => Game.CurrentUserClubData.LeagueID;

  public ManagedClubProfile ManagedClubProfile { get; set; }

  public ManagedInternationalTeamProfile ManagedInternationalTeamProfile { get; set; } = new ManagedInternationalTeamProfile();

  public Matchday Matchday { get; set; } = new Matchday();

  public WeightForHeight WeightForHeight { get; set; } = new WeightForHeight();

  public static System.Random Rand { get; set; } = new System.Random();

  public RNG Random { get; } = new RNG();

  public int RandomRange(int min, int max) => Game.Rand.Next(min, max);

  public int Seed { get; set; }

  public SQLiteDataService sqLiteDataService { get; set; }

  public SQLiteService sqLiteService { get; set; }

  public static Game.DebugForceResults debugForceResults { get; set; } = Game.DebugForceResults.OFF;

  public DateTime StartDate { get; set; }

  public DateTime CurrentDate { get; set; }

  public Season g_season { get; set; } = new Season();

  public CountryAssociationID ManagedClubCountryId { get; set; }

  public CountryData ManagedClubCountry => this.g_CountryData[(int) this.ManagedClubCountryId];

  public short g_startClubID { get; set; } = -1;

  public eLeagueDataId g_startLeagueID { get; set; }

  public int g_clubRating { get; set; }

  public int g_currUser { get; set; }

  public ManagedClub[] managedClub { get; set; }

  public EventSystemController eventSystemController { get; set; } = new EventSystemController();

  public CountryDataList g_CountryData { get; set; } = new CountryDataList();

  public Dictionary<CountryAssociationID, InternationalTeam> g_InternationalTeam { get; set; } = new Dictionary<CountryAssociationID, InternationalTeam>();

  public Dictionary<CountryAssociationID, Association> g_association { get; set; } = new Dictionary<CountryAssociationID, Association>();

  public Dictionary<CountryAssociationID, AssociationSeasonLogList> g_association_seasonlog { get; set; } = new Dictionary<CountryAssociationID, AssociationSeasonLogList>();

  public Dictionary<CompetitionID, global::Competition> g_competitions { get; set; } = new Dictionary<CompetitionID, global::Competition>();

  public List<ContinentalSeasonLogDictionary> g_continental_seasonlog { get; set; } = new List<ContinentalSeasonLogDictionary>();

  public List<CountryAssociationID> ChosenCountries { get; set; } = new List<CountryAssociationID>();

  public Dictionary<int, CupData> g_CupData { get; set; } = new Dictionary<int, CupData>();

  public Dictionary<int, CupData> g_InternationalCupData { get; set; } = new Dictionary<int, CupData>();

  public Dictionary<eLeagueDataId, LeagueData> g_LeagueData { get; set; } = new Dictionary<eLeagueDataId, LeagueData>();

  public Dictionary<eLeagueDataId, LeagueData> g_UnplayableLeagueData { get; set; } = new Dictionary<eLeagueDataId, LeagueData>();

  public PlayerDataList g_PlayerData { get; set; } = new PlayerDataList();

  public Dictionary<int, int> WikiIDToPlayerID { get; set; } = new Dictionary<int, int>();

  public InjuredPlayers g_injuredPlayers { get; set; } = new InjuredPlayers();

  public PlayerRespawnProfile g_player_respawnprofile { get; set; } = new PlayerRespawnProfile();

  public PlayerRespawnClubManager PlayerRespawnClubManager { get; set; } = new PlayerRespawnClubManager();

  public ClubDataList g_ClubData { get; set; } = new ClubDataList();

  public Dictionary<short, short> WikiIDToClubID { get; set; } = new Dictionary<short, short>();

  public ManagerController ManagerController { get; set; } = new ManagerController();

  public FacilityManager FacilityManager { get; set; } = new FacilityManager();

  public List<UnlockedManagerTraitData> UserManagerTraits { get; set; } = new List<UnlockedManagerTraitData>();

  public ManagerCreationSaveData managerCreationSaveData { get; set; } = new ManagerCreationSaveData();

  public ScoutManager g_scoutManager { get; set; } = new ScoutManager();

  public TrainingManager g_trainingManager { get; set; } = new TrainingManager();

  public YouthManager g_youthManager { get; set; } = new YouthManager();

  public DateTime BalanceSheetTime { get; set; }

  public JobApplicationManager jobApplicationManager { get; set; }

  public ClubFacilitites CurrentFacilities
  {
    get
    {
      return Game.instance.g_ClubFacilities[(int) Game.instance.managedClub[Game.instance.g_currUser].ClubID];
    }
  }

  public Dictionary<int, ClubFacilitites> g_ClubFacilities { get; set; } = new Dictionary<int, ClubFacilitites>();

  public DateTime g_StadiumPieceConstructionFinish { get; set; }

  public bool g_StadiumUpgradeInProgress { get; set; }

  public int g_BuildingSeats { get; set; }

  public int g_PrevStandLevel { get; set; }

  public Dictionary<int, StadiumData> g_StadiumData { get; set; } = new Dictionary<int, StadiumData>();

  public Dictionary<int, int> g_StadiumDataIDLookup { get; set; } = new Dictionary<int, int>();

  public TacticInfo g_tacticinfo { get; set; } = new TacticInfo();

  public TacticAction g_tacticaction { get; set; } = new TacticAction();

  public int[] g_tm_aim { get; set; } = new int[2];

  public Team[] g_tm { get; set; } = new Team[2];

  public DateTime g_fixtureTime { get; set; }

  public Fixture g_matchday_nextfix { get; set; }

  public PhotoFileManager photoFileManager { get; } = new PhotoFileManager();

  public PlayerConcernsScheduler playerConcernsScheduler { get; set; } = new PlayerConcernsScheduler();

  public InternationalController InternationalController { get; set; } = new InternationalController();

  public bool g_bringUpToDate { get; set; }

  public MatchdayFixture g_fixInfo { get; set; } = new MatchdayFixture();

  public CreateClubGameOverManager CaCGameOverManager { get; set; } = new CreateClubGameOverManager();

  public TransfersController transfersControllerInstance { get; set; }

  public bool IsFirstDay
  {
    get
    {
      DateTime dateTime = this.CurrentDate;
      DateTime date1 = dateTime.Date;
      dateTime = this.StartDate;
      DateTime date2 = dateTime.Date;
      return date1 == date2;
    }
  }

  public static Game GetInstance()
  {
    if (Game.instance == null)
      Game.instance = new Game();
    return Game.instance;
  }

  public Continent SelectedContinent
  {
    get => this.g_CountryData[(int) this.ChosenCountries[0]].ContinentId;
  }

  public void AddToCompetitionsList(CompetitionID competitionID)
  {
    if (Game.instance.g_competitions.ContainsKey(competitionID))
      Game.instance.g_competitions[competitionID] = new global::Competition();
    else
      Game.instance.g_competitions.Add(competitionID, new global::Competition());
  }

  public static PlayerData playerData(int playerId)
  {
    PlayerData playerData;
    return Game.instance.g_PlayerData.TryGetValue(playerId, out playerData) ? playerData : new PlayerData();
  }

  public short GetManagedTeamIDForMode(GameMode gameMode)
  {
    if (gameMode != GameMode.Club)
      return (short) this.CurrentManagedAssociationId;
    return this.managedClub == null ? this.g_startClubID : this.CurrentManagedClubId;
  }

  public static Club CurrentUserClubData
  {
    get
    {
      ManagedClub currentUserClub = Game.CurrentUserClub;
      return currentUserClub != null ? Game.instance.g_ClubData[(int) currentUserClub.ClubID] : (Club) null;
    }
  }

  public static short GetCurrentUserClubID()
  {
    ManagedClub currentUserClub = Game.CurrentUserClub;
    if (currentUserClub != null)
      return currentUserClub.ClubID;
    return Game.instance.CurrentDate == Game.instance.StartDate ? Game.instance.g_startClubID : (short) -1;
  }

  public static LeagueData CurrentUserClubLeagueData
  {
    get => Game.instance.g_LeagueData[Game.CurrentUserClubData.LeagueID];
  }

  public static CountryData CurrentUserClubCountryData
  {
    get => Game.instance.g_CountryData[(int) Game.CurrentUserClubData.AssociationId];
  }

  public static ManagedClub CurrentUserClub
  {
    get
    {
      return (UnityEngine.Object) Game.instance == (UnityEngine.Object) null || Game.instance.managedClub == null ? (ManagedClub) null : Game.instance.managedClub[Game.instance.g_currUser];
    }
  }

  public static ManagedAssociation CurrentUserManagedAssociation
  {
    get
    {
      return InternationalController.Instance == null ? (ManagedAssociation) null : InternationalController.Instance.ManagedAssociation;
    }
  }

  public static InternationalTeam CurrentUserInternationalTeam
  {
    get => Game.CurrentUserManagedAssociation?.Data;
  }

  public static CountryAssociationID CurrentUserInternationalTeamId
  {
    get
    {
      ManagedAssociation managedAssociation = Game.CurrentUserManagedAssociation;
      return managedAssociation != null ? managedAssociation.AssociationID : CountryAssociationID.NoAssociation;
    }
  }

  public static CountryAssociationID CurrentUserClubAssociationID
  {
    get
    {
      ManagedClub currentUserClub = Game.CurrentUserClub;
      return currentUserClub != null ? currentUserClub.AssociationID : Game.clubData(Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID).AssociationId;
    }
  }

  public static Association CurrentUserClubAssociation
  {
    get => Game.instance.g_association[Game.CurrentUserClubAssociationID];
  }

  public static Club clubData(short clubId)
  {
    Club club;
    Game.instance.g_ClubData.TryGetValue((int) clubId, out club);
    return club;
  }

  public static CountryData countryData(CountryAssociationID countryId)
  {
    return Game.instance.g_CountryData[(int) countryId];
  }

  public static InternationalTeam GetInternationalTeam(int teamId)
  {
    return Game.GetInternationalTeam((CountryAssociationID) teamId);
  }

  public static InternationalTeam GetInternationalTeam(CountryAssociationID teamId)
  {
    InternationalTeam internationalTeam;
    Game.instance.g_InternationalTeam.TryGetValue(teamId, out internationalTeam);
    return internationalTeam;
  }

  public static bool TryGetInternationalTeam(int teamId, out InternationalTeam internationalTeam)
  {
    return Game.TryGetInternationalTeam((CountryAssociationID) teamId, out internationalTeam);
  }

  public static bool TryGetInternationalTeam(
    CountryAssociationID teamId,
    out InternationalTeam internationalTeam)
  {
    return Game.instance.g_InternationalTeam.TryGetValue(teamId, out internationalTeam);
  }

  internal void InitDates()
  {
    this.CurrentDate = DateTime.MinValue;
    this.StartDate = this.CurrentDate;
  }

  internal void PostStaticLoad()
  {
    Dictionary<int, ManagerData> managerDataList = this.ManagerController.ManagerDataList;
    ManagerData managerData = new ManagerData();
    managerData.Id = 0;
    managerData.Forename = "User";
    managerData.Surname = "Manager";
    managerData.DateOfBirth = new DateTime(1990, 7, 1);
    managerData.CountryDataId = CountryAssociationID.England;
    managerData.ClubId = (short) -1;
    managerData.PhotoFileName = "";
    managerData.ManagerDataId = 0;
    managerData.Rating = (byte) 1;
    managerDataList.Add(0, managerData);
    this.g_tm[0] = new Team();
    this.g_tm[1] = new Team();
  }

  internal void OpenSqLiteServices()
  {
    this.sqLiteService = new SQLiteService();
    this.sqLiteDataService = new SQLiteDataService();
    this.sqLiteDataService.Start();
  }

  internal async void InitialiseAll(short managedClubId, int seed = 0)
  {
    Game game1 = this;
    CountryAssociationID leagueCountry = game1.Init(managedClubId, seed);
    int existingManagerId = game1.Init2(managedClubId);
    game1.LoadFixtureData();
    game1.sqLiteService.NewGameStarted();
    game1.Init3(managedClubId);
    await game1.Init4(managedClubId);
    Game game2 = game1;
    List<string> seasonIdsForDate = Game.instance.g_association[leagueCountry].GetAllSeasonIDsForDate(game1.StartDate);
    string latestSeasonID = seasonIdsForDate[seasonIdsForDate.Count - 1];
    int leagueCountry1 = (int) leagueCountry;
    int existingManagerId1 = existingManagerId;
    game2.Init5(latestSeasonID, (CountryAssociationID) leagueCountry1, existingManagerId1);
    game1.Init6(managedClubId);
    game1.Init7(managedClubId);
  }

  internal CountryAssociationID Init(short managedClubId, int seed = -1)
  {
    this.Seed = seed == -1 ? new System.Random().Next(1000) : seed;
    ++this.Seed;
    this.Random.SetSeed(this.Seed);
    this.g_startClubID = managedClubId;
    Club oldClub = Game.clubData(managedClubId);
    if (App.instance.IsCreateClubSave)
      CreateClub.OverrideClubData(oldClub);
    this.g_startLeagueID = oldClub.LeagueID;
    this.ManagedClubCountryId = oldClub.AssociationId;
    this.SetStartDate(oldClub.LeagueID);
    MLSPlayoffs.Instance = (MLSPlayoffs) null;
    global::Competition.RemoveInvalidCompetitions();
    CountryAssociationID countryAssociationId = CountryAssociationID.NoAssociation;
    foreach (LeagueData leagueData in this.g_LeagueData.Values)
    {
      leagueData.Init();
      if (leagueData.ClubIdList.Contains(managedClubId))
        countryAssociationId = leagueData.AssociationID;
    }
    return countryAssociationId;
  }

  internal int Init2(short managedClubId)
  {
    this.jobApplicationManager = new JobApplicationManager(this.StartDate);
    YouthManager gYouthManager = this.g_youthManager;
    DateTime dateTime1 = this.StartDate;
    dateTime1 = dateTime1.AddMonths(1);
    DateTime dateTime2 = dateTime1.AddDays((double) (this.StartDate.Day * -1 + 1));
    gYouthManager.NextYouthIntakeDate = dateTime2;
    int managerId = Game.clubData(managedClubId).ManagerId;
    this.ManagerController.InitUserManager(managedClubId);
    return managerId;
  }

  internal void Init3(short managedClubId)
  {
    this.WeightForHeight.Initialise();
    TransfersController.GetInstance().LoanManager.ReturnManager.SetupPreGameLoans();
    PlayerPotentialManager.GenerateAllPlayersPotential();
    PlayerList.RefreshPlayerCachedRatings();
    this.g_player_respawnprofile.Init();
    this.FacilityManager = new FacilityManager();
    Scouting.Init();
    ManagerList.Init();
    InternationalController.Instance.ManagerController.InitManagers();
    InternationalExpectations.SetInitialExpectations();
    Game.instance.g_PlayerData.InitHiddenAttributes();
    Game.instance.g_PlayerData.InitNationalityCounts();
    this.managedClub = new ManagedClub[1];
    this.managedClub[this.g_currUser] = new ManagedClub();
    if (App.instance.IsCreateClubSave)
      this.managedClub[this.g_currUser].CacData = new CreatedClubData(CreateClubScreen.CaCData);
    TransfersController.instance.FreeAgentManager.RebuildList();
    ClubList.Init();
    AssociationList.BuildCupLists();
    this.InitRGYBCodes();
    this.g_ClubFacilities.Add((int) managedClubId, new ClubFacilitites());
    this.g_ClubFacilities[(int) managedClubId].Init();
  }

  internal void InitCreateClub()
  {
    if (!App.instance.IsCreateClubSave)
      return;
    CreateClub.ReleasePlayers(CreateClub.AddPlayersFromJson());
  }

  internal async Task Init4(short managedClubId)
  {
    ClubList.InitTransferAI();
    LeagueList.GeneratePlayerContracts();
    this.managedClub[this.g_currUser].Init(managedClubId);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      this.g_trainingManager.TryAddTrainingPlayer(player);
    ClubList.PrepareForFirstSeason();
    int num = await TransfersController.instance.Process() ? 1 : 0;
    StadiumStaticData.Load();
    this.CurrentFacilities.StadiumPieces = Stadium.SetupStadium(forceRegen: true);
    if (App.instance.IsCreateClubSave)
      CreateClub.CreateNewStadium(managedClubId, CreateClubScreen.CaCData.StadiumName);
    Game.CurrentUserClubData.SetUnassignedSquadNumbers();
  }

  internal void Init5(
    string latestSeasonID,
    CountryAssociationID leagueCountry,
    int existingManagerId)
  {
    this.g_season.processNewSeasonManagedClub(latestSeasonID, leagueCountry, new DateTime?(this.StartDate));
    TransfersController.instance.SendMessages();
    if (existingManagerId != -1)
    {
      ManagerData managerData = this.ManagerController.ManagerDataList[existingManagerId];
      managerData.ClubId = (short) -1;
      managerData.Status = ManagerStatus.Unemployed;
      this.ManagerController.UnemployedManagers.Add(existingManagerId);
    }
    Game.clubData(this.managedClub[this.g_currUser].ClubID).ManagerId = 0;
  }

  internal void Init6(short managedClubId)
  {
    LeagueList.InitLeagueTablesForNewSeason();
    this.WikiIDToPlayerID = (Dictionary<int, int>) null;
    this.ManagerController.ManagerWikiIdLookup = (Dictionary<int, int>) null;
    this.ManagedClubProfile = new ManagedClubProfile(managedClubId);
    this.ManagedClubProfile.CreateNewObjectives(true);
    this.ManagedInternationalTeamProfile = new ManagedInternationalTeamProfile();
    MessageManager.NewAppointment(managedClubId, (int) Game.instance.managedClub[Game.instance.g_currUser].Balance);
    this.g_season.SendNewSeasonFixtureMessage();
  }

  internal void Init7(short managedClubId)
  {
    ClubList.Init();
    PlayerConcernsScheduler.Instance.Process();
    this.g_clubRating = Game.instance.g_ClubData[(int) managedClubId].squad.Rating;
    if (App.instance.IsCreateClubSave)
      CreateClub.HandleLoanedPlayers();
    Scouting.CreateStartGameScoutReports();
    this.g_youthManager.GenerateYouthIntake();
  }

  internal void InitRGYBCodes()
  {
    int seed = this.Random.GetSeed();
    this.Random.SetSeed(this.Seed);
    ClubList.InitRGYBCodes();
    PlayerList.InitRGYBCodes();
    this.Random.SetSeed(seed);
  }

  internal void LoadFixtureData()
  {
    ChosenCountriesManager.CreateAssociations();
    PreSeason.GenerateFriendlies();
    foreach (KeyValuePair<CompetitionID, global::Competition> gCompetition in this.g_competitions)
      gCompetition.Value.ReadContinentalStructure();
    this.ReInitialiseCups(this.ChosenCountries);
  }

  public void ReInitialiseCups(List<CountryAssociationID> assocsToInitialise)
  {
    Season gSeason = this.g_season;
    foreach (CountryAssociationID assocID in assocsToInitialise)
    {
      List<Cup> cupList = new List<Cup>();
      for (int index = 0; index < gSeason.Cups.Count; ++index)
      {
        Cup cup = gSeason.Cups[index];
        if ((cup.CupOrderIndex == 2 || cup.CupOrderIndex == 3) && cup.InCup.Count == 1)
          cupList.Add(cup);
      }
      for (int index = 0; index < cupList.Count; ++index)
        gSeason.Cups.Remove(cupList[index]);
      if (assocID != CountryAssociationID.NoAssociation && assocID != CountryAssociationID.FriendlyAssociation)
      {
        foreach (CupData cupData in this.g_CupData.Values)
        {
          if (cupData.CountryID == assocID && assocID != CountryAssociationID.USA && cupData.CupDataID != (short) 99)
            Cup.Initialise((int) cupData.CupDataID, assocID, gSeason.SeasonID);
        }
      }
    }
    AssociationList.BuildCupLists();
  }

  public async Task Continue()
  {
    Game game1 = this;
    GameLoopController.Instance.Reset();
    int counter = 0;
    DateTime dateTime1 = game1.CurrentDate;
    int hourOfDay = dateTime1.Hour;
    bool showToolTip = true;
    int hoursToolTip = 0;
    while (!game1.CurrentManagedClub.sacked)
    {
      if (!App.instance.IsCreateClubSave || !game1.CaCGameOverManager.CheckGameOver())
      {
        if (Game.CurrentUserClub.LoanToBuyDeadlineManager.IsUserLoanToBuyDeadline())
        {
          ModalController.Instance().ShowLoanToBuyModal();
          goto label_92;
        }
        if (UserManagerProfileController.ManagerXPController.ShouldShowXPModal)
        {
          UserManagerProfileController.ManagerXPController.ShowXPModal();
          goto label_92;
        }
        if (Game.CurrentUserManagedAssociation.RequiresSquadSelection)
        {
          GameLoopController.Instance.PauseGameLoopForInternationalSquadConfirmation();
          goto label_92;
        }
        if (++counter == 72)
        {
          GameLoopController.Instance.PauseGameLoop();
          goto label_92;
        }
        bool managedClubHasMatchNow = game1.g_season.Schedule.UnplayedScheduleDateForCustomer == Game.instance.CurrentDate;
        if (!managedClubHasMatchNow && game1.Matchday.FlowPosition == FlowPosition.Off)
        {
          Game game2 = game1;
          dateTime1 = game1.CurrentDate;
          DateTime dateTime2 = dateTime1.AddHours(1.0);
          game2.CurrentDate = dateTime2;
          if (hourOfDay == 23)
            hourOfDay = 0;
          else
            ++hourOfDay;
          ++hoursToolTip;
        }
        if (App.instance.ReturningFromMatchday)
          return;
        if (game1.Matchday.Process())
        {
          game1.Matchday.UpdateAfterProcessFlowPos();
          if (game1.Matchday.FlowPosition == FlowPosition.Finish)
            hourOfDay += 2;
          showToolTip = false;
        }
        dateTime1 = game1.CurrentDate;
        if (dateTime1.Day == 1 && hourOfDay == 0)
        {
          if (Game.instance.g_trainingManager.LoanReports.Count > 0)
            MessageManager.LoanReport();
          game1.CaCGameOverManager.CheckState();
          global::Competition.ProcessInternationalChecksForFirstDayOfCurrentMonth(game1.CurrentDate);
        }
        if (!App.instance.DEBUG_TOOLS_PROCESSING && global::UI.GetInstance().g_currentscreen == 36)
        {
          global::UI.GetInstance().CheckForAndCreateScreenIfNeeded(36);
          CompetitionID compid = global::UI.GetInstance().CupDrawScreen.compid;
          if (compid != CompetitionID.None)
            global::UI.GetInstance().CupDrawScreen.FinishContinentalDraw(compid);
        }
        Awards.Process();
        if (hourOfDay != 10)
        {
          global::UI.GetInstance().loadingScreen.UpdateDateText();
          await UniTask.Yield();
        }
        switch (hourOfDay)
        {
          case 0:
            dateTime1 = game1.CurrentDate;
            if (dateTime1.Day == 1)
            {
              LeagueData topDivision = Game.CurrentUserClubAssociation.GetTopDivision();
              dateTime1 = game1.CurrentDate;
              if (dateTime1.Month == (int) topDivision.SeasonOneStart)
              {
                if (FinanceReport.StoredFinanceReport == null)
                  FinanceReport.StoredFinanceReport = new FinanceReport(Game.instance.g_season);
                Season.NewSeasonProcess();
              }
            }
            InternationalPlayerCareerStatsManager.Instance.ArchiveOldSeasons();
            Awards.Calculate();
            GameHealthCheck.DailyHealthCheck();
            game1.CurrentManagedClub.UpdateBalanceLog();
            if (game1.CurrentManagedClub.ShouldPaySponsorMoney())
            {
              game1.CurrentManagedClub.PaySponsorMoney();
              if (game1.CurrentManagedClub.CurrentSponsor.PayFrequency == Sponsor.PaymentFrequency.Annual)
                MessageManager.SponsorDealSecondSeason(game1.CurrentManagedClub.CurrentSponsor.ID, game1.CurrentManagedClub.CurrentSponsor.PerSeasonAmount);
            }
            Facilities.ProcessUpgrades();
            break;
          case 1:
            dateTime1 = game1.CurrentDate;
            if (dateTime1.Day == 1)
            {
              await game1.BringSeasonsUpToDate();
              Messages.CleanupInbox();
              Messages.CleanWorldNewsMessages();
              Game.instance.ManagedClubProfile.CurrentClubConfidence.CalculateBoardConfidenceMonthly();
              if (ClubSacking.ProcessManagerSacking())
              {
                Game.instance.Random.SetSeed(Game.instance.CurrentDate.GetEpochSeconds());
                ModalController.Instance().ShowSackedModal();
                Game.instance.CurrentManagedClub.sacked = true;
                Game.instance.eventSystemController.PooledEvents.Clear();
                Save.SaveData();
                GameLoopController.Instance.PauseGameLoop();
              }
            }
            global::Competition.DrawNextRoundIfDueDayArrived();
            dateTime1 = game1.CurrentDate;
            if (dateTime1.DayOfWeek == DayOfWeek.Saturday)
            {
              DateTime currentDate = game1.CurrentDate;
              dateTime1 = game1.BalanceSheetTime;
              DateTime dateTime3 = dateTime1.AddDays(6.0);
              if (currentDate > dateTime3)
              {
                game1.BalanceSheetTime = game1.CurrentDate;
                game1.CurrentManagedClub.WeeklyBalanceSheetUpdate();
                break;
              }
              break;
            }
            break;
          case 2:
            game1.SeasonLogHealthCheck();
            break;
          case 7:
            LeagueList.DailyTasks();
            PlayerList.Process();
            game1.CurrentManagedClub.CreatePlayerContractWarnings();
            break;
          case 8:
            Game.instance.g_youthManager.ProcessYouthIntake();
            if (game1.g_season.Schedule.HasSecondInternationalFriendlyBeenPlayed())
              MessageManager.InternationalManagementJobOffers();
            EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.NewDay);
            RandomGameEvent randomGameEvent = game1.eventSystemController.PooledEvents.FirstOrDefault<RandomGameEvent>((Func<RandomGameEvent, bool>) (x => x.EventMessage != null && !x.EventMessage.Read && x.EventMessage.HasResponses));
            if (randomGameEvent != null)
              GameLoopController.Instance.PauseGameLoopForResponseMessage(randomGameEvent.EventMessageID);
            if (Scouting.Process())
              GameLoopController.Instance.PauseGameLoop();
            dateTime1 = Game.instance.g_trainingManager.LastSessionDate;
            dateTime1 = dateTime1.AddDays(7.0);
            int dayOfWeek1 = (int) dateTime1.DayOfWeek;
            dateTime1 = Game.instance.CurrentDate;
            int dayOfWeek2 = (int) dateTime1.DayOfWeek;
            if (dayOfWeek1 == dayOfWeek2)
            {
              GameLoopController.Instance.PauseGameLoop();
              break;
            }
            break;
          case 9:
            if (await TransfersController.instance.Process())
              GameLoopController.Instance.PauseGameLoop();
            global::Competition.ProcessInternationalCompSquadSelection();
            InternationalFriendly.ProcessDaily();
            game1.ManagerController.HiringScheduler.Run();
            game1.InternationalController.ManagerController.HiringScheduler.Run();
            game1.g_ClubData[(int) game1.CurrentManagedClubId].squad.HealthCheck();
            break;
          case 10:
            PlayerConcernsScheduler.Instance.Process();
            break;
          case 11:
            RandomEvent.SendMediaQuestion(RandomEvent.QuestionType.LowBalance, (Fixture) null);
            DateTime transferWindowDate = Game.CurrentUserClubAssociation.MidSeasonTransferWindowDate;
            if (transferWindowDate != DateTime.MinValue)
            {
              dateTime1 = game1.CurrentDate;
              if (dateTime1.Day == transferWindowDate.Day)
              {
                dateTime1 = game1.CurrentDate;
                if (dateTime1.Month == transferWindowDate.Month)
                  Game.instance.sendUserProgressMessage();
              }
            }
            if (game1.Matchday.BuildUpProcess())
            {
              GameLoopController.Instance.PauseGameLoop();
              break;
            }
            break;
          case 12:
            Cup.DrawNextRoundIfDue();
            if (await TransfersController.instance.ProcessLastDayOfTransferWindow())
            {
              GameLoopController.Instance.PauseGameLoop();
              break;
            }
            break;
          case 20:
            global::Competition.ProgressCompetitionIfRequired();
            InternationalFriendly.ProcessDaily();
            if (await TransfersController.instance.ProcessLastDayOfTransferWindow())
            {
              GameLoopController.Instance.PauseGameLoop();
              break;
            }
            break;
          case 23:
            if (await TransfersController.instance.ProcessLastDayOfTransferWindow())
            {
              GameLoopController.Instance.PauseGameLoop();
              break;
            }
            break;
        }
        if (game1.CurrentManagedClubId == (short) -1)
        {
          dateTime1 = game1.CurrentDate;
          if (dateTime1.DayOfWeek == DayOfWeek.Saturday && dateTime1.Hour == 12)
            GameLoopController.Instance.PauseGameLoop();
        }
        if (game1.g_season.Schedule.ClubHasInternationalFixtureOnDate(game1.CurrentManagedAssociationId, Game.instance.CurrentDate))
          GameLoopController.Instance.PauseGameLoopForInternationalMatchDay();
        if (!managedClubHasMatchNow)
        {
          Stadium.ProcessStadiumUpgrade();
          if (!App.instance.DEBUG_TOOLS_PROCESSING)
            PreSeason.LaunchPreSeasonIfRequired();
          if (!App.instance.DEBUG_TOOLS_PROCESSING && App.instance.IsCreateClubSave)
            CreateClub.ShowInvestors();
          if (GameLoopController.Instance.IsDelayed)
          {
            GameLoopController.Instance.ShowDelayScreen();
            game1.StartCoroutine(game1.DelayLoadingScreen());
          }
          else if (showToolTip)
          {
            showToolTip = false;
            global::UI.GetInstance().loadingScreen.DisplayToolTip();
          }
          if (GameLoopController.Instance.IsPaused)
            goto label_92;
        }
        else
          goto label_92;
      }
      else
        goto label_92;
    }
    GameLoopController.Instance.PauseGameLoopForSacking();
label_92:
    if (!App.instance.DEBUG_TOOLS_PROCESSING && App.SaveNextContinue)
    {
      Save.SaveData(Save.CurrentSlot, false);
      App.SaveNextContinue = false;
    }
    GameLoopController.Instance.ShowInboxIfApplicable();
    GameLoopController.Instance.ShowNextScreen();
    ReviewController.Instance.CanShowReviewOrEnjoymentPrompt(Game.CurrentUserClubData.DidWinLastMatch);
    AnalyticsController.LogEvent("continuePressed");
  }

  public IEnumerator DelayLoadingScreen()
  {
    GameLoopController.Instance.SetIsDelayed(false);
    yield return (object) new WaitForSeconds(GameLoopController.Instance.DelayInSecs);
  }

  public enum DebugForceResults
  {
    OFF,
    WIN,
    LOSE,
    DRAW,
  }
}
