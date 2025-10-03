// Decompiled with JetBrains decompiler
// Type: UI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using SMSeries.UI.Desktop;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UI : MonoBehaviour
{
  private const int DebugToolsKeyRequired = 100;
  public static Action<int, object> OnScreenChanged;
  public static GameMode Mode = GameMode.Club;
  private static global::UI instance;
  public static Dictionary<int, GameObject> screens = new Dictionary<int, GameObject>();
  public int g_currentscreen;
  private bool screenChanging;
  public GameObject screenHolder;
  public TopBar topBar;
  public SideBarMobile sideBar;
  private GameObject modalController;
  public GameObject facilities3DPrefab;
  [Header("Sprites")]
  public MoraleSpriteData moraleSpriteData;
  public bool isUltraThinScreen;
  public float screenMargin;
  private Vector2 screenReferenceResolution = new Vector2(1920f, 1080f);
  private float worldToPixelRatio = 0.01037037f;
  public bool backBtnPressed;
  public bool backButtonEnabled = true;
  public bool instantMatchMode;
  private int debugToolsKeyCount;
  [SerializeField]
  public LoadingScreen loadingScreen;

  public static Action<GameMode> OnGameModeSwitched { get; set; }

  public static bool IsClubMode => global::UI.Mode == GameMode.Club;

  public static void ContinueClick()
  {
    System.Action onContinueClick = global::UI.OnContinueClick;
    if (onContinueClick == null)
      return;
    onContinueClick();
  }

  public static event System.Action OnContinueClick;

  public ManagedTeamProfile CurrentTeamProfile
  {
    get
    {
      return global::UI.Mode != GameMode.Club ? (ManagedTeamProfile) Game.instance.ManagedInternationalTeamProfile : (ManagedTeamProfile) Game.instance.ManagedClubProfile;
    }
  }

  public GameObject OverlayCanvas { get; set; }

  public GameObject GameCanvas { get; set; }

  public BackgroundCanvas BackgroundCanvas { get; private set; }

  public DesktopCanvas DesktopCanvas { get; set; }

  public InboxScreen InboxScreen { get; private set; }

  public TacticsScreen TacticsScreen { get; private set; }

  public TacticsScreen InternationalTacticsScreen { get; private set; }

  public MatchdayResultsFixturesScreen MatchdayResultsFixturesScreen { get; private set; }

  public CupDrawScreen CupDrawScreen { get; private set; }

  public StadiumScreen StadiumScreen { get; private set; }

  public Facilities3D Facilities3D { get; private set; }

  public CreateClubScreen CreateClubScreen { get; private set; }

  public ClubPickerScreen ClubPickerScreen { get; private set; }

  public bool FacilityMode { get; private set; }

  public static global::UI GetInstance()
  {
    if ((UnityEngine.Object) global::UI.instance == (UnityEngine.Object) null)
    {
      GameObject gameObject = GameObject.Find(nameof (UI));
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        global::UI.instance = gameObject.GetComponent<global::UI>();
    }
    return global::UI.instance;
  }

  public static void SwitchMode(GameMode mode)
  {
    if (global::UI.Mode == mode)
      return;
    global::UI.Mode = mode;
    CrashReportLogging.Log("Switching to Mode: " + global::UI.Mode.ToString());
    Action<GameMode> gameModeSwitched = global::UI.OnGameModeSwitched;
    if (gameModeSwitched == null)
      return;
    gameModeSwitched(mode);
  }

  private static bool ScreenIsModeSpecific(int screenID, out GameMode gameMode)
  {
    bool flag = false;
    gameMode = GameMode.Club;
    switch (screenID)
    {
      case 4:
      case 9:
      case 13:
      case 14:
      case 15:
      case 20:
      case 23:
      case 41:
      case 43:
      case 51:
      case 52:
      case 53:
      case 54:
      case 60:
      case 61:
      case 62:
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 65:
      case 66:
      case 67:
      case 68:
      case 69:
      case 72:
      case 74:
      case 75:
      case 76:
      case 77:
      case 78:
      case 79:
      case 80 /*0x50*/:
      case 81:
      case 82:
      case 83:
      case 84:
      case 85:
      case 86:
      case 87:
      case 96 /*0x60*/:
      case 102:
      case 215:
        flag = true;
        gameMode = GameMode.Club;
        break;
      case 106:
      case 108:
      case 109:
      case 202:
      case 208 /*0xD0*/:
      case 209:
      case 210:
      case 211:
      case 212:
      case 213:
        flag = true;
        gameMode = GameMode.International;
        break;
    }
    return flag;
  }

  public short GetUserTeamIdFromGameMode()
  {
    return global::UI.Mode == GameMode.International ? (short) Game.instance.CurrentManagedAssociationId : Game.instance.CurrentManagedClubId;
  }

  private void GameModeSwitched(GameMode mode)
  {
    if (this.screenChanging)
      return;
    int screenID = mode == GameMode.Club ? 4 : 106;
    global::UI.GetInstance().ChangeScreen(screenID);
  }

  public static void UpdateContinueButton()
  {
    try
    {
      int num = Game.instance.CurrentManagedClub.messages.FirstOrDefault<Message>((Func<Message, bool>) (x => x.HasResponses && !x.Read)) != null ? 1 : 0;
      TMP_Text component = global::UI.GetInstance().OverlayCanvas.transform.Find("TopBar(Clone)/LayoutContainer/Continue/Text").GetComponent<TMP_Text>();
      if (num != 0)
      {
        if (TutorialHolderPanel.TutorialPanelActive)
          return;
        component.SetText(Translation.GetText("respond"));
      }
      else
        component.SetText(Translation.GetText("continue"));
    }
    catch (Exception ex)
    {
    }
  }

  public static void ResetDictionaries() => global::UI.screens = new Dictionary<int, GameObject>();

  public static void ScrollToTop(RectTransform rectTransform, bool y = true, float pos = -100000f)
  {
    if (y)
      rectTransform.localPosition = (Vector3) new Vector2(rectTransform.localPosition.x, pos);
    else
      rectTransform.localPosition = (Vector3) new Vector2(pos * -1f, rectTransform.localPosition.y);
  }

  private void Awake()
  {
    if (!((UnityEngine.Object) global::UI.instance == (UnityEngine.Object) null))
      return;
    global::UI.instance = this;
  }

  private void OnEnable() => global::UI.OnGameModeSwitched += new Action<GameMode>(this.GameModeSwitched);

  private void OnDisable() => global::UI.OnGameModeSwitched -= new Action<GameMode>(this.GameModeSwitched);

  private void Update()
  {
    if (!Input.GetKeyUp(KeyCode.Escape))
      return;
    BackButtonAction.ButtonPressed();
  }

  public IEnumerator ExecuteChangeLanguage()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    global::UI ui = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      Translation.LoadTranslationFromFile();
      string str = PlayerPrefs.GetString("PrefLang");
      Constants.usingRTL = Translation.RTLlanguages.Contains(str);
      AnalyticsController.LogEvent("languageSelect", "language", FirebaseEventParam.GetGameLanguageParamValue());
      ui.StartCoroutine(App.ReloadSceneToMainMenu());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    ui.ShowLoadingSpinner();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void UnityEditorInput()
  {
    if (Input.GetKey(KeyCode.Z))
    {
      if (this.debugToolsKeyCount++ != 100)
        return;
      GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools").gameObject;
      if (!gameObject.activeSelf)
      {
        this.debugToolsKeyCount = 0;
        DebugTools.DrawDebugTools();
        gameObject.SetActive(true);
      }
      else
        gameObject.SetActive(false);
    }
    else if (Input.GetKeyUp(KeyCode.Escape))
      BackButtonAction.ButtonPressed();
    else
      this.debugToolsKeyCount = 0;
  }

  private void DrawOverlayUI()
  {
    foreach (Transform transform in this.OverlayCanvas.transform)
    {
      if (transform.CompareTag("MainOverlay"))
        transform.gameObject.SetActive(true);
    }
    this.CheckForOverlayElement(Constants.OverlayElement.TOP_BAR);
    this.CheckForOverlayElement(Constants.OverlayElement.SideBar);
    this.CheckForOverlayElement(Constants.OverlayElement.MODAL_CONTROLLER);
    if (this.g_currentscreen == 0)
      this.g_currentscreen = 4;
    this.OverlaySpecifics(this.g_currentscreen);
  }

  public void SetupUI()
  {
    this.OverlayCanvas = GameObject.Find("OverlayCanvas");
    this.GameCanvas = GameObject.Find("GameCanvas");
    this.BackgroundCanvas = GameObject.Find("BackgroundCanvas").GetComponent<BackgroundCanvas>();
    float num1 = 1.77777779f;
    double num2 = (double) Screen.width / (double) Screen.height;
    float num3 = (float) num2 / num1;
    this.worldToPixelRatio = (float) ((double) DontDestroySingleton<SceneController>.Instance.MainCamera.orthographicSize * 2.0 / 1080.0) * num3;
    this.GameCanvas.transform.localScale = new Vector3(this.worldToPixelRatio, this.worldToPixelRatio, this.worldToPixelRatio);
    this.GameCanvas.GetComponent<RectTransform>().sizeDelta = new Vector2(1920f, 1080f / num3);
    if (num2 > (double) num1 + 0.05000000074505806)
    {
      this.isUltraThinScreen = true;
      this.screenReferenceResolution.x = 1080f / (float) Screen.height * (float) Screen.width;
      Rect safeArea = Screen.safeArea;
      this.screenMargin = Mathf.Max(1080f / (float) Screen.height * safeArea.xMin, (float) (1080.0 / (double) Screen.height * ((double) Screen.width - (double) safeArea.xMax)));
      CanvasScaler component1 = this.GameCanvas.GetComponent<CanvasScaler>();
      CanvasScaler component2 = this.OverlayCanvas.GetComponent<CanvasScaler>();
      CanvasScaler component3 = this.BackgroundCanvas.GetComponent<CanvasScaler>();
      component1.referenceResolution = this.screenReferenceResolution;
      component2.referenceResolution = this.screenReferenceResolution;
      Vector2 referenceResolution = this.screenReferenceResolution;
      component3.referenceResolution = referenceResolution;
      this.worldToPixelRatio = (float) ((double) DontDestroySingleton<SceneController>.Instance.MainCamera.orthographicSize * 2.0 / 1080.0);
      this.GameCanvas.transform.localScale = new Vector3(this.worldToPixelRatio, this.worldToPixelRatio, this.worldToPixelRatio);
      this.GameCanvas.GetComponent<RectTransform>().sizeDelta = this.screenReferenceResolution;
    }
    if (this.isUltraThinScreen)
    {
      this.GameCanvas = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("ThinScreenScaler"), this.GameCanvas.transform, false);
      this.GameCanvas.GetComponent<RectTransform>().offsetMin = new Vector2(this.screenMargin, 0.0f);
      this.GameCanvas.GetComponent<RectTransform>().offsetMax = new Vector2(-this.screenMargin, 0.0f);
      this.GameCanvas.name = "ThinScreenScaler";
    }
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      App.instance.ResumeGameAfterMatch();
    if (!App.instance.ReturningFromMatchday)
      return;
    AudioController.Instance.LoadBackgroundMusic(AudioController.SoundToPlay.MENU_BACKGROUND);
  }

  public void SetupUIMatch() => this.OverlayCanvas = GameObject.Find("OverlayCanvasMatch");

  public void SetupClubOverviewScreenForNewJob()
  {
    this.ClearScreens();
    this.ChangeScreen(4, (object) false);
    this.ResetFacilities3DPrefab();
  }

  public void RemoveScreen(int screenId)
  {
    GameObject gameObject;
    if (!global::UI.screens.TryGetValue(screenId, out gameObject))
      return;
    global::UI.screens.Remove(screenId);
    UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
  }

  public void ClearScreens()
  {
    this.g_currentscreen = -1;
    foreach (KeyValuePair<int, GameObject> screen in global::UI.screens)
    {
      if ((UnityEngine.Object) screen.Value != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) screen.Value);
    }
    global::UI.screens = new Dictionary<int, GameObject>();
  }

  public Sprite GetMoralSprite(int morale) => this.moraleSpriteData.GetMoralSprite(morale);

  public Sprite GetDevelopmentSprite(PlayerRatingState playerRatingState)
  {
    return this.moraleSpriteData.GetDevelopmentSprite(playerRatingState);
  }

  public Sprite GetPatienceSprite(double patience)
  {
    return this.moraleSpriteData.GetPatienceSprite(patience);
  }

  public void DeleteStartingScreens()
  {
    int[] numArray = new int[3]{ 0, 2, 103 };
    for (int index = 0; index < numArray.Length; ++index)
    {
      if (global::UI.screens.ContainsKey(numArray[index]))
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) global::UI.screens[numArray[index]]);
        global::UI.screens.Remove(numArray[index]);
      }
    }
    UnityEngine.Object.Destroy((UnityEngine.Object) NewGameController.Instance.gameObject);
  }

  public void AddToStack(int screenID, object opts)
  {
    if (App.instance.screenStack.Count != 0)
    {
      List<int> screenStack = App.instance.screenStack;
      if (this.GetParentScreenId(screenStack[screenStack.Count - 1]) == this.GetParentScreenId(screenID))
        return;
    }
    App.instance.screenStack.Add(screenID);
    App.instance.screenStackOpts.Add(opts);
  }

  public void ClearStack()
  {
    App.instance.screenStack.Clear();
    App.instance.screenStackOpts.Clear();
  }

  public void RemoveFromStack(int index)
  {
    App.instance.screenStack.RemoveAt(index);
    App.instance.screenStackOpts.RemoveAt(index);
    this.RemoveDuplicateNeighboursFromStack();
  }

  private void RemoveDuplicateNeighboursFromStack()
  {
    for (int index = App.instance.screenStack.Count - 1; index > 0; --index)
    {
      if (App.instance.screenStack[index] == App.instance.screenStack[index - 1])
      {
        App.instance.screenStack.RemoveAt(index);
        App.instance.screenStackOpts.RemoveAt(index);
      }
    }
  }

  public void RemoveScreenFromStack(int screenID)
  {
    if (!App.instance.screenStack.Contains(screenID))
      return;
    App.instance.screenStack.Remove(screenID);
  }

  public int GetParentScreenId(int screenId)
  {
    switch (screenId)
    {
      case 6:
      case 40:
      case 46:
      case 50:
      case 71:
      case 92:
      case 214:
        return 40;
      case 9:
      case 14:
      case 51:
      case 52:
      case 60:
      case 61:
        return 9;
      case 15:
      case 23:
      case 53:
      case 54:
      case 56:
      case 96 /*0x60*/:
        return 15;
      case 76:
      case 77:
      case 78:
      case 79:
      case 80 /*0x50*/:
      case 81:
      case 82:
      case 83:
      case 84:
      case 85:
      case 86:
      case 87:
      case 203:
      case 204:
      case 205:
      case 206:
      case 215:
        return 76;
      case 109:
      case 209:
      case 210:
      case 211:
      case 212:
      case 213:
        return 109;
      default:
        return screenId;
    }
  }

  public async void ContinueButtonClick(Button continueButton, Button secondaryButton = null)
  {
    global::UI ui = this;
    if (App.StopGameContinue)
      return;
    CrashReportLogging.LogToConsole($"ContinueButtonClick - Game.instance.CurrentManagedClub is NULL? {Game.instance.CurrentManagedClub == null}");
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.HasResponses && !x.Read)).ToList<Message>();
    if (list.Count > 0)
    {
      ui.StartCoroutine(ui.InboxMessageHasResponses(list[0]));
    }
    else
    {
      global::UI.ContinueClick();
      global::UI.UpdateContinueButton();
      RandomEvent.MEDIA_QUESTION_SENT_TODAY = false;
      ui.ShowLoadingSpinner();
      if ((UnityEngine.Object) continueButton != (UnityEngine.Object) null)
        continueButton.interactable = false;
      if ((UnityEngine.Object) secondaryButton != (UnityEngine.Object) null)
        secondaryButton.interactable = false;
      CrashReportLogging.LogToConsole("ContinueButtonClick - Starting Async Coroutine");
      await Game.instance.Continue();
      if (Game.instance.Matchday.FlowPosition == FlowPosition.Tactics && Game.instance.g_matchday_nextfix != (Fixture) null)
      {
        int num = Game.instance.g_matchday_nextfix.IsClubMode ? 1 : 0;
      }
      if ((UnityEngine.Object) continueButton != (UnityEngine.Object) null)
        continueButton.interactable = true;
      if ((UnityEngine.Object) secondaryButton != (UnityEngine.Object) null)
        secondaryButton.interactable = true;
      ui.loadingScreen.gameObject.SetActive(false);
    }
  }

  public IEnumerator InboxMessageHasResponses(Message messageFound)
  {
    int messageIDFound = messageFound.MessageId;
    CrashReportLogging.LogToConsole($"SM25-1199 - messageFound is null? {messageFound == null}");
    if (messageIDFound >= 0)
    {
      if (this.g_currentscreen != 26)
        this.ChangeScreen(26, (object) messageIDFound);
      CrashReportLogging.LogToConsole($"SM25-1199 - InboxScreen is null? {(UnityEngine.Object) this.InboxScreen == (UnityEngine.Object) null}");
      this.InboxScreen.RefreshMessage(messageIDFound);
      yield return (object) new WaitForEndOfFrame();
      this.InboxScreen.ScrollTo(messageIDFound);
    }
  }

  public void ShowLoadingSpinner()
  {
    CrashReportLogging.LogToConsole($"SM25-987 - Game.instance is null? {(UnityEngine.Object) Game.instance == (UnityEngine.Object) null}");
    if ((UnityEngine.Object) Game.instance != (UnityEngine.Object) null)
      CrashReportLogging.LogToConsole($"SM25-987 - Game.instance.Matchday is null? {Game.instance.Matchday == null}");
    CrashReportLogging.LogToConsole($"SM25-987 - UI.GetInstance() is null? {(UnityEngine.Object) global::UI.GetInstance() == (UnityEngine.Object) null}");
    if (Game.instance.Matchday.FlowPosition != FlowPosition.Off && !Game.instance.Matchday.IsInMatchDay || Game.instance.Matchday.FlowPosition == FlowPosition.TypeSelectA)
      return;
    global::UI.GetInstance().ShowGenericLoading();
  }

  public void SetNewsFeedTime()
  {
    GameObject gameObject = (GameObject) null;
    if (global::UI.GetInstance().g_currentscreen == 0)
      gameObject = global::UI.screens[0].transform.Find("SocialMedia/NewsFeed").gameObject.transform.Find("MessageBlob").gameObject;
    long timeMilliseconds = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.NewsFeedLastViewed >= timeMilliseconds)
      return;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
      gameObject.SetActive(false);
    CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.NewsFeedLastViewed = timeMilliseconds;
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public void SwitchToNewGameScreen(int screenId)
  {
    if (!global::UI.screens.ContainsKey(screenId))
      this.CreateScreen(screenId);
    CrashReportLogging.LogToConsole("NewGameCoroutine - Hide splash");
    global::UI.screens[0].SetActive(false);
    CrashReportLogging.LogToConsole("NewGameCoroutine - Show club picker screen");
    global::UI.screens[screenId].SetActive(true);
  }

  public async void LoadSaveGameButtonClickHandler(int slotID)
  {
    if (RemoteConfig.GetValue(RemoteKeys.DisableLoading, false))
    {
      ToastController.Instance.ShowToast("Loading games is currently disabled, please try again later.");
    }
    else
    {
      CrashReportLogging.Log($"Loading game from save slot: {slotID}");
      global::UI.screens[0].SetActive(false);
      this.loadingScreen.DisplayProgress(Translation.GetText("loading-save-game"));
      await Save.LoadData(slotID);
      if (Save.LoadGameFailure)
      {
        Save.LoadGameFailure = false;
        Helpers.ShowToast(Translation.GetText("load-game-failed"));
        LoadingProgress.Report(100f);
        ModalController.Instance().StartCoroutine(this.ReloadScene());
        global::UI.screens[0].SetActive(true);
      }
      else
      {
        this.DeleteStartingScreens();
        this.DrawInGameUI();
        if (Game.instance.CurrentManagedClub.sacked)
          ModalController.Instance().ShowSackedModal();
        if (App.instance.IsCreateClubSave)
          Game.instance.CaCGameOverManager.CheckGameOver();
      }
      LoadingProgress.Report(100f);
    }
  }

  private IEnumerator ReloadScene()
  {
    global::UI ui = this;
    yield return (object) new WaitForSeconds(1f);
    ui.StartCoroutine(App.ReloadSceneToMainMenu());
    yield return (object) null;
  }

  public void ShowGenericLoading(string specificText = null)
  {
    this.loadingScreen.DisplayGeneric(specificText);
  }

  public void HideGenericLoading() => this.loadingScreen.gameObject.SetActive(false);

  public void DrawInGameUI()
  {
    this.CheckForOverlayElement(Constants.OverlayElement.TOP_BAR);
    this.CheckForOverlayElement(Constants.OverlayElement.SideBar);
    this.CheckForOverlayElement(Constants.OverlayElement.DesktopCanvas);
    if (!App.instance.ReturningFromMatchday)
      this.ChangeScreen(4);
    this.DrawOverlayUI();
  }

  public bool IsFacilityScreen(int screenID)
  {
    switch (screenID)
    {
      case 13:
      case 20:
      case 41:
      case 43:
      case 45:
      case 62:
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 65:
      case 66:
      case 67:
      case 68:
      case 69:
      case 72:
      case 73:
      case 74:
      case 75:
      case 102:
        return true;
      default:
        return false;
    }
  }

  public FacilitySection.Type GetFacilityScreenType(int screenID)
  {
    switch (screenID)
    {
      case 13:
      case 67:
      case 68:
      case 69:
        return FacilitySection.Type.TRAINING;
      case 20:
      case 64 /*0x40*/:
      case 65:
      case 66:
        return FacilitySection.Type.SCOUTING;
      case 41:
      case 62:
      case 63 /*0x3F*/:
      case 72:
        return FacilitySection.Type.YOUTH_ACADEMY;
      case 43:
        return FacilitySection.Type.STADIUM;
      case 73:
      case 74:
      case 75:
      case 102:
        return FacilitySection.Type.CLUB_ZONE;
      default:
        return FacilitySection.Type.OVERVIEW;
    }
  }

  public GameObject LoadScreenFromResources(ref GameObject obj, string screenName, string path)
  {
    if (path != "")
    {
      string str = path;
      if (str[str.Length - 1] != '/')
        path += "/";
    }
    Transform transform = this.GameCanvas.transform;
    obj = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(path + screenName), transform, false);
    return obj;
  }

  public void CreateScreen(int screenID)
  {
    Transform parent = this.GameCanvas.transform;
    if ((UnityEngine.Object) this.DesktopCanvas != (UnityEngine.Object) null)
      parent = this.DesktopCanvas.ScreenParent;
    GameObject gameObject = (GameObject) null;
    switch (screenID)
    {
      case 2:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("ClubPicker_Screen"), parent, false);
        gameObject.name = "ClubPickerScreen";
        this.ClubPickerScreen = gameObject.GetComponent<ClubPickerScreen>();
        break;
      case 4:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(4)), parent);
        global::UI.screens.Add(4, gameObject);
        break;
      case 6:
      case 40:
      case 46:
      case 50:
      case 71:
      case 92:
      case 214:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(40)), parent);
        global::UI.screens.Add(40, gameObject);
        global::UI.screens.Add(92, gameObject);
        global::UI.screens.Add(71, gameObject);
        global::UI.screens.Add(50, gameObject);
        global::UI.screens.Add(6, gameObject);
        global::UI.screens.Add(214, gameObject);
        global::UI.screens.Add(46, gameObject);
        break;
      case 9:
      case 51:
      case 52:
      case 61:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(9)), parent);
        global::UI.screens.Add(9, gameObject);
        global::UI.screens.Add(51, gameObject);
        global::UI.screens.Add(52, gameObject);
        global::UI.screens.Add(61, gameObject);
        break;
      case 13:
      case 20:
      case 41:
      case 62:
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 65:
      case 66:
      case 67:
      case 68:
      case 69:
      case 72:
      case 73:
      case 74:
      case 75:
      case 102:
        if (screenID <= 20)
        {
          if (screenID != 13)
          {
            if (screenID != 20)
              break;
          }
          else
            goto label_34;
        }
        else
        {
          if (screenID != 41)
          {
            switch (screenID - 62)
            {
              case 0:
              case 1:
              case 10:
                break;
              case 2:
              case 3:
              case 4:
                goto label_33;
              case 5:
              case 6:
              case 7:
                goto label_34;
              case 8:
              case 9:
                goto label_36;
              case 11:
              case 12:
              case 13:
                gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(102)), parent);
                gameObject.SetActive(true);
                global::UI.screens.Add(102, gameObject);
                global::UI.screens.Add(73, gameObject);
                global::UI.screens.Add(74, gameObject);
                global::UI.screens.Add(75, gameObject);
                goto label_36;
              default:
                if (screenID == 102)
                  goto case 11;
                goto label_36;
            }
          }
          gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(41)), parent);
          gameObject.SetActive(true);
          global::UI.screens.Add(41, gameObject);
          global::UI.screens.Add(62, gameObject);
          global::UI.screens.Add(63 /*0x3F*/, gameObject);
          global::UI.screens.Add(72, gameObject);
          break;
        }
