// Decompiled with JetBrains decompiler
// Type: DateOfBirthPicker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DateOfBirthPicker : MonoBehaviour
{
  private Dropdown monthDropdown;
  private Dropdown yearDropdown;

  public void Awake()
  {
    this.InitialiseMonthsFilter();
    this.InitialiseYearsFilter();
  }

  private void InitialiseMonthsFilter()
  {
    this.monthDropdown = this.transform.Find("Month").GetComponent<Dropdown>();
    this.monthDropdown.options = new List<Dropdown.OptionData>();
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-January")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-February")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-March")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-April")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-May")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-June")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-July")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-August")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-September")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-October")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-November")));
    this.monthDropdown.options.Add(new Dropdown.OptionData(Translation.GetText("date-December")));
    this.monthDropdown.onValueChanged.AddListener((UnityAction<int>) (value => PlayerPrefs.SetInt("prefsdobmonth1", value)));
    if (!PlayerPrefs.HasKey("prefsdobmonth1"))
      return;
    this.monthDropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("prefsdobmonth1"));
  }

  private void InitialiseYearsFilter()
  {
    this.yearDropdown = this.transform.Find("Year").GetComponent<Dropdown>();
    this.yearDropdown.options = new List<Dropdown.OptionData>();
    for (int index = 2020; index >= 1900; --index)
      this.yearDropdown.options.Add(new Dropdown.OptionData(index.ToString()));
    this.yearDropdown.onValueChanged.AddListener((UnityAction<int>) (value => PlayerPrefs.SetInt("prefsdobyear1", value)));
    if (PlayerPrefs.HasKey("prefsdobyear1"))
      this.yearDropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("prefsdobyear1"));
    else
      this.yearDropdown.SetValueWithoutNotify(20);
  }

  public DateTime GetSelectedDate()
  {
    return new DateTime(Convert.ToInt32(this.yearDropdown.transform.Find("Label").GetComponent<Text>().text), this.monthDropdown.value + 1, 1);
  }

  public bool CalculateIfOver18()
  {
    DateTime selectedDate = this.GetSelectedDate();
    return (CustomerDataController.Instance.ServerTime.Date - selectedDate).TotalDays > 6574.0;
  }
}
