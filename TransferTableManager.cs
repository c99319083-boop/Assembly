// Decompiled with JetBrains decompiler
// Type: TransferTableManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class TransferTableManager
{
  internal TransferHistoryTbl transferHistoryTbl { get; set; }

  internal void Persist()
  {
    TransfersController.instance.HistoryManager.PersistTransferHistory();
    this.transferHistoryTbl.Persist();
  }

  internal void OpenTables(SQLiteConnection connection)
  {
    this.transferHistoryTbl = new TransferHistoryTbl(connection);
  }

  internal void AddHistory(Transfer transfer) => this.transferHistoryTbl.AddItem(transfer);

  internal List<Transfer> TransferHistory() => this.transferHistoryTbl.GetHistory();

  internal List<Transfer> TransferHistoryForPlayer(int playerId)
  {
    return this.transferHistoryTbl.GetHistoryForPlayer(playerId);
  }

  internal List<Transfer> TransferHistoryForSeason(string seasonId)
  {
    return this.transferHistoryTbl.GetHistoryForSeason(seasonId);
  }

  internal void CreateTables() => this.transferHistoryTbl.CreateTable();
}
