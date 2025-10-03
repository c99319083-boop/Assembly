// Decompiled with JetBrains decompiler
// Type: RuntimeErrorHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
public class RuntimeErrorHandler : MonoBehaviour
{
  public const string OutputLogFilename = "outputlog.txt";
  private const int MaxAutomatedErrorsPerSession = 5;
  private const int OutputLogLength = 100;
  private const bool EnableOutputLog = true;
  private bool ShoutAboutAllErrors;
  private bool LaunchErrorModalOnLoad;
  private List<string> errorsToIgnore = new List<string>()
  {
    "Cannot load image: download failed",
    "Screen position out of view frustum",
    "Unsupported GraphicsFormat(117) for GetPixel operations.",
    "ScreenGroupInput.Update () ",
    "UnityEngine.UI.Graphic.SetAllDirty",
    "EGL_BAD_NATIVE_WINDOW",
    "Could not allocate memory: System out of memory!",
    "Error: Disk full.",
    "Disk full.",
    "IOException: Disk full.",
    "UnityEngine.UI.InputField.SetDrawRangeToContainCaretPosition"
  };
  private List<string> errorsForSubmitBugModal = new List<string>()
  {
    "Game.Continue",
    "Transfers.Process",
    "Load Game Failed",
    "Save Game Failed"
  };
  private List<string> errorsForSilentSubmissionOnly = new List<string>()
  {
    "MISSING TRANSLATION"
  };
  private List<string> errorsForSubmitBugModalOnLoad = new List<string>()
  {
    "Save Game Failed",
    "Load Game Failed"
  };
  private bool hasSetupErrorConfigFromServer;
  private string lastErrorCondition = "";
  private string errorCondition;
  private string errorStackTrace;
  private RuntimeErrorHandler.Log[] outputLog = new RuntimeErrorHandler.Log[100];
  private int outputLogIndex;
  private bool hasUploadedErrorSaveThisSession;
  private int numAutomatedErrorsThisSession;
  private string outputLogFilePath;
  private string errorLogDirectoryPath;
  private bool isSceneLoading;
  private string loadedScene = "Splash";
  private UniTask errorHandlerAsync;
  private static RuntimeErrorHandler instance;

  public static RuntimeErrorHandler GetInstance() => RuntimeErrorHandler.instance;

  public void SetShoutAboutAllErrors(bool enable) => this.ShoutAboutAllErrors = enable;

