// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferClubOutTransactionPeriodTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferClubOutTransactionPeriodTbl : DataServiceTbl
{
  private TransferClubOutTransactionPeriodRec transferClubTransactionPeriodRec { get; set; }

  public TransferClubOutTransactionPeriodTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TransferClubOutTransactionPeriodRec>();
  }

  public void AddItem(TransferTransactionsItem transactions, Club clubData)
  {
    this.transferClubTransactionPeriodRec = new TransferClubOutTransactionPeriodRec();
    this.transferClubTransactionPeriodRec.Add(clubData, "Gk", transactions.Items[0]);
    this.dbConnection.Insert((object) this.transferClubTransactionPeriodRec);
    this.transferClubTransactionPeriodRec.Add(clubData, "Def", transactions.Items[1]);
    this.dbConnection.Insert((object) this.transferClubTransactionPeriodRec);
    this.transferClubTransactionPeriodRec.Add(clubData, "Mid", transactions.Items[2]);
    this.dbConnection.Insert((object) this.transferClubTransactionPeriodRec);
    this.transferClubTransactionPeriodRec.Add(clubData, "Att", transactions.Items[3]);
    this.dbConnection.Insert((object) this.transferClubTransactionPeriodRec);
  }
}
