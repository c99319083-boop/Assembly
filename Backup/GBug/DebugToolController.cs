// Decompiled with JetBrains decompiler
// Type: GBug.DebugToolController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace GBug;

public class DebugToolController : MonoBehaviour
{
  [SerializeField]
  private Canvas debugCanvasPrefab;
  private Canvas debugCanvasParent;
  [Header("Widgets")]
  [SerializeField]
  private GameObject debugPreviewButton;
  [SerializeField]
  private GameObject debugLogs;
  [SerializeField]
  private GameObject fpsCounter;
  [SerializeField]
  private GameObject deviceMemory;
  [SerializeField]
  private GameObject deviceSpecs;
  [SerializeField]
  private GameObject commandWindow;
  [SerializeField]
  private GameObject debugOverlay;
  public List<Log> logs = new List<Log>();

  public static bool Initialised { get; private set; }

  public Canvas DebugCanvasParent => this.debugCanvasParent;

  public static void InitialiseTool()
  {
    DebugToolController debugToolController = Object.Instantiate<DebugToolController>(Resources.Load<DebugToolController>("GBugDebugToolController"));
    debugToolController.CreateCanvas();
    debugToolController.CreateDebugPreviewButton();
    DebugToolController.Initialised = true;
  }

  public void CreateCanvas()
  {
    this.debugCanvasParent = Object.Instantiate<Canvas>(this.debugCanvasPrefab);
    Object.DontDestroyOnLoad((Object) this.debugCanvasParent);
  }

  private void Awake()
  {
    Application.logMessageReceived += new Application.LogCallback(this.LogMessageReceived);
    Object.DontDestroyOnLoad((Object) this);
  }

  private void OnDestroy()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.LogMessageReceived);
  }

  private void LogMessageReceived(string logString, string stackTrace, LogType type)
  {
    this.logs.Add(new Log(logString, stackTrace, type));
  }

  [DebugCommand("widget-debug-preview")]
  public void CreateDebugPreviewButton()
  {
    Object.Instantiate<GameObject>(this.debugPreviewButton, this.DebugCanvasParent.transform);
    Object.DontDestroyOnLoad((Object) this.DebugCanvasParent.gameObject);
  }

  [DebugCommand("widget-debug-log")]
  public void CreateDebugLogPanel()
  {
    Object.Instantiate<GameObject>(this.debugLogs, this.DebugCanvasParent.transform);
  }

  [DebugCommand("widget-fps")]
  public void CreateFPSPanel()
  {
    Object.Instantiate<GameObject>(this.fpsCounter, this.DebugCanvasParent.transform);
  }

  [DebugCommand("widget-device-memory")]
  public void CreateDeviceMemoryPanel()
  {
    Object.Instantiate<GameObject>(this.deviceMemory, this.DebugCanvasParent.transform);
  }

  [ContextMenu("Create Device Specs")]
  [DebugCommand("widget-device-specs")]
  public void CreateDeviceSpecsPanel()
  {
    Object.Instantiate<GameObject>(this.deviceSpecs, this.DebugCanvasParent.transform);
  }

  [ContextMenu("Create Command Window")]
  public void CreateCommandWindowPanel()
  {
    Object.Instantiate<GameObject>(this.commandWindow, this.DebugCanvasParent.transform);
  }

  [DebugCommand("widget-debug-preview")]
  public void CreateDebugOverlay()
  {
    Object.Instantiate<GameObject>(this.debugOverlay, this.DebugCanvasParent.transform);
  }
}
