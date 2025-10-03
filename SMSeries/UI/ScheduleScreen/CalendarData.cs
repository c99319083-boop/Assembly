// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.CalendarData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class CalendarData
{
  public DateTime SeasonStart { get; private set; }

  public DateTime LastFixture { get; private set; }

  public DateTime FirstFixtureAllowed { get; private set; }

  public DateTime LastFriendlyAllowed { get; private set; }

  public CalendarData(
    DateTime seasonStart,
    DateTime lastFixture,
    DateTime firstFixtureAllowed,
    DateTime lastFriendlyAllowed)
  {
    this.SeasonStart = seasonStart;
    this.LastFixture = lastFixture;
    this.FirstFixtureAllowed = firstFixtureAllowed;
    this.LastFriendlyAllowed = lastFriendlyAllowed;
  }
}
