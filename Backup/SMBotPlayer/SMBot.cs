// Decompiled with JetBrains decompiler
// Type: SMBotPlayer.SMBot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using SMSeries.UI.MainMenu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace SMBotPlayer;

public class SMBot : MonoBehaviour
{
  private const float DefaultDelayInSeconds = 0.5f;
  private const string ContinueButtonPath = "LayoutContainer/Continue";
  private bool disableContinueForError = true;
  private MatchEngineType _matchEngineType;
  private int matchesPlayedCount;
  private List<string> errorsToIgnore = new List<string>()
  {
    "SMCameraController.UpdateCameraPositionTarget",
    "'TokenStorage' is missing the class attribute 'ExtensionOfNativeClass'"
  };

  public static SMBot Instance { get; private set; }

  public event EventHandler<bool> AllowPauseStatusChanged;

  public bool startNewGame { get; set; }

  public Continent newGameContinent { get; set; }

  public CountryAssociationID newGameAssociationId { get; set; } = CountryAssociationID.NoAssociation;

  public eLeagueDataId newGameLeagueId { get; set; } = eLeagueDataId.NoLeague;

  public short newGameClubId { get; set; }

  public CountryAssociationID newGameInternationalTeamId { get; set; } = CountryAssociationID.NoAssociation;

  public int saveSlot { get; set; } = 2;

  public bool profilingToolOn { get; set; }

  public int profilingToolXMatches { get; set; } = 10;

  public bool reloadAfterXthMatch { get; set; }

  public int reloadAfterMatchNum { get; set; }

  public bool deleteDBOnReload { get; set; }

  public bool DisableContinueForError
  {
    get => this.disableContinueForError;
    set
    {
      this.disableContinueForError = value;
      if (this.disableContinueForError || !App.StopGameContinue)
        return;
      App.StopGameContinue = false;
    }
  }

  public MatchEngineType matchEngineType
  {
    get => this._matchEngineType;
    set
    {
      this._matchEngineType = value;
      this.ConfigureMatchEngine();
    }
  }

  public bool allowPause { get; private set; }

  public bool isPaused { get; private set; }

  public void Pause()
  {
    if (!this.allowPause)
      return;
    this.isPaused = true;
  }

  public void UnPause() => this.isPaused = false;

  public static IEnumerator CreateSMBot()
  {
    yield return (object) App.instance.ParseGameStaticDataIfNeeded(true);
    ModalController.Instance().CloseAllModals();
    global::UI.GetInstance().HideGenericLoading();
    UnityEngine.Object.Instantiate<GameObject>((GameObject) UnityEngine.Resources.Load(nameof (SMBot)));
  }

  private void Awake()
  {
    if ((UnityEngine.Object) SMBot.Instance == (UnityEngine.Object) null)
    {
      SMBot.Instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  private IEnumerator Start()
  {
    SMBot smBot = this;
    if (smBot.saveSlot <= 0 && smBot.saveSlot > CustomerDataController.Instance.CustomerDataHolder.Userdata.SaveSlots)
      throw new Exception("Invalid save slot number");
    if (smBot.profilingToolOn)
    {
      smBot.disableContinueForError = false;
      UnityEngine.Object.Instantiate<GameObject>((GameObject) UnityEngine.Resources.Load("Profiler"));
    }
    if (smBot.startNewGame)
      yield return (object) smBot.StartCoroutine(smBot.StartNewGame());
    else
      yield return (object) smBot.StartCoroutine(smBot.LoadGame());
    yield return (object) Driver.Perform.WaitFor((Func<bool>) (() => Driver.Perform.IsActiveInHierarchy("LayoutContainer/Continue")));
    smBot.ConfigureMatchEngine();
    if (smBot.startNewGame && smBot.newGameInternationalTeamId != CountryAssociationID.NoAssociation)
      smBot.GetComponent<InternationalJobController>().TakeInternationalJob(smBot.newGameInternationalTeamId);
    yield return (object) smBot.StartCoroutine(smBot.PlayGame());
  }

  private void OnEnable()
  {
    this.InitialiseSMBot();
    Application.logMessageReceived += new Application.LogCallback(this.LogCallback);
  }

  private void OnDisable()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.LogCallback);
  }

