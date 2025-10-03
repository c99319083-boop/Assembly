// Decompiled with JetBrains decompiler
// Type: SceneController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

#nullable disable
public class SceneController : DontDestroySingleton<SceneController>
{
  public const float DefaultAspect = 1.77777779f;
  private const int GraphicsLowUpperMemoryThreshold = 3000;
  private const int GraphicsMediumMemoryUpperThreshold = 8000;
  private bool eventsEnabled = true;
  public EventSystem events;
  public StandaloneInputModule input;
  [Space]
  public UniversalRenderPipelineAsset menuQuality;
  public UniversalRenderPipelineAsset managerSelectQuality;
  public UniversalRenderPipelineAsset facilitiesQuality;
  public UniversalRenderPipelineAsset stadiumScreenQuality;
  [Space]
  public UniversalRenderPipelineAsset matchQualityLow;
  public UniversalRenderPipelineAsset matchQualityMedium;
  public UniversalRenderPipelineAsset matchQualityHigh;
  private SceneController.QualitySetting currentQuality = SceneController.QualitySetting.MATCH;
  private SceneController.QualityLevel qualityLevel;
  private bool cameraFound;
  private Camera mainCamera;
  private Vector2 screenReferenceResolution = new Vector2(1920f, 1080f);

  public static Action<string> OnSceneLoading { get; set; }

  public static Action<SceneController.QualityLevel> OnQualityLevelSet { get; set; }

  public SceneController.QualityLevel CurrentQualityLevel => this.qualityLevel;

  public List<SceneController.QualityLevel> AvailableQualityOptions { get; private set; } = new List<SceneController.QualityLevel>()
  {
    SceneController.QualityLevel.MEDIUM,
    SceneController.QualityLevel.HIGH
  };

  public Camera MainCamera
  {
    get
    {
      if (!this.cameraFound)
      {
        this.mainCamera = this.transform.Find("CameraAnchor/GameCamera").GetComponent<Camera>();
        this.cameraFound = true;
      }
      return this.mainCamera;
    }
  }

  public Vector2 ScreenReferenceResolution => this.screenReferenceResolution;

  public void ResetCameraPosition()
  {
    this.MainCamera.transform.parent.localPosition = this.MainCamera.transform.parent.localPosition with
    {
      x = 0.0f,
      y = 0.0f
    };
  }

  public void ChangeQuality(SceneController.QualitySetting setting, bool force = false)
  {
    if (!force && setting == this.currentQuality)
      return;
    SkinWeights skinWeights;
    switch (setting)
    {
      case SceneController.QualitySetting.MENU:
        skinWeights = SkinWeights.TwoBones;
        break;
      case SceneController.QualitySetting.MANAGER_SELECT:
        skinWeights = SkinWeights.FourBones;
        break;
      case SceneController.QualitySetting.MANAGER_SCREEN:
        skinWeights = SkinWeights.FourBones;
        break;
      case SceneController.QualitySetting.STADIUM_SCREEN:
        skinWeights = SkinWeights.TwoBones;
        break;
      case SceneController.QualitySetting.FACILITIES:
        skinWeights = SkinWeights.TwoBones;
        break;
      case SceneController.QualitySetting.MATCH:
        skinWeights = SkinWeights.TwoBones;
        break;
      case SceneController.QualitySetting.LOWEST:
        skinWeights = SkinWeights.TwoBones;
        break;
      default:
        skinWeights = SkinWeights.TwoBones;
        break;
    }
    QualitySettings.skinWeights = skinWeights;
    switch (this.qualityLevel)
    {
      case SceneController.QualityLevel.LOW:
        QualitySettings.renderPipeline = (RenderPipelineAsset) this.matchQualityLow;
        break;
      case SceneController.QualityLevel.HIGH:
        UniversalRenderPipelineAsset renderPipelineAsset1;
        switch (setting)
        {
          case SceneController.QualitySetting.MATCH:
            renderPipelineAsset1 = this.matchQualityHigh;
            break;
          case SceneController.QualitySetting.LOWEST:
            renderPipelineAsset1 = this.matchQualityMedium;
            break;
          default:
            renderPipelineAsset1 = this.matchQualityHigh;
            break;
        }
        QualitySettings.renderPipeline = (RenderPipelineAsset) renderPipelineAsset1;
        break;
      default:
        UniversalRenderPipelineAsset renderPipelineAsset2;
        switch (setting)
        {
          case SceneController.QualitySetting.MENU:
            renderPipelineAsset2 = this.menuQuality;
            break;
          case SceneController.QualitySetting.MANAGER_SELECT:
            renderPipelineAsset2 = this.managerSelectQuality;
            break;
          case SceneController.QualitySetting.MANAGER_SCREEN:
            renderPipelineAsset2 = this.menuQuality;
            break;
          case SceneController.QualitySetting.STADIUM_SCREEN:
            renderPipelineAsset2 = this.stadiumScreenQuality;
            break;
          case SceneController.QualitySetting.FACILITIES:
            renderPipelineAsset2 = this.facilitiesQuality;
            break;
          case SceneController.QualitySetting.MATCH:
            renderPipelineAsset2 = this.matchQualityMedium;
            break;
          case SceneController.QualitySetting.LOWEST:
            renderPipelineAsset2 = this.matchQualityLow;
            break;
          default:
            renderPipelineAsset2 = this.menuQuality;
            break;
        }
        QualitySettings.renderPipeline = (RenderPipelineAsset) renderPipelineAsset2;
        break;
    }
    this.currentQuality = setting;
    Action<SceneController.QualityLevel> onQualityLevelSet = SceneController.OnQualityLevelSet;
    if (onQualityLevelSet == null)
      return;
    onQualityLevelSet(this.qualityLevel);
  }

