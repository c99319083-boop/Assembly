// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Settings.DebugSettingRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Settings;

public class DebugSettingRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text currentValue;
  [Header("Setting Types")]
  [SerializeField]
  private Button button;
  [SerializeField]
  private TMP_Dropdown dropdown;
  [SerializeField]
  private Toggle toggle;
  [SerializeField]
  private Slider slider;
  [SerializeField]
  private TMP_Text sliderText;

  public TMP_Dropdown Dropdown => this.dropdown;

  public Slider Slider => this.slider;

  private void Awake() => this.slider.gameObject.SetActive(false);

  public void Populate(string title, SettingType settingType)
  {
    this.title.SetText(title);
    this.ToggleComponentForType(settingType);
  }

  public void Populate(string title, List<string> dropdownValues)
  {
    this.title.SetText(title);
    this.dropdown.AddOptions(dropdownValues);
    this.dropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetCurrentValue(dropdownValues[index])));
    this.ToggleComponentForType(SettingType.Dropdown);
  }

  public void SetSliderValues(int minSliderValue, int maxSliderValue)
  {
    this.slider.minValue = (float) minSliderValue;
    this.slider.maxValue = (float) maxSliderValue;
    this.slider.gameObject.SetActive(true);
    this.slider.onValueChanged.AddListener((UnityAction<float>) (value =>
    {
      this.sliderText.SetText("{0}", this.slider.value);
      this.SetSliderText((int) this.slider.value);
    }));
    this.slider.value = 0.0f;
  }

  public void SetCurrentValue(string text) => this.currentValue.SetText(text);

  public void SetToggleStartValue(bool value)
  {
    this.toggle.isOn = value;
    this.currentValue.SetText(this.toggle.isOn.ToString());
  }

  public void SetSliderText(int value) => this.sliderText.SetText("{0}", (float) value);

  private void ToggleComponentForType(SettingType settingType)
  {
    this.button.gameObject.SetActive(settingType != SettingType.Toggle);
    this.dropdown.gameObject.SetActive(settingType == SettingType.Dropdown);
    this.toggle.gameObject.SetActive(settingType == SettingType.Toggle);
  }

  public void AssignOnInteract(Action action)
  {
    this.button.onClick.AddListener(new UnityAction(action.Invoke));
  }

  public void AssignOnInteract(Action<bool> action)
  {
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(action.Invoke));
  }

  public void AssignOnInteract(Action<int> action)
  {
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(action.Invoke));
  }
}
