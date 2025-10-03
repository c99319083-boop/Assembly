// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferStatsTotals
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

internal class TransferStatsTotals
{
  internal int Loans { get; set; }

  internal int FreeAgents { get; set; }

  internal int FreeSigned { get; set; }

  internal int Transfers { get; set; }

  internal int Respawns { get; set; }

  public void Add(TransferStatsTotals transferStatsTotals)
  {
    this.Transfers += transferStatsTotals.Transfers;
    this.Loans += transferStatsTotals.Loans;
    this.FreeAgents += transferStatsTotals.FreeAgents;
    this.FreeSigned += transferStatsTotals.FreeSigned;
    this.Respawns += transferStatsTotals.Respawns;
  }

  public void ClearStats()
  {
    this.Transfers = this.Loans = this.FreeAgents = this.FreeSigned = this.Respawns = 0;
  }
}
