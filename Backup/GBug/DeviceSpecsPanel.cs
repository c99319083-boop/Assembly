// Decompiled with JetBrains decompiler
// Type: GBug.DeviceSpecsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace GBug;

public class DeviceSpecsPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text screenSize;
  [SerializeField]
  private TMP_Text cpu;
  [SerializeField]
  private TMP_Text ram;
  [SerializeField]
  private TMP_Text gpu;
  [SerializeField]
  private TMP_Text textureSize;
  [SerializeField]
  private TMP_Text os;
  [SerializeField]
  private TMP_Text deviceModel;
  [SerializeField]
  private TMP_Text deviceType;

  private void Awake() => this.GetDeviceSpecs();

  private void GetDeviceSpecs()
  {
    TMP_Text screenSize = this.screenSize;
    string sourceText = $"Screen: {{0}}x{{1}}@{Screen.currentResolution.refreshRateRatio.ToString()}Hz";
    Resolution currentResolution = Screen.currentResolution;
    double width = (double) currentResolution.width;
    currentResolution = Screen.currentResolution;
    double height = (double) currentResolution.height;
    screenSize.SetText(sourceText, (float) width, (float) height);
    this.cpu.SetText($"CPU: {SystemInfo.processorType} ({SystemInfo.processorCount.ToString()} cores)");
    this.ram.SetText($"RAM: {SystemInfo.systemMemorySize.ToString()} MB");
    this.gpu.SetText($"GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsMemorySize.ToString()} MB)");
    this.textureSize.SetText("Max Texture Size: " + SystemInfo.maxTextureSize.ToString());
    this.os.SetText("Operating System: " + SystemInfo.operatingSystem);
    this.deviceModel.SetText("Device Model: " + SystemInfo.deviceModel);
    this.deviceType.SetText("Device Type: " + SystemInfo.deviceType.ToString());
  }
}
