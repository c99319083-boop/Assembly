// Decompiled with JetBrains decompiler
// Type: GBug.DebugButton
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

public class DebugButton : MonoBehaviour
{
  [SerializeField]
  private GameObject debugToolPanel;
  private GameObject debugMenuInstance;
  [Header("Log Counters")]
  [SerializeField]
  private TMP_Text logCounter;
  [SerializeField]
  private TMP_Text warningCounter;
  [SerializeField]
  private TMP_Text errorCounter;
  private int logCount;
  private int warningCount;
  private int errorCount;

  private void Awake()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogMessageReceived);
    this.GetComponent<Toggle>().onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleValueChanged));
    this.debugMenuInstance = Object.Instantiate<GameObject>(this.debugToolPanel, this.transform.parent);
    this.debugMenuInstance.SetActive(false);
    this.CountExistingLogs();
  }

  private void CountExistingLogs()
  {
    List<Log> logs = Object.FindObjectOfType<DebugToolController>().logs;
    for (int index = 0; index < logs.Count; ++index)
    {
      switch (logs[index].Type)
      {
        case LogType.Error:
        case LogType.Assert:
        case LogType.Exception:
          ++this.errorCount;
          break;
        case LogType.Warning:
          ++this.warningCount;
          break;
        case LogType.Log:
          ++this.logCount;
          break;
      }
    }
    this.logCounter.SetText("{0}", (float) this.logCount);
    this.warningCounter.SetText("{0}", (float) this.warningCount);
    this.errorCounter.SetText("{0}", (float) this.errorCount);
  }

  private void OnDestroy()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogMessageReceived);
  }

  private void LogMessageReceived(string logString, string stackTrace, LogType type)
  {
    switch (type)
    {
      case LogType.Error:
      case LogType.Assert:
      case LogType.Exception:
        ++this.errorCount;
        this.errorCounter.SetText("{0}", (float) this.errorCount);
        break;
      case LogType.Warning:
        ++this.warningCount;
        this.warningCounter.SetText("{0}", (float) this.warningCount);
        break;
      case LogType.Log:
        ++this.logCount;
        this.logCounter.SetText("{0}", (float) this.logCount);
        break;
    }
  }

  private void OnToggleValueChanged(bool enable) => this.debugMenuInstance.SetActive(enable);
}