  public void LoadMainScene() => this.StartCoroutine(this.LoadSceneAsync("SP_Generated_Scene"));

  public void LoadMatchScene()
  {
    CrashReportLogging.LogToConsole("SM25-987 - Calling LoadMatchScene");
    this.StartCoroutine(this.LoadSceneAsync("Match"));
  }

  public IEnumerator LoadSceneAsync(string scene)
  {
    CrashReportLogging.Log("Loading Scene - " + scene);
    Action<string> onSceneLoading = SceneController.OnSceneLoading;
    if (onSceneLoading != null)
      onSceneLoading(scene);
    BackButtonAction.ResetBackBtnFunction();
    AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("EmptyScene", LoadSceneMode.Additive);
    while (!asyncLoad.isDone)
      yield return (object) null;
    Scene sceneByName = SceneManager.GetSceneByName("EmptyScene");
    Scene activeScene = SceneManager.GetActiveScene();
    SceneManager.SetActiveScene(sceneByName);
    asyncLoad = SceneManager.UnloadSceneAsync(activeScene);
    while (!asyncLoad.isDone)
      yield return (object) null;
    asyncLoad = Resources.UnloadUnusedAssets();
    while (!asyncLoad.isDone)
      yield return (object) null;
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    yield return (object) new WaitForEndOfFrame();
    if (scene == "Match")
      CrashReportLogging.LogToThirdParty($"009-{(App.instance.SkipMatch ? "QE" : "ME")} Loading match scene");
    asyncLoad = SceneManager.LoadSceneAsync(scene);
  }

  public void SetEventsEnabled(bool enabled)
  {
    if (this.eventsEnabled == enabled)
      return;
    this.events.enabled = enabled;
    this.input.enabled = enabled;
    this.eventsEnabled = enabled;
  }

  private void Update()
  {
    if (!Input.GetKey(KeyCode.G))
      return;
    bool flag = false;
    if (Input.GetKeyDown(KeyCode.Alpha1))
    {
      this.qualityLevel = SceneController.QualityLevel.LOW;
      flag = true;
    }
    if (Input.GetKeyDown(KeyCode.Alpha2))
    {
      this.qualityLevel = SceneController.QualityLevel.MEDIUM;
      flag = true;
    }
    if (Input.GetKeyDown(KeyCode.Alpha3))
    {
      this.qualityLevel = SceneController.QualityLevel.HIGH;
      flag = true;
    }
    if (!flag)
      return;
    this.ChangeQuality(this.currentQuality, true);
  }

  private new void Awake()
  {
    bool flag1 = false;
    bool flag2 = false;
    if (PlayerPrefs.HasKey("MatchGraphicsManuallySet"))
    {
      flag1 = PlayerPrefs.GetInt("MatchGraphicsManuallySet") == 1;
    }
    else
    {
      flag2 = true;
      PlayerPrefs.SetInt("MatchGraphicsManuallySet", 0);
    }
    if (!flag2 & flag1)
    {
      this.qualityLevel = (SceneController.QualityLevel) PlayerPrefs.GetInt("MatchGraphicsQualityLevel");
      if (!this.AvailableQualityOptions.Contains(this.qualityLevel))
        flag1 = false;
    }
    if (flag2 || !flag1)
    {
      this.qualityLevel = this.GetDefaultQualityLevel();
      PlayerPrefs.SetInt("MatchGraphicsQualityLevel", (int) this.qualityLevel);
    }
    this.ChangeQuality(SceneController.QualitySetting.MENU, true);
    base.Awake();
  }

  private SceneController.QualityLevel GetDefaultQualityLevel()
  {
    int systemMemorySize = SystemInfo.systemMemorySize;
    return systemMemorySize < 3000 || systemMemorySize < 8000 ? SceneController.QualityLevel.MEDIUM : SceneController.QualityLevel.HIGH;
  }

  public void SetQualityLevel(int optionNumber)
  {
    SceneController.QualityLevel availableQualityOption = this.AvailableQualityOptions[optionNumber];
    PlayerPrefs.SetInt("MatchGraphicsQualityLevel", (int) availableQualityOption);
    PlayerPrefs.SetInt("MatchGraphicsManuallySet", 1);
    this.qualityLevel = availableQualityOption;
    this.ChangeQuality(this.currentQuality, true);
  }

  public static class Scenes
  {
    public const string Splash = "Splash";
    public const string SPGeneratedMenu = "SP_Generated_Scene";
    public const string Match = "Match";
    public const string MatchNight = "MatchNight";
    public const string PostMatch = "PostMatch";
    public const string PreMatch = "PreMatch";
    public const string ManagerCreation = "ManagerCreation";
    public const string BadgeCreation = "BadgeCreation";
    public const string PostMatchEvent = "PostMatchEvent";
    public const string Mirror = "MirrorScene";
    public const string Empty = "EmptyScene";
    public const string GiveawayEvent = "GiveawayEvent";
  }

  public enum QualityLevel
  {
    LOW,
    MEDIUM,
    HIGH,
  }

  public enum QualitySetting
  {
    MENU,
    MANAGER_SELECT,
    MANAGER_SCREEN,
    STADIUM_SCREEN,
    FACILITIES,
    MATCH,
    LOWEST,
  }
}