  private void InitialiseSMBot()
  {
    ClubSacking.DisableUserSacking = true;
    InternationalJobController.DisableUserSacking = true;
    RuntimeErrorHandler.GetInstance()?.SetShoutAboutAllErrors(true);
    Save.EnableSaveSnapshots = true;
    AdsController.Instance.DisableInterstitialAds = true;
    ReviewController.Instance.IsDisabled = true;
    this.ConfigureErrorsToIgnore();
  }

  private void ConfigureErrorsToIgnore()
  {
    foreach (string str in JsonUtility.FromJson<RuntimeErrorHandler.ErrorSettings>(RemoteConfig.GetValue(RemoteKeys.ErrorSettings, "{\"ErrorsForSubmitBugModal\":[],\"ErrorsToIgnore\":[]}")).ErrorsToIgnore)
    {
      if (!this.errorsToIgnore.Contains(str))
        this.errorsToIgnore.Add(str);
    }
  }

  private void LogCallback(string condition, string stackTrace, LogType logType)
  {
    if (logType != LogType.Error && logType != LogType.Assert && logType != LogType.Exception || !this.disableContinueForError || this.IsErrorIgnoreable(condition, stackTrace))
      return;
    App.StopGameContinue = true;
  }

  private bool IsErrorIgnoreable(string condition, string stackTrace)
  {
    foreach (string str in this.errorsToIgnore)
    {
      if (condition.Contains(str) || stackTrace.Contains(str))
        return true;
    }
    return false;
  }

  private void Update()
  {
    if (!((UnityEngine.Object) SeController.instance != (UnityEngine.Object) null) || !((UnityEngine.Object) TacticsParent.Instance != (UnityEngine.Object) null) || !((UnityEngine.Object) TacticsScreen.Instance != (UnityEngine.Object) null) || !SeController.instance.IsMatchPaused && !TacticsScreen.Instance.gameObject.activeInHierarchy)
      return;
    base.StartCoroutine(this.HandleMatchPause());
  }

  private IEnumerator HandleMatchPause()
  {
    yield return (object) 0;
    if (TacticsScreen.Instance.gameObject.activeInHierarchy)
      TacticsControlParentSM.Instance.ConfirmBtn.GetComponent<Button>().onClick.Invoke();
    else
      SeController.instance.UnPauseGame();
  }

  private IEnumerator StartNewGame()
  {
    yield return (object) this.StartCoroutine(DataPackController.instance.LoadSelectedNamePack());
    if (DataPackController.instance.IsDataPackOutOfDate())
    {
      ModalController.Instance().ShowDataPackModal();
      string pathToButton = "DataPackModal/BottomPanel/ScrollView/Viewport/Content";
      yield return (object) this.StartCoroutine(Driver.Perform.WaitFor(new Func<bool>(condition)));
      GameObject go = GameObject.Find(pathToButton);
      yield return (object) this.StartCoroutine(Driver.Perform.WaitFor(new Func<bool>(condition2)));
      string name = go.transform.GetChild(1).name;
      yield return (object) this.ClickButtonNoDelay($"{pathToButton}/{name}/Select");

      bool condition() => Driver.Perform.IsActiveInHierarchy(pathToButton);

      bool condition2() => go.transform.childCount > 1;
    }
    yield return (object) this.ClickButton("NewGame");
    yield return (object) 0;
    if (this.newGameContinent == Continent.Europe)
      yield return (object) this.ClickButton("Europe/SelectBtn");
    else if (this.newGameContinent == Continent.Americas)
      yield return (object) this.ClickButton("Americas/SelectBtn");
    else
      yield return (object) this.ClickButton("Asia/SelectBtn");
    UnityEngine.Object.FindObjectOfType<ClubPickerScreen>().PickClubById(this.newGameClubId);
    yield return (object) this.ClickButton("ClubPicker/TeamInfo/TakeControlBtn");
    yield return (object) 0;
    if (Save.IsSaveSlotOccupied(1))
      yield return (object) this.ClickButton(this.GetSaveSlotButton());
  }