label_33:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(20)), parent);
        gameObject.SetActive(true);
        global::UI.screens.Add(20, gameObject);
        global::UI.screens.Add(65, gameObject);
        global::UI.screens.Add(64 /*0x40*/, gameObject);
        global::UI.screens.Add(66, gameObject);
        break;
label_34:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(13)), parent);
        gameObject.SetActive(true);
        global::UI.screens.Add(13, gameObject);
        global::UI.screens.Add(67, gameObject);
        global::UI.screens.Add(68, gameObject);
        global::UI.screens.Add(69, gameObject);
        break;
      case 14:
      case 60:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(14)), parent);
        global::UI.screens.Add(14, gameObject);
        global::UI.screens.Add(60, gameObject);
        this.TacticsScreen = gameObject.GetComponentInChildren<TacticsScreen>();
        break;
      case 15:
      case 23:
      case 53:
      case 54:
      case 56:
      case 96 /*0x60*/:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(15)), parent);
        global::UI.screens.Add(15, gameObject);
        global::UI.screens.Add(23, gameObject);
        global::UI.screens.Add(53, gameObject);
        global::UI.screens.Add(54, gameObject);
        global::UI.screens.Add(96 /*0x60*/, gameObject);
        global::UI.screens.Add(56, gameObject);
        break;
      case 19:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("MatchDayResultsFixtures_Screen"), parent);
        gameObject.name = "matchdayResultsFixturesScreen";
        this.MatchdayResultsFixturesScreen = gameObject.GetComponent<MatchdayResultsFixturesScreen>();
        break;
      case 22:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("Screens/ContinentPickerScreen"), parent, false);
        gameObject.name = "continentPickerScreen";
        break;
      case 26:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(26)), parent);
        global::UI.screens.Add(26, gameObject);
        this.InboxScreen = gameObject.GetComponent<InboxScreen>();
        this.InboxScreen.DrawInboxScreen();
        break;
      case 34:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("MatchPreviewLineupsScreen"), parent);
        gameObject.name = "matchPreviewScreen";
        break;
      case 36:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("CupDrawScreen"), parent);
        gameObject.name = "cupDrawScreen";
        this.CupDrawScreen = gameObject.GetComponent<CupDrawScreen>();
        break;
      case 43:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(43)), parent);
        gameObject.name = "stadiumScreen";
        this.StadiumScreen = gameObject.GetComponent<StadiumScreen>();
        break;
      case 45:
        gameObject = this.LoadScreenFromResources(ref gameObject, "FacilitiesOverviewScreen", "Screens");
        gameObject.name = "facilitiesOverviewScreen";
        break;
      case 76:
      case 77:
      case 78:
      case 79:
      case 80 /*0x50*/:
      case 81:
      case 82:
      case 83:
      case 84:
      case 85:
      case 86:
      case 87:
      case 203:
      case 204:
      case 205:
      case 206:
      case 215:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(77)), parent);
        global::UI.screens.Add(76, gameObject);
        global::UI.screens.Add(77, gameObject);
        global::UI.screens.Add(78, gameObject);
        global::UI.screens.Add(87, gameObject);
        global::UI.screens.Add(215, gameObject);
        global::UI.screens.Add(79, gameObject);
        global::UI.screens.Add(80 /*0x50*/, gameObject);
        global::UI.screens.Add(81, gameObject);
        global::UI.screens.Add(86, gameObject);
        global::UI.screens.Add(82, gameObject);
        global::UI.screens.Add(83, gameObject);
        global::UI.screens.Add(84, gameObject);
        global::UI.screens.Add(85, gameObject);
        global::UI.screens.Add(203, gameObject);
        global::UI.screens.Add(204, gameObject);
        global::UI.screens.Add(205, gameObject);
        global::UI.screens.Add(206, gameObject);
        break;
      case 95:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(95)), parent);
        break;
      case 97:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("EndofSeason_Screen"), parent, false);
        break;
      case 103:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("CreateClub_Modal"), parent, false);
        this.CreateClubScreen = gameObject.GetComponent<CreateClubScreen>();
        break;
      case 106:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(106)), parent);
        global::UI.screens.Add(106, gameObject);
        break;
      case 109:
      case 211:
      case 212:
      case 213:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(109)), parent);
        gameObject.SetActive(true);
        global::UI.screens.Add(109, gameObject);
        global::UI.screens.Add(212, gameObject);
        global::UI.screens.Add(211, gameObject);
        global::UI.screens.Add(213, gameObject);
        break;
      case 207:
        gameObject = this.LoadScreenFromResources(ref gameObject, "InternationalCompOverviewScreen", "Screens");
        gameObject.name = "InternationalCompOverviewScreen";
        gameObject.SetActive(true);
        global::UI.screens.Add(207, gameObject);
        break;
      case 208 /*0xD0*/:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(208 /*0xD0*/)), parent);
        gameObject.SetActive(true);
        global::UI.screens.Add(208 /*0xD0*/, gameObject);
        break;
      case 209:
      case 210:
        gameObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(this.GetScreenName(209)), parent);
        gameObject.SetActive(true);
        global::UI.screens.Add(209, gameObject);
        global::UI.screens.Add(210, gameObject);
        this.InternationalTacticsScreen = gameObject.GetComponentInChildren<TacticsScreen>();
        break;
    }
