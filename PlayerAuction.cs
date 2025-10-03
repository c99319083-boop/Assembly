// Decompiled with JetBrains decompiler
// Type: PlayerAuction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerAuction
{
  public PlayerData playerData { get; set; }

  public InterestedUnmanagedClubsForPlayer interestedUnmanagedClubsForPlayer { get; } = new InterestedUnmanagedClubsForPlayer();

  public int BidRoundsCompleted { get; set; }

  public AuctionBidList BidList { get; } = new AuctionBidList();

  public int RequiredBidAmount { get; set; }

  internal bool AreAllBidsWithdrawn => this.BidList.AreAllBidsWithdrawn;

  internal void SetAcceptedBidState(AuctionBid bid)
  {
    this.BidList.SetAcceptedBidState(bid, this.playerData);
  }

  internal AuctionBid HighestBid => this.BidList.HighestBid;

  public List<Club> InterestedClubsList => this.BidList.InterestedClubsList;

  internal bool IsBidRealistic(int amount)
  {
    return (double) amount >= (double) this.RequiredBidAmount * 0.75;
  }

  public bool IsAuctionComplete => this.MaxRounds < this.BidRoundsCompleted;

  internal void RejectBids(eBidStatus rejectionType) => this.BidList.RejectBids(rejectionType);

  public void UpdateUsersBid(int amount, AuctionBid usersBid = null)
  {
    this.BidList.UpdateUsersBid(amount, usersBid);
  }

  private void InitialisePlayer(PlayerData playerData1)
  {
    this.playerData = playerData1;
    this.RequiredBidAmount = this.playerData.RequiredTransferBidAmount();
  }

  public void Initialise(PlayerData playerData1, List<AuctionBid> bids)
  {
    this.InitialisePlayer(playerData1);
    this.BidList.Initialise(playerData1, bids);
  }

  public void CreateInterestedUnmanagedClubsForPlayer(PlayerData _playerData)
  {
    this.InitialisePlayer(_playerData);
    List<short> shortList1 = this.interestedUnmanagedClubsForPlayer.CalcPartnerClubs(this.playerData);
    List<Club> source = new List<Club>(shortList1.Count);
    List<short> shortList2 = new List<short>(shortList1.Count);
    int num1;
    switch (this.playerData.SquadStatus)
    {
      case ePlayerSquadStatus.KeyPlayer:
      case ePlayerSquadStatus.FirstTeam:
        num1 = (int) this.playerData.ClubData.transferTier;
        break;
      case ePlayerSquadStatus.Rotation:
      case ePlayerSquadStatus.HotProspect:
        num1 = (int) this.playerData.ClubData.transferTier + 1;
        break;
      default:
        num1 = (int) this.playerData.ClubData.transferTier + 3;
        break;
    }
    int num2 = num1;
    foreach (short clubId in shortList1)
    {
      Club biddingClub = Game.clubData(clubId);
      if (!this.playerData.ClubData.AreBitterRivals(clubId) && biddingClub.TransferAI.IsPlayerSuitableForAuctionBid(this.playerData) && ((int) biddingClub.transferTier <= num2 || this.playerData.IsAIClubGoodEnoughForTransfer(biddingClub)))
        source.Add(Game.clubData(biddingClub.ID));
    }
    source.Sort((Comparison<Club>) ((a, b) => b.TransferBudget - a.TransferBudget));
    this.interestedUnmanagedClubsForPlayer.Process(this.playerData, partnerClubs: source.Select<Club, short>((Func<Club, short>) (x => x.ID)).ToList<short>(), isAuction: true);
    this.interestedUnmanagedClubsForPlayer.ClubsInterested.Shuffle<Club>();
    this.InitialiseBids(this.interestedUnmanagedClubsForPlayer.ClubsInterested);
    foreach (TransferBid bid in TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(this.playerData.Id))
    {
      if (!this.BidList.BidsListContainsClub(bid.ClubBidFromId))
      {
        this.interestedUnmanagedClubsForPlayer.ClubsInterested.Insert(0, bid.ClubBidFromData);
        this.BidList.Bids.Insert(0, new AuctionBid(bid));
      }
    }
  }

  public void InitialiseBids(List<Club> interestedClubs)
  {
    this.BidRoundsCompleted = 0;
    this.BidList.Create(interestedClubs, this.playerData, this.RequiredBidAmount);
  }

  internal int MaxRounds
  {
    get
    {
      int maxRounds;
      switch (this.playerData.SquadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
          maxRounds = 3;
          break;
        case ePlayerSquadStatus.FirstTeam:
          maxRounds = 3;
          break;
        case ePlayerSquadStatus.Rotation:
          maxRounds = 4;
          break;
        case ePlayerSquadStatus.Backup:
          maxRounds = 4;
          break;
        case ePlayerSquadStatus.HotProspect:
          maxRounds = 3;
          break;
        case ePlayerSquadStatus.Youngster:
          maxRounds = 4;
          break;
        default:
          maxRounds = 5;
          break;
      }
      return maxRounds;
    }
  }

  internal bool HasAuctionBeenWon
  {
    get
    {
      return this.IsAutoWinningBid != null || this.OnlyBidLeft && this.BidList.Bids[0].Processed == eBidStatus.Accepted;
    }
  }

  public AuctionBid WinningBid
  {
    get
    {
      AuctionBid highestBid = this.HighestBid;
      bool? nullable = highestBid?.TryReject(this.RequiredBidAmount);
      if (!nullable.HasValue || nullable.GetValueOrDefault())
        return (AuctionBid) null;
      highestBid.Processed = eBidStatus.Accepted;
      return highestBid;
    }
  }

  public AuctionBid IsAutoWinningBid
  {
    get
    {
      AuctionBid winningBid = this.WinningBid;
      if (this.WinningBid != null)
      {
        if ((int) ((double) winningBid.Amount * 0.75) > this.RequiredBidAmount && this.BidList.CheckForAutoWinningBid(winningBid))
          return winningBid;
      }
      return (AuctionBid) null;
    }
  }

  internal bool OnlyBidLeft => this.BidList.ActiveCount == 1;

  public List<AuctionBid> Bids => this.BidList.Bids;

  public void CreateNextRound(bool isLastRound)
  {
    this.BidList.ResetActiveBidsForRound();
    this.NextBid(this.HighestBid.Amount, isLastRound);
    this.BidList.OrderByAmountDescending();
  }

  public void DoNextRound(bool isLastRound)
  {
    if (this.AreAllBidsWithdrawn)
      return;
    this.NextBid(this.HighestBid.Amount, isLastRound);
    this.BidList.AlterWithdrawnBids();
  }

  public void OrderByAmountDescending() => this.BidList.OrderByAmountDescending();

  public void NextBid(int currentBest, bool isLastRound = false)
  {
    ++this.BidRoundsCompleted;
    if (this.IsAuctionComplete)
      return;
    this.BidList.NextBid(currentBest, isLastRound);
  }

  public void EndAuction(bool exceptManagedClubBid)
  {
    TransfersController.instance.TransferBidManager.RemoveBidsForPlayer(this.playerData.Id, exceptManagedClubBid);
    this.BidList.Clear(exceptManagedClubBid);
  }
}
