// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanHistoryLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanHistoryLogTbl : DataServiceTbl
{
  private LoanHistoryLogRec loanHistoryLogRec { get; }

  public LoanHistoryLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.loanHistoryLogRec = new LoanHistoryLogRec();
    this.dbConnection.CreateTable<LoanHistoryLogRec>();
  }

  private IEnumerable<LoanHistoryLogRec> GetItems()
  {
    return (IEnumerable<LoanHistoryLogRec>) this.dbConnection.Table<LoanHistoryLogRec>();
  }

  public void AddItem(TransferBase record)
  {
    this.loanHistoryLogRec.Add(record);
    this.dbConnection.Insert((object) this.loanHistoryLogRec);
  }
}
