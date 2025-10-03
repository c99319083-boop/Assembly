// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTransactionLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTransactionLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string date { get; set; }

  public int Sold { get; set; }

  public int AssociationCount { get; set; }

  public int AssociationCountUnder75Rated { get; set; }

  public int LeagueCount { get; set; }

  public int Value { get; set; }

  public int LoanedOut { get; set; }

  public int LoanEnd { get; set; }

  public int Respawn { get; set; }

  public int FreeAgentSigned { get; set; }

  public int ToFreeAgent { get; set; }

  public int FreeAgentListCount { get; set; }

  public void Add(TransferTransactions transferTransactions)
  {
    this.date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.Sold = transferTransactions.Sold;
    this.Value = transferTransactions.Value;
    this.LoanedOut = transferTransactions.LoanedOut;
    this.LoanEnd = transferTransactions.LoanEnd;
    this.Respawn = transferTransactions.Respawn;
    this.FreeAgentSigned = transferTransactions.FreeAgentSigned;
    this.ToFreeAgent = transferTransactions.ToFreeAgent;
    this.FreeAgentListCount = transferTransactions.FreeAgentListCount;
    this.AssociationCount = transferTransactions.AssociationCount;
    this.AssociationCountUnder75Rated = transferTransactions.AssociationCountUnder75Rated;
    this.LeagueCount = transferTransactions.LeagueCount;
  }
}
