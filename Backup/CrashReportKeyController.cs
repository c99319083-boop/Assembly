// Decompiled with JetBrains decompiler
// Type: CrashReportKeyController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
public class CrashReportKeyController : MonoBehaviour
{
  private void Awake() => UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);

  private void OnEnable()
  {
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.HandleSceneChange);
    SceneController.OnSceneLoading += new Action<string>(this.HandleSceneChanging);
    EventManager.Instance.Subscribe<OnModalOpenedEvent>(new Action<OnModalOpenedEvent>(this.OnModalOpened));
  }

  private void OnDisable()
  {
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.HandleSceneChange);
    SceneController.OnSceneLoading -= new Action<string>(this.HandleSceneChanging);
    EventManager.Instance.Unsubscribe<OnModalOpenedEvent>(new Action<OnModalOpenedEvent>(this.OnModalOpened));
  }

  private void OnModalOpened(OnModalOpenedEvent eventArgs)
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.LastModalOpened, (UnityEngine.Object) eventArgs.Modal != (UnityEngine.Object) null ? eventArgs.Modal.name : "Unknown");
  }

  private void HandleSceneChange(Scene scene, LoadSceneMode loadSceneMode)
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.SceneName, scene.name);
    if (!(scene.name == "SP_Generated_Scene"))
      return;
    this.AddMainSceneListeners();
  }

  private void HandleSceneChanging(string sceneName)
  {
    if (!(sceneName != "SP_Generated_Scene"))
      return;
    this.RemoveMainSceneListeners();
  }

  private void AddMainSceneListeners()
  {
    App.OnSaveGameEntered += new Action<string>(this.InitForLoadedSave);
    App.OnSaveGameExit += new System.Action(this.InitForUnloadedSave);
    Translation.OnLanguageSet += new Action<string>(this.SetLanguage);
    ManagedClub.OnManageNewClub += new System.Action(this.SetClub);
    InternationalController.OnStartInternationalJob += new System.Action(this.SetInternationalTeam);
    InternationalController.OnLeaveInternationalJob += new System.Action(this.SetInternationalTeam);
    UI.OnGameModeSwitched += new Action<GameMode>(this.SetGameMode);
    GameLoopController.OnGameLoopPaused += new System.Action(this.SetCurrentDate);
    SceneController.OnQualityLevelSet += new Action<SceneController.QualityLevel>(this.SetGraphicsQuality);
    ShopController.OnPurchaseProcessed += new Action<string>(this.SetVIPLevel);
  }

  private void RemoveMainSceneListeners()
  {
    App.OnSaveGameEntered -= new Action<string>(this.InitForLoadedSave);
    App.OnSaveGameExit -= new System.Action(this.InitForUnloadedSave);
    Translation.OnLanguageSet -= new Action<string>(this.SetLanguage);
    ManagedClub.OnManageNewClub -= new System.Action(this.SetClub);
    InternationalController.OnStartInternationalJob -= new System.Action(this.SetInternationalTeam);
    InternationalController.OnLeaveInternationalJob -= new System.Action(this.SetInternationalTeam);
    UI.OnGameModeSwitched -= new Action<GameMode>(this.SetGameMode);
    GameLoopController.OnGameLoopPaused -= new System.Action(this.SetCurrentDate);
    SceneController.OnQualityLevelSet -= new Action<SceneController.QualityLevel>(this.SetGraphicsQuality);
    ShopController.OnPurchaseProcessed -= new Action<string>(this.SetVIPLevel);
  }

  private void InitForLoadedSave(string _)
  {
    this.SetClub();
    this.SetInternationalTeam();
    this.SetLanguage(App.instance.CustomerLang);
    this.SetVIPLevel();
    this.SetGameMode(UI.Mode);
    this.SetGraphicsQuality(DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel);
  }

  private void InitForUnloadedSave()
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.ClubName, "None");
    this.SetCustomKey(CrashReportKeyController.CustomKey.ClubDataID, "None");
    this.SetCustomKey(CrashReportKeyController.CustomKey.Association, "None");
    this.SetCustomKey(CrashReportKeyController.CustomKey.League, "None");
    this.SetCustomKey(CrashReportKeyController.CustomKey.InternationalTeamName, "None");
    this.SetCustomKey(CrashReportKeyController.CustomKey.GameMode, "None");
  }

  private void SetLanguage(string language)
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.Language, language);
  }

  private void SetClub()
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.ClubName, Game.CurrentUserClubData.Name);
    this.SetCustomKey(CrashReportKeyController.CustomKey.ClubDataID, Game.CurrentUserClubData.WikiId.ToString());
    this.SetCustomKey(CrashReportKeyController.CustomKey.Association, Game.CurrentUserClubCountryData.Name);
    this.SetCustomKey(CrashReportKeyController.CustomKey.League, Game.CurrentUserClubData.League.Name);
  }

  private void SetInternationalTeam()
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.InternationalTeamName, Game.instance.ManagesInternationalTeam ? Game.instance.CurrentManagedInternationalTeam.Name : "No Managed International Team");
  }

  private void SetGameMode(GameMode mode)
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.GameMode, mode.ToString());
  }

  private void SetCurrentDate()
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.CurrentDate, Game.instance.CurrentDate.ToString("dd MMM yyyy"));
  }

  private void SetGraphicsQuality(SceneController.QualityLevel qualityLevel)
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.GraphicsQuality, Enum.GetName(typeof (SceneController.QualityLevel), (object) qualityLevel));
  }

  private void SetVIPLevel(string productId = "")
  {
    this.SetCustomKey(CrashReportKeyController.CustomKey.VIPStatus, (UnityEngine.Object) CustomerDataController.Instance != (UnityEngine.Object) null ? CustomerDataController.Instance.IsVIPUser.ToString() : "false");
  }

  private void SetCustomKey(CrashReportKeyController.CustomKey key, string keyValue)
  {
    UnityEngine.CrashReportHandler.CrashReportHandler.SetUserMetadata(key.ToString(), keyValue);
  }

  public enum CustomKey
  {
    Language,
    SaveVersion,
    ClubName,
    ClubDataID,
    Association,
    League,
    InternationalTeamName,
    GameMode,
    CurrentDate,
    VIPStatus,
    GraphicsQuality,
    RemoteConfigStatus,
    SceneName,
    LastModalOpened,
  }
}
