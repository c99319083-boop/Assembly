// Decompiled with JetBrains decompiler
// Type: LoanManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LoanManager
{
  public PlayerIdList LoanList { get; } = new PlayerIdList();

  public List<LoanBid> loanBids { get; set; } = new List<LoanBid>();

  public LoanReturnManager ReturnManager { get; } = new LoanReturnManager();

  public void BidForUnmanagedClubListedPlayers()
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.instance.g_ClubData[(int) currentManagedClubId].squad.Players)
    {
      if (this.IsPlayerOnLoanList(player) && player.IsSuitableForLoan)
      {
        List<short> unmanagedClubsLoanPlayer = player.GetInterestedUnmanagedClubsLoanPlayer(currentManagedClubId);
        if (unmanagedClubsLoanPlayer.Count > 0)
          this.TryPlaceLoanBid(unmanagedClubsLoanPlayer[0], player, 0, (short) 3);
      }
    }
  }

  public bool HasMadeLoanBid(int playerId, int clubId)
  {
    bool flag = false;
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.IsForPlayerFromClub(playerId, clubId))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public int GetNumberActiveLoanInBids(int clubId)
  {
    int activeLoanInBids = 0;
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.IsLoanInFromClub(clubId))
        ++activeLoanInBids;
    }
    return activeLoanInBids;
  }

  public int GetWaitingLoanBidCountFromClub(int clubId)
  {
    int bidCountFromClub = 0;
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.UnprocessedForClub(clubId))
        ++bidCountFromClub;
    }
    return bidCountFromClub;
  }

  public LoanBid LoanBidFromClubForPlayer(int clubId, int playerId)
  {
    LoanBid loanBid1 = (LoanBid) null;
    foreach (LoanBid loanBid2 in this.loanBids)
    {
      if (loanBid2.IsForPlayerFromClub(playerId, clubId))
      {
        loanBid1 = loanBid2;
        break;
      }
    }
    return loanBid1;
  }

  public LoanBid GetUnprocessedBid(int clubId, int playerId)
  {
    LoanBid unprocessedBid = (LoanBid) null;
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.IsUnprocessedBid(playerId, clubId))
      {
        unprocessedBid = loanBid;
        break;
      }
    }
    return unprocessedBid;
  }

  public void Process(bool isLastDay = false)
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    for (int index = this.loanBids.Count - 1; index >= 0; --index)
    {
      LoanBid loanBid = this.loanBids[index];
      if (!loanBid.Process(currentManagedClubId, isLastDay))
        this.WithdrawLoanBid(loanBid, 1);
      else if (loanBid.Processed == eBidStatus.LoanBidRejected)
        this.loanBids.RemoveAt(index);
    }
    this.ReturnManager.Process();
  }

  public void RejectAllLoanBidsForPlayer(int playerId)
  {
    while (this.UnprocessedLoanBid(playerId) != null)
      this.RejectLoanBid(this.UnprocessedLoanBid(playerId));
  }

  private bool unmanagedClubMakeLoanApproach(PlayerData playerData, short approachingClubId)
  {
    if (TransfersController.instance.TransferBidManager.UnprocessedBid(playerData.Id) != null || playerData.IsOnLoan || (int) playerData.ClubId == (int) approachingClubId || playerData.YearsToRetirement < 2)
      return false;
    bool flag = true;
    if ((int) Game.instance.CurrentManagedClubId == (int) playerData.ClubId)
    {
      if (Game.clubData(approachingClubId).CanBidForPlayer(playerData))
        this.TryPlaceLoanBid(approachingClubId, playerData, 0, (short) 2);
      else
        flag = false;
    }
    else
    {
      TransferPlayer transferPlayer = new TransferPlayer();
      transferPlayer.Type = eType.Loan;
      transferPlayer.PlayerId = playerData.Id;
      transferPlayer.ClubBidToId = playerData.ClubId;
      transferPlayer.ClubBidFromId = approachingClubId;
      TransferPlayer transfer = transferPlayer;
      this.ReturnManager.AddReturnDate(new LoanReturn((TransferBase) transfer));
      transfer.CompleteDeal();
    }
    return flag;
  }

  public bool TryPlaceLoanBid(LoanBid loanBid, PlayerData playerData)
  {
    return this.PlaceLoanBid(loanBid, playerData);
  }

  public bool TryPlaceLoanBid(
    short clubFromId,
    PlayerData playerData,
    int optionToBuyFee,
    short duration,
    ContractInfo contract = null)
  {
    LoanBid bid = new LoanBid();
    bid.Type = eType.Loan;
    bid.ClubBidFromId = clubFromId;
    bid.ClubBidToId = playerData.ClubId;
    bid.PlayerId = playerData.Id;
    bid.Date = Game.instance.CurrentDate;
    bid.Amount = optionToBuyFee;
    bid.Duration = duration;
    bid.Contract = contract;
    return this.PlaceLoanBid(bid, playerData);
  }

  private bool PlaceLoanBid(LoanBid bid, PlayerData playerData)
  {
    if (!bid.ClubBidFromData.IsTransferWindowOpen || !playerData.IsEligibleForLoanBidFromClub(bid.ClubBidFromData))
      return false;
    bid.Type = eType.Loan;
    this.loanBids.Add(bid);
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    if ((int) bid.ClubBidFromId == currentManagedClubId)
    {
      MessageManager.LoanBidSent(playerData.Id, bid);
      playerData.AddToShortList();
    }
    else if ((int) bid.ClubBidToId == currentManagedClubId)
    {
      TransfersController.instance.BidForManagedPlayer();
      playerData.setLastBidDate(Game.instance.CurrentDate);
      MessageManager.LoanBidRecieved(bid.ClubBidFromId, playerData.Id, bid);
    }
    else if (playerData.IsOnShortList && !TransfersController.instance.HasPlayerTransfersInProgress(playerData.Id))
      MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Shortlist_Bid_Recieved), new PlayerMessage()
      {
        ClubFromID = bid.ClubBidFromId,
        PlayerId = playerData.Id,
        Value = (float) bid.Amount
      });
    TransfersController.instance.AddClubToPlayerInterestedList(playerData.Id, (int) bid.ClubBidFromId);
    return true;
  }

  public int getUnprocessedLoanBidCountForPlayer(int playerId)
  {
    int bidCountForPlayer = 0;
    foreach (LoanBid loanBid in this.loanBids)
    {
      if ((loanBid.Processed == eBidStatus.Unprocessed || loanBid.Processed == eBidStatus.LoanBidAccepted) && loanBid.PlayerId == playerId)
        ++bidCountForPlayer;
    }
    return bidCountForPlayer;
  }

  public bool IsBidInProgress(int playerId)
  {
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.Processed == eBidStatus.LoanBidAccepted && loanBid.PlayerId == playerId)
        return true;
    }
    return false;
  }

  public LoanBid UnprocessedLoanBid(int playerId, int clubIdFrom = -1)
  {
    foreach (LoanBid loanBid in this.loanBids)
    {
      if (loanBid.IsUnprocessedForPlayerFromCLub(playerId, clubIdFrom))
        return loanBid;
    }
    return (LoanBid) null;
  }

  public void RejectLoanBid(LoanBid bid)
  {
    bid.Reject();
    this.loanBids.Remove(bid);
  }

  public void acceptLoanBid(LoanBid bid) => bid.Accept();

  public void WithdrawLoanBid(LoanBid bid, int msgType)
  {
    if (bid == null)
      return;
    bid.Withdraw(msgType);
    this.loanBids.Remove(bid);
  }

  public void WithdrawLoanBid(int playerId, short clubFromId, int msgType)
  {
    CrashReportLogging.Log($"Loan Bid Withdrawn For {playerId}");
    this.WithdrawLoanBid(this.LoanBidFromClubForPlayer((int) clubFromId, playerId), msgType);
  }

  public void RejectLoanBidForPlayerFromClub(int clubId, int playerId)
  {
    this.RejectLoanBid(this.LoanBidFromClubForPlayer(clubId, playerId));
  }

  public void DeleteExpiredBids()
  {
    for (int index = this.loanBids.Count - 1; index >= 0; --index)
    {
      if ((Game.instance.CurrentDate - this.loanBids[index].Date).TotalSeconds >= 7776000.0)
        this.loanBids.RemoveAt(index);
    }
  }

  public void MakeLoanBidsForClub(Club clubData)
  {
    if (clubData.squad.Count <= 0 || !clubData.squad.CanLoanInPlayers || clubData.squad.Count >= 32 /*0x20*/)
      return;
    TransferTarget weakestFirstTeamPlayer = TeamPlayerStrengths.GetWeakestFirstTeamPlayer(clubData.ID);
    int minRating = (int) weakestFirstTeamPlayer.PlayerToReplace.CacheRating + 1;
    PlayerIdList playerIdList = this.LoanList.ForAssociationPositionRatingRange(clubData.AssociationId, weakestFirstTeamPlayer.PlayerToReplace.PositionMask, (byte) minRating, (byte) (minRating + 10), true);
    if (playerIdList.Count <= 0)
      return;
    PlayerData playerData = Game.playerData(playerIdList[0]);
    if ((int) clubData.ID == (int) playerData.ClubId)
      return;
    this.unmanagedClubMakeLoanApproach(playerData, clubData.ID);
  }

  public void RemoveLoanBidForPlayer(PlayerData playerData)
  {
    for (int index = this.loanBids.Count - 1; index >= 0; --index)
    {
      if (this.loanBids[index].PlayerId == playerData.Id)
        this.loanBids.RemoveAt(index);
    }
  }

  public bool RemovePlayerFromLoanList(int playerId) => this.LoanList.Remove(playerId);

  public bool IsPlayerOnLoanList(PlayerData playerData) => this.LoanList.Contains(playerData.Id);

  public bool AddToLoanList(PlayerData playerData) => this.LoanList.Add(playerData.Id, true);

  public List<int> LoanListByValue() => this.LoanList.ByValue();

  public void NewSeason()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (!club.IsUserManaged)
      {
        this.LoanList.RemoveClubPlayers(club.squad);
        club.DecidePlayersToAddToLoanList();
      }
    }
  }

  public bool AnyBidsForPlayer(int playerId)
  {
    foreach (TransferBase loanBid in this.loanBids)
    {
      if (loanBid.PlayerId == playerId)
        return true;
    }
    return false;
  }
}
