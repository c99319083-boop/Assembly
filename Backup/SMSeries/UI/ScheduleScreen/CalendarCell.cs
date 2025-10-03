// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.CalendarCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class CalendarCell : MonoBehaviour
{
  protected const string DateFormat = "dd-MM-yyyy";
  [SerializeField]
  private Image currentDayHighlight;
  [SerializeField]
  private Image currentMonthHighlight;
  [SerializeField]
  private TMP_Text date;
  private CalendarScreen calendarScreen;

  public string CellId { get; private set; }

  public DateTime CellDate { get; private set; }

  public bool HasChild { get; set; }

  private void OnEnable() => this.HasChild = false;

  private void OnDisable() => this.calendarScreen.OnChangeMonth -= new Action(this.OnChangeMonth);

  public void AssignCalendarParent(CalendarScreen calendarScreen)
  {
    this.calendarScreen = calendarScreen;
    calendarScreen.OnChangeMonth += new Action(this.OnChangeMonth);
  }

  public void PopulateDate(bool sameDay, bool sameMonth, DateTime cellDate)
  {
    this.CellDate = cellDate;
    this.CellId = cellDate.ToString("dd-MM-yyyy");
    this.currentDayHighlight.enabled = sameDay;
    this.currentMonthHighlight.enabled = sameMonth;
    this.date.text = cellDate.Day.ToString();
  }

  private void OnChangeMonth() => this.HasChild = false;
}
