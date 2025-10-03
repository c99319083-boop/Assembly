// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanBidManagerTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanBidManagerTbl : DataServiceTbl
{
  public LoanBidManagerRec loanBidManagerRec { get; set; }

  public LoanBidManagerTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.loanBidManagerRec = new LoanBidManagerRec();
    this.dbConnection.CreateTable<LoanBidManagerRec>();
  }

  public void AddItem(LoanBid loanBid)
  {
    this.loanBidManagerRec.Add(loanBid);
    this.dbConnection.Insert((object) this.loanBidManagerRec);
  }
}
