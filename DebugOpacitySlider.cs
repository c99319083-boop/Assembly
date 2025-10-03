// Decompiled with JetBrains decompiler
// Type: DebugOpacitySlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DebugOpacitySlider : MonoBehaviour
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  [Range(0.1f, 1f)]
  private float opacityLimit = 0.1f;
  private Slider slider;

  private void Awake()
  {
    this.slider = this.GetComponent<Slider>();
    this.slider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
  }

  private void OnSliderValueChanged(float value)
  {
    if ((double) value <= (double) this.opacityLimit)
      return;
    this.canvasGroup.alpha = value;
  }
}
