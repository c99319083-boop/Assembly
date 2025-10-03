// Decompiled with JetBrains decompiler
// Type: ContinentalRound
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ContinentalRound
{
  public byte NumTeams { get; set; }

  public byte NumLegs { get; set; }

  public string RoundName { get; set; }

  public List<DateTime> FixtureWeekNums { get; set; }

  public ContinentalRound()
  {
  }

  public ContinentalRound(
    ContinentalCompScheduleRec continentalCompScheduleRec)
  {
    this.NumTeams = (byte) continentalCompScheduleRec.numTeams;
    this.NumLegs = (byte) continentalCompScheduleRec.legs;
    this.FixtureWeekNums = continentalCompScheduleRec.BuildWeekList();
    this.RoundName = continentalCompScheduleRec.roundName;
  }
}
