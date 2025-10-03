// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.PositionToggle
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
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class PositionToggle : MonoBehaviour
{
  public static Action<global::PlayerPosition, bool> OnPositionToggled;
  [SerializeField]
  private global::PlayerPosition position;
  private Toggle toggle;

  private void Awake() => this.toggle = this.GetComponent<Toggle>();

  private void OnEnable()
  {
    PositionToggle.OnPositionToggled += new Action<global::PlayerPosition, bool>(this.ToggleOff);
  }

  private void OnDisable()
  {
    PositionToggle.OnPositionToggled -= new Action<global::PlayerPosition, bool>(this.ToggleOff);
  }

  private void ToggleOff(global::PlayerPosition selectedPosition, bool enable)
  {
    if (!enable)
      return;
    bool flag1 = this.position == global::PlayerPosition.GK || this.position == global::PlayerPosition.Any;
    bool flag2 = selectedPosition == global::PlayerPosition.GK || selectedPosition == global::PlayerPosition.Any;
    if (!(this.position != selectedPosition & flag2) && !(this.position != selectedPosition & flag1))
      return;
    this.toggle.isOn = false;
    this.toggle.onValueChanged.Invoke(false);
  }

  public void Populate(List<int> previouslySelectedPositions = null)
  {
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnTogglePositionSelected));
    this.GetComponentInChildren<TMP_Text>().text = this.position == global::PlayerPosition.Any ? Translation.GetText("any") : Helpers.GetPlayerPositionString((int) this.position);
    if (previouslySelectedPositions == null || !previouslySelectedPositions.Contains((int) this.position))
      return;
    this.toggle.isOn = true;
    this.toggle.onValueChanged?.Invoke(true);
  }

  private void OnTogglePositionSelected(bool enable)
  {
    Action<global::PlayerPosition, bool> onPositionToggled = PositionToggle.OnPositionToggled;
    if (onPositionToggled == null)
      return;
    onPositionToggled(this.position, enable);
  }
}
