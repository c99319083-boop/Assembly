// Decompiled with JetBrains decompiler
// Type: Reporter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

#nullable disable
public class Reporter : MonoBehaviour
{
  public static bool ReporterEnabled = true;
  private List<Reporter.Sample> samples = new List<Reporter.Sample>(216000);
  private List<Reporter.Log> logs = new List<Reporter.Log>();
  private List<Reporter.Log> collapsedLogs = new List<Reporter.Log>();
  private List<Reporter.Log> currentLog = new List<Reporter.Log>();
  private MultiKeyDictionary<string, string, Reporter.Log> logsDic = new MultiKeyDictionary<string, string, Reporter.Log>();
  private Dictionary<string, string> cachedString = new Dictionary<string, string>();
  [HideInInspector]
  public bool show;
  private bool collapse;
  private bool clearOnNewSceneLoaded;
  private bool showTime;
  private bool showScene;
  private bool showMemory;
  private bool showFps;
  private bool showGraph;
  private bool showLog = true;
  private bool showWarning = true;
  private bool showError = true;
  private int numOfLogs;
  private int numOfLogsWarning;
  private int numOfLogsError;
  private int numOfCollapsedLogs;
  private int numOfCollapsedLogsWarning;
  private int numOfCollapsedLogsError;
  private bool showClearOnNewSceneLoadedButton = true;
  private bool showTimeButton = true;
  private bool showSceneButton = true;
  private bool showMemButton = true;
  private bool showFpsButton = true;
  private bool showSearchText = true;
  private string buildDate;
  private string logDate;
  private float logsMemUsage;
  private float graphMemUsage;
  private float gcTotalMemory;
  public string UserData = "";
  public float fps;
  public string fpsText;
  private Reporter.ReportView currentView = Reporter.ReportView.Logs;
  private static bool created = false;
  public Images images;
  private GUIContent clearContent;
  private GUIContent collapseContent;
  private GUIContent clearOnNewSceneContent;
  private GUIContent showTimeContent;
  private GUIContent showSceneContent;
  private GUIContent userContent;
  private GUIContent showMemoryContent;
  private GUIContent softwareContent;
  private GUIContent dateContent;
  private GUIContent showFpsContent;
  private GUIContent infoContent;
  private GUIContent searchContent;
  private GUIContent closeContent;
  private GUIContent saveAsContent;
  private GUIContent buildFromContent;
  private GUIContent systemInfoContent;
  private GUIContent graphicsInfoContent;
  private GUIContent backContent;
  private GUIContent logContent;
  private GUIContent warningContent;
  private GUIContent errorContent;
  private GUIStyle barStyle;
  private GUIStyle buttonActiveStyle;
  private GUIStyle nonStyle;
  private GUIStyle lowerLeftFontStyle;
  private GUIStyle backStyle;
  private GUIStyle evenLogStyle;
  private GUIStyle oddLogStyle;
  private GUIStyle logButtonStyle;
  private GUIStyle selectedLogStyle;
  private GUIStyle selectedLogFontStyle;
  private GUIStyle stackLabelStyle;
  private GUIStyle scrollerStyle;
  private GUIStyle searchStyle;
  private GUIStyle sliderBackStyle;
  private GUIStyle sliderThumbStyle;
  private GUISkin toolbarScrollerSkin;
  private GUISkin logScrollerSkin;
  private GUISkin graphScrollerSkin;
  public Vector2 size = new Vector2(32f, 32f);
  public float maxSize = 20f;
  public int numOfCircleToShow = 1;
  private static string[] scenes;
  private string currentScene;
  private string filterText = "";
  private string deviceModel;
  private string deviceType;
  private string deviceName;
  private string graphicsMemorySize;
  private string maxTextureSize;
  private string systemMemorySize;
  private EventSystem eventSystem;
  public bool Initialized;
  private Rect screenRect;
  private Rect toolBarRect;
  private Rect logsRect;
  private Rect stackRect;
  private Rect graphRect;
  private Rect graphMinRect;
  private Rect graphMaxRect;
  private Rect buttomRect;
  private Vector2 stackRectTopLeft;
  private Rect detailRect;
  private Vector2 scrollPosition;
  private Vector2 scrollPosition2;
  private Vector2 toolbarScrollPosition;
  private Reporter.Log selectedLog;
  private float toolbarOldDrag;
  private float oldDrag;
  private float oldDrag2;
  private float oldDrag3;
  private int startIndex;
  private Rect countRect;
  private Rect timeRect;
  private Rect timeLabelRect;
  private Rect sceneRect;
  private Rect sceneLabelRect;
  private Rect memoryRect;
  private Rect memoryLabelRect;
  private Rect fpsRect;
  private Rect fpsLabelRect;
  private GUIContent tempContent = new GUIContent();
  private Vector2 infoScrollPosition;
  private Vector2 oldInfoDrag;
  private Rect tempRect;
  private float graphSize = 4f;
  private int startFrame;
  private int currentFrame;
  private Vector3 tempVector1;
  private Vector3 tempVector2;
  private Vector2 graphScrollerPos;
  private float maxFpsValue;
  private float minFpsValue;
  private float maxMemoryValue;
  private float minMemoryValue;
  private List<Vector2> gestureDetector = new List<Vector2>();
  private Vector2 gestureSum = Vector2.zero;
  private float gestureLength;
  private int gestureCount;
  private float lastClickTime = -1f;
  private Vector2 startPos;
  private Vector2 downPos;
  private Vector2 mousePosition;
  private int frames;
  private bool firstTime = true;
  private float lastUpdate;
  private const int requiredFrames = 10;
  private const float updateInterval = 0.25f;
  private List<Reporter.Log> threadedLogs = new List<Reporter.Log>();

  public float TotalMemUsage => this.logsMemUsage + this.graphMemUsage;

  private EventSystem EventSystem
  {
    get
    {
      if ((UnityEngine.Object) this.eventSystem == (UnityEngine.Object) null)
        this.eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
      return this.eventSystem;
    }
  }

  private void Awake()
  {
    if (!this.Initialized)
      this.Initialize();
    this.eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
  }

  private void OnEnable()
  {
    if (this.logs.Count != 0)
      return;
    this.clear();
  }

  private void OnDisable()
  {
  }

  private void addSample()
  {
    this.samples.Add(new Reporter.Sample()
    {
      fps = this.fps,
      fpsText = this.fpsText,
      loadedScene = (byte) SceneManager.GetActiveScene().buildIndex,
      time = Time.realtimeSinceStartup,
      memory = this.gcTotalMemory
    });
    this.graphMemUsage = (float) ((double) this.samples.Count * (double) Reporter.Sample.MemSize() / 1024.0 / 1024.0);
  }

