// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.FixtureCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public abstract class FixtureCell : MonoBehaviour
{
  protected CalendarScreen calendarScreen;

  private void OnDestroy() => this.calendarScreen.OnChangeMonth -= new Action(this.OnChangeMonth);

  public void AssignCalendarParent(CalendarScreen calendarScreen)
  {
    this.calendarScreen = calendarScreen;
    calendarScreen.OnChangeMonth += new Action(this.OnChangeMonth);
  }

  protected void OnChangeMonth()
  {
    this.calendarScreen.OnChangeMonth -= new Action(this.OnChangeMonth);
    UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }
}
