// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTransactionLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTransactionLogTbl : DataServiceTbl
{
  public TransferTransactionLogRec transferTransactionLogRec = new TransferTransactionLogRec();

  public TransferTransactionLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TransferTransactionLogRec>();
  }

  public void AddItem(TransferTransactions transferTransactions)
  {
    this.transferTransactionLogRec.Add(transferTransactions);
    this.dbConnection.Insert((object) this.transferTransactionLogRec);
  }
}