  public void Initialize()
  {
    if (!Reporter.created)
    {
      try
      {
        this.gameObject.SendMessage("OnPreStart");
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
      Reporter.scenes = new string[SceneManager.sceneCountInBuildSettings];
      this.currentScene = SceneManager.GetActiveScene().name;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      Application.logMessageReceivedThreaded += new Application.LogCallback(this.CaptureLogThread);
      Reporter.created = true;
      this.clearContent = new GUIContent("", (Texture) this.images.clearImage, "Clear logs");
      this.collapseContent = new GUIContent("", (Texture) this.images.collapseImage, "Collapse logs");
      this.clearOnNewSceneContent = new GUIContent("", (Texture) this.images.clearOnNewSceneImage, "Clear logs on new scene loaded");
      this.showTimeContent = new GUIContent("", (Texture) this.images.showTimeImage, "Show Hide Time");
      this.showSceneContent = new GUIContent("", (Texture) this.images.showSceneImage, "Show Hide Scene");
      this.showMemoryContent = new GUIContent("", (Texture) this.images.showMemoryImage, "Show Hide Memory");
      this.softwareContent = new GUIContent("", (Texture) this.images.softwareImage, "Software");
      this.dateContent = new GUIContent("", (Texture) this.images.dateImage, "Date");
      this.showFpsContent = new GUIContent("", (Texture) this.images.showFpsImage, "Show Hide fps");
      this.infoContent = new GUIContent("", (Texture) this.images.infoImage, "Information about application");
      this.searchContent = new GUIContent("", (Texture) this.images.searchImage, "Search for logs");
      this.closeContent = new GUIContent("", (Texture) this.images.closeImage, "Hide logs");
      this.saveAsContent = new GUIContent("", (Texture) this.images.softwareImage, "Save logs");
      this.userContent = new GUIContent("", (Texture) this.images.userImage, "User");
      this.buildFromContent = new GUIContent("", (Texture) this.images.buildFromImage, "Build From");
      this.systemInfoContent = new GUIContent("", (Texture) this.images.systemInfoImage, "System Info");
      this.graphicsInfoContent = new GUIContent("", (Texture) this.images.graphicsInfoImage, "Graphics Info");
      this.backContent = new GUIContent("", (Texture) this.images.backImage, "Back");
      this.logContent = new GUIContent("", (Texture) this.images.logImage, "show or hide logs");
      this.warningContent = new GUIContent("", (Texture) this.images.warningImage, "show or hide warnings");
      this.errorContent = new GUIContent("", (Texture) this.images.errorImage, "show or hide errors");
      this.currentView = (Reporter.ReportView) PlayerPrefs.GetInt("Reporter_currentView", 1);
      this.show = PlayerPrefs.GetInt("Reporter_show") == 1;
      this.collapse = PlayerPrefs.GetInt("Reporter_collapse") == 1;
      this.clearOnNewSceneLoaded = PlayerPrefs.GetInt("Reporter_clearOnNewSceneLoaded") == 1;
      this.showTime = PlayerPrefs.GetInt("Reporter_showTime") == 1;
      this.showScene = PlayerPrefs.GetInt("Reporter_showScene") == 1;
      this.showMemory = PlayerPrefs.GetInt("Reporter_showMemory") == 1;
      this.showFps = PlayerPrefs.GetInt("Reporter_showFps") == 1;
      this.showGraph = PlayerPrefs.GetInt("Reporter_showGraph") == 1;
      this.showLog = PlayerPrefs.GetInt("Reporter_showLog", 1) == 1;
      this.showWarning = PlayerPrefs.GetInt("Reporter_showWarning", 1) == 1;
      this.showError = PlayerPrefs.GetInt("Reporter_showError", 1) == 1;
      this.filterText = PlayerPrefs.GetString("Reporter_filterText");
      this.size.x = this.size.y = PlayerPrefs.GetFloat("Reporter_size", 32f);
      this.showClearOnNewSceneLoadedButton = PlayerPrefs.GetInt("Reporter_showClearOnNewSceneLoadedButton", 1) == 1;
      this.showTimeButton = PlayerPrefs.GetInt("Reporter_showTimeButton", 1) == 1;
      this.showSceneButton = PlayerPrefs.GetInt("Reporter_showSceneButton", 1) == 1;
      this.showMemButton = PlayerPrefs.GetInt("Reporter_showMemButton", 1) == 1;
      this.showFpsButton = PlayerPrefs.GetInt("Reporter_showFpsButton", 1) == 1;
      this.showSearchText = PlayerPrefs.GetInt("Reporter_showSearchText", 1) == 1;
      this.initializeStyle();
      this.Initialized = true;
      if (this.show)
        this.doShow();
      this.deviceModel = SystemInfo.deviceModel.ToString();
      this.deviceType = SystemInfo.deviceType.ToString();
      this.deviceName = SystemInfo.deviceName.ToString();
      this.graphicsMemorySize = SystemInfo.graphicsMemorySize.ToString();
      int num = SystemInfo.maxTextureSize;
      this.maxTextureSize = num.ToString();
      num = SystemInfo.systemMemorySize;
      this.systemMemorySize = num.ToString();
    }
    else
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.gameObject, true);
  }

  private void initializeStyle()
  {
    int num1 = (int) ((double) this.size.x * 0.20000000298023224);
    int num2 = (int) ((double) this.size.y * 0.20000000298023224);
    this.nonStyle = new GUIStyle();
    this.nonStyle.clipping = TextClipping.Clip;
    this.nonStyle.border = new RectOffset(0, 0, 0, 0);
    this.nonStyle.normal.background = (Texture2D) null;
    this.nonStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.nonStyle.alignment = TextAnchor.MiddleCenter;
    this.lowerLeftFontStyle = new GUIStyle();
    this.lowerLeftFontStyle.clipping = TextClipping.Clip;
    this.lowerLeftFontStyle.border = new RectOffset(0, 0, 0, 0);
    this.lowerLeftFontStyle.normal.background = (Texture2D) null;
    this.lowerLeftFontStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.lowerLeftFontStyle.fontStyle = FontStyle.Bold;
    this.lowerLeftFontStyle.alignment = TextAnchor.LowerLeft;
    this.barStyle = new GUIStyle();
    this.barStyle.border = new RectOffset(1, 1, 1, 1);
    this.barStyle.normal.background = this.images.barImage;
    this.barStyle.active.background = this.images.button_activeImage;
    this.barStyle.alignment = TextAnchor.MiddleCenter;
    this.barStyle.margin = new RectOffset(1, 1, 1, 1);
    this.barStyle.clipping = TextClipping.Clip;
    this.barStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.buttonActiveStyle = new GUIStyle();
    this.buttonActiveStyle.border = new RectOffset(1, 1, 1, 1);
    this.buttonActiveStyle.normal.background = this.images.button_activeImage;
    this.buttonActiveStyle.alignment = TextAnchor.MiddleCenter;
    this.buttonActiveStyle.margin = new RectOffset(1, 1, 1, 1);
    this.buttonActiveStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.backStyle = new GUIStyle();
    this.backStyle.normal.background = this.images.even_logImage;
    this.backStyle.clipping = TextClipping.Clip;
    this.backStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.evenLogStyle = new GUIStyle();
    this.evenLogStyle.normal.background = this.images.even_logImage;
    this.evenLogStyle.fixedHeight = this.size.y;
    this.evenLogStyle.clipping = TextClipping.Clip;
    this.evenLogStyle.alignment = TextAnchor.UpperLeft;
    this.evenLogStyle.imagePosition = ImagePosition.ImageLeft;
    this.evenLogStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.oddLogStyle = new GUIStyle();
    this.oddLogStyle.normal.background = this.images.odd_logImage;
    this.oddLogStyle.fixedHeight = this.size.y;
    this.oddLogStyle.clipping = TextClipping.Clip;
    this.oddLogStyle.alignment = TextAnchor.UpperLeft;
    this.oddLogStyle.imagePosition = ImagePosition.ImageLeft;
    this.oddLogStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.logButtonStyle = new GUIStyle();
    this.logButtonStyle.fixedHeight = this.size.y;
    this.logButtonStyle.clipping = TextClipping.Clip;
    this.logButtonStyle.alignment = TextAnchor.UpperLeft;
    this.logButtonStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.logButtonStyle.padding = new RectOffset(num1, num1, num2, num2);
    this.selectedLogStyle = new GUIStyle();
    this.selectedLogStyle.normal.background = this.images.selectedImage;
    this.selectedLogStyle.fixedHeight = this.size.y;
    this.selectedLogStyle.clipping = TextClipping.Clip;
    this.selectedLogStyle.alignment = TextAnchor.UpperLeft;
    this.selectedLogStyle.normal.textColor = Color.white;
    this.selectedLogStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.selectedLogFontStyle = new GUIStyle();
    this.selectedLogFontStyle.normal.background = this.images.selectedImage;
    this.selectedLogFontStyle.fixedHeight = this.size.y;
    this.selectedLogFontStyle.clipping = TextClipping.Clip;
    this.selectedLogFontStyle.alignment = TextAnchor.UpperLeft;
    this.selectedLogFontStyle.normal.textColor = Color.white;
    this.selectedLogFontStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.selectedLogFontStyle.padding = new RectOffset(num1, num1, num2, num2);
    this.stackLabelStyle = new GUIStyle();
    this.stackLabelStyle.wordWrap = true;
    this.stackLabelStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.stackLabelStyle.padding = new RectOffset(num1, num1, num2, num2);
    this.scrollerStyle = new GUIStyle();
    this.scrollerStyle.normal.background = this.images.barImage;
    this.searchStyle = new GUIStyle();
    this.searchStyle.clipping = TextClipping.Clip;
    this.searchStyle.alignment = TextAnchor.LowerCenter;
    this.searchStyle.fontSize = (int) ((double) this.size.y / 2.0);
    this.searchStyle.wordWrap = true;
    this.sliderBackStyle = new GUIStyle();
    this.sliderBackStyle.normal.background = this.images.barImage;
    this.sliderBackStyle.fixedHeight = this.size.y;
    this.sliderBackStyle.border = new RectOffset(1, 1, 1, 1);
    this.sliderThumbStyle = new GUIStyle();
    this.sliderThumbStyle.normal.background = this.images.selectedImage;
    this.sliderThumbStyle.fixedWidth = this.size.x;
    GUISkin reporterScrollerSkin = this.images.reporterScrollerSkin;
    this.toolbarScrollerSkin = UnityEngine.Object.Instantiate<GUISkin>(reporterScrollerSkin);
    this.toolbarScrollerSkin.verticalScrollbar.fixedWidth = 0.0f;
    this.toolbarScrollerSkin.horizontalScrollbar.fixedHeight = 0.0f;
    this.toolbarScrollerSkin.verticalScrollbarThumb.fixedWidth = 0.0f;
    this.toolbarScrollerSkin.horizontalScrollbarThumb.fixedHeight = 0.0f;
    this.logScrollerSkin = UnityEngine.Object.Instantiate<GUISkin>(reporterScrollerSkin);
    this.logScrollerSkin.verticalScrollbar.fixedWidth = this.size.x * 2f;
    this.logScrollerSkin.horizontalScrollbar.fixedHeight = 0.0f;
    this.logScrollerSkin.verticalScrollbarThumb.fixedWidth = this.size.x * 2f;
    this.logScrollerSkin.horizontalScrollbarThumb.fixedHeight = 0.0f;
    this.graphScrollerSkin = UnityEngine.Object.Instantiate<GUISkin>(reporterScrollerSkin);
    this.graphScrollerSkin.verticalScrollbar.fixedWidth = 0.0f;
    this.graphScrollerSkin.horizontalScrollbar.fixedHeight = this.size.x * 2f;
    this.graphScrollerSkin.verticalScrollbarThumb.fixedWidth = 0.0f;
    this.graphScrollerSkin.horizontalScrollbarThumb.fixedHeight = this.size.x * 2f;
  }

