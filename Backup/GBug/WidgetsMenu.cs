// Decompiled with JetBrains decompiler
// Type: GBug.WidgetsMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class WidgetsMenu : MonoBehaviour
{
  [Header("Logs Widget")]
  [SerializeField]
  private Toggle logsToggle;
  [SerializeField]
  private GameObject logsPrefab;
  private GameObject logsInstance;
  [Header("FPS Widget")]
  [SerializeField]
  private Toggle fpsToggle;
  [SerializeField]
  private GameObject fpsPrefab;
  private GameObject fpsInstance;
  [Header("Device Spec Widget")]
  [SerializeField]
  private Toggle deviceSpecToggle;
  [SerializeField]
  private GameObject deviceSpecPrefab;
  private GameObject deviceSpecInstance;
  [Header("Profile Widget")]
  [SerializeField]
  private Toggle profilerToggle;
  [SerializeField]
  private GameObject profilerPrefab;
  private GameObject profilerInstance;
  [Header("Device Memory Widget")]
  [SerializeField]
  private Toggle deviceMemoryToggle;
  [SerializeField]
  private GameObject deviceMemoryPrefab;
  private GameObject deviceMemoryInstance;
  [Header("Command Widget")]
  [SerializeField]
  private Toggle commandToggle;
  [SerializeField]
  private GameObject commandPrefab;
  private GameObject commandInstance;
  [Header("Overlay Widget")]
  [SerializeField]
  private Toggle overlayToggle;
  [SerializeField]
  private GameObject overlayPrefab;
  private GameObject overlayInstance;

  private void Awake()
  {
    this.fpsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFPSValueChanged));
    this.logsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnLogsValueChanged));
    this.deviceSpecToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnDeviceSpecsValueChanged));
    this.profilerToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnProfilerValueChanged));
    this.deviceMemoryToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnDeviceMemoryValueChanged));
    this.commandToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnCommandPanelValueChanged));
    this.overlayToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnOverlayValueChanged));
  }

  private void OnLogsValueChanged(bool enable)
  {
    if ((Object) this.logsInstance == (Object) null)
      this.logsInstance = Object.Instantiate<GameObject>(this.logsPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.logsInstance.SetActive(enable);
  }

  private void OnDeviceSpecsValueChanged(bool enable)
  {
    if ((Object) this.deviceSpecInstance == (Object) null)
      this.deviceSpecInstance = Object.Instantiate<GameObject>(this.deviceSpecPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.deviceSpecInstance.SetActive(enable);
  }

  private void OnProfilerValueChanged(bool enable)
  {
    if ((Object) this.profilerInstance == (Object) null)
      this.profilerInstance = Object.Instantiate<GameObject>(this.profilerPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.profilerInstance.SetActive(enable);
  }

  private void OnDeviceMemoryValueChanged(bool enable)
  {
    if ((Object) this.deviceMemoryInstance == (Object) null)
      this.deviceMemoryInstance = Object.Instantiate<GameObject>(this.deviceMemoryPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.deviceMemoryInstance.SetActive(enable);
  }

  private void OnCommandPanelValueChanged(bool enable)
  {
    if ((Object) this.commandInstance == (Object) null)
      this.commandInstance = Object.Instantiate<GameObject>(this.commandPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.commandInstance.SetActive(enable);
  }

  private void OnFPSValueChanged(bool enable)
  {
    if ((Object) this.fpsInstance == (Object) null)
      this.fpsInstance = Object.Instantiate<GameObject>(this.fpsPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
    this.fpsInstance.SetActive(enable);
  }

  private void OnOverlayValueChanged(bool enable)
  {
    if ((Object) this.overlayInstance == (Object) null)
    {
      this.overlayInstance = Object.Instantiate<GameObject>(this.overlayPrefab, Object.FindObjectOfType<DebugToolController>().DebugCanvasParent.transform);
      this.overlayInstance.transform.SetSiblingIndex(1);
    }
    this.overlayInstance.SetActive(enable);
  }
}
