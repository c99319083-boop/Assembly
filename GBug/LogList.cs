// Decompiled with JetBrains decompiler
// Type: GBug.LogList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class LogList : MonoBehaviour
{
  [SerializeField]
  private Transform parent;
  [SerializeField]
  private LogListRow helperRow;
  [SerializeField]
  private TMP_Text stackTrace;
  [Header("Toggles")]
  [SerializeField]
  private Toggle defaultToggle;
  [SerializeField]
  private Toggle warningToggle;
  [SerializeField]
  private Toggle errorToggle;
  [Header("Sprites")]
  [SerializeField]
  private Sprite logDefault;
  [SerializeField]
  private Sprite logWarning;
  [SerializeField]
  private Sprite logError;
  [Header("Components")]
  [SerializeField]
  private PanelResizer resizer;
  private List<LogListRow> logs = new List<LogListRow>();

  private void Awake()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogMessageReceived);
    this.resizer.OnBeginResize += new System.Action(this.OnBeginResize);
    this.resizer.OnFinishResize += new System.Action(this.OnFinishResize);
    this.defaultToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFilterDefault));
    this.warningToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFilterWarning));
    this.errorToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFilterError));
    this.CreateRowsForExistingLogs();
  }

  private void OnDestroy()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.LogMessageReceived);
  }

  private void CreateRowsForExistingLogs()
  {
    List<Log> logs = UnityEngine.Object.FindObjectOfType<DebugToolController>().logs;
    for (int index = 0; index < logs.Count; ++index)
      this.CreateRow(logs[index]);
  }

  private void OnBeginResize() => this.parent.gameObject.SetActive(false);

  private void OnFinishResize() => this.parent.gameObject.SetActive(true);

  private void LogMessageReceived(string logString, string stackTrace, LogType type)
  {
    this.CreateRow(new Log(logString, stackTrace, type));
  }

  private void CreateRow(Log logData)
  {
    LogListRow logListRow = UnityEngine.Object.Instantiate<LogListRow>(this.helperRow, this.parent);
    logListRow.gameObject.SetActive(true);
    logListRow.Populate(logData, this.GetLogSprite(logData.Type));
    logListRow.transform.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.stackTrace.SetText($"{logData.LogString}\n\n{logData.StackTrace}")));
    this.logs.Add(logListRow);
    this.FilterCreatedRow(logListRow.gameObject, logData.Type);
  }

  private void FilterCreatedRow(GameObject createdLogRow, LogType logType)
  {
    switch (logType)
    {
      case LogType.Error:
      case LogType.Assert:
      case LogType.Exception:
        createdLogRow.SetActive(this.errorToggle.isOn);
        break;
      case LogType.Warning:
        createdLogRow.SetActive(this.defaultToggle.isOn);
        break;
      case LogType.Log:
        createdLogRow.SetActive(this.warningToggle.isOn);
        break;
    }
  }

  private Sprite GetLogSprite(LogType type)
  {
    Sprite logSprite;
    switch (type)
    {
      case LogType.Error:
      case LogType.Assert:
      case LogType.Exception:
        logSprite = this.logError;
        break;
      case LogType.Warning:
        logSprite = this.logWarning;
        break;
      case LogType.Log:
        logSprite = this.logDefault;
        break;
      default:
        logSprite = this.logDefault;
        break;
    }
    return logSprite;
  }

  private void OnFilterDefault(bool enable)
  {
    for (int index = 0; index < this.logs.Count; ++index)
    {
      if (this.logs[index].GetLogType() == LogType.Log)
        this.logs[index].gameObject.SetActive(enable);
    }
  }

  private void OnFilterWarning(bool enable)
  {
    for (int index = 0; index < this.logs.Count; ++index)
    {
      if (this.logs[index].GetLogType() == LogType.Warning)
        this.logs[index].gameObject.SetActive(enable);
    }
  }

  private void OnFilterError(bool enable)
  {
    for (int index = 0; index < this.logs.Count; ++index)
    {
      if (this.logs[index].GetLogType() == LogType.Error || this.logs[index].GetLogType() == LogType.Exception)
        this.logs[index].gameObject.SetActive(enable);
    }
  }

  [DebugCommand("clear-logs")]
  public void ClearLogs()
  {
    foreach (LogListRow log in this.logs)
    {
      if ((UnityEngine.Object) log.gameObject != (UnityEngine.Object) this.helperRow.gameObject)
        UnityEngine.Object.Destroy((UnityEngine.Object) log.gameObject);
    }
    this.stackTrace.SetText("");
    Debug.ClearDeveloperConsole();
    this.logs.Clear();
  }
}
