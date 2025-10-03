// Decompiled with JetBrains decompiler
// Type: App
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class App : MonoBehaviour
{
  public static bool debugFast2DPitchEngine = false;
  private readonly ValidateGameState validateGameState = new ValidateGameState();
  private Color redTextColour = new Color(1f, 0.0f, 0.0f);
  private Color orangeTextColour = new Color(1f, 0.44f, 0.0f);
  private Color oliveTextColour = new Color(0.63f, 0.81f, 0.0f);
  private Color greenTextColour = new Color(0.0f, 1f, 0.13f);
  private Color redTextColourFitness = Helpers.HexToColour("921000");
  private Color darkOrangeColourFitness = Helpers.HexToColour("7D2000");
  private Color orangeTextColourFitness = Helpers.HexToColour("D7702C");
  private Color darkerYellowTextColourFitness = Helpers.HexToColour("E7C600");
  private Color brigherYellowTextColourFitness = Helpers.HexToColour("EBFF2B");
  private Color slightGreenTextColourFitness = Helpers.HexToColour("B2FF35");
  private Color brighterGreenTextColourFitness = Helpers.HexToColour("5DFF3B");
  private Color greenTextColourFitness = Helpers.HexToColour("26D241");

  public static App instance { get; set; }

  public static Action<string> OnSaveGameEntered { get; set; }

  public static System.Action OnSaveGameExit { get; set; }

  public App() => Game.GetInstance();

  public bool HasParsedStaticData { get; set; }

  public int LoadedDataPackId { get; set; } = -1;

  public string LastSaveServerTimeTicks { get; set; }

  public bool DEBUG_TOOLS_PROCESSING { get; set; }

  public bool DEBUG_TOOLS_PROCESSING_MATCH_ENGINE { get; set; }

  public DateTime DEBUG_TOOLS_PROCESSING_DATE { get; set; }

  public List<LiveScoresOutput> g_LiveScores { get; set; } = new List<LiveScoresOutput>();

  public List<LiveScoresOutput> g_allGames { get; set; } = new List<LiveScoresOutput>();

  public List<LiveTableOutput> g_LiveTable { get; set; } = new List<LiveTableOutput>();

  public UI ui { get; set; }

  private string ClearSavedImagesPlayerPref { get; set; } = nameof (ClearSavedImagesPlayerPref);

  public string CustomerLang { get; set; } = "";

  public static bool debugAutoPickTeam { get; set; } = false;

  public App.PackState freePackState { get; set; }

  public List<TasklistTask> TasklistTasks { get; set; } = new List<TasklistTask>();

  public MatchdayBoost matchdayBoost { get; set; }

  public static bool SaveNextContinue { get; set; } = false;

  public bool hasSetSession { get; set; }

  public int NumGamesPlayedThisSession { get; set; }

  public bool PlayedFirstMatch => this.NumGamesPlayedThisSave > 0;

  public int NumGamesPlayedThisSave { get; set; }

  public int NumSeasonsPlayedThisSave { get; set; }

  public List<int> screenStack { get; set; } = new List<int>();

  public List<object> screenStackOpts { get; set; } = new List<object>();

  public SaveFileUpload upload { get; set; }

  public static string CurrencySymbol { get; set; } = "£";

  public static double CurrencyConversionRate { get; set; } = 1.0;

  public bool ReturningFromMatchday { get; set; }

  public bool SkipMatch { get; set; }

  public bool IsCreateClubSave { get; set; }

  public static bool StopGameContinue { get; set; } = false;

  public void Start()
  {
    if (Constants.isGameLoading)
      return;
    this.GameStart();
  }

  public void OnDestroy()
  {
  }

  public void GameStart()
  {
    ES2.Init();
    Stadium.yourGrassCut = 0;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) GameObject.Find("GameContainer").gameObject);
    if (PlayerPrefs.HasKey("PrefLang"))
    {
      this.CustomerLang = PlayerPrefs.GetString("PrefLang");
      Constants.usingRTL = Translation.RTLlanguages.Contains(this.CustomerLang);
    }
    else
      ModalController.Instance().ShowLanguageModal();
    if (PlayerPrefs.HasKey("prefcurrency"))
    {
      short num = (short) PlayerPrefs.GetInt("prefcurrency");
      if (Constants.CONST_CURRENCY_CONVERSION.ContainsKey(num))
        MonetaryHelpers.SetCurrency(num);
      else
        PlayerPrefs.DeleteKey("prefcurrency");
    }
    RuntimeErrorHandler instance = RuntimeErrorHandler.GetInstance();
    if ((UnityEngine.Object) instance != (UnityEngine.Object) null)
      instance.ShowErrorModalOnLoadIfRequired();
    this.InitGame();
  }

  public void InitGame()
  {
    if (Constants.runOnce)
    {
      Game.instance.OpenSqLiteServices();
      UI.GetInstance().HideGenericLoading();
      if (Game.instance.managedClub == null)
        App.LogConsole("App::InitGame() - managed club Null");
      else
        App.LogConsole("App::InitGame() - managed club length: " + Game.instance.managedClub.Length.ToString());
      Game.instance.InitDates();
      this.ui = GameObject.Find("UI").GetComponent<UI>();
      FormationData.Initialise();
      Messages.SetupMessageTemplateList();
      UserManagerProfileController.PopulateUserManagerLevels();
      ValueModifierController.PopulateStaticValueModifiers();
      if (!UI.GetInstance().instantMatchMode)
        this.StartGameServerLogicUpdate();
      if (!this.hasSetSession)
      {
        PlayerPrefs.SetInt("sessions", PlayerPrefs.GetInt("sessions", 0) + 1);
        PlayerPrefs.GetInt("sessions", 0);
        this.hasSetSession = true;
      }
      Game.instance.PostStaticLoad();
      if (!UI.GetInstance().instantMatchMode && CustomerDataController.Instance.FirstTimeUserProfile)
        this.StartCoroutine(this.WaitAndShowTermsModal(0.5f));
      this.upload = new SaveFileUpload();
      TasklistManager.CreateStartingTasks();
      Constants.runOnce = false;
      this.ClearSavedImagesIfRequired();
      this.StartCoroutine(this.UnloadUnusedAssets());
    }
    else
    {
      if (Game.instance.managedClub == null)
        return;
      this.ui = GameObject.Find("UI").GetComponent<UI>();
      this.upload = new SaveFileUpload();
      Game.instance.CheckForTicketPriceError();
    }
  }

  public IEnumerator ParseGameStaticDataIfNeeded(bool includeDefaultData)
  {
    if (!this.HasParsedStaticData)
    {
      UI.GetInstance().ShowGenericLoading(Translation.GetText("init-game-data"));
      yield return (object) 0;
      StaticDataParser.PopulateStaticData();
      if (includeDefaultData)
        DataPackController.GetInstance().ApplyDefaultDataPack();
    }
  }

  private void ClearSavedImagesIfRequired()
  {
    int num = (int) RemoteConfig.GetValue(RemoteKeys.ClearSavedImagesCount, 0.0);
    if (PlayerPrefs.GetInt(this.ClearSavedImagesPlayerPref, 0) >= num)
      return;
    ImageController.GetInstance().DeleteImageCacheDirectories();
    PlayerPrefs.SetInt(this.ClearSavedImagesPlayerPref, num);
  }

  public void StartGameServerLogicUpdate()
  {
    if (CustomerDataController.Instance.CustomerDataHolder == null)
      return;
    if (CustomerDataController.Instance.CustomerDataHolder.Metadata != null && CustomerDataController.Instance.CustomerDataHolder.Metadata.Version != null && !Debug.isDebugBuild && !CustomerDataController.Instance.IsValidApplicationVersion())
      ServerRequestController.Instance.showUpdateModal();
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata == null || CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile == null || !UserManagerProfileController.HasSpecialOfferExpired() || CustomerDataController.Instance.FirstTimeUserProfile)
      return;
    UserManagerProfileController.SpecialofferSetLogic(true);
  }

  public void ExitGame()
  {
    if (!UI.GetInstance().BackgroundCanvas.BackgroundImage.activeSelf)
      UI.GetInstance().BackgroundCanvas.BackgroundImage.SetActive(true);
    if ((UnityEngine.Object) UI.GetInstance().facilities3DPrefab != (UnityEngine.Object) null)
      UI.GetInstance().facilities3DPrefab.gameObject.SetActive(false);
    UI.GetInstance().ResetGameCanvasAndCamera();
    ModalController.Instance().CloseModal();
    UI.GetInstance().ShowGenericLoading();
    this.StartCoroutine(this.ExecuteExitCode());
  }

  public IEnumerator ExecuteExitCode()
  {
    App app = this;
    UI.GetInstance().ShowGenericLoading();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) app.StartCoroutine(App.ReloadSceneToMainMenu());
  }

  public static void ChangeLanguage(string langCode)
  {
    PlayerPrefs.SetString("PrefLang", langCode);
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
    {
      App.instance.CustomerLang = langCode;
      Constants.usingRTL = Translation.RTLlanguages.Contains(App.instance.CustomerLang);
    }
    UI.GetInstance().StartCoroutine(UI.GetInstance().ExecuteChangeLanguage());
  }

  public static IEnumerator ReloadSceneToMainMenu()
  {
    Game.instance.sqLiteService?.CloseConnectionWithGarbageCollection();
    GameObject gameObject = GameObject.Find("GameContainer").gameObject;
    App.instance = (App) null;
    TransfersController.instance = (TransfersController) null;
    TacticsController.Instance = (TacticsController) null;
    UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
    UI.screens.Clear();
    UI.Mode = GameMode.Club;
    ImageController.GetInstance().Clear();
    Constants.runOnce = true;
    Save.CurrentSlot = -1;
    GameStateChecker.SetGameStateOutGame();
    System.Action onSaveGameExit = App.OnSaveGameExit;
    if (onSaveGameExit != null)
      onSaveGameExit();
    DontDestroySingleton<SceneController>.Instance?.ResetCameraPosition();
    SceneManager.UnloadSceneAsync("SP_Generated_Scene");
    SceneManager.LoadScene("SP_Generated_Scene");
    yield return (object) null;
  }

  public IEnumerator UnloadUnusedAssets()
  {
    AsyncOperation unloading = Resources.UnloadUnusedAssets();
    while (!unloading.isDone)
      yield return (object) null;
  }

  public AwardsContainerList Goal50Awards(string seasonid)
  {
    return Game.instance.sqLiteService.playerAwardTbl.GetSeasonAward(AwardType.Goal50, seasonid);
  }

  public AwardsContainerList NxGnU19Awards(string seasonid)
  {
    return Game.instance.sqLiteService.playerAwardTbl.GetSeasonAward(AwardType.NxGnU19, seasonid);
  }

  public AwardsContainer GetLeagueSeasonAward(
    AwardType awardType,
    string seasonId,
    eLeagueDataId leagueDataId)
  {
    AwardsContainer leagueSeasonAward1 = (AwardsContainer) null;
    AwardsContainerList leagueSeasonAward2 = Game.instance.sqLiteService.playerAwardTbl.GetLeagueSeasonAward(awardType, seasonId, (int) leagueDataId);
    if (leagueSeasonAward2.List.Count == 1)
      leagueSeasonAward1 = leagueSeasonAward2.List[0];
    return leagueSeasonAward1;
  }

  public IEnumerator WaitAndShowTermsModal(float waitTime)
  {
    yield return (object) new WaitForSeconds(waitTime);
    ModalController.Instance().ShowTermsModal();
  }

  public bool IsGermanUser => this.CustomerLang == "de_DE";

  public void Awake()
  {
    if (Constants.isGameLoading)
      return;
    if ((UnityEngine.Object) App.instance == (UnityEngine.Object) null)
    {
      App.instance = this;
    }
    else
    {
      if (!((UnityEngine.Object) App.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  public static App GetInstance()
  {
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      return App.instance;
    App.LogConsole("There is no App instance object");
    return new App();
  }

  public async Task Init(short managedClubId, int seed)
  {
    PlayerData.SetUseFixedWageCalculation(true);
    LoadingProgress.Report(20f, Translation.GetText("loading-schedule-data"));
    UniTask uniTask = UniTask.DelayFrame(1);
    await uniTask;
    CountryAssociationID leagueCountry = Game.instance.Init(managedClubId, seed);
    FormationData.MakeGridPos();
    int existingManagerId = Game.instance.Init2(managedClubId);
    LoadingProgress.Report(40f, Translation.GetText("loading-fixture-data"));
    uniTask = UniTask.DelayFrame(1);
    await uniTask;
    Game.instance.LoadFixtureData();
    LoadingProgress.Report(60f, Translation.GetText("loading-squad-data"));
    uniTask = UniTask.DelayFrame(1);
    await uniTask;
    Game.instance.sqLiteService.NewGameStarted();
    Game.instance.Init3(managedClubId);
    LoadingProgress.Report(75f, Translation.GetText("loading-league"));
    uniTask = UniTask.DelayFrame(1);
    await uniTask;
    await UniTask.Yield();
    Game.instance.InitCreateClub();
    LoadingProgress.Report(85f, Translation.GetText("loading-transfer-data"));
    uniTask = UniTask.DelayFrame(1);
    await uniTask;
    await Game.instance.Init4(managedClubId);
    LoadingProgress.Report(90f, Translation.GetText("loading-please-wait"));
    List<string> seasonIdsForDate = Game.instance.g_association[leagueCountry].GetAllSeasonIDsForDate(Game.instance.StartDate);
    string latestSeasonID = seasonIdsForDate[seasonIdsForDate.Count - 1];
    Game.instance.Init5(latestSeasonID, leagueCountry, existingManagerId);
    LoadingProgress.Report(95f, Translation.GetText("loading-please-wait"));
    uniTask = UniTask.DelayFrame(1);
    await uniTask;
    Game.instance.Init6(managedClubId);
    Game.instance.Init7(managedClubId);
    GameHealthCheck.FixMultiSquadPlayersBug();
    this.InitialiseTrackingVariables();
    PlayerPrefs.SetString("prefdatevisitedtraining" + Save.CurrentSlot.ToString(), "0");
    Competition.ProgressCompetitionIfRequired();
    InternationalFriendly.AutoCreateInternationalFriendlies();
    Save.SaveData(Save.CurrentSlot, firstSave: true);
    App.instance.OnSaveGameStartedOrLoaded();
    FirebaseEventLogger.TrackNewGameEvent();
    LoadingProgress.Report(100f);
    ModalController.Instance().ShowStartingBalanceModal();
  }

  public void OnSaveGameStartedOrLoaded()
  {
    GameStateChecker.SetGameStateInGame();
    ShopController.Instance.ConsumeCashToAdd();
    NotificationController.Instance.ScheduleDailyNotifications();
    NotificationController.Instance.ScheduleNewSaveNoMatchNotification();
    Action<string> onSaveGameEntered = App.OnSaveGameEntered;
    if (onSaveGameEntered == null)
      return;
    onSaveGameEntered(Save.saveUID);
  }

  private void InitialiseTrackingVariables()
  {
    this.NumGamesPlayedThisSave = 0;
    this.NumSeasonsPlayedThisSave = 0;
  }

  public Color getColourForText(float Value)
  {
    if ((double) Value <= 2.0 || (double) Value <= 4.0)
      return this.redTextColour;
    if ((double) Value <= 6.0)
      return this.orangeTextColour;
    return (double) Value <= 8.0 ? this.oliveTextColour : this.greenTextColour;
  }

  public Color getColourForFitnessText(float Value)
  {
    if ((double) Value <= 60.0)
      return this.redTextColourFitness;
    if ((double) Value <= 60.0)
      return this.darkOrangeColourFitness;
    if ((double) Value <= 70.0)
      return this.orangeTextColourFitness;
    if ((double) Value <= 75.0)
      return this.darkerYellowTextColourFitness;
    if ((double) Value <= 80.0)
      return this.brigherYellowTextColourFitness;
    if ((double) Value <= 90.0)
      return this.slightGreenTextColourFitness;
    return (double) Value <= 95.0 ? this.brighterGreenTextColourFitness : this.greenTextColourFitness;
  }

  public float GetCashAmount(long cashAmount)
  {
    int num1 = (int) ShopHelpers.AverageTeamRatingForShopPricesOfClub(Game.instance.CurrentManagedClubId);
    float num2 = (float) cashAmount * Mathf.Pow((float) (((double) num1 + 1.0) / 100.0), 15f);
    return (double) num2 >= 250000.0 ? (float) (Math.Round((double) num2 / 250000.0) * 250000.0) : (float) (Math.Round((double) num2 / 1000.0) * 1000.0);
  }

  public void ResumeGameAfterMatch()
  {
    if (!this.ReturningFromMatchday)
      return;
    this.ui = GameObject.Find("UI").GetComponent<UI>();
    this.ui.CheckForOverlayElement(Constants.OverlayElement.TOP_BAR);
    this.ui.CheckForOverlayElement(Constants.OverlayElement.SideBar);
    GameObject.Find("SceneManager/CameraAnchor/GameCamera").GetComponent<Camera>().enabled = true;
    GameObject.Find("SceneManager/CameraAnchor/GameCamera").GetComponent<AudioListener>().enabled = true;
    Game.instance.Matchday.ProcessAfterMatchDay();
    ++this.NumGamesPlayedThisSession;
    PlayerPrefs.SetInt("gamesplayed", PlayerPrefs.GetInt("gamesplayed", 0) + 1);
    ReviewController.Instance.IncrementMatchPlayedTotal();
    PlayerPrefs.SetInt("matcheswithoutrewardad", PlayerPrefs.GetInt("matcheswithoutrewardad", 4) + 1);
    FirebaseEventLogger.TrackMatchCompleteEvents(Game.instance.g_matchday_nextfix);
    PlayerPrefs.Save();
    this.StartCoroutine(this.SetupScreenAfterMatch());
    StadiumGenerator.seatsMaterial = (Material) null;
    StadiumGenerator.seatsMaterialAway = (Material) null;
    StadiumGenerator.crowdMaterial = (Material) null;
    StadiumGenerator.pitchMaterial = (Material) null;
  }

  private IEnumerator SetupScreenAfterMatch()
  {
    yield return (object) new WaitForEndOfFrame();
    this.ui.DrawInGameUI();
    this.ReturningFromMatchday = false;
    if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick)
    {
      GameObject gameObject = GameObject.Find("matchPreviewScreen");
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        gameObject.SetActive(false);
    }
    if (this.DEBUG_TOOLS_PROCESSING_MATCH_ENGINE)
      App.instance.StartCoroutine(DebugTools.ContinueAfterMatchEngine());
  }

  public static void CheckManagedClubPlayers()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    PlayerSquad players = Club.GetPlayers(currentUserClubId);
    for (int key = 0; key < players.Count; ++key)
    {
      int id = players[key].Id;
      PlayerData playerData;
      if (Game.instance.g_PlayerData.TryGetValue(id, out playerData) && (int) playerData.ClubId != (int) currentUserClubId)
      {
        short clubId = playerData.ClubId;
        Game.instance.g_ClubData[(int) clubId].squad.RemovePlayer(playerData, eSquadAction.Ignore);
        playerData.ClubId = currentUserClubId;
        TransfersController.instance.HistoryManager.RemoveDuplicateClubForPlayerEntries(id, clubId);
      }
    }
  }

  public static void LogConsole(string log)
  {
  }

  public void ClearLiveScores()
  {
    this.g_LiveScores.Clear();
    this.g_LiveTable.Clear();
    this.g_allGames.Clear();
  }

  public enum PackState
  {
    Unknown,
    WaitForNextPack,
    PackAvailable,
    RewardVideoPackAvailable,
    Offline,
  }
}
