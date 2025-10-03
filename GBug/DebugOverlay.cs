// Decompiled with JetBrains decompiler
// Type: GBug.DebugOverlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class DebugOverlay : MonoBehaviour
{
  [SerializeField]
  private Image overlayImage;

  private void Awake() => this.transform.SetSiblingIndex(0);

  public void ToggleAllowClickThrough(bool enable) => this.overlayImage.raycastTarget = enable;
}
