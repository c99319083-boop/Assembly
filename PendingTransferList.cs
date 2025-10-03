// Decompiled with JetBrains decompiler
// Type: PendingTransferList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PendingTransferList
{
  public List<global::PendingTransfer> list { get; set; } = new List<global::PendingTransfer>();

  public List<short> clubsToRefresh { get; } = new List<short>();

  internal void Add(TransferBase transfer, ContractInfo contract = null)
  {
    this.list.Add(new global::PendingTransfer(transfer, contract));
    Game.playerData(transfer.PlayerId).PendingTransferExists = true;
  }

  internal void Process()
  {
    for (int index = this.list.Count - 1; index >= 0; --index)
    {
      if (this.list[index].Process())
        this.list.RemoveAt(index);
    }
    for (int index = 1; index < this.clubsToRefresh.Count; ++index)
      Game.instance.g_ClubData[(int) this.clubsToRefresh[index]].UpdateAfterTransfers();
  }

  public void AddToRefreshList(short clubId)
  {
    if (clubId == (short) -1 || this.clubsToRefresh.Contains(clubId))
      return;
    this.clubsToRefresh.Add(clubId);
  }

  public global::PendingTransfer PendingTransfer(int playerId)
  {
    for (int index = this.list.Count - 1; index >= 0; --index)
    {
      if (this.list[index].PlayerId == playerId)
        return this.list[index];
    }
    return (global::PendingTransfer) null;
  }

  public void RemovePendingTransfer(PlayerData playerData)
  {
    for (int index = this.list.Count - 1; index >= 0; --index)
    {
      if (this.list[index].PlayerId == playerData.Id)
      {
        playerData.PendingTransferExists = false;
        this.list.RemoveAt(index);
      }
    }
  }
}
