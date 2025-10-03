// Decompiled with JetBrains decompiler
// Type: CareerEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class CareerEntry
{
  public short ClubId { get; set; } = -1;

  public DateTime StartDate { get; set; }

  public DateTime EndDate { get; set; }

  public Dictionary<string, SeasonHistory> seasonHistory { get; set; } = new Dictionary<string, SeasonHistory>();

  public int WeeksHere => (Game.instance.CurrentDate - this.StartDate).Days / 7;

  public CareerEntry() => this.seasonHistory = new Dictionary<string, SeasonHistory>();

  public CareerEntry(short clubId, DateTime startDate, string seasonId)
  {
    this.ClubId = clubId;
    this.StartDate = startDate;
    this.seasonHistory.Add(seasonId, new SeasonHistory(seasonId));
  }
}
