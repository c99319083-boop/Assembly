// Decompiled with JetBrains decompiler
// Type: NewGameController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class NewGameController : MonoBehaviour
{
  private Coroutine startGameRoutine;
  private SaveType selectedSaveType;
  private bool wasDataPackOutOfDate;

  public static NewGameController Instance { get; private set; }

  private void Awake() => NewGameController.Instance = this;

  private void OnEnable()
  {
    DataPackController.GetInstance().OnNamePackChange += new System.Action(this.OnNamePackChange);
    DataPackController.GetInstance().OnNamePackChangeError += new System.Action(this.OnNamePackChangeError);
  }

  private void OnDisable()
  {
    DataPackController.GetInstance().OnNamePackChange -= new System.Action(this.OnNamePackChange);
    DataPackController.GetInstance().OnNamePackChangeError -= new System.Action(this.OnNamePackChangeError);
  }

  public void StartNewGame(SaveType saveType)
  {
    if (this.startGameRoutine != null)
      return;
    AnalyticsController.LogEvent("gameModeSelected", "gameMode", saveType.ToString());
    AnalyticsController.LogEvent("startNewGamePressed");
    this.startGameRoutine = this.StartCoroutine(this.StartNewGameCoroutine(saveType));
  }

  public IEnumerator StartNewGameCoroutine(SaveType saveType, bool checkDataPackAge = true)
  {
    NewGameController newGameController = this;
    newGameController.selectedSaveType = saveType;
    int screenID = newGameController.GetScreenIDFromSaveType();
    UI.GetInstance().ShowGenericLoading();
    CrashReportLogging.LogToConsole("NewGameCoroutine");
    CrashReportLogging.LogToConsole("NewGameCoroutine - DataPackController " + ((UnityEngine.Object) DataPackController.GetInstance() != (UnityEngine.Object) null ? "exists" : "doesn't exist"));
    yield return (object) App.instance.ParseGameStaticDataIfNeeded(false);
    if (!DataPackController.GetInstance().IsCorrectDataPackLoaded())
    {
      CrashReportLogging.LogToConsole("NewGameCoroutine - Reload Data Pack");
      yield return (object) newGameController.StartCoroutine(DataPackController.GetInstance().LoadSelectedNamePack());
      if (!DataPackController.GetInstance().IsCorrectDataPackLoaded())
      {
        CrashReportLogging.LogToConsole("NewGameCoroutine - Reload Data Pack Failed");
        ModalController.Instance().ShowDataPackModal();
        UI.GetInstance().g_currentscreen = 0;
        newGameController.startGameRoutine = (Coroutine) null;
        yield break;
      }
    }
    CrashReportLogging.LogToConsole("NewGameCoroutine - Apply DFL pack");
    if (DflLicenseHelper.IsFromLicensedCountry)
      DataPackController.GetInstance().ApplyDFLPack();
    CrashReportLogging.LogToConsole("NewGameCoroutine - Initialise Image Cache");
    ImageController.GetInstance().DeleteImageCacheDirectories();
    ImageController.GetInstance().SetupImageCacheDirectories(App.instance.LoadedDataPackId);
    CrashReportLogging.LogToConsole("NewGameCoroutine - Background");
    CrashReportLogging.LogToConsole("NewGameCoroutine - Initialise club picker screen");
    UI.GetInstance().SwitchToNewGameScreen(screenID);
    yield return (object) new WaitForEndOfFrame();
    CrashReportLogging.LogToConsole("NewGameCoroutine - Check data pack out of date");
    if (checkDataPackAge && (DataPackController.GetInstance().IsDataPackOutOfDate() || DataPackController.GetInstance().GetSelectedDataPackId() == 11))
    {
      CrashReportLogging.LogToConsole("NewGameCoroutine - Show data pack out of date");
      newGameController.wasDataPackOutOfDate = true;
      ModalController.Instance().ShowDataPackOutOfDateModal();
    }
    UI.GetInstance().HideGenericLoading();
    CrashReportLogging.LogToConsole("NewGameCoroutine - End of Coroutine");
    newGameController.startGameRoutine = (Coroutine) null;
  }

  private int GetScreenIDFromSaveType() => this.selectedSaveType != SaveType.Career ? 103 : 2;

  private void OnNamePackChange() => this.RedrawClubPickerIfNeeded();

  private void OnNamePackChangeError() => this.RedrawClubPickerIfNeeded();

  private void RedrawClubPickerIfNeeded()
  {
    if (!this.wasDataPackOutOfDate)
      return;
    UI.GetInstance().ResetClubPickerScreen();
    if (this.startGameRoutine != null)
      return;
    this.startGameRoutine = this.StartCoroutine(this.StartNewGameCoroutine(this.selectedSaveType, false));
  }
}