  private void Start()
  {
    this.logDate = DateTime.Now.ToString();
    this.StartCoroutine("readInfo");
  }

  private void clear()
  {
    this.logs.Clear();
    this.collapsedLogs.Clear();
    this.currentLog.Clear();
    this.logsDic.Clear();
    this.selectedLog = (Reporter.Log) null;
    this.numOfLogs = 0;
    this.numOfLogsWarning = 0;
    this.numOfLogsError = 0;
    this.numOfCollapsedLogs = 0;
    this.numOfCollapsedLogsWarning = 0;
    this.numOfCollapsedLogsError = 0;
    this.logsMemUsage = 0.0f;
    this.graphMemUsage = 0.0f;
    this.samples.Clear();
    GC.Collect();
    this.selectedLog = (Reporter.Log) null;
  }

  private void calculateCurrentLog()
  {
    bool flag = !string.IsNullOrEmpty(this.filterText);
    string str = "";
    if (flag)
      str = this.filterText.ToLower();
    this.currentLog.Clear();
    if (this.collapse)
    {
      for (int index = 0; index < this.collapsedLogs.Count; ++index)
      {
        Reporter.Log collapsedLog = this.collapsedLogs[index];
        if ((collapsedLog.logType != Reporter._LogType.Log || this.showLog) && (collapsedLog.logType != Reporter._LogType.Warning || this.showWarning) && (collapsedLog.logType != Reporter._LogType.Error || this.showError) && (collapsedLog.logType != Reporter._LogType.Assert || this.showError) && (collapsedLog.logType != Reporter._LogType.Exception || this.showError))
        {
          if (flag)
          {
            if (collapsedLog.condition.ToLower().Contains(str))
              this.currentLog.Add(collapsedLog);
          }
          else
            this.currentLog.Add(collapsedLog);
        }
      }
    }
    else
    {
      for (int index = 0; index < this.logs.Count; ++index)
      {
        Reporter.Log log = this.logs[index];
        if ((log.logType != Reporter._LogType.Log || this.showLog) && (log.logType != Reporter._LogType.Warning || this.showWarning) && (log.logType != Reporter._LogType.Error || this.showError) && (log.logType != Reporter._LogType.Assert || this.showError) && (log.logType != Reporter._LogType.Exception || this.showError))
        {
          if (flag)
          {
            if (log.condition.ToLower().Contains(str))
              this.currentLog.Add(log);
          }
          else
            this.currentLog.Add(log);
        }
      }
    }
    if (this.selectedLog == null)
      return;
    int num1 = this.currentLog.IndexOf(this.selectedLog);
    if (num1 == -1)
    {
      int num2 = this.currentLog.IndexOf(this.logsDic[this.selectedLog.condition][this.selectedLog.stacktrace]);
      if (num2 == -1)
        return;
      this.scrollPosition.y = (float) num2 * this.size.y;
    }
    else
      this.scrollPosition.y = (float) num1 * this.size.y;
  }