  private IEnumerator LoadGame()
  {
    yield return (object) this.ClickButton(nameof (LoadGame));
    yield return (object) this.ClickButton(this.GetSaveSlotButton());
  }

  private Button GetSaveSlotButton()
  {
    foreach (Transform transform in GameObject.Find("SaveSlotContainer/ScrollView/Viewport/Panel").transform)
    {
      if (transform.GetComponent<SaveLoadRow>().SaveSlotIndex == this.saveSlot - 1)
        return transform.Find("Button_Primary").GetComponent<Button>();
    }
    return (Button) null;
  }

  private IEnumerator PlayGame()
  {
    while (true)
    {
      do
      {
        this.allowPause = true;
        this.OnAllowPauseStatusChanged(this.allowPause);
        yield return (object) this.StartCoroutine(this.GoToNextMatch());
        this.allowPause = false;
        this.OnAllowPauseStatusChanged(this.allowPause);
        yield return (object) this.StartCoroutine(this.SelectMatchTactics());
        yield return (object) this.StartCoroutine(this.GetIntoMatch());
        if (this.matchEngineType != MatchEngineType.Skip_Match)
        {
          yield return (object) this.StartCoroutine(this.LoadIntoMatchScene());
          yield return (object) this.StartCoroutine(this.PlayMatch());
          yield return (object) this.StartCoroutine(this.LoadIntoMainScene());
          yield return (object) this.StartCoroutine(this.HandlePostMatch());
        }
        else
        {
          yield return (object) this.StartCoroutine(this.ClickPlayMatch());
          App.instance.ReturningFromMatchday = true;
          global::UI.ResetDictionaries();
          yield return (object) this.LoadEmptyScene();
          DontDestroySingleton<SceneController>.Instance.LoadMainScene();
          while (SceneManager.GetActiveScene().name != "SP_Generated_Scene")
            yield return (object) new WaitForSeconds(1f);
          yield return (object) this.StartCoroutine(this.HandlePostMatch());
        }
        ++this.matchesPlayedCount;
        if (this.profilingToolOn && this.matchesPlayedCount == this.profilingToolXMatches)
        {
          this.isPaused = true;
          ModalController.Instance().ShowConfirmModal("Profiling Complete", "Profiling Complete", (System.Action) (() => ModalController.Instance().CloseModal()));
        }
      }
      while (!this.reloadAfterXthMatch || this.matchesPlayedCount % this.reloadAfterMatchNum != 0);
      yield return (object) this.StartCoroutine(this.ReloadSaveGame());
    }
  }

