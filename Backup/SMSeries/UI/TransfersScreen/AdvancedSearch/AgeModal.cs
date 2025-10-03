// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AgeModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AgeModal : MonoBehaviour
{
  public Action<int, int> OnAgesSelected;
  [Header("Minimum")]
  [SerializeField]
  private Slider minimumSlider;
  [SerializeField]
  private TMP_Text minTitle;
  [SerializeField]
  private TMP_Text minValue;
  [SerializeField]
  private Button decreaseMinimumButton;
  [SerializeField]
  private Button increaseMinimumButton;
  [Header("Maximum")]
  [SerializeField]
  private Slider maximumSlider;
  [SerializeField]
  private TMP_Text maxTitle;
  [SerializeField]
  private TMP_Text maxValue;
  [SerializeField]
  private Button decreaseMaximumButton;
  [SerializeField]
  private Button increaseMaximumButton;
  [Header("Confirm")]
  [SerializeField]
  private Button confirmButton;
  private int minimumValue;
  private int maximumValue;

  public void Populate(int minimumAge, int maximumAge, int selectedMinAge = -1, int selectedMaxAge = -1)
  {
    this.minimumValue = minimumAge;
    this.maximumValue = maximumAge;
    this.PopulateMinimumSlider();
    this.PopulateMaximumSlider();
    this.minimumSlider.value = selectedMinAge > 0 ? (float) selectedMinAge : (float) minimumAge;
    this.maximumSlider.value = selectedMaxAge > 0 ? (float) selectedMaxAge : (float) maximumAge;
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void PopulateMinimumSlider()
  {
    this.minTitle.SetText($"{Translation.GetText("min")} {Translation.GetText("Squad-Age")}");
    this.minimumSlider.minValue = (float) this.minimumValue;
    this.minimumSlider.maxValue = (float) this.maximumValue;
    this.minValue.SetText("{0}", this.minimumSlider.value);
    this.minimumSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMinimumSliderValueChanged));
    this.decreaseMinimumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.minimumSlider.value == (double) this.minimumSlider.minValue)
        return;
      --this.minimumSlider.value;
    }));
    this.increaseMinimumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.minimumSlider.value == (double) this.minimumSlider.maxValue)
        return;
      ++this.minimumSlider.value;
    }));
  }

  private void OnMinimumSliderValueChanged(float value)
  {
    if ((double) value > (double) this.maximumSlider.value)
      this.maximumSlider.value = value;
    if ((double) value == (double) this.maximumValue)
      this.minValue.SetText("+{0}", value);
    else
      this.minValue.SetText("{0}", value);
  }

  private void PopulateMaximumSlider()
  {
    this.maxTitle.SetText($"{Translation.GetText("max")} {Translation.GetText("Squad-Age")}");
    this.maximumSlider.minValue = (float) this.minimumValue;
    this.maximumSlider.maxValue = (float) this.maximumValue;
    this.maxValue.SetText("{0}", this.maximumSlider.value);
    this.maximumSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMaximumSliderValueChanged));
    this.decreaseMaximumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.maximumSlider.value == (double) this.maximumSlider.minValue)
        return;
      --this.maximumSlider.value;
    }));
    this.increaseMaximumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.maximumSlider.value == (double) this.maximumSlider.maxValue)
        return;
      ++this.maximumSlider.value;
    }));
  }

  private void OnMaximumSliderValueChanged(float value)
  {
    if ((double) value < (double) this.minimumSlider.value)
      this.minimumSlider.value = value;
    if ((double) value == (double) this.maximumValue)
      this.maxValue.SetText("{0}+", value);
    else
      this.maxValue.SetText("{0}", value);
  }

  private void OnClickConfirm()
  {
    Action<int, int> onAgesSelected = this.OnAgesSelected;
    if (onAgesSelected != null)
      onAgesSelected((int) this.minimumSlider.value, (int) this.maximumSlider.value);
    ModalController.Instance().CloseModal();
  }
}