label_36:
    if (!((UnityEngine.Object) gameObject != (UnityEngine.Object) null))
      return;
    if (!global::UI.screens.ContainsKey(screenID))
      global::UI.screens.Add(screenID, gameObject);
    if (this.IsFacilityScreen(screenID))
    {
      this.SetOrInitFacilitiesMap();
    }
    else
    {
      if ((UnityEngine.Object) this.facilities3DPrefab != (UnityEngine.Object) null)
        this.facilities3DPrefab.SetActive(false);
      this.BackgroundCanvas.BackgroundImage.SetActive(true);
    }
    gameObject.GetComponent<RectTransform>().StretchToParent();
  }

  private string GetScreenName(int screenId)
  {
    string screenName = "";
    switch (screenId)
    {
      case 4:
        screenName = "OverviewScreen";
        break;
      case 9:
        screenName = "TeamScreen";
        break;
      case 13:
        screenName = "TrainingLanding";
        break;
      case 14:
        screenName = "TacticsScreen";
        break;
      case 15:
        screenName = "ManagerScreen";
        break;
      case 20:
        screenName = "ScoutingLanding";
        break;
      case 26:
        screenName = "InboxScreen";
        break;
      case 40:
        screenName = "TransfersScreen";
        break;
      case 41:
        screenName = "YouthLanding";
        break;
      case 43:
        screenName = "Stadium_Screen";
        break;
      case 77:
        screenName = "CompetitionsScreen";
        break;
      case 95:
        screenName = "ScheduleScreen";
        break;
      case 102:
        screenName = "ClubZoneLanding";
        break;
      case 106:
        screenName = "OverviewScreen_International";
        break;
      case 109:
        screenName = "TeamScreen_International";
        break;
      case 208 /*0xD0*/:
        screenName = "ManagerScreen_International";
        break;
      case 209:
        screenName = "TacticsScreen_International";
        break;
    }
    if (this.HasDesktopVariant(screenId))
      screenName = $"Desktop/{screenName}_Desktop";
    return screenName;
  }

  private bool HasDesktopVariant(int screenId)
  {
    bool flag;
    switch (screenId)
    {
      case 4:
      case 9:
      case 13:
      case 14:
      case 15:
      case 20:
      case 26:
      case 40:
      case 41:
      case 43:
      case 77:
      case 95:
      case 102:
      case 106:
      case 109:
      case 208 /*0xD0*/:
      case 209:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  private void SetOrInitFacilitiesMap()
  {
    if ((UnityEngine.Object) this.facilities3DPrefab == (UnityEngine.Object) null)
    {
      this.facilities3DPrefab = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("Facilities/SM21_Map/Prefabs/Desktop/Map_Desktop"));
      this.facilities3DPrefab.name = "facilities3D";
      this.Facilities3D = this.facilities3DPrefab.GetComponent<Facilities3D>();
      this.Facilities3D.InstantlyJumpToPosition(FacilitySection.Type.OVERVIEW);
    }
    else if (!this.facilities3DPrefab.activeSelf)
    {
      this.facilities3DPrefab.SetActive(true);
      this.Facilities3D.CheckForUpdatedModels();
    }
    this.BackgroundCanvas.BackgroundImage.SetActive(false);
  }

  public void ResetClubPickerScreen()
  {
    if (!((UnityEngine.Object) this.ClubPickerScreen != (UnityEngine.Object) null))
      return;
    this.ClubPickerScreen = (ClubPickerScreen) null;
    if (global::UI.screens.ContainsKey(22))
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) global::UI.screens[22]);
      global::UI.screens.Remove(22);
    }
    if (!global::UI.screens.ContainsKey(2))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) global::UI.screens[2]);
    global::UI.screens.Remove(2);
  }

  public void ResetFacilities3DPrefab()
  {
    UnityEngine.Object.Destroy((UnityEngine.Object) this.facilities3DPrefab);
    this.facilities3DPrefab = (GameObject) null;
    this.Facilities3D = (Facilities3D) null;
  }

  public void CheckForAndCreateScreenIfNeeded(int screenID)
  {
    if (global::UI.screens.ContainsKey(screenID))
      return;
    this.CreateScreen(screenID);
  }

  public void CreateOverlayElement(Constants.OverlayElement ID)
  {
    switch (ID)
    {
      case Constants.OverlayElement.TOP_BAR:
        string path = "TopBar" + "_Desktop";
        UnityEngine.Debug.Log((object) ("Instantiating " + path));
        this.topBar = UnityEngine.Object.Instantiate<TopBar>(UnityEngine.Resources.Load<TopBar>(path), UnityEngine.Object.FindObjectOfType<global::OverlayCanvas>().transform);
        this.topBar.transform.SetAsFirstSibling();
        break;
      case Constants.OverlayElement.MODAL_CONTROLLER:
        this.modalController = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("ModalController"), this.OverlayCanvas.transform, false);
        break;
      case Constants.OverlayElement.DesktopCanvas:
        this.DesktopCanvas = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("DesktopCanvas")).GetComponent<DesktopCanvas>();
        this.DesktopCanvas.transform.SetSiblingIndex(this.GameCanvas.transform.GetSiblingIndex() - 1);
        this.DesktopCanvas.name = "DesktopCanvas";
        break;
    }
  }

  public void CheckForOverlayElement(Constants.OverlayElement ID)
  {
    switch (ID)
    {
      case Constants.OverlayElement.TOP_BAR:
        if (!((UnityEngine.Object) this.topBar == (UnityEngine.Object) null))
          break;
        this.CreateOverlayElement(ID);
        break;
      case Constants.OverlayElement.MODAL_CONTROLLER:
        if (!((UnityEngine.Object) this.modalController == (UnityEngine.Object) null))
          break;
        this.CreateOverlayElement(ID);
        break;
      case Constants.OverlayElement.DesktopCanvas:
        if (!((UnityEngine.Object) this.DesktopCanvas == (UnityEngine.Object) null))
          break;
        this.CreateOverlayElement(ID);
        break;
      case Constants.OverlayElement.SideBar:
        if (!((UnityEngine.Object) this.sideBar == (UnityEngine.Object) null))
          break;
        this.CreateOverlayElement(ID);
        break;
    }
  }

  public void ChangeScreen(int screenID, object opts = null, bool forceRedraw = false)
  {
    this.screenChanging = true;
    GameMode gameMode;
    if (global::UI.ScreenIsModeSpecific(screenID, out gameMode) && global::UI.Mode != gameMode)
      global::UI.SwitchMode(gameMode);
    BackButtonAction.ResetBackBtnFunction();
    if (App.instance.DEBUG_TOOLS_PROCESSING)
    {
      global::UI.instance.g_currentscreen = screenID;
    }
    else
    {
      if ((UnityEngine.Object) this.Facilities3D != (UnityEngine.Object) null && this.Facilities3D.PreventScreenChange)
        return;
      FirebaseEventLogger.LogScreenChange(screenID);
      CrashReportLogging.LogToConsole($"UI.ChangeScreen - Screens ContainsKey {screenID}: {global::UI.screens.ContainsKey(screenID)}");
      foreach (int key in global::UI.screens.Keys)
      {
        if (global::UI.screens[key].activeSelf && key != 101)
          global::UI.screens[key].SetActive(false);
      }
      if (!global::UI.screens.ContainsKey(screenID))
        this.CreateScreen(screenID);
      if (global::UI.screens.ContainsKey(screenID) && !global::UI.screens[screenID].activeSelf)
      {
        global::UI.screens[screenID].SetActive(true);
        if (this.IsFacilityScreen(screenID))
        {
          this.ChangeToFacilityScreen(screenID);
        }
        else
        {
          if (!this.BackgroundCanvas.BackgroundImage.activeSelf)
            this.BackgroundCanvas.BackgroundImage.SetActive(true);
          if ((UnityEngine.Object) this.facilities3DPrefab != (UnityEngine.Object) null)
            this.facilities3DPrefab.SetActive(false);
        }
      }
      if (this.IsFacilityScreen(screenID))
      {
        if (!this.FacilityMode || screenID == 43 || screenID == 45)
        {
          this.FacilityMode = true;
          DontDestroySingleton<SceneController>.Instance.MainCamera.enabled = false;
        }
        if (screenID == 43)
          DontDestroySingleton<SceneController>.Instance.ChangeQuality(SceneController.QualitySetting.STADIUM_SCREEN);
        else
          DontDestroySingleton<SceneController>.Instance.ChangeQuality(SceneController.QualitySetting.FACILITIES);
      }
      else if (this.FacilityMode)
      {
        this.FacilityMode = false;
        this.Facilities3D.nextFacility = FacilitySection.Type.OVERVIEW;
        DontDestroySingleton<SceneController>.Instance.MainCamera.enabled = true;
      }
      CrashReportLogging.LogToConsole("UI.ChangeScreen - Screen Specifics");
      this.OverlaySpecifics(screenID);
      this.ScreenSpecifics(screenID, opts, forceRedraw);
      DontDestroySingleton<SceneController>.Instance.SetEventsEnabled(true);
      if (screenID == 4 && !this.backBtnPressed)
      {
        CrashReportLogging.LogToConsole("UI.ChangeScreen - Clear Stack");
        this.ClearStack();
      }
      if (!this.backBtnPressed)
      {
        CrashReportLogging.LogToConsole("UI.ChangeScreen - Add To Stack");
        this.AddToStack(screenID, opts);
      }
      global::UI.instance.g_currentscreen = screenID;
      this.StartCoroutine(this.TryAutoRunTutorial(screenID));
      this.backBtnPressed = false;
      Action<int, object> onScreenChanged = global::UI.OnScreenChanged;
      if (onScreenChanged != null)
        onScreenChanged(screenID, opts);
      this.screenChanging = false;
    }
  }

  private IEnumerator TryAutoRunTutorial(int screenID)
  {
    if (TutorialData.ShouldShowScreenTutorialAutomatically(screenID))
    {
      TutorialData tutorialData = (TutorialData) null;
      GameObject gameObject;
      if (global::UI.screens.TryGetValue(screenID, out gameObject))
      {
        ScreenBase component;
        if (gameObject.TryGetComponent<ScreenBase>(out component))
          tutorialData = component.GetSpecificTutorialData(screenID);
        if ((UnityEngine.Object) tutorialData == (UnityEngine.Object) null)
          gameObject.TryGetComponent<TutorialData>(out tutorialData);
        yield return (object) new WaitUntil((Func<bool>) (() => !ModalController.Instance().IsModalDisplayed));
        if ((UnityEngine.Object) tutorialData != (UnityEngine.Object) null && screenID == this.g_currentscreen)
          tutorialData.ShowTutorial();
      }
      tutorialData = (TutorialData) null;
    }
  }

  public void SetScreenId(int screenId)
  {
    if (this.g_currentscreen == screenId)
      return;
    this.g_currentscreen = screenId;
    FirebaseEventLogger.LogScreenChange(screenId);
  }

  private void ChangeToFacilityScreen(int screenID)
  {
    if (!this.facilities3DPrefab.activeSelf)
    {
      this.Facilities3D.ResetCamera();
      this.BackgroundCanvas.BackgroundImage.SetActive(false);
      this.Facilities3D.currentFacility = FacilitySection.Type.OVERVIEW;
      this.facilities3DPrefab.SetActive(true);
      this.Facilities3D.CheckForUpdatedModels();
    }
    this.Facilities3D.ChangeFacility(this.GetFacilityScreenType(screenID));
  }

  public void ResetGameCanvasAndCamera()
  {
    this.FacilityMode = false;
    DontDestroySingleton<SceneController>.Instance.MainCamera.enabled = true;
  }

  public void DrawClubScreen(short clubID)
  {
    if (!Game.instance.CurrentManagedClub.sacked)
      ModalController.Instance().CloseAllModals();
    if ((int) clubID == (int) Game.instance.CurrentManagedClubId)
    {
      this.ChangeScreen(9);
    }
    else
    {
      if (clubID == (short) -1)
        return;
      ModalController.Instance().ShowOppositionClubModal((int) clubID);
    }
  }

  public void DrawInternationalTeamScreen(CountryAssociationID teamID)
  {
    if (!Game.instance.CurrentManagedClub.sacked)
      ModalController.Instance().CloseAllModals();
    InternationalTeam internationalTeam;
    if (!Game.TryGetInternationalTeam(teamID, out internationalTeam))
      return;
    if (internationalTeam.AssociationID == Game.instance.CurrentManagedAssociationId)
    {
      global::UI.SwitchMode(GameMode.International);
      this.ChangeScreen(109);
    }
    else
      ModalController.Instance().ShowInternationalTeamModal(internationalTeam);
  }

  public void ScreenSpecifics(int screenID, object opts, bool forceRedraw = false)
  {
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    this.CheckForAndCreateScreenIfNeeded(screenID);
    switch (screenID)
    {
      case 19:
        if (opts == null)
          break;
        this.MatchdayResultsFixturesScreen.DrawMatchdayFixtures((MatchdayResultsFixturesScreenStackOpts) opts);
        break;
      case 26:
        this.InboxScreenSpecifics(opts);
        break;
      case 36:
        if (opts == null)
          break;
        if (opts.GetType() == typeof (Competition))
        {
          this.CupDrawScreen.DrawGroupDrawScreen((Competition) opts);
          break;
        }
        if (opts.GetType() == typeof (Cup))
        {
          this.CupDrawScreen.DrawCupDrawScreen((Cup) opts);
          break;
        }
        global::UI.GetInstance().ChangeScreen(4);
        break;
      case 43:
        StadiumScreen.ChangeStadiumCamera(StadiumGenerator.StadiumPos.NORTH);
        break;
      case 45:
        AnalyticsController.LogEvent("visitFacilities");
        if (PlayerPrefs.HasKey("prefanalyticsvisitedfacilities"))
          break;
        PlayerPrefs.SetInt("prefanalyticsvisitedfacilities", 1);
        break;
    }
  }

  private void InboxScreenSpecifics(object opts, InboxScreen inboxScreen = null)
  {
    if ((UnityEngine.Object) inboxScreen == (UnityEngine.Object) null)
      inboxScreen = this.InboxScreen;
    if (opts != null)
    {
      List<Message> list = Game.instance.CurrentManagedClub.messages.OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>();
      Message message1 = (Message) null;
      for (int index = 0; index < list.Count; ++index)
      {
        if (list[index].MessageId == (int) opts)
        {
          message1 = list[index];
          break;
        }
      }
      if (message1 != null)
      {
        inboxScreen.DrawInboxScreen(message1.MessageId, true, message1.FilterType);
        inboxScreen.RefreshInboxScreen(message1.MessageId);
        return;
      }
      Message message2 = (Message) null;
      for (int index = 0; index < list.Count; ++index)
      {
        if (!list[index].Read && list[index].HasResponses)
          message2 = list[index];
      }
      CrashReportLogging.LogToConsole($"EventMessage is null? {message2 == null}");
      MessageFilterType filter;
      int messageId;
      if (message2 != null)
      {
        filter = message2.FilterType;
        messageId = message2.MessageId;
      }
      else
      {
        filter = MessageFilterType.All;
        Message message3 = (Message) null;
        for (int index = 0; index < list.Count; ++index)
        {
          if (!list[index].Read)
            message3 = list[index];
        }
        CrashReportLogging.LogToConsole($"EventMessage null. UnreadMesage is null? {message3 == null}");
        if (message3 == null)
          return;
        messageId = message3.MessageId;
      }
      if (messageId > -1)
      {
        inboxScreen.DrawInboxScreen(messageId, true, filter);
        inboxScreen.RefreshInboxScreen(messageId);
      }
    }
    else
    {
      Message message = (Message) null;
      List<Message> list = Game.instance.CurrentManagedClub.messages.ToList<Message>();
      for (int index = 0; index < list.Count; ++index)
      {
        if (!list[index].Read && list[index].HasResponses)
          message = list[index];
      }
      CrashReportLogging.LogToConsole($"EventMessage is null? {message == null}");
      if (message != null)
        inboxScreen.RefreshInboxScreen(message.MessageId);
    }
    inboxScreen.RefreshInboxScreen();
  }

  public void OverlaySpecifics(int screenID)
  {
    bool enable = true;
    if (screenID == 34 || screenID == 36 || screenID == 97)
      enable = false;
    if ((UnityEngine.Object) this.topBar != (UnityEngine.Object) null)
      this.topBar.gameObject.SetActive(enable);
    if (!((UnityEngine.Object) this.DesktopCanvas != (UnityEngine.Object) null) || !DesktopCanvas.SideBarEnabled)
      return;
    this.DesktopCanvas.ToggleSideBar(enable, true);
  }
}
