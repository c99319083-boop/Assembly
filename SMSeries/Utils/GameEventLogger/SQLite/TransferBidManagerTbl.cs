// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferBidManagerTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferBidManagerTbl : DataServiceTbl
{
  public TransferBidManagerRec transferBidManagerRec { get; set; }

  private int NextBidId { get; set; } = 1;

  internal int CreateBidId => this.NextBidId++;

  public TransferBidManagerTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TransferBidManagerRec>();
  }

  public void AddItem(TransferBid transferBid, string message = "")
  {
    if (transferBid.Id == 0)
      transferBid.Id = this.CreateBidId;
    this.transferBidManagerRec = new TransferBidManagerRec();
    this.transferBidManagerRec.Add(transferBid, message);
    this.dbConnection.Insert((object) this.transferBidManagerRec);
  }

  public void AddItem(TransferBase transferBase, string message = "")
  {
    if (transferBase.Id == 0)
      transferBase.Id = this.CreateBidId;
    this.transferBidManagerRec = new TransferBidManagerRec();
    this.transferBidManagerRec.Add(transferBase, message);
    this.dbConnection.Insert((object) this.transferBidManagerRec);
  }
}
