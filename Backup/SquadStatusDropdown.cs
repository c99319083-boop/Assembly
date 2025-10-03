// Decompiled with JetBrains decompiler
// Type: SquadStatusDropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class SquadStatusDropdown : MonoBehaviour
{
  private Action<ePlayerSquadStatus> callback;
  private List<ePlayerSquadStatus> dropdownOptions;
  private ePlayerSquadStatus selectedSquadStatus;
  private TMP_Dropdown squadStatusDropdown;

  public void Init(
    List<ePlayerSquadStatus> options,
    ePlayerSquadStatus initialValue,
    Action<ePlayerSquadStatus> callbackFunction)
  {
    this.dropdownOptions = options;
    this.callback = callbackFunction;
    this.selectedSquadStatus = initialValue;
    this.squadStatusDropdown = this.GetComponent<TMP_Dropdown>();
    this.DrawDropdown();
  }

  private void DrawDropdown()
  {
    this.DrawDropdownOptions();
    this.SetInitialDropdownValue();
    this.SetupDropdownChangeEvent();
  }

  private void DrawDropdownOptions()
  {
    this.squadStatusDropdown.options = new List<TMP_Dropdown.OptionData>();
    foreach (ePlayerSquadStatus dropdownOption in this.dropdownOptions)
      this.squadStatusDropdown.options.Add(new TMP_Dropdown.OptionData(PlayerSquadStatus.GetStatusString(dropdownOption)));
  }

  private void SetInitialDropdownValue()
  {
    this.squadStatusDropdown.transform.Find("Label").GetComponent<TMP_Text>().text = PlayerSquadStatus.GetStatusString(this.selectedSquadStatus);
    this.squadStatusDropdown.SetValueWithoutNotify(this.dropdownOptions.IndexOf(this.selectedSquadStatus));
  }

  private void SetupDropdownChangeEvent()
  {
    this.squadStatusDropdown.onValueChanged.RemoveAllListeners();
    this.squadStatusDropdown.onValueChanged.AddListener((UnityAction<int>) (value =>
    {
      this.selectedSquadStatus = this.dropdownOptions[this.squadStatusDropdown.value];
      this.squadStatusDropdown.transform.Find("Label").GetComponent<TMP_Text>().text = PlayerSquadStatus.GetStatusString(this.selectedSquadStatus);
      this.callback(this.selectedSquadStatus);
    }));
  }
}
