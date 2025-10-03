// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.ValueModal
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

public class ValueModal : MonoBehaviour
{
  public const int SliderValueMultiplier = 1000;
  public Action<int, int> OnValuesSelected;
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

  public void Populate(
    int minimumValue,
    int maximumValue,
    int selectedMinimumValue = -1,
    int selectedMaximumValue = -1)
  {
    this.minimumValue = minimumValue;
    this.maximumValue = maximumValue;
    this.PopulateMinimumSlider();
    this.PopulateMaximumSlider();
    this.minimumSlider.value = selectedMinimumValue > 0 ? (float) (selectedMinimumValue / 1000) : this.minimumSlider.minValue;
    this.maximumSlider.value = selectedMaximumValue > 0 ? (float) (selectedMaximumValue / 1000) : this.maximumSlider.maxValue;
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void PopulateMinimumSlider()
  {
    this.minTitle.text = $"{Translation.GetText("min")} {Translation.GetText("Squad-Value")}";
    this.minimumSlider.minValue = (float) this.minimumValue;
    this.minimumSlider.maxValue = (float) this.maximumValue;
    this.minValue.text = MonetaryHelpers.GetValueText((double) ((int) this.minimumSlider.value * 1000));
    this.minimumSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMinimumSliderValueChanged));
    this.decreaseMinimumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.minimumSlider.value == (double) this.minimumSlider.minValue)
        return;
      this.minimumSlider.value = (float) MonetaryHelpers.DecrementMonetaryValue((double) this.minimumSlider.value, true);
    }));
    this.increaseMinimumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.minimumSlider.value == (double) this.minimumSlider.maxValue)
        return;
      this.minimumSlider.value = (float) MonetaryHelpers.IncrementMonetaryValue((double) this.minimumSlider.value, true);
    }));
  }

  private void OnMinimumSliderValueChanged(float value)
  {
    if ((double) value > (double) this.maximumSlider.value)
      this.maximumSlider.value = value;
    string valueText = MonetaryHelpers.GetValueText((double) ((int) value * 1000));
    this.minValue.text = (double) value == (double) this.maximumValue ? valueText + "+" : valueText;
  }

  private void PopulateMaximumSlider()
  {
    this.maxTitle.text = $"{Translation.GetText("max")} {Translation.GetText("Squad-Value")}";
    this.maximumSlider.minValue = (float) this.minimumValue;
    this.maximumSlider.maxValue = (float) this.maximumValue;
    this.maxValue.text = MonetaryHelpers.GetValueText((double) ((int) this.maximumSlider.value * 1000));
    this.maximumSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMaximumSliderValueChanged));
    this.decreaseMaximumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.maximumSlider.value == (double) this.maximumSlider.minValue)
        return;
      this.maximumSlider.value = (float) MonetaryHelpers.DecrementMonetaryValue((double) this.maximumSlider.value, true);
    }));
    this.increaseMaximumButton.onClick.AddListener((UnityAction) (() =>
    {
      if ((double) this.maximumSlider.value == (double) this.maximumSlider.maxValue)
        return;
      this.maximumSlider.value = (float) MonetaryHelpers.IncrementMonetaryValue((double) this.maximumSlider.value, true);
    }));
  }

  private void OnMaximumSliderValueChanged(float value)
  {
    if ((double) value < (double) this.minimumSlider.value)
      this.minimumSlider.value = value;
    string valueText = MonetaryHelpers.GetValueText((double) ((int) value * 1000));
    this.maxValue.text = (double) value == (double) this.maximumValue ? valueText + "+" : valueText;
  }

  private void OnClickConfirm()
  {
    Action<int, int> onValuesSelected = this.OnValuesSelected;
    if (onValuesSelected != null)
      onValuesSelected((int) this.minimumSlider.value * 1000, (int) this.maximumSlider.value * 1000);
    ModalController.Instance().CloseModal();
  }
}