  private IEnumerator LoadEmptyScene()
  {
    SceneManager.LoadScene("EmptyScene");
    while (SceneManager.GetActiveScene().name != "EmptyScene")
      yield return (object) new WaitForSeconds(1f);
    AsyncOperation asyncLoad = UnityEngine.Resources.UnloadUnusedAssets();
    while (!asyncLoad.isDone)
      yield return (object) null;
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  protected virtual void OnAllowPauseStatusChanged(bool allowPause)
  {
    EventHandler<bool> pauseStatusChanged = this.AllowPauseStatusChanged;
    if (pauseStatusChanged == null)
      return;
    pauseStatusChanged((object) this, allowPause);
  }

  private IEnumerator ReloadSaveGame()
  {
    yield return (object) this.ClickButtonNoDelay("TopBar(Clone)/LayoutContainer/Settings");
    yield return (object) this.ClickButtonNoDelay("SettingsModal/Container/Buttons/ExitButton");
    yield return (object) this.WaitForLoadingScreen();
    if (this.deleteDBOnReload)
    {
      yield return (object) this.StartCoroutine(Driver.Perform.WaitFor(new Func<bool>(condition2)));
      Game.instance.sqLiteService.CloseConnectionWithGarbageCollection();
      File.Delete($"{Application.persistentDataPath}/SM22_{this.saveSlot - 1}.db");
    }
    yield return (object) this.StartCoroutine(this.LoadGame());

    static bool condition2() => !Driver.Perform.IsActiveInHierarchy("GameLandingScreen");
  }

  private IEnumerator GoToNextMatch()
  {
    do
    {
      yield return (object) this.StartCoroutine(this.ContinueGame());
    }
    while (!this.IsMatchNow());
  }

  private IEnumerator SelectMatchTactics()
  {
    yield return (object) this.ClickButton("AutoPickButton (1)");
  }

  private IEnumerator GetIntoMatch()
  {
    yield return (object) this.ClickButton("LayoutContainer/Continue");
    yield return (object) new WaitForSeconds(1f);
    if (Driver.Perform.IsActiveInHierarchy("SquadNumber_Modal(Clone)"))
    {
      yield return (object) this.ClickButton("Buttons/AutoPick");
      yield return (object) this.ClickButton("Buttons/Submit");
      yield return (object) this.ClickButton("LayoutContainer/Continue");
      yield return (object) new WaitForSeconds(1f);
    }
    if (Driver.Perform.IsActiveInHierarchy("SquadNumber_Modal(Clone)"))
    {
      yield return (object) this.ClickButton("Buttons/AutoPick");
      yield return (object) this.ClickButton("Buttons/Submit");
      yield return (object) this.ClickButton("LayoutContainer/Continue");
      yield return (object) new WaitForSeconds(1f);
    }
    if (Driver.Perform.IsActiveInHierarchy("PreMatchPlayerBoost_Modal(Clone)"))
      yield return (object) this.ClickButton("PreMatchPlayerBoost_Modal(Clone)/Container/TopPanel/CloseBtn");
  }

  private IEnumerator LoadIntoMatchScene()
  {
    yield return (object) this.StartCoroutine(this.ClickPlayMatch());
    while (SceneManager.GetActiveScene().name != "Match")
      yield return (object) null;
  }

  private void ConfigureMatchEngine()
  {
    if (Save.CurrentSlot <= -1)
      return;
    if (this._matchEngineType == MatchEngineType.Skip_Match)
      Game.instance.CurrentManagedClub.MatchdayType = MatchdayType.EngineQuick;
    else
      Game.instance.CurrentManagedClub.MatchdayType = MatchdayType.Full3D;
  }

  private IEnumerator ClickPlayMatch()
  {
    if (this.matchEngineType == MatchEngineType.Full_Match)
      yield return (object) this.ClickButton("TopPanel/PlayMatch");
    else
      yield return (object) this.ClickButton("TopPanel/QuickMatch");
  }

  private IEnumerator PlayMatch()
  {
    yield return (object) this.StartCoroutine(Driver.Perform.WaitFor((Func<bool>) (() => SeController.instance.match != null)));
    while (!SeController.instance.HasFinishedMatch)
      yield return (object) new WaitForSeconds(1f);
    yield return (object) new WaitForSeconds(1f);
  }

  private IEnumerator LoadIntoMainScene()
  {
    yield return (object) this.ClickButton("MatchOverlay/EndContinueButton");
    while (SceneManager.GetActiveScene().name != "SP_Generated_Scene")
    {
      yield return (object) new WaitForSeconds(1f);
      if (Driver.Perform.IsActiveInHierarchy("MatchOverlay/EndContinueButton"))
        this.ClickButton("MatchOverlay/EndContinueButton");
    }
  }

  private IEnumerator HandlePostMatch()
  {
    yield return (object) this.StartCoroutine(Driver.Perform.WaitFor((Func<bool>) (() => Driver.Perform.IsActiveInHierarchy("MatchReportScreen(Clone)") && !App.instance.ReturningFromMatchday)));
    while (Driver.Perform.IsActiveInHierarchy("MatchReportScreen(Clone)"))
    {
      yield return (object) new WaitForSeconds(0.5f);
      if (Driver.Perform.IsActiveInHierarchy("LevelupModal(Clone)"))
        yield return (object) this.StartCoroutine(this.CloseMatchRewardsModal());
      else
        yield return (object) this.ClickButton("MatchReportScreen(Clone)/TopPanel/Button_Continue");
    }
    yield return (object) new WaitForSeconds(0.5f);
  }

  private IEnumerator CloseMatchRewardsModal()
  {
    if (Driver.Perform.IsActiveInHierarchy("LevelupModal(Clone)/MatchRewardPoints"))
      yield return (object) this.ClickButton("LevelupModal(Clone)/MatchRewardPoints/Buttons/Close");
    else if (Driver.Perform.IsActiveInHierarchy("LevelupModal(Clone)/BottomPanel"))
      yield return (object) this.ClickButton("LevelupModal(Clone)/BottomPanel/Panel/Close");
  }

  private IEnumerator ContinueGame()
  {
    yield return (object) new WaitForSeconds(0.5f);
    switch (this.GetActiveModal())
    {
      case "CompetitionWinnersModal(Clone)":
        yield return (object) this.ClickButton("CompetitionWinnersModal(Clone)/BottomPanel/ConfirmBtn");
        goto default;
      case "DailyLoginModal(Clone)":
        yield return (object) this.ClickButton("DailyLoginModal(Clone)/TopPanel/CloseBtn");
        goto default;
      case "DynamicShopOfferModal(Clone)":
        yield return (object) this.ClickButton("DynamicShopOfferModal(Clone)/TopPanel/CloseBtn");
        goto default;
      case "EnjoyModal(Clone)":
        yield return (object) this.ClickButton("EnjoyModal(Clone)/BottomPanel/Buttons/Yes");
        goto default;
      case "InboxModal(Clone)":
        yield return (object) this.ClickButton("InboxModal(Clone)/Container/TopPanel/CloseBtn");
        goto default;
      case "Investor_Modal(Clone)":
        yield return (object) this.ClickButton("Investor_Modal(Clone)/Container/Buttons/Button_Primary");
        goto default;
      case "JobOffersModal(Clone)":
        yield return (object) this.ClickButton("JobOffersModal(Clone)/TopPanel/CloseBtn");
        goto default;
      case "LevelupModal(Clone)":
        yield return (object) this.StartCoroutine(this.CloseMatchRewardsModal());
        goto default;
      case "LimitedTimeShopOffer(Clone)":
        yield return (object) this.ClickButton("LimitedTimeShopOffer(Clone)/TopPanel/CloseBtn");
        goto default;
      case "PreSeasonComp_Modal(Clone)":
        yield return (object) this.ClickButton("PreSeasonComp_Modal(Clone)/Container/TopPanel/Skip");
        goto default;
      case "StartingBalance_Modal(Clone)":
        yield return (object) this.ClickButton("StartingBalance_Modal(Clone)/Container/Content/Panel/Free");
        goto default;
      case "TutorialHolderPanel(Clone)":
        yield return (object) this.ClickButton("TutorialHolderPanel(Clone)/MiddleCentre/TopPanel/CloseBtn");
        goto default;
      case "VIPShopOffer(Clone)":
        yield return (object) this.ClickButton("VIPShopOffer(Clone)/TopPanel/CloseBtn");
        goto default;
      case null:
        yield return (object) this.WaitForLoadingScreen();
        yield return (object) this.StartCoroutine(Driver.Perform.WaitFor(new Func<bool>(condition)));
        if (Driver.Perform.IsActiveInHierarchy("cupDrawScreen"))
        {
          if (Driver.Perform.IsActiveInHierarchy("cupDrawScreen/Container/Headers/Buttons"))
          {
            yield return (object) this.ClickButton("cupDrawScreen/Container/Headers/Buttons/CompleteBtn");
            yield return (object) this.ClickButton("cupDrawScreen/Container/Headers/Buttons/FinishDrawBtn");
          }
          else if (Driver.Perform.IsActiveInHierarchy("cupDrawScreen/Container/Headers/Row"))
            yield return (object) this.ClickButton("cupDrawScreen/Container/CupDraw/FinishDrawButton");
          yield return (object) new WaitForSeconds(0.5f);
        }
        else if (Driver.Perform.IsActiveInHierarchy("EndofSeason_Screen(Clone)"))
          yield return (object) this.ClickButton("EndofSeason_Screen(Clone)/ScreenContainer/ContentHeader/Button_Continue");
        else if (Driver.Perform.IsActiveInHierarchy("International_SquadSelection_Modal(Clone)"))
        {
          yield return (object) this.ClickButton("Container/Buttons/Button_Secondary (1)");
          yield return (object) this.ClickButton("Container/Buttons/Button_Primary");
        }
        yield return (object) 0;
        if (!Driver.Perform.IsActiveInHierarchy("LayoutContainer/Continue"))
          break;
        yield return (object) this.ClickButton("LayoutContainer/Continue");
        break;
      default:
        yield return (object) new WaitForSeconds(0.5f);
        goto case null;
    }

    static bool condition()
    {
      return Driver.Perform.IsActiveInHierarchy("LayoutContainer/Continue") || Driver.Perform.IsActiveInHierarchy("cupDrawScreen") || Driver.Perform.IsActiveInHierarchy("EndofSeason_Screen(Clone)");
    }
  }

  private string GetActiveModal()
  {
    GameObject gameObject = GameObject.Find("OverlayCanvas/ModalPanel(Clone)/Content");
    string activeModal = (string) null;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
    {
      foreach (Transform transform in gameObject.transform)
      {
        if (transform.gameObject.activeSelf)
          activeModal = transform.name;
      }
    }
    return activeModal;
  }

  private bool IsMatchNow()
  {
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    return gMatchdayNextfix != (Fixture) null && gMatchdayNextfix.Time == Game.instance.CurrentDate && Driver.Perform.IsActiveInHierarchy("TacticsScreenPitch");
  }

  private IEnumerator StartCoroutine(IEnumerator routine)
  {
    SMBot smBot = this;
    while (smBot.isPaused)
      yield return (object) null;
    yield return (object) ((MonoBehaviour) smBot).StartCoroutine(routine);
  }

  private IEnumerator ClickButton(string buttonPath, float delay = 0.5f)
  {
    yield return (object) this.StartCoroutine(Driver.Perform.Click(buttonPath, delay));
  }

  private IEnumerator ClickButton(Button button, float delay = 0.5f)
  {
    yield return (object) this.StartCoroutine(Driver.Perform.Click(button, delay));
  }

  private IEnumerator ClickButtonNoDelay(string buttonPath)
  {
    yield return (object) this.StartCoroutine(Driver.Perform.Click(buttonPath));
  }

  private IEnumerator Select(ISelectHandler selectHandler, Transform transform, float delay = 0.5f)
  {
    yield return (object) Driver.Perform.Select(selectHandler, transform, delay);
  }

  private IEnumerator WaitForLoadingScreen()
  {
    yield return (object) Driver.Perform.WaitFor(new Func<bool>(condition));

    static bool condition()
    {
      return !Driver.Perform.IsActiveInHierarchy("OverlayCanvas/LoadSpinner/LoadingPanel") && !Driver.Perform.IsActiveInHierarchy("OverlayCanvas/Loading_Screen");
    }
  }
}
