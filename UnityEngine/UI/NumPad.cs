// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.NumPad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI;

public class NumPad : MonoBehaviour
{
  private const int MaxStringLength = 10;
  public Action<double> OnValueChanged;
  [SerializeField]
  private TMP_Text currentEnteredValue;
  [SerializeField]
  private List<Button> valueButtons;
  [SerializeField]
  private Button undoButton;
  [SerializeField]
  private Button clearButton;
  private double enteredValue;
  private string valueText;
  private double maximumValue = double.PositiveInfinity;

  private void Awake()
  {
    this.enteredValue = 0.0;
    this.valueText = "0";
    this.PopulateButtons();
    this.GetComponent<KeyboardInput>().OnKeyPressed += new Action<KeyCode>(this.OnKeyPressed);
  }

  public void SetMaximumValue(double value) => this.maximumValue = value.Ceiling(1000);

  private void PopulateButtons()
  {
    for (int index = 0; index < this.valueButtons.Count; ++index)
    {
      int keyNumber = index;
      this.valueButtons[index].onClick.AddListener((UnityAction) (() => this.OnClickNumberButton(keyNumber)));
    }
    this.undoButton.onClick.AddListener(new UnityAction(this.OnClickUndoButton));
    this.clearButton.onClick.AddListener(new UnityAction(this.OnClickClearButton));
  }

  private void ToggleValueButtons(bool enable)
  {
    for (int index = 0; index < this.valueButtons.Count; ++index)
      this.valueButtons[index].interactable = enable;
  }

  private void OnClickUndoButton()
  {
    if (!(this.valueText != "0"))
      return;
    this.valueText = this.valueText.Remove(this.valueText.Length - 1, 1);
    if (this.valueText.Length == 0)
      this.valueText = "0";
    this.ToggleValueButtons(true);
    this.enteredValue = double.Parse(this.valueText);
    this.ValueChanged(this.enteredValue);
  }

  private void OnClickClearButton()
  {
    this.enteredValue = 0.0;
    this.valueText = "0";
    this.ToggleValueButtons(true);
    this.ValueChanged(this.enteredValue);
  }

  private void OnClickNumberButton(int selectedNumber)
  {
    if (this.valueText.Length > 10)
      return;
    string s = this.valueText != "0" ? this.valueText + selectedNumber.ToString() : selectedNumber.ToString();
    double num = double.Parse(s);
    this.valueText = s;
    if (num <= this.maximumValue)
    {
      this.enteredValue = num;
      this.ValueChanged(this.enteredValue);
    }
    else
    {
      this.MaxValueReached();
      this.ValueChanged(this.maximumValue);
    }
  }

  private void ValueChanged(double value)
  {
    this.currentEnteredValue.SetText(MonetaryHelpers.GetLongValueText(value));
    Action<double> onValueChanged = this.OnValueChanged;
    if (onValueChanged == null)
      return;
    onValueChanged(value);
  }

  private void MaxValueReached() => this.ToggleValueButtons(false);

  private void OnKeyPressed(KeyCode keyCode)
  {
    switch (keyCode)
    {
      case KeyCode.Backspace:
        this.OnClickUndoButton();
        break;
      case KeyCode.Alpha0:
      case KeyCode.Keypad0:
        this.OnClickNumberButton(0);
        break;
      case KeyCode.Alpha1:
      case KeyCode.Keypad1:
        this.OnClickNumberButton(1);
        break;
      case KeyCode.Alpha2:
      case KeyCode.Keypad2:
        this.OnClickNumberButton(2);
        break;
      case KeyCode.Alpha3:
      case KeyCode.Keypad3:
        this.OnClickNumberButton(3);
        break;
      case KeyCode.Alpha4:
      case KeyCode.Keypad4:
        this.OnClickNumberButton(4);
        break;
      case KeyCode.Alpha5:
      case KeyCode.Keypad5:
        this.OnClickNumberButton(5);
        break;
      case KeyCode.Alpha6:
      case KeyCode.Keypad6:
        this.OnClickNumberButton(6);
        break;
      case KeyCode.Alpha7:
      case KeyCode.Keypad7:
        this.OnClickNumberButton(7);
        break;
      case KeyCode.Alpha8:
      case KeyCode.Keypad8:
        this.OnClickNumberButton(8);
        break;
      case KeyCode.Alpha9:
      case KeyCode.Keypad9:
        this.OnClickNumberButton(9);
        break;
      case KeyCode.Delete:
        this.OnClickClearButton();
        break;
    }
  }
}
