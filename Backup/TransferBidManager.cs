// Decompiled with JetBrains decompiler
// Type: TransferBidManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TransferBidManager
{
  public const byte UnmanagedBidRatingThreshold = 90;
  public const int BidResponseDeadlineSecs = 1209600;
  public const int OldTransferBids = 7776000;
  private const byte MaximumUnprocessedBidsPerPlayer = 3;
  private const int TookTooLongDays = 7;

  public short BidsForManagedPlayersThisTurn { get; set; }

  public List<int> TransferBlackList { get; } = new List<int>();

  public void Reset()
  {
    this.BidsForManagedPlayersThisTurn = (short) 0;
    this.TransferBlackList.Clear();
  }

  internal void RejectUnconsideredBidsForPlayer(int playerId)
  {
    foreach (TransferBid transferBid in this.TransferBids)
      transferBid.RejectUnconsideredBidsForPlayer(playerId);
  }

  public void RemoveBidsForPlayer(int playerDataId, bool exceptManagedClubBid)
  {
    foreach (TransferBid transferBid in this.UnprocessedBidForPlayer(playerDataId))
    {
      if (!exceptManagedClubBid || !transferBid.IsManagedClubBidFrom)
        this.RemoveBidFromClub(transferBid.ClubBidFromId, transferBid.PlayerId);
    }
  }

  internal void RejectAllBidsForPlayer(short clubToID, int playerID, eType type)
  {
    if (type != eType.Loan)
      this.GetTransferBid(clubToID, playerID)?.RejectTransferBid(eBidStatus.ClubRejectedNoReasonGiven);
    else
      TransfersController.instance.LoanManager.RejectLoanBidForPlayerFromClub((int) clubToID, playerID);
  }

  public void RemoveAllBidsForPlayer(int playerId)
  {
    this.RemoveBidFromClub(Game.GetCurrentUserClubID(), playerId);
    while (this.HasUnprocessedBid(playerId))
      this.UnprocessedBid(playerId).RejectTransferBid(eBidStatus.ClubRejectedHadBetterOffer);
  }

  public int UnprocessedBidCountFromClub(short clubId)
  {
    int num = 0;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayerFromClub(clubId))
        ++num;
    }
    return num;
  }

  public int UnprocessedBidCountToClub(short clubId)
  {
    int club = 0;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidToClub(clubId))
        ++club;
    }
    return club;
  }

  public bool ClubHasSentBidInProgress(short clubId)
  {
    for (int index = 0; index < this.TransferBids.Count; ++index)
    {
      TransferBid transferBid = this.TransferBids[index];
      if ((int) transferBid.ClubBidFromId == (int) clubId && transferBid.BidInProgress)
        return true;
    }
    return false;
  }

  public bool ClubHasReceivedBidInProgress(short clubId)
  {
    for (int index = 0; index < this.TransferBids.Count; ++index)
    {
      TransferBid transferBid = this.TransferBids[index];
      if ((int) transferBid.ClubBidToId == (int) clubId && transferBid.BidInProgress)
        return true;
    }
    return false;
  }

  public int WaitingContractsCountFromClub(short clubId)
  {
    int num = 0;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsWaitingContractFromClub(clubId) && !transferBid.HasContractBeenOffered)
        ++num;
    }
    return num;
  }

  public bool TryBidForPlayer(PlayerData playerData, short fromClubId)
  {
    if (this.HasUnprocessedBidFromClub(playerData.Id, fromClubId) || this.ClubHasFailedBidForPlayer(playerData.Id, fromClubId))
      return false;
    this.PlaceTransferBid(fromClubId, playerData, (float) playerData.RequiredTransferBidAmount());
    return true;
  }

  public bool ClubHasFailedBidForPlayer(int playerId, short clubId)
  {
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsFailedBidForPlayerFromClub(playerId, clubId))
        return true;
    }
    return false;
  }

  public bool PlaceTransferBid(TransferPlayer transferPlayer)
  {
    return this.PlaceTransferBid(transferPlayer.ClubBidFromId, transferPlayer.playerData, (float) transferPlayer.Amount);
  }

  public bool PlaceTransferBid(short clubIdFrom, PlayerData playerData, float amount)
  {
    if (!playerData.IsEligibleForTransferBids || this.UnprocessedBidCountForPlayer(playerData.Id) >= 3)
      return false;
    if ((int) clubIdFrom == (int) Game.GetCurrentUserClubID())
    {
      if ((double) amount > Game.instance.CurrentManagedClub.Balance * App.CurrencyConversionRate)
        return false;
    }
    else if ((double) Game.clubData(clubIdFrom).TransferBudget < (double) amount)
      return false;
    if (TransfersController.instance.PendingTransferList.PendingTransfer(playerData.Id) != null)
      return false;
    TransferBid transferBid = new TransferBid();
    transferBid.ClubBidFromId = clubIdFrom;
    transferBid.ClubBidToId = playerData.ClubId;
    transferBid.PlayerId = playerData.Id;
    transferBid.Date = Game.instance.CurrentDate;
    transferBid.Amount = (int) amount;
    transferBid.ContractInfo = (ContractInfo) null;
    TransferBid bid = transferBid;
    if (bid.ClubBidToId == (short) -1)
      bid.CreateFreeAgent();
    this.AddBid(bid);
    TransferTrackingManager.Add(bid, "Bid Added 2");
    if ((int) clubIdFrom == (int) Game.GetCurrentUserClubID())
    {
      TransferTrackingManager.TransferBidSent(bid, 0);
      playerData.AddToShortList();
    }
    else if ((int) bid.ClubBidToId == (int) Game.GetCurrentUserClubID())
    {
      ++this.BidsForManagedPlayersThisTurn;
      playerData.BidForManagedPlayerReceived(bid);
    }
    else
      bid.ConsiderInformingUserIfRelevant();
    TransfersController.instance.AddClubToPlayerInterestedList(playerData.Id, (int) clubIdFrom);
    return true;
  }

  internal void AddBid(TransferBid bid)
  {
    if (!TransfersController.instance.CanMakeBidOrLoanBidForPlayer(bid.playerData.Id, bid.ClubBidFromId))
      return;
    this.TransferBids.Add(bid);
  }

  public int UnprocessedBidCountForPlayer(int playerId)
  {
    int num = 0;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayer(playerId))
        ++num;
    }
    return num;
  }

  public List<TransferBid> UnprocessedBidForPlayer(int playerId)
  {
    List<TransferBid> transferBidList = new List<TransferBid>();
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayer(playerId))
        transferBidList.Add(transferBid);
    }
    return transferBidList;
  }

  public List<AuctionBid> UnprocessedBidForPlayerAuction(int playerId)
  {
    List<AuctionBid> auctionBidList = new List<AuctionBid>();
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayer(playerId))
        auctionBidList.Add(new AuctionBid(transferBid));
    }
    return auctionBidList;
  }

  public bool CanMakeBidForPlayer(int playerId) => this.UnprocessedBidCountForPlayer(playerId) < 3;

  public TransferBid UnprocessedBid(int playerId, short clubIdFrom = -1)
  {
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (clubIdFrom == (short) -1)
      {
        if (transferBid.IsUnprocessedBidForPlayer(playerId))
          return transferBid;
      }
      else if (transferBid.IsUnprocessedBidForPlayerFromClub(playerId, clubIdFrom))
        return transferBid;
    }
    return (TransferBid) null;
  }

  public bool HasUnprocessedBid(int playerId)
  {
    bool flag = false;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayer(playerId))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public bool HasUnprocessedBidFromClub(int playerId, short clubId)
  {
    bool flag = false;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsUnprocessedBidForPlayerFromClub(playerId, clubId))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public bool ClubsHaveHadRivalBids(int club1Id, int club2Id, int maxDays = 14)
  {
    List<int> first = new List<int>();
    List<int> second = new List<int>();
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (Game.instance.CurrentDate.Subtract(transferBid.Date) < TimeSpan.FromDays((double) maxDays))
      {
        if ((int) transferBid.ClubBidFromId == club1Id)
          first.Add(transferBid.PlayerId);
        if ((int) transferBid.ClubBidFromId == club2Id)
          second.Add(transferBid.PlayerId);
      }
    }
    return first.Intersect<int>((IEnumerable<int>) second).ToList<int>().Count<int>() > 0;
  }

  public void RemoveUnprocessedTransferBids(int playerID)
  {
    for (int index = this.TransferBids.Count - 1; index >= 0; --index)
    {
      if (this.TransferBids[index].PlayerId == playerID)
        this.RemoveTransferBid(index);
    }
    TransfersController.instance.LoanManager.RemovePlayerFromLoanList(playerID);
  }

  public int ManagedClubUnprocessedBids
  {
    get
    {
      int clubUnprocessedBids = 0;
      foreach (TransferBid transferBid in this.TransferBids)
      {
        if (transferBid.IsBidToManagedClubUnprocessed)
          ++clubUnprocessedBids;
      }
      return clubUnprocessedBids;
    }
  }

  public List<TransferBid> BidsToManagedClubInLast7Days
  {
    get
    {
      List<TransferBid> managedClubInLast7Days = new List<TransferBid>();
      foreach (TransferBid transferBid in this.TransferBids)
      {
        if (transferBid.IsBidToManagedClubUnprocessed && transferBid.WasReceivedInLastDays(7))
          managedClubInLast7Days.Add(transferBid);
      }
      return managedClubInLast7Days;
    }
  }

  public bool HasUnprocessedBidsForPlayer(int playerId) => this.UnprocessedBid(playerId) != null;

  public eBidStatus BidStatusForPlayer(int playerId) => this.UnprocessedBid(playerId).Processed;

  public bool HasImminentTransferBid(int playerID)
  {
    bool flag = false;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.IsImminentTransferBidForPlayer(playerID))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public TransferBid GetTransferBid(short clubID, int playerID)
  {
    TransferBid transferBid1 = (TransferBid) null;
    foreach (TransferBid transferBid2 in this.TransferBids)
    {
      if (transferBid2.IsBidFromClubForPlayer(clubID, playerID))
      {
        transferBid1 = transferBid2;
        break;
      }
    }
    return transferBid1;
  }

  public bool PlayerHasTransferBid(int playerId)
  {
    bool flag = false;
    foreach (TransferBase transferBid in this.TransferBids)
    {
      if (transferBid.PlayerId == playerId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public void RejectAllBidsForPlayer(int playerId, eBidStatus reason)
  {
    while (this.UnprocessedBid(playerId) != null)
      this.UnprocessedBid(playerId).RejectTransferBid(reason);
  }

  public void RemoveBidFromClub(short clubId, int playerId)
  {
    TransferBid transferBid = this.GetTransferBid(clubId, playerId);
    if (transferBid == null)
      return;
    this.RemoveTransferBid(transferBid);
  }

  public void WithdrawTransferBid(int playerID, int msgType)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    TransferBid bid = this.UnprocessedBid(playerID, currentUserClubId);
    if (bid == null)
      return;
    bid.Withdraw(msgType);
    this.RemoveTransferBid(bid);
    Helpers.ShowToast(Translation.GetText("offer-withdrawn"));
  }

  internal void RemoveTransferBid(int idx) => this.TransferBids.RemoveAt(idx);

  internal void RemoveTransferBid(TransferBid bid)
  {
    for (int index = 0; index < this.TransferBids.Count; ++index)
    {
      if (this.TransferBids[index] == bid)
      {
        this.RemoveTransferBid(index);
        break;
      }
    }
  }

  public void DeleteExpiredBids()
  {
    for (int index = this.TransferBids.Count - 1; index >= 0; --index)
    {
      if (this.TransferBids[index].Processed == eBidStatus.ClubRejectedDeadlinePassed || (Game.instance.CurrentDate - this.TransferBids[index].Date).TotalSeconds >= 7776000.0)
        this.RemoveTransferBid(index);
    }
  }

  public void FindClubToBidForPlay(PlayerData playerData, List<Club> clubsInterested, int maxBids = 1)
  {
    clubsInterested.Shuffle<Club>();
    int num = 0;
    foreach (Club club in clubsInterested)
    {
      if (this.UnprocessedBid(playerData.Id, club.ID) == null && !this.ClubHasFailedBidForPlayer(playerData.Id, club.ID))
      {
        this.PlaceTransferBid(club.ID, playerData, (float) playerData.RequiredTransferBidAmount());
        if (++num == maxBids)
          break;
      }
    }
  }

  public List<TransferBid> TransferBids { get; set; } = new List<TransferBid>();

  internal void AddBids(IEnumerable<TransferBid> bids) => this.TransferBids.AddRange(bids);

  internal void Process(bool isLastDay)
  {
    this.ProcessTransferBids(isLastDay);
    this.ProcessContractOffers();
  }

  public void ProcessTransferBids(bool isLastDay = false)
  {
    for (int index = this.TransferBids.Count - 1; index >= 0; --index)
    {
      TransferBid transferBid = this.TransferBids[index];
      if (transferBid.Process(isLastDay) && transferBid.Type != eType.NewContract)
        this.RemoveTransferBid(index);
    }
  }

  public void ProcessContractOffers()
  {
    for (int index = this.TransferBids.Count - 1; index >= 0; --index)
    {
      TransferBid transferBid = this.TransferBids[index];
      if (transferBid.IsContractOffer)
        transferBid.Type = eType.NewContract;
      if (transferBid.IsManagedClubBidTo && transferBid.Type == eType.NewContract)
        transferBid.TryWithdrawContract();
      if (transferBid.Processed == eBidStatus.Accepted)
        transferBid.ProcessAccepted();
    }
  }

  internal void ProcessContractOffersForPlayer(TransferBid bid)
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    List<TransferBid> transferBidList = new List<TransferBid>();
    int index1 = -1;
    double managedClubDemandedWages = 0.0;
    short preferredClub = 0;
    foreach (TransferBid transferBid in this.TransferBids)
    {
      if (transferBid.Processed == eBidStatus.Accepted && transferBid.PlayerId == bid.PlayerId && transferBid.ContractInfo != null)
      {
        transferBidList.Add(transferBid);
        if ((int) transferBid.ClubBidFromId == (int) currentManagedClubId)
        {
          managedClubDemandedWages = (double) bid.playerData.GenerateNewContractWages(transferBid.ContractInfo.ContractLength);
          if (bid.playerData.WillAcceptSquadStatus(transferBid.ContractInfo.SquadStatus, currentManagedClubId) == eContractRejectReason.Accepted && (double) transferBid.ContractInfo.Wage >= managedClubDemandedWages && (index1 == -1 || transferBid.ContractInfo.Wage > transferBidList[index1].ContractInfo.Wage))
          {
            index1 = transferBidList.Count - 1;
            preferredClub = currentManagedClubId;
          }
        }
        else if (index1 == -1 || transferBid.ContractInfo.Wage > transferBidList[index1].ContractInfo.Wage)
        {
          index1 = transferBidList.Count - 1;
          preferredClub = transferBid.ClubBidFromId;
        }
      }
    }
    for (int index2 = 0; index2 < transferBidList.Count; ++index2)
    {
      TransferBid bid1 = transferBidList[index2];
      if (index2 == index1)
        bid1.TryCompleteContractOffer();
      else if ((int) bid1.ClubBidFromId == (int) currentManagedClubId)
      {
        if (index1 == -1)
        {
          if (!this.TookTooLong(bid) && bid.ContractInfo.NegotiationCount > (short) 0)
          {
            ++bid.ContractInfo.NegotiationCount;
            if (managedClubDemandedWages > 1000.0 && (double) bid.ContractInfo.Wage < managedClubDemandedWages / 2.0)
              this.RejectContactNegotiationsAndBlacklist(eContractRejectReason.Insulted, bid1, (int) managedClubDemandedWages);
            else if (bid.ContractInfo.NegotiationCount > (short) 3)
              this.RejectContactNegotiationsAndBlacklist(eContractRejectReason.Negotiations, bid, (int) managedClubDemandedWages);
          }
          managedClubDemandedWages = 0.0;
        }
        else
          bid1.RejectContractOffer(eContractRejectReason.OtherOffer, preferredClub: preferredClub);
      }
      else
        bid1.NewState = eBidStatus.PlayerRejectedContract;
    }
  }

  private bool TookTooLong(TransferBid bid)
  {
    if (bid.ContractInfo.NegotiationCount == (short) 0)
    {
      DateTime currentDate = Game.instance.CurrentDate;
      DateTime dateTime = bid.Date;
      dateTime = dateTime.AddDays(7.0);
      DateTime date = dateTime.Date;
      if (currentDate >= date)
      {
        this.RejectContactNegotiationsAndBlacklist(eContractRejectReason.TookTooLong, bid);
        return true;
      }
    }
    return false;
  }

  private void RejectContactNegotiationsAndBlacklist(
    eContractRejectReason reason,
    TransferBid bid,
    int managedClubDemandedWages = 0)
  {
    this.TransferBlackList.Add(bid.PlayerId);
    bid.RejectContractOffer(reason, managedClubDemandedWages);
  }
}
