// Decompiled with JetBrains decompiler
// Type: AuctionBidList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class AuctionBidList
{
  private const int MaxClubsToBid = 4;

  internal List<AuctionBid> Bids { get; set; } = new List<AuctionBid>();

  public void Initialise(PlayerData playerData, List<AuctionBid> bids)
  {
    this.SetupBidList(bids);
    this.SetupBidsAppealToPlayer(playerData);
    this.ResetActiveBidsForRound();
    this.OrderByAmountDescending();
  }

  internal bool AreAllBidsWithdrawn
  {
    get
    {
      foreach (TransferBid bid in this.Bids)
      {
        if (bid.Processed != eBidStatus.BidCancelled)
          return false;
      }
      return true;
    }
  }

  internal AuctionBid HighestBid
  {
    get
    {
      AuctionBid highestBid = (AuctionBid) null;
      int num = 0;
      foreach (AuctionBid bid in this.Bids)
      {
        if (bid.Amount > num && bid.Processed != eBidStatus.BidCancelled)
        {
          highestBid = bid;
          num = highestBid.Amount;
        }
      }
      return highestBid;
    }
  }

  public int ActiveCount
  {
    get
    {
      int activeCount = 0;
      foreach (TransferBid bid in this.Bids)
      {
        if (bid.Processed != eBidStatus.BidCancelled)
          ++activeCount;
      }
      return activeCount;
    }
  }

  public List<Club> InterestedClubsList
  {
    get
    {
      List<Club> interestedClubsList = new List<Club>();
      foreach (AuctionBid bid in this.Bids)
        interestedClubsList.Add(bid.ClubBidFromData);
      return interestedClubsList;
    }
  }

  public void NextBid(int currentBest, bool isLastRound = false)
  {
    foreach (AuctionBid bid in this.Bids)
      bid.TryRaiseOffer(currentBest, isLastRound);
  }

  internal void RejectBids(eBidStatus rejectionType)
  {
    foreach (AuctionBid bid in this.Bids)
    {
      if (bid.IsManagedClubBidFrom)
        bid.RejectAuctionBid(rejectionType);
    }
  }

  public void WithdrawUserBid()
  {
    foreach (AuctionBid bid in this.Bids)
    {
      if ((int) bid.ClubBidFromId == (int) Game.instance.CurrentManagedClubId)
      {
        bid.Processed = eBidStatus.BidCancelled;
        break;
      }
    }
  }

  internal void ResetActiveBidsForRound()
  {
    foreach (AuctionBid bid in this.Bids)
      bid.ResetForRoundIfActive();
  }

  internal void SetupBidList(List<AuctionBid> receivedBids)
  {
    this.Bids.Clear();
    this.TryAddBids(receivedBids);
  }

  internal void TryAddBids(List<AuctionBid> receivedBids)
  {
    for (int index = 0; index < receivedBids.Count; ++index)
      this.TryAddBid(receivedBids[index]);
  }

  internal void TryAddBid(AuctionBid receivedBid)
  {
    if (this.BidsListContainsClub(receivedBid.ClubBidFromId))
      return;
    this.Bids.Add(receivedBid);
  }

  internal bool BidsListContainsClub(short clubBidFromId)
  {
    bool flag = false;
    foreach (TransferBase bid in this.Bids)
    {
      if ((int) bid.ClubBidFromId == (int) clubBidFromId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  internal void SetProcessedValue(AuctionBid bid)
  {
    foreach (AuctionBid bid1 in this.Bids)
    {
      if ((int) bid1.ClubBidFromId == (int) bid.ClubBidFromId)
      {
        bid1.Processed = bid.Processed;
        break;
      }
    }
  }

  internal void SetAcceptedBidState(AuctionBid bid, PlayerData playerData)
  {
    foreach (AuctionBid bid1 in this.Bids)
    {
      if ((int) bid1.ClubBidFromId == (int) bid.ClubBidFromId)
      {
        bid1.Processed = eBidStatus.Accepted;
        TransferTrackingManager.TransferBidAccepted((TransferBid) bid1);
      }
      else
        bid1.RejectTransferBid(eBidStatus.BidCancelled);
    }
  }

  internal void OrderByAmountDescending()
  {
    this.Bids.Sort((Comparison<AuctionBid>) ((x, y) =>
    {
      if (y.Processed == eBidStatus.BidCancelled)
        return -1;
      return x.Processed == eBidStatus.BidCancelled ? 1 : y.Amount.CompareTo(x.Amount);
    }));
  }

  internal void SetupBidsAppealToPlayer(PlayerData playerData)
  {
    IEnumerable<TransferBid> bids = this.Bids.ConvertAll<TransferBid>((Converter<AuctionBid, TransferBid>) (x => (TransferBid) x)).Where<TransferBid>((Func<TransferBid, bool>) (x => x.Processed != eBidStatus.BidCancelled));
    AuctionBid preferredBid = (AuctionBid) playerData.GetPreferredBid(bids);
    foreach (AuctionBid bid in this.Bids)
    {
      if (bid == preferredBid)
      {
        bid.AppealToPlayer = 1f;
      }
      else
      {
        if (playerData.IsWillingToTransferToClub(bid.ClubBidFromId))
          bid.AppealToPlayer += 0.5f;
        bid.AppealToPlayer += (float) (Game.Rand.Next() % 3) * 0.25f;
      }
    }
  }

  public void UpdateUsersBid(int amount, AuctionBid usersBid = null)
  {
    if (usersBid != null)
    {
      this.TryAddBid(usersBid);
    }
    else
    {
      foreach (AuctionBid bid in this.Bids)
      {
        if (bid.IsManagedClubBidFrom)
          bid.Amount = amount;
      }
    }
  }

  public void AlterWithdrawnBids()
  {
    foreach (AuctionBid bid in this.Bids)
    {
      if (bid.Processed == eBidStatus.BidCancelled)
        bid.Amount = 0;
    }
  }

  public bool HasBidFromClub(short clubID)
  {
    bool flag = false;
    foreach (TransferBase bid in this.Bids)
    {
      if ((int) bid.ClubBidFromId == (int) clubID)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public void Create(List<Club> interestedClubs, PlayerData playerData, int requiredBidAmount)
  {
    this.Bids.Clear();
    foreach (Club interestedClub in interestedClubs)
    {
      if (interestedClub.TransferBudget >= requiredBidAmount)
        this.TryAddBid(new AuctionBid(playerData, interestedClub.ID));
    }
    this.Bids.OrderByDescending<AuctionBid, int>((Func<AuctionBid, int>) (x => x.Desirability));
    while (this.Bids.Count > 4)
      this.Bids.RemoveAt(this.Bids.Count - 1);
  }

  public bool CheckForAutoWinningBid(AuctionBid winningBid)
  {
    bool flag = true;
    foreach (AuctionBid bid in this.Bids)
    {
      if (bid != winningBid && !bid.IsCancelled && bid.Amount > winningBid.Amount)
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  public void Clear(bool exceptManagedClubBid)
  {
    for (int index = this.Bids.Count - 1; index >= 0; --index)
    {
      if (!exceptManagedClubBid || !this.Bids[index].IsManagedClubBidFrom)
        this.Bids.RemoveAt(index);
    }
  }
}
