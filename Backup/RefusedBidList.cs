// Decompiled with JetBrains decompiler
// Type: RefusedBidList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class RefusedBidList
{
  public List<RefusedBid> BidsList { get; set; } = new List<RefusedBid>();

  internal void Add(int playerId, int amount)
  {
    RefusedBid bidForPlayer = this.FindBidForPlayer(playerId);
    if (bidForPlayer == null)
    {
      this.BidsList.Add(new RefusedBid()
      {
        PlayerId = playerId,
        Amount = amount,
        date = Game.instance.CurrentDate
      });
    }
    else
    {
      if (bidForPlayer.Amount >= amount)
        return;
      bidForPlayer.Amount = amount;
    }
  }

  internal bool ShouldAllowBid(int playerId, float bidAmount)
  {
    if ((double) bidAmount > 0.0)
    {
      RefusedBid bidForPlayer = this.FindBidForPlayer(playerId);
      if (bidForPlayer != null && (double) bidAmount < (double) bidForPlayer.Amount * 1.1000000238418579)
        return false;
    }
    return true;
  }

  internal void NewSeason() => this.BidsList.Clear();

  private RefusedBid FindBidForPlayer(int playerId)
  {
    foreach (RefusedBid bids in this.BidsList)
    {
      if (bids.PlayerId == playerId)
        return bids;
    }
    return (RefusedBid) null;
  }

  private bool AllowBid(int playerId, int amount)
  {
    RefusedBid bidForPlayer = this.FindBidForPlayer(playerId);
    return amount > bidForPlayer.Amount;
  }
}