  private void Awake()
  {
    if ((UnityEngine.Object) RuntimeErrorHandler.instance == (UnityEngine.Object) null)
    {
      RuntimeErrorHandler.instance = this;
      this.InitOutputLog();
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) RuntimeErrorHandler.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void Start()
  {
    this.outputLogFilePath = Application.persistentDataPath + "/outputlog.txt";
  }

  private void OnEnable()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogCallback);
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.OnSceneUnloaded);
  }

  private void OnDisable()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.LogCallback);
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.OnSceneUnloaded);
  }

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    this.isSceneLoading = false;
    this.loadedScene = scene.name;
  }

  private void OnSceneUnloaded(Scene scene) => this.isSceneLoading = true;

  public void ShowErrorModalOnLoadIfRequired()
  {
    if (!this.LaunchErrorModalOnLoad)
      return;
    this.ShowSubmitBugModal();
    this.LaunchErrorModalOnLoad = false;
  }

  private void InitOutputLog()
  {
    for (int index = 0; index < 100; ++index)
      this.outputLog[index] = new RuntimeErrorHandler.Log();
  }

  private void LogCallback(string condition, string stackTrace, LogType type)
  {
    if (!((UnityEngine.Object) App.instance != (UnityEngine.Object) null) || !this.IsValidScene())
      return;
    if (type != LogType.Warning)
      this.AddToOutputLog(type, condition);
    if (!this.IsError(type) || this.errorHandlerAsync.Status == UniTaskStatus.Pending)
      return;
    this.errorHandlerAsync = this.HandleErrorAsync(condition, stackTrace, type);
  }

  private bool IsValidScene()
  {
    return !App.instance.ReturningFromMatchday && this.loadedScene != "Match" && this.loadedScene != "MatchNight" && this.loadedScene != "Splash";
  }

  private async UniTask HandleErrorAsync(string condition, string stackTrace, LogType type)
  {
    if (!await this.WaitUntilScenesHaveLoaded())
      return;
    this.errorCondition = condition;
    this.errorStackTrace = stackTrace;
    this.HandleError();
    this.lastErrorCondition = condition;
  }

  private async UniTask<bool> WaitUntilScenesHaveLoaded()
  {
    int attempts = 0;
    while (this.isSceneLoading)
    {
      await UniTask.Delay(1000);
      if (attempts++ > 10)
        return false;
    }
    return true;
  }

  private void AddToOutputLog(LogType type, string condition)
  {
    this.outputLog[this.outputLogIndex].Type = type;
    this.outputLog[this.outputLogIndex].Condition = condition;
    this.outputLogIndex = (this.outputLogIndex + 1) % 100;
  }

  private bool IsError(LogType logType)
  {
    return logType == LogType.Error || logType == LogType.Assert || logType == LogType.Exception;
  }

  private void HandleError()
  {
    if (!this.hasSetupErrorConfigFromServer)
    {
      this.SetupErrorConfigFromServer();
      this.hasSetupErrorConfigFromServer = true;
      if (RemoteConfig.GetValue(RemoteKeys.ForceErrorModal, false))
        this.ShoutAboutAllErrors = true;
    }
    if (!this.ShouldHandleError())
      return;
    UnityEngine.Debug.Log((object) $"ERROR: {this.errorCondition},{this.errorStackTrace}");
    if (this.IsErrorForSubmitBugModal())
    {
      if (this.IsErrorForShowingAfterSceneReload())
        this.LaunchErrorModalOnLoad = true;
      else
        this.ShowSubmitBugModal();
    }
    else
      this.SendErrorMessageSilently();
    ++this.numAutomatedErrorsThisSession;
  }

  private void SetupErrorConfigFromServer()
  {
    string json = RemoteConfig.GetValue(RemoteKeys.ErrorSettings, "{\"ErrorsForSubmitBugModal\":[],\"ErrorsToIgnore\":[]}");
    if (string.IsNullOrEmpty(json))
      return;
    RuntimeErrorHandler.ErrorSettings errorSettings = JsonUtility.FromJson<RuntimeErrorHandler.ErrorSettings>(json);
    foreach (string str in errorSettings.ErrorsForSubmitBugModal)
    {
      if (!this.errorsForSubmitBugModal.Contains(str))
        this.errorsForSubmitBugModal.Add(str);
    }
    foreach (string str in errorSettings.ErrorsToIgnore)
    {
      if (!this.errorsToIgnore.Contains(str))
        this.errorsToIgnore.Add(str);
    }
  }

  private bool ShouldHandleError()
  {
    if (this.ShoutAboutAllErrors && this.errorCondition != this.lastErrorCondition)
      return !this.IsIgnorableError();
    return !this.IsIgnorableError() && this.numAutomatedErrorsThisSession < 5 && this.errorCondition != this.lastErrorCondition;
  }

  private bool IsIgnorableError()
  {
    bool flag = false;
    foreach (string str in this.errorsToIgnore)
    {
      if (this.errorCondition.Contains(str) || this.errorStackTrace.Contains(str) || $"{this.errorCondition},{this.errorStackTrace}".Contains(str))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  private bool IsErrorForSubmitBugModal()
  {
    if (this.ShoutAboutAllErrors)
      return !this.IsErrorForSilentSubmissionOnly();
    bool flag = false;
    foreach (string str in this.errorsForSubmitBugModal)
    {
      if (this.errorCondition.Contains(str) || this.errorStackTrace.Contains(str) || $"{this.errorCondition},{this.errorStackTrace}".Contains(str))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  private bool IsErrorForSilentSubmissionOnly()
  {
    foreach (string str in this.errorsForSilentSubmissionOnly)
    {
      if (this.errorCondition.Contains(str) || this.errorStackTrace.Contains(str) || $"{this.errorCondition},{this.errorStackTrace}".Contains(str))
        return true;
    }
    return false;
  }

  private bool IsErrorForShowingAfterSceneReload()
  {
    bool flag = false;
    foreach (string str in this.errorsForSubmitBugModalOnLoad)
    {
      if (this.errorCondition.Contains(str) || this.errorStackTrace.Contains(str) || $"{this.errorCondition},{this.errorStackTrace}".Contains(str))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  private void ShowSubmitBugModal()
  {
    bool sendOutputLog = true;
    try
    {
      this.CreateOutputLog();
    }
    catch (Exception ex)
    {
      sendOutputLog = false;
    }
    string errorString = $"{this.errorCondition},{this.errorStackTrace}";
    ModalController.Instance().ShowAutomatedErrorModal((Action<string>) (userComment => new CrashSubmit().SubmitCrash(errorString, userComment, this.hasUploadedErrorSaveThisSession, sendOutputLog)), (System.Action) (() =>
    {
      ModalController.Instance().CloseModal();
      this.SendErrorMessageSilently();
    }));
  }

  private void SendErrorMessageSilently()
  {
    bool sendErrorLog = true;
    try
    {
      this.CreateOutputLog();
    }
    catch (Exception ex)
    {
      sendErrorLog = false;
    }
    new CrashSubmitSilent().SubmitCrash($"{this.errorCondition},{this.errorStackTrace}", sendErrorLog);
  }

  private void CreateOutputLog()
  {
    using (FileStream fileStream = File.Create(this.outputLogFilePath))
    {
      int num = 0;
      int index = this.outputLogIndex;
      for (; num < 100; ++num)
      {
        if (!string.IsNullOrEmpty(this.outputLog[index].Condition))
        {
          byte[] bytes = Encoding.UTF8.GetBytes($"{this.outputLog[index].Type} - {this.outputLog[index].Condition}\n");
          fileStream.Write(bytes, 0, bytes.Length);
        }
        index = (index + 1) % 100;
      }
    }
  }

  private struct Log
  {
    public LogType Type;
    public string Condition;
  }

  [Serializable]
  public class ErrorSettings
  {
    public string[] ErrorsForSubmitBugModal;
    public string[] ErrorsToIgnore;
  }
}
