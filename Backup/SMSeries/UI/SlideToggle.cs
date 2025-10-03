// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SlideToggle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[RequireComponent(typeof (Animator))]
public class SlideToggle : MonoBehaviour
{
  private const string OnAnimation = "ToggleOn";
  private const string OffAnimation = "ToggleOff";
  [SerializeField]
  private Animator animations;

  public void OnValueChanged(bool enable)
  {
    this.animations.Play(enable ? "ToggleOn" : "ToggleOff");
  }
}
