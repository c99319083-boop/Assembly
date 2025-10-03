// Decompiled with JetBrains decompiler
// Type: GBug.GraphicsMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class GraphicsMenu : MonoBehaviour
{
  [SerializeField]
  private Toggle shadowsToggle;
  [SerializeField]
  private Toggle fogToggle;

  private void Awake()
  {
    this.shadowsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleShadows));
    this.fogToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleFog));
  }

  [DebugCommand("toggle-shadows")]
  public void OnToggleShadows(bool enable)
  {
    QualitySettings.shadows = enable ? ShadowQuality.All : ShadowQuality.Disable;
  }

  [DebugCommand("toggle-fog")]
  public void OnToggleFog(bool enable)
  {
    RenderSettings.fog = enable;
    RenderSettings.fogDensity = enable ? 0.05f : 0.0f;
    RenderSettings.fogColor = enable ? Color.white : Color.clear;
  }

  [DebugCommand("set-fog")]
  public void SetFog(float value) => RenderSettings.fogDensity = value;
}
