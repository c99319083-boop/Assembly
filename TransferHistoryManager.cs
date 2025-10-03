// Decompiled with JetBrains decompiler
// Type: TransferHistoryManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TransferHistoryManager
{
  public List<Transfer> TransferHistory { get; set; } = new List<Transfer>();

  public void AddTransferHistory(Transfer transfer) => this.TransferHistory.Add(transfer);

  internal List<Transfer> History
  {
    get => Game.instance.sqLiteService.transferTableManager.transferHistoryTbl.GetHistory();
  }

  public void PersistTransferHistory()
  {
    foreach (Transfer transfer in this.TransferHistory)
      Game.instance.sqLiteService.AddHistoryItem(transfer);
    this.TransferHistory.Clear();
  }

  public void RemoveDuplicateClubForPlayerEntries(int playerId, short clubId)
  {
    Transfer transfer1 = (Transfer) null;
    foreach (Transfer transfer2 in this.TransferHistory)
    {
      if (transfer2.PlayerId == playerId && (int) transfer2.ClubBidToId == (int) clubId)
      {
        transfer1 = transfer2;
        break;
      }
    }
    if (transfer1 == null)
      return;
    this.TransferHistory.Remove(transfer1);
  }

  public void RemoveAllTransferHistoryForPlayer(int playerId)
  {
    List<Transfer> transferList = new List<Transfer>();
    foreach (Transfer transfer in this.TransferHistory)
    {
      if (transfer.PlayerId == playerId)
        transferList.Add(transfer);
    }
    foreach (Transfer transfer in transferList)
      this.TransferHistory.Remove(transfer);
  }

  public List<Transfer> HistoryForPlayer(int playerId)
  {
    return Game.instance.sqLiteService.TransferHistoryForPlayer(playerId);
  }

  public List<Transfer> SeasonHistory()
  {
    List<Transfer> transferList1 = new List<Transfer>();
    transferList1.AddRange((IEnumerable<Transfer>) this.TransferHistory);
    List<Transfer> transferList2 = Game.instance.sqLiteService.TransferHistoryForSeason(Season.GetCurrentSeasonID());
    if (transferList2.Any<Transfer>())
      transferList1.AddRange((IEnumerable<Transfer>) transferList2);
    return transferList1;
  }

  public void AddTransfer(TransferBase transferBase)
  {
    Transfer transfer = new Transfer(transferBase);
    transfer.Create();
    this.AddTransferHistory(transfer);
  }

  public void AddLoan(TransferBase transferBase)
  {
    Transfer transfer = new Transfer(transferBase);
    transfer.Create();
    this.AddTransferHistory(transfer);
  }
}
