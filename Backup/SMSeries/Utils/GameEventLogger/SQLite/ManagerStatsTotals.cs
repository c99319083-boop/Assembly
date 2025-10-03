// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerStatsTotals
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

internal class ManagerStatsTotals
{
  internal int Hires { get; set; }

  internal int Sacks { get; set; }

  internal int Resigns { get; set; }

  internal int Retires { get; set; }

  internal int Respawns { get; set; }

  internal int Poachings { get; set; }

  public void Add(ManagerStatsTotals managerStatsTotals)
  {
    this.Hires += managerStatsTotals.Hires;
    this.Sacks += managerStatsTotals.Sacks;
    this.Resigns += managerStatsTotals.Resigns;
    this.Retires += managerStatsTotals.Retires;
    this.Respawns += managerStatsTotals.Respawns;
    this.Poachings += managerStatsTotals.Poachings;
  }

  public void ClearStats()
  {
    this.Hires = this.Sacks = this.Resigns = this.Retires = this.Respawns = this.Poachings = 0;
  }
}