  private void DrawInfo()
  {
    GUILayout.BeginArea(this.screenRect, this.backStyle);
    Vector2 drag = this.getDrag();
    if ((double) drag.x != 0.0 && this.downPos != Vector2.zero)
      this.infoScrollPosition.x -= drag.x - this.oldInfoDrag.x;
    if ((double) drag.y != 0.0 && this.downPos != Vector2.zero)
      this.infoScrollPosition.y += drag.y - this.oldInfoDrag.y;
    this.oldInfoDrag = drag;
    GUI.skin = this.toolbarScrollerSkin;
    this.infoScrollPosition = GUILayout.BeginScrollView(this.infoScrollPosition);
    GUILayout.Space(this.size.x);
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.buildFromContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.buildDate, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.systemInfoContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.deviceModel, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.deviceType, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.deviceName, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.graphicsInfoContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(SystemInfo.graphicsDeviceName, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.graphicsMemorySize, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.maxTextureSize, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Space(this.size.x);
    GUILayout.Space(this.size.x);
    int num1 = Screen.width;
    GUILayout.Label("Screen Width " + num1.ToString(), this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    num1 = Screen.height;
    GUILayout.Label("Screen Height " + num1.ToString(), this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.showMemoryContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.systemMemorySize + " mb", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Space(this.size.x);
    GUILayout.Space(this.size.x);
    GUILayout.Label($"Mem Usage Of Logs {this.logsMemUsage.ToString("0.000")} mb", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label($"GC Memory {this.gcTotalMemory.ToString("0.000")} mb", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.softwareContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(SystemInfo.operatingSystem, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.dateContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(DateTime.Now.ToString(), this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Label(" - Application Started At " + this.logDate, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.showTimeContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    float num2 = Time.realtimeSinceStartup;
    GUILayout.Label(num2.ToString("000"), this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.showFpsContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.fpsText, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.userContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.UserData, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.showSceneContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label(this.currentScene, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Box(this.showSceneContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.Label("Unity Version = " + Application.unityVersion, this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    this.drawInfo_enableDisableToolBarButtons();
    GUILayout.FlexibleSpace();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Label("Size = " + this.size.x.ToString("0.0"), this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    float num3 = GUILayout.HorizontalSlider(this.size.x, 16f, 64f, this.sliderBackStyle, this.sliderThumbStyle, GUILayout.Width((float) Screen.width * 0.5f));
    if ((double) this.size.x != (double) num3)
    {
      ref Vector2 local = ref this.size;
      this.size.y = num2 = num3;
      double num4 = (double) num2;
      local.x = (float) num4;
      this.initializeStyle();
    }
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    if (GUILayout.Button(this.backContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.currentView = Reporter.ReportView.Logs;
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.EndScrollView();
    GUILayout.EndArea();
  }

  private void drawInfo_enableDisableToolBarButtons()
  {
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    GUILayout.Label("Hide or Show tool bar buttons", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.Space(this.size.x);
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Space(this.size.x);
    if (GUILayout.Button(this.clearOnNewSceneContent, this.showClearOnNewSceneLoadedButton ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showClearOnNewSceneLoadedButton = !this.showClearOnNewSceneLoadedButton;
    if (GUILayout.Button(this.showTimeContent, this.showTimeButton ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showTimeButton = !this.showTimeButton;
    this.tempRect = GUILayoutUtility.GetLastRect();
    GUI.Label(this.tempRect, Time.realtimeSinceStartup.ToString("0.0"), this.lowerLeftFontStyle);
    if (GUILayout.Button(this.showSceneContent, this.showSceneButton ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showSceneButton = !this.showSceneButton;
    this.tempRect = GUILayoutUtility.GetLastRect();
    GUI.Label(this.tempRect, this.currentScene, this.lowerLeftFontStyle);
    if (GUILayout.Button(this.showMemoryContent, this.showMemButton ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showMemButton = !this.showMemButton;
    this.tempRect = GUILayoutUtility.GetLastRect();
    GUI.Label(this.tempRect, this.gcTotalMemory.ToString("0.0"), this.lowerLeftFontStyle);
    if (GUILayout.Button(this.showFpsContent, this.showFpsButton ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showFpsButton = !this.showFpsButton;
    this.tempRect = GUILayoutUtility.GetLastRect();
    GUI.Label(this.tempRect, this.fpsText, this.lowerLeftFontStyle);
    if (GUILayout.Button(this.searchContent, this.showSearchText ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.showSearchText = !this.showSearchText;
    this.tempRect = GUILayoutUtility.GetLastRect();
    GUI.TextField(this.tempRect, this.filterText, this.searchStyle);
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
  }

  private void DrawReport()
  {
    this.screenRect.x = 0.0f;
    this.screenRect.y = 0.0f;
    this.screenRect.width = (float) Screen.width;
    this.screenRect.height = (float) Screen.height;
    GUILayout.BeginArea(this.screenRect, this.backStyle);
    GUILayout.BeginVertical();
    GUILayout.FlexibleSpace();
    GUILayout.BeginHorizontal();
    GUILayout.FlexibleSpace();
    GUILayout.Label("Select Photo", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.Label("Coming Soon", this.nonStyle, GUILayout.Height(this.size.y));
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();
    GUILayout.FlexibleSpace();
    if (GUILayout.Button(this.backContent, this.barStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y)))
      this.currentView = Reporter.ReportView.Logs;
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.FlexibleSpace();
    GUILayout.EndVertical();
    GUILayout.EndArea();
  }

  private void drawToolBar()
  {
    this.toolBarRect.x = 0.0f;
    this.toolBarRect.y = 0.0f;
    this.toolBarRect.width = (float) Screen.width;
    this.toolBarRect.height = this.size.y * 2f;
    GUI.skin = this.toolbarScrollerSkin;
    Vector2 drag = this.getDrag();
    if ((double) drag.x != 0.0 && this.downPos != Vector2.zero && (double) this.downPos.y > (double) Screen.height - (double) this.size.y * 2.0)
      this.toolbarScrollPosition.x -= drag.x - this.toolbarOldDrag;
    this.toolbarOldDrag = drag.x;
    GUILayout.BeginArea(this.toolBarRect);
    this.toolbarScrollPosition = GUILayout.BeginScrollView(this.toolbarScrollPosition);
    GUILayout.BeginHorizontal(this.barStyle);
    if (GUILayout.Button(this.clearContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.clear();
    if (GUILayout.Button(this.collapseContent, this.collapse ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.collapse = !this.collapse;
      this.calculateCurrentLog();
    }
    if (this.showClearOnNewSceneLoadedButton)
    {
      if (GUILayout.Button(this.clearOnNewSceneContent, this.clearOnNewSceneLoaded ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
        this.clearOnNewSceneLoaded = !this.clearOnNewSceneLoaded;
    }
    if (this.showTimeButton)
    {
      if (GUILayout.Button(this.showTimeContent, this.showTime ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
        this.showTime = !this.showTime;
    }
    if (this.showSceneButton)
    {
      this.tempRect = GUILayoutUtility.GetLastRect();
      GUI.Label(this.tempRect, Time.realtimeSinceStartup.ToString("0.0"), this.lowerLeftFontStyle);
      if (GUILayout.Button(this.showSceneContent, this.showScene ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
        this.showScene = !this.showScene;
      this.tempRect = GUILayoutUtility.GetLastRect();
      GUI.Label(this.tempRect, this.currentScene, this.lowerLeftFontStyle);
    }
    if (this.showMemButton)
    {
      if (GUILayout.Button(this.showMemoryContent, this.showMemory ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
        this.showMemory = !this.showMemory;
      this.tempRect = GUILayoutUtility.GetLastRect();
      GUI.Label(this.tempRect, this.gcTotalMemory.ToString("0.0"), this.lowerLeftFontStyle);
    }
    if (this.showFpsButton)
    {
      if (GUILayout.Button(this.showFpsContent, this.showFps ? this.buttonActiveStyle : this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
        this.showFps = !this.showFps;
      this.tempRect = GUILayoutUtility.GetLastRect();
      GUI.Label(this.tempRect, this.fpsText, this.lowerLeftFontStyle);
    }
    if (this.showSearchText)
    {
      GUILayout.Box(this.searchContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f));
      this.tempRect = GUILayoutUtility.GetLastRect();
      string str = GUI.TextField(this.tempRect, this.filterText, this.searchStyle);
      if (str != this.filterText)
      {
        this.filterText = str;
        this.calculateCurrentLog();
      }
    }
    if (GUILayout.Button(this.infoContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
      this.currentView = Reporter.ReportView.Info;
    if (GUILayout.Button(this.saveAsContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.SaveLogToFile();
      Helpers.ShowToast("Logs Downloaded");
    }
    GUILayout.FlexibleSpace();
    string str1 = " ";
    string text1 = !this.collapse ? str1 + this.numOfLogs.ToString() : str1 + this.numOfCollapsedLogs.ToString();
    string str2 = " ";
    string text2 = !this.collapse ? str2 + this.numOfLogsWarning.ToString() : str2 + this.numOfCollapsedLogsWarning.ToString();
    string str3 = " ";
    string text3 = !this.collapse ? str3 + this.numOfLogsError.ToString() : str3 + this.numOfCollapsedLogsError.ToString();
    GUILayout.BeginHorizontal(this.showLog ? this.buttonActiveStyle : this.barStyle);
    if (GUILayout.Button(this.logContent, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showLog = !this.showLog;
      this.calculateCurrentLog();
    }
    if (GUILayout.Button(text1, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showLog = !this.showLog;
      this.calculateCurrentLog();
    }
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(this.showWarning ? this.buttonActiveStyle : this.barStyle);
    if (GUILayout.Button(this.warningContent, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showWarning = !this.showWarning;
      this.calculateCurrentLog();
    }
    if (GUILayout.Button(text2, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showWarning = !this.showWarning;
      this.calculateCurrentLog();
    }
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(this.showError ? this.buttonActiveStyle : this.nonStyle);
    if (GUILayout.Button(this.errorContent, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showError = !this.showError;
      this.calculateCurrentLog();
    }
    if (GUILayout.Button(text3, this.nonStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.showError = !this.showError;
      this.calculateCurrentLog();
    }
    GUILayout.EndHorizontal();
    if (GUILayout.Button(this.closeContent, this.barStyle, GUILayout.Width(this.size.x * 2f), GUILayout.Height(this.size.y * 2f)))
    {
      this.show = false;
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.gameObject.GetComponent<ReporterGUI>());
      this.StartCoroutine(this.EnableInput());
      try
      {
        this.gameObject.SendMessage("OnHideReporter");
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
    GUILayout.EndHorizontal();
    GUILayout.EndScrollView();
    GUILayout.EndArea();
  }

  private IEnumerator EnableInput()
  {
    yield return (object) new WaitForEndOfFrame();
    this.EventSystem.enabled = true;
  }

  private void DrawLogs()
  {
    GUILayout.BeginArea(this.logsRect, this.backStyle);
    GUI.skin = this.logScrollerSkin;
    Vector2 drag = this.getDrag();
    if ((double) drag.y != 0.0 && this.logsRect.Contains(new Vector2(this.downPos.x, (float) Screen.height - this.downPos.y)))
      this.scrollPosition.y += drag.y - this.oldDrag;
    this.scrollPosition = GUILayout.BeginScrollView(this.scrollPosition);
    this.oldDrag = drag.y;
    int a = (int) ((double) Screen.height * 0.75 / (double) this.size.y);
    int count = this.currentLog.Count;
    int num1 = Mathf.Min(a, count - this.startIndex);
    int num2 = 0;
    int height1 = (int) ((double) this.startIndex * (double) this.size.y);
    if (height1 > 0)
    {
      GUILayout.BeginHorizontal(GUILayout.Height((float) height1));
      GUILayout.Label("---");
      GUILayout.EndHorizontal();
    }
    int num3 = Mathf.Clamp(this.startIndex + num1, 0, count);
    bool flag = num1 < count;
    for (int startIndex = this.startIndex; this.startIndex + num2 < num3 && startIndex < this.currentLog.Count; ++startIndex)
    {
      Reporter.Log log = this.currentLog[startIndex];
      if ((log.logType != Reporter._LogType.Log || this.showLog) && (log.logType != Reporter._LogType.Warning || this.showWarning) && (log.logType != Reporter._LogType.Error || this.showError) && (log.logType != Reporter._LogType.Assert || this.showError) && (log.logType != Reporter._LogType.Exception || this.showError))
      {
        if (num2 < num1)
        {
          GUIContent content = log.logType != Reporter._LogType.Log ? (log.logType != Reporter._LogType.Warning ? this.errorContent : this.warningContent) : this.logContent;
          GUIStyle style = (this.startIndex + num2) % 2 == 0 ? this.evenLogStyle : this.oddLogStyle;
          if (log == this.selectedLog)
            style = this.selectedLogStyle;
          this.tempContent.text = log.count.ToString();
          float num4 = 0.0f;
          if (this.collapse)
            num4 = this.barStyle.CalcSize(this.tempContent).x + 3f;
          this.countRect.x = (float) Screen.width - num4;
          this.countRect.y = this.size.y * (float) startIndex;
          if (height1 > 0)
            this.countRect.y += 8f;
          this.countRect.width = num4;
          this.countRect.height = this.size.y;
          if (flag)
            this.countRect.x -= this.size.x * 2f;
          Reporter.Sample sample = this.samples[log.sampleId];
          this.fpsRect = this.countRect;
          if (this.showFps)
          {
            this.tempContent.text = sample.fpsText;
            float num5 = style.CalcSize(this.tempContent).x + this.size.x;
            this.fpsRect.x -= num5;
            this.fpsRect.width = this.size.x;
            this.fpsLabelRect = this.fpsRect;
            this.fpsLabelRect.x += this.size.x;
            this.fpsLabelRect.width = num5 - this.size.x;
          }
          this.memoryRect = this.fpsRect;
          if (this.showMemory)
          {
            this.tempContent.text = sample.memory.ToString("0.000");
            float num6 = style.CalcSize(this.tempContent).x + this.size.x;
            this.memoryRect.x -= num6;
            this.memoryRect.width = this.size.x;
            this.memoryLabelRect = this.memoryRect;
            this.memoryLabelRect.x += this.size.x;
            this.memoryLabelRect.width = num6 - this.size.x;
          }
          this.sceneRect = this.memoryRect;
          if (this.showScene)
          {
            this.tempContent.text = sample.GetSceneName();
            float num7 = style.CalcSize(this.tempContent).x + this.size.x;
            this.sceneRect.x -= num7;
            this.sceneRect.width = this.size.x;
            this.sceneLabelRect = this.sceneRect;
            this.sceneLabelRect.x += this.size.x;
            this.sceneLabelRect.width = num7 - this.size.x;
          }
          this.timeRect = this.sceneRect;
          if (this.showTime)
          {
            this.tempContent.text = sample.time.ToString("0.000");
            float num8 = style.CalcSize(this.tempContent).x + this.size.x;
            this.timeRect.x -= num8;
            this.timeRect.width = this.size.x;
            this.timeLabelRect = this.timeRect;
            this.timeLabelRect.x += this.size.x;
            this.timeLabelRect.width = num8 - this.size.x;
          }
          GUILayout.BeginHorizontal(style);
          if (log == this.selectedLog)
          {
            GUILayout.Box(content, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
            GUILayout.Label(log.condition, this.selectedLogFontStyle);
            if (this.showTime)
            {
              GUI.Box(this.timeRect, this.showTimeContent, style);
              GUI.Label(this.timeLabelRect, sample.time.ToString("0.000"), style);
            }
            if (this.showScene)
            {
              GUI.Box(this.sceneRect, this.showSceneContent, style);
              GUI.Label(this.sceneLabelRect, sample.GetSceneName(), style);
            }
            if (this.showMemory)
            {
              GUI.Box(this.memoryRect, this.showMemoryContent, style);
              GUI.Label(this.memoryLabelRect, sample.memory.ToString("0.000") + " mb", style);
            }
            if (this.showFps)
            {
              GUI.Box(this.fpsRect, this.showFpsContent, style);
              GUI.Label(this.fpsLabelRect, sample.fpsText, style);
            }
          }
          else
          {
            if (GUILayout.Button(content, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y)))
              this.selectedLog = log;
            if (GUILayout.Button(log.condition, this.logButtonStyle))
              this.selectedLog = log;
            if (this.showTime)
            {
              GUI.Box(this.timeRect, this.showTimeContent, style);
              GUI.Label(this.timeLabelRect, sample.time.ToString("0.000"), style);
            }
            if (this.showScene)
            {
              GUI.Box(this.sceneRect, this.showSceneContent, style);
              GUI.Label(this.sceneLabelRect, sample.GetSceneName(), style);
            }
            if (this.showMemory)
            {
              GUI.Box(this.memoryRect, this.showMemoryContent, style);
              GUI.Label(this.memoryLabelRect, sample.memory.ToString("0.000") + " mb", style);
            }
            if (this.showFps)
            {
              GUI.Box(this.fpsRect, this.showFpsContent, style);
              GUI.Label(this.fpsLabelRect, sample.fpsText, style);
            }
          }
          if (this.collapse)
            GUI.Label(this.countRect, log.count.ToString(), this.barStyle);
          GUILayout.EndHorizontal();
          ++num2;
        }
        else
          break;
      }
    }
    int height2 = (int) ((double) (count - (this.startIndex + num1)) * (double) this.size.y);
    if (height2 > 0)
    {
      GUILayout.BeginHorizontal(GUILayout.Height((float) height2));
      GUILayout.Label(" ");
      GUILayout.EndHorizontal();
    }
    GUILayout.EndScrollView();
    GUILayout.EndArea();
    this.buttomRect.x = 0.0f;
    this.buttomRect.y = (float) Screen.height - this.size.y;
    this.buttomRect.width = (float) Screen.width;
    this.buttomRect.height = this.size.y;
    if (this.showGraph)
      this.drawGraph();
    else
      this.drawStack();
  }

  private void SaveLogToFile()
  {
    DateTime now = DateTime.Now;
    string str1 = now.ToString("dd/MM/yyyy").Replace('/', '.');
    now = DateTime.Now;
    string str2 = now.ToString("HH:mm:ss").Replace(':', '.');
    string str3 = $"{str1} {str2}";
    string path1 = Application.persistentDataPath + "/Logs";
    string path2 = $"{path1}/SM26 Log - {str3}.txt";
    if (!Directory.Exists(path1))
      Directory.CreateDirectory(path1);
    StreamWriter text = File.CreateText(path2);
    text.WriteLine("Version: " + Application.version);
    text.WriteLine($"Platform: {Application.platform}");
    text.WriteLine("Game Language: " + FirebaseEventParam.GetGameLanguageParamValue());
    text.WriteLine($"Device Language: {Application.systemLanguage}");
    text.WriteLine("UID: " + CustomerDataController.Instance.GetCurUserID());
    if (GameStateChecker.CurrentGameState == GameState.InGame)
    {
      string name = Club.GetName(Game.instance.CurrentManagedClubId);
      string str4 = Game.instance.CurrentDate.ToString("dd/MM/yyyy HH:mm:ss");
      text.WriteLine($"Club: {name} - In-Game Date: {str4}");
    }
    text.WriteLine("------");
    for (int index = 0; index < this.currentLog.Count; ++index)
    {
      Reporter.Log log = this.currentLog[index];
      text.WriteLine($"{log.logType.ToString().ToUpper()}: {log.condition}");
    }
    text.Close();
  }

  private void drawGraph()
  {
    this.graphRect = this.stackRect;
    this.graphRect.height = (float) Screen.height * 0.25f;
    GUI.skin = this.graphScrollerSkin;
    Vector2 drag = this.getDrag();
    if (this.graphRect.Contains(new Vector2(this.downPos.x, (float) Screen.height - this.downPos.y)))
    {
      if ((double) drag.x != 0.0)
      {
        this.graphScrollerPos.x -= drag.x - this.oldDrag3;
        this.graphScrollerPos.x = Mathf.Max(0.0f, this.graphScrollerPos.x);
      }
      Vector2 downPos = this.downPos;
      if (downPos != Vector2.zero)
        this.currentFrame = this.startFrame + (int) ((double) downPos.x / (double) this.graphSize);
    }
    this.oldDrag3 = drag.x;
    GUILayout.BeginArea(this.graphRect, this.backStyle);
    this.graphScrollerPos = GUILayout.BeginScrollView(this.graphScrollerPos);
    this.startFrame = (int) ((double) this.graphScrollerPos.x / (double) this.graphSize);
    if ((double) this.graphScrollerPos.x >= (double) this.samples.Count * (double) this.graphSize - (double) Screen.width)
      this.graphScrollerPos.x += this.graphSize;
    GUILayout.Label(" ", GUILayout.Width((float) this.samples.Count * this.graphSize));
    GUILayout.EndScrollView();
    GUILayout.EndArea();
    this.maxFpsValue = 0.0f;
    this.minFpsValue = 100000f;
    this.maxMemoryValue = 0.0f;
    this.minMemoryValue = 100000f;
    for (int index1 = 0; (double) index1 < (double) Screen.width / (double) this.graphSize; ++index1)
    {
      int index2 = this.startFrame + index1;
      if (index2 < this.samples.Count)
      {
        Reporter.Sample sample = this.samples[index2];
        if ((double) this.maxFpsValue < (double) sample.fps)
          this.maxFpsValue = sample.fps;
        if ((double) this.minFpsValue > (double) sample.fps)
          this.minFpsValue = sample.fps;
        if ((double) this.maxMemoryValue < (double) sample.memory)
          this.maxMemoryValue = sample.memory;
        if ((double) this.minMemoryValue > (double) sample.memory)
          this.minMemoryValue = sample.memory;
      }
      else
        break;
    }
    if (this.currentFrame != -1 && this.currentFrame < this.samples.Count)
    {
      Reporter.Sample sample = this.samples[this.currentFrame];
      GUILayout.BeginArea(this.buttomRect, this.backStyle);
      GUILayout.BeginHorizontal();
      GUILayout.Box(this.showTimeContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.time.ToString("0.0"), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showSceneContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.GetSceneName(), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showMemoryContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.memory.ToString("0.000"), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showFpsContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.fpsText, this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.FlexibleSpace();
      GUILayout.EndHorizontal();
      GUILayout.EndArea();
    }
    this.graphMaxRect = this.stackRect;
    this.graphMaxRect.height = this.size.y;
    GUILayout.BeginArea(this.graphMaxRect);
    GUILayout.BeginHorizontal();
    GUILayout.Box(this.showMemoryContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Label(this.maxMemoryValue.ToString("0.000"), this.nonStyle);
    GUILayout.Box(this.showFpsContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Label(this.maxFpsValue.ToString("0.000"), this.nonStyle);
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.EndArea();
    this.graphMinRect = this.stackRect;
    this.graphMinRect.y = this.stackRect.y + this.stackRect.height - this.size.y;
    this.graphMinRect.height = this.size.y;
    GUILayout.BeginArea(this.graphMinRect);
    GUILayout.BeginHorizontal();
    GUILayout.Box(this.showMemoryContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Label(this.minMemoryValue.ToString("0.000"), this.nonStyle);
    GUILayout.Box(this.showFpsContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
    GUILayout.Label(this.minFpsValue.ToString("0.000"), this.nonStyle);
    GUILayout.FlexibleSpace();
    GUILayout.EndHorizontal();
    GUILayout.EndArea();
  }

  private void drawStack()
  {
    if (this.selectedLog != null)
    {
      Vector2 drag = this.getDrag();
      if ((double) drag.y != 0.0 && this.stackRect.Contains(new Vector2(this.downPos.x, (float) Screen.height - this.downPos.y)))
        this.scrollPosition2.y += drag.y - this.oldDrag2;
      this.oldDrag2 = drag.y;
      GUILayout.BeginArea(this.stackRect, this.backStyle);
      this.scrollPosition2 = GUILayout.BeginScrollView(this.scrollPosition2);
      Reporter.Sample sample = (Reporter.Sample) null;
      try
      {
        sample = this.samples[this.selectedLog.sampleId];
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
      GUILayout.BeginHorizontal();
      GUILayout.Label(this.selectedLog.condition, this.stackLabelStyle);
      GUILayout.EndHorizontal();
      GUILayout.Space(this.size.y * 0.25f);
      GUILayout.BeginHorizontal();
      GUILayout.Label(this.selectedLog.stacktrace, this.stackLabelStyle);
      GUILayout.EndHorizontal();
      GUILayout.Space(this.size.y);
      GUILayout.EndScrollView();
      GUILayout.EndArea();
      GUILayout.BeginArea(this.buttomRect, this.backStyle);
      GUILayout.BeginHorizontal();
      GUILayout.Box(this.showTimeContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.time.ToString("0.000"), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showSceneContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.GetSceneName(), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showMemoryContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.memory.ToString("0.000"), this.nonStyle);
      GUILayout.Space(this.size.x);
      GUILayout.Box(this.showFpsContent, this.nonStyle, GUILayout.Width(this.size.x), GUILayout.Height(this.size.y));
      GUILayout.Label(sample.fpsText, this.nonStyle);
      GUILayout.FlexibleSpace();
      GUILayout.EndHorizontal();
      GUILayout.EndArea();
    }
    else
    {
      GUILayout.BeginArea(this.stackRect, this.backStyle);
      GUILayout.EndArea();
      GUILayout.BeginArea(this.buttomRect, this.backStyle);
      GUILayout.EndArea();
    }
  }

  public void OnGUIDraw()
  {
    if (!this.show)
      return;
    this.screenRect.x = 0.0f;
    this.screenRect.y = 0.0f;
    this.screenRect.width = (float) Screen.width;
    this.screenRect.height = (float) Screen.height;
    this.getDownPos();
    this.logsRect.x = 0.0f;
    this.logsRect.y = this.size.y * 2f;
    this.logsRect.width = (float) Screen.width;
    this.logsRect.height = (float) ((double) Screen.height * 0.75 - (double) this.size.y * 2.0);
    this.stackRectTopLeft.x = 0.0f;
    this.stackRect.x = 0.0f;
    this.stackRectTopLeft.y = (float) Screen.height * 0.75f;
    this.stackRect.y = (float) Screen.height * 0.75f;
    this.stackRect.width = (float) Screen.width;
    this.stackRect.height = (float) Screen.height * 0.25f - this.size.y;
    this.detailRect.x = 0.0f;
    this.detailRect.y = (float) Screen.height - this.size.y * 3f;
    this.detailRect.width = (float) Screen.width;
    this.detailRect.height = this.size.y * 3f;
    if (this.currentView == Reporter.ReportView.Info)
    {
      this.DrawInfo();
    }
    else
    {
      if (this.currentView != Reporter.ReportView.Logs)
        return;
      this.drawToolBar();
      this.DrawLogs();
    }
  }

  private bool isGestureDone()
  {
    if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
    {
      if (Input.touches.Length != 1)
      {
        this.gestureDetector.Clear();
        this.gestureCount = 0;
      }
      else if (Input.touches[0].phase == TouchPhase.Canceled || Input.touches[0].phase == TouchPhase.Ended)
        this.gestureDetector.Clear();
      else if (Input.touches[0].phase == TouchPhase.Moved)
      {
        Vector2 position = Input.touches[0].position;
        if (this.gestureDetector.Count == 0 || (double) (position - this.gestureDetector[this.gestureDetector.Count - 1]).magnitude > 10.0)
          this.gestureDetector.Add(position);
      }
    }
    else if (Input.GetMouseButtonUp(0))
    {
      this.gestureDetector.Clear();
      this.gestureCount = 0;
    }
    else if (Input.GetMouseButton(0))
    {
      Vector2 vector2 = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
      if (this.gestureDetector.Count == 0 || (double) (vector2 - this.gestureDetector[this.gestureDetector.Count - 1]).magnitude > 10.0)
        this.gestureDetector.Add(vector2);
    }
    if (this.gestureDetector.Count < 10)
      return false;
    this.gestureSum = Vector2.zero;
    this.gestureLength = 0.0f;
    Vector2 rhs = Vector2.zero;
    for (int index = 0; index < this.gestureDetector.Count - 2; ++index)
    {
      Vector2 lhs = this.gestureDetector[index + 1] - this.gestureDetector[index];
      float magnitude = lhs.magnitude;
      this.gestureSum += lhs;
      this.gestureLength += magnitude;
      if ((double) Vector2.Dot(lhs, rhs) < 0.0)
      {
        this.gestureDetector.Clear();
        this.gestureCount = 0;
        return false;
      }
      rhs = lhs;
    }
    int num = (Screen.width + Screen.height) / 4;
    if ((double) this.gestureLength > (double) num && (double) this.gestureSum.magnitude < (double) (num / 2))
    {
      this.gestureDetector.Clear();
      ++this.gestureCount;
      if (this.gestureCount >= this.numOfCircleToShow)
        return true;
    }
    return false;
  }

  private bool isDoubleClickDone()
  {
    if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
    {
      if (Input.touches.Length != 1)
        this.lastClickTime = -1f;
      else if (Input.touches[0].phase == TouchPhase.Began)
      {
        if ((double) this.lastClickTime == -1.0)
        {
          this.lastClickTime = Time.realtimeSinceStartup;
        }
        else
        {
          if ((double) Time.realtimeSinceStartup - (double) this.lastClickTime < 0.20000000298023224)
          {
            this.lastClickTime = -1f;
            return true;
          }
          this.lastClickTime = Time.realtimeSinceStartup;
        }
      }
    }
    else if (Input.GetMouseButtonDown(0))
    {
      if ((double) this.lastClickTime == -1.0)
      {
        this.lastClickTime = Time.realtimeSinceStartup;
      }
      else
      {
        if ((double) Time.realtimeSinceStartup - (double) this.lastClickTime < 0.20000000298023224)
        {
          this.lastClickTime = -1f;
          return true;
        }
        this.lastClickTime = Time.realtimeSinceStartup;
      }
    }
    return false;
  }

  private Vector2 getDownPos()
  {
    if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
    {
      if (Input.touches.Length == 1 && Input.touches[0].phase == TouchPhase.Began)
      {
        this.downPos = Input.touches[0].position;
        return this.downPos;
      }
    }
    else if (Input.GetMouseButtonDown(0))
    {
      this.downPos.x = Input.mousePosition.x;
      this.downPos.y = Input.mousePosition.y;
      return this.downPos;
    }
    return Vector2.zero;
  }

  private Vector2 getDrag()
  {
    if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
      return Input.touches.Length != 1 ? Vector2.zero : Input.touches[0].position - this.downPos;
    if (!Input.GetMouseButton(0))
      return Vector2.zero;
    this.mousePosition = (Vector2) Input.mousePosition;
    return this.mousePosition - this.downPos;
  }

  private void calculateStartIndex()
  {
    this.startIndex = (int) ((double) this.scrollPosition.y / (double) this.size.y);
    this.startIndex = Mathf.Clamp(this.startIndex, 0, this.currentLog.Count);
  }

  private void doShow()
  {
    if (!Reporter.ReporterEnabled)
      return;
    this.EventSystem.enabled = false;
    this.show = true;
    this.currentView = Reporter.ReportView.Logs;
    this.gameObject.AddComponent<ReporterGUI>();
    try
    {
      this.gameObject.SendMessage("OnShowReporter");
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }

  private void Update()
  {
    if (this.show && this.EventSystem.enabled)
      this.EventSystem.enabled = false;
    this.fpsText = this.fps.ToString("0.000");
    this.gcTotalMemory = (float) ((double) GC.GetTotalMemory(false) / 1024.0 / 1024.0);
    Scene activeScene = SceneManager.GetActiveScene();
    int buildIndex1 = activeScene.buildIndex;
    if (buildIndex1 != -1 && string.IsNullOrEmpty(Reporter.scenes[buildIndex1]))
    {
      string[] scenes = Reporter.scenes;
      activeScene = SceneManager.GetActiveScene();
      int buildIndex2 = activeScene.buildIndex;
      activeScene = SceneManager.GetActiveScene();
      string name = activeScene.name;
      scenes[buildIndex2] = name;
    }
    this.calculateStartIndex();
    if (!this.show && this.isGestureDone())
      this.doShow();
    if (this.threadedLogs.Count > 0)
    {
      lock (this.threadedLogs)
      {
        for (int index = 0; index < this.threadedLogs.Count; ++index)
        {
          Reporter.Log threadedLog = this.threadedLogs[index];
          this.AddLog(threadedLog.condition, threadedLog.stacktrace, (LogType) threadedLog.logType);
        }
        this.threadedLogs.Clear();
      }
    }
    if (this.firstTime)
    {
      this.firstTime = false;
      this.lastUpdate = Time.realtimeSinceStartup;
      this.frames = 0;
    }
    else
    {
      ++this.frames;
      float num = Time.realtimeSinceStartup - this.lastUpdate;
      if ((double) num <= 0.25 || this.frames <= 10)
        return;
      this.fps = (float) this.frames / num;
      this.lastUpdate = Time.realtimeSinceStartup;
      this.frames = 0;
    }
  }

  private void CaptureLog(string condition, string stacktrace, LogType type)
  {
    this.AddLog(condition, stacktrace, type);
  }

  private void AddLog(string condition, string stacktrace, LogType type)
  {
    float num = 0.0f;
    string str;
    if (this.cachedString.ContainsKey(condition))
    {
      str = this.cachedString[condition];
    }
    else
    {
      str = condition;
      this.cachedString.Add(str, str);
      num = num + (string.IsNullOrEmpty(str) ? 0.0f : (float) (str.Length * 2)) + (float) IntPtr.Size;
    }
    string key;
    if (this.cachedString.ContainsKey(stacktrace))
    {
      key = this.cachedString[stacktrace];
    }
    else
    {
      key = stacktrace;
      this.cachedString.Add(key, key);
      num = num + (string.IsNullOrEmpty(key) ? 0.0f : (float) (key.Length * 2)) + (float) IntPtr.Size;
    }
    bool flag1 = false;
    this.addSample();
    Reporter.Log log = new Reporter.Log()
    {
      logType = (Reporter._LogType) type,
      condition = str,
      stacktrace = key,
      sampleId = this.samples.Count - 1
    };
    this.logsMemUsage += (float) ((double) (num + log.GetMemoryUsage()) / 1024.0 / 1024.0);
    if ((double) this.TotalMemUsage > (double) this.maxSize)
    {
      this.clear();
    }
    else
    {
      bool flag2;
      if (this.logsDic.ContainsKey(str, stacktrace))
      {
        flag2 = false;
        ++this.logsDic[str][stacktrace].count;
      }
      else
      {
        flag2 = true;
        this.collapsedLogs.Add(log);
        this.logsDic[str][stacktrace] = log;
        switch (type)
        {
          case LogType.Warning:
            ++this.numOfCollapsedLogsWarning;
            break;
          case LogType.Log:
            ++this.numOfCollapsedLogs;
            break;
          default:
            ++this.numOfCollapsedLogsError;
            break;
        }
      }
      switch (type)
      {
        case LogType.Warning:
          ++this.numOfLogsWarning;
          break;
        case LogType.Log:
          ++this.numOfLogs;
          break;
        default:
          ++this.numOfLogsError;
          break;
      }
      this.logs.Add(log);
      if (!this.collapse | flag2)
      {
        bool flag3 = false;
        if (log.logType == Reporter._LogType.Log && !this.showLog)
          flag3 = true;
        if (log.logType == Reporter._LogType.Warning && !this.showWarning)
          flag3 = true;
        if (log.logType == Reporter._LogType.Error && !this.showError)
          flag3 = true;
        if (log.logType == Reporter._LogType.Assert && !this.showError)
          flag3 = true;
        if (log.logType == Reporter._LogType.Exception && !this.showError)
          flag3 = true;
        if (!flag3 && (string.IsNullOrEmpty(this.filterText) || log.condition.ToLower().Contains(this.filterText.ToLower())))
        {
          this.currentLog.Add(log);
          flag1 = true;
        }
      }
      if (flag1)
      {
        this.calculateStartIndex();
        if (this.startIndex >= this.currentLog.Count - (int) ((double) Screen.height * 0.75 / (double) this.size.y))
          this.scrollPosition.y += this.size.y;
      }
      try
      {
        this.gameObject.SendMessage("OnLog", (object) log);
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
  }

  private void CaptureLogThread(string condition, string stacktrace, LogType type)
  {
    Reporter.Log log = new Reporter.Log()
    {
      condition = condition,
      stacktrace = stacktrace,
      logType = (Reporter._LogType) type
    };
    lock (this.threadedLogs)
      this.threadedLogs.Add(log);
  }

  private void OnLevelWasLoaded()
  {
    if (this.clearOnNewSceneLoaded)
      this.clear();
    this.currentScene = SceneManager.GetActiveScene().name;
  }

  private void OnApplicationQuit()
  {
    PlayerPrefs.SetInt("Reporter_currentView", (int) this.currentView);
    PlayerPrefs.SetInt("Reporter_show", this.show ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_collapse", this.collapse ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_clearOnNewSceneLoaded", this.clearOnNewSceneLoaded ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showTime", this.showTime ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showScene", this.showScene ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showMemory", this.showMemory ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showFps", this.showFps ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showGraph", this.showGraph ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showLog", this.showLog ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showWarning", this.showWarning ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showError", this.showError ? 1 : 0);
    PlayerPrefs.SetString("Reporter_filterText", this.filterText);
    PlayerPrefs.SetFloat("Reporter_size", this.size.x);
    PlayerPrefs.SetInt("Reporter_showClearOnNewSceneLoadedButton", this.showClearOnNewSceneLoadedButton ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showTimeButton", this.showTimeButton ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showSceneButton", this.showSceneButton ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showMemButton", this.showMemButton ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showFpsButton", this.showFpsButton ? 1 : 0);
    PlayerPrefs.SetInt("Reporter_showSearchText", this.showSearchText ? 1 : 0);
    PlayerPrefs.Save();
    MonoBehaviour.print((object) "OnApplicationQuit -- Reporter Saved");
  }

  private IEnumerator readInfo()
  {
    string path2 = "build_info.txt";
    string url = path2;
    if (path2.IndexOf("://") == -1)
    {
      string path1 = Application.streamingAssetsPath;
      if (path1 == "")
        path1 = Application.dataPath + "/StreamingAssets/";
      url = Path.Combine(path1, path2);
    }
    if (!url.Contains("://"))
      url = "file://" + url;
    WWW www = new WWW(url);
    yield return (object) www;
    if (!string.IsNullOrEmpty(www.error))
      Debug.LogError((object) www.error);
    else
      this.buildDate = www.text;
  }

  public enum _LogType
  {
    Error,
    Assert,
    Warning,
    Log,
    Exception,
  }

  public class Sample
  {
    public float time;
    public byte loadedScene;
    public float memory;
    public float fps;
    public string fpsText;

    public static float MemSize() => 13f;

    public string GetSceneName()
    {
      return this.loadedScene == byte.MaxValue ? "AssetBundleScene" : Reporter.scenes[(int) this.loadedScene];
    }
  }

  public class Log
  {
    public int count = 1;
    public Reporter._LogType logType;
    public string condition;
    public string stacktrace;
    public int sampleId;

    public Reporter.Log CreateCopy() => (Reporter.Log) this.MemberwiseClone();

    public float GetMemoryUsage()
    {
      return (float) (8 + this.condition.Length * 2 + this.stacktrace.Length * 2 + 4);
    }
  }

  private enum ReportView
  {
    None,
    Logs,
    Info,
    Snapshot,
  }

  private enum DetailView
  {
    None,
    StackTrace,
    Graph,
  }
}
