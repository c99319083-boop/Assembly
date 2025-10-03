// Decompiled with JetBrains decompiler
// Type: TransferBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class TransferBid : TransferBase
{
  private const byte PlayerRatingTriggerCompetingBids = 80 /*0x50*/;
  private const byte PlayerPotentialTriggerCompetingBids = 87;
  private const byte InjuryMaximumLength = 7;
  private const float NegotiationPercentage = 0.3f;
  private const int ContractCompletionDeadlineSecs = 1814400;
  private const int ChancePlayerWontAgreeTerms = 90;

  public eBidStatus Processed { get; set; }

  public short NegotiationCount { get; set; }

  public ContractInfo ContractInfo { get; set; } = new ContractInfo();

  public int SuggestedAmount { get; set; }

  internal bool HasClubOfferBeenAccepted
  {
    get
    {
      eBidStatus processed = this.Processed;
      int num;
      switch (processed)
      {
        case eBidStatus.Accepted:
        case eBidStatus.AcceptedFinalised:
        case eBidStatus.AcceptedTransferSoon:
        case eBidStatus.AcceptedTransferNow:
        case eBidStatus.RejectedHappyAtClub:
        case eBidStatus.PlayerRejectedContract:
          num = 0;
          break;
        default:
          num = processed != eBidStatus.PlayerRejectedLoyalToClub ? 1 : 0;
          break;
      }
      return num == 0;
    }
  }

  internal eBidStatus NewState
  {
    set => this.Processed = value;
  }

  internal void CreateLoanToBuyTransfer(TransferBase loanBase)
  {
    this.Copy(loanBase);
    this.Type = eType.Transfer;
    this.Date = Game.instance.CurrentDate;
    this.CreateContractForPlayer();
    this.ManagedClubContractAccepted();
    this.Processed = eBidStatus.Accepted;
  }

  internal void SetContractNegotiationType()
  {
    if (this.playerData.IsFreeAgent)
      this.Type = eType.FreeAgent;
    else
      this.Type = eType.NewContract;
  }

  private bool PlayerRejected()
  {
    eBidStatus processed = this.Processed;
    int num;
    switch (processed)
    {
      case eBidStatus.ClubRejectedImportantPlayer:
      case eBidStatus.RejectedHappyAtClub:
      case eBidStatus.RejectedClubRating:
      case eBidStatus.RejectedMoveCountry:
      case eBidStatus.PlayerRejectedClubRecentResults:
      case eBidStatus.PlayerRejectedUpset:
        num = 0;
        break;
      default:
        num = processed != eBidStatus.PlayerRejectedRetiringSoon ? 1 : 0;
        break;
    }
    return num == 0;
  }

  public void TryWithdrawContract()
  {
    if (this.Processed == eBidStatus.PlayerRejectedContract || this.Processed == eBidStatus.Accepted || this.Processed == eBidStatus.AcceptedFinalised || (Game.instance.CurrentDate - this.Date).TotalSeconds <= 1814400.0)
      return;
    this.ContractInfo.Initialise();
    this.RejectContractOffer(eContractRejectReason.TookTooLong);
  }

  internal void ManagedClubContractAccepted()
  {
    if (this.ManagedClubBalanceSufficient)
    {
      this.AcceptContractOffer();
    }
    else
    {
      this.NewState = eBidStatus.InsufficientFunds;
      TransferTrackingManager.TransferRenewedContractFailedFunds(this);
    }
  }

  internal void CreateFreeAgent()
  {
    this.Type = eType.FreeAgent;
    this.NewState = eBidStatus.Accepted;
    this.CreateContractForPlayer();
  }

  private void CreateContractForPlayer()
  {
    if (this.ContractInfo == null)
      this.ContractInfo = new ContractInfo();
    PlayerContract playerContract = new PlayerContract(this.playerData, this.ClubBidFromData);
    this.ContractInfo.Wage = playerContract.Wage;
    this.ContractInfo.ExpiryDate = playerContract.ExpiryDate;
  }

  internal bool RequiresContractOfferResponse
  {
    get
    {
      return this.Processed != eBidStatus.ClubRejectedBidTooLow && this.Processed != eBidStatus.Accepted && this.Type != eType.NewContract;
    }
  }

  internal bool ContentRequiresDisplaying
  {
    get
    {
      return this.Processed != eBidStatus.ClubRejectedBidTooLow && this.Processed != eBidStatus.Accepted && this.Type != eType.NewContract;
    }
  }

  internal bool IsBidFromClubForPlayer(short clubID, int playerID)
  {
    return this.PlayerId == playerID && (int) this.ClubBidFromId == (int) clubID;
  }

  internal bool IsContractOffer
  {
    get
    {
      return this.Amount == 0 && (int) this.ClubBidFromId == (int) this.playerData.ClubId && this.ClubBidToId == (short) -1;
    }
  }

  internal bool IsUnprocessedBidForPlayerFromClub(short clubId)
  {
    if ((int) this.ClubBidFromId != (int) clubId)
      return false;
    eBidStatus processed = this.Processed;
    return (processed == eBidStatus.Unprocessed ? 0 : (processed != eBidStatus.Accepted ? 1 : 0)) == 0;
  }

  internal bool BidInProgress
  {
    get
    {
      return this.Processed == eBidStatus.Unprocessed || this.Processed == eBidStatus.Accepted || this.Processed == eBidStatus.UnmanagedConsidering || this.Processed == eBidStatus.AcceptedTransferNow || this.Processed == eBidStatus.AcceptedTransferSoon;
    }
  }

  internal bool IsUnprocessedBidToClub(short clubId)
  {
    return (int) this.ClubBidToId == (int) clubId && this.Processed == eBidStatus.Unprocessed;
  }

  internal bool IsWaitingContractFromClub(short clubId)
  {
    return (int) this.ClubBidFromId == (int) clubId && this.Processed == eBidStatus.Accepted || this.Processed == eBidStatus.PlayerRejectedContract;
  }

  internal bool IsFailedBidForPlayerFromClub(int playerId, short clubId)
  {
    bool flag1 = false;
    if (this.IsBidFromClubForPlayer(clubId, playerId))
    {
      bool flag2;
      switch (this.Processed)
      {
        case eBidStatus.Unprocessed:
          flag2 = false;
          break;
        case eBidStatus.Accepted:
          flag2 = false;
          break;
        case eBidStatus.AcceptedFinalised:
          flag2 = false;
          break;
        case eBidStatus.AcceptedTransferSoon:
          flag2 = false;
          break;
        case eBidStatus.AcceptedTransferNow:
          flag2 = false;
          break;
        default:
          flag2 = true;
          break;
      }
      flag1 = flag2;
    }
    return flag1;
  }

  internal bool HasContractBeenOffered
  {
    get
    {
      ContractInfo contractInfo = this.ContractInfo;
      return contractInfo != null && contractInfo.Wage > 0;
    }
  }

  internal bool IsCancelled => this.Processed == eBidStatus.BidCancelled;

  internal bool IsImminentTransferBidForPlayer(int playerID)
  {
    if (this.PlayerId != playerID)
      return false;
    return this.Processed == eBidStatus.AcceptedTransferSoon || this.Processed == eBidStatus.AcceptedTransferNow;
  }

  private void UpdateStatus(eBidStatus reason)
  {
    this.Processed = reason;
    this.NewState = reason;
  }

  public void RejectTransferBid(eBidStatus reason, float requiredBid = 0.0f)
  {
    this.UpdateStatus(reason);
    if (!this.IsManagedClubBidFrom && !this.IsManagedClubBidTo)
    {
      this.playerData.SendRejectTransferBidMessage(this);
    }
    else
    {
      switch (this.Processed)
      {
        case eBidStatus.ClubRejectedDeadlinePassed:
          Messages.DeleteTransferBidReceivedForPlayerFromClub(this.PlayerId, this.ClubBidFromId);
          if ((Game.instance.CurrentDate - this.Date).Days <= 1)
            break;
          TransferTrackingManager.TransferBidWithdrawn(this, reason);
          break;
        case eBidStatus.ClubRejectedSellToRivals:
          TransferTrackingManager.TransferBidRejected(this);
          break;
        case eBidStatus.ClubRejectedNoMoreNegotiations:
        case eBidStatus.ClubRejectedNegotiationUnacceptable:
          break;
        default:
          if (this.IsManagedClubBidFrom)
          {
            if (this.ChairmanConsiderOverRulingHighBidRejection())
              break;
            TransfersController.instance.RefusedBidHistoryList.Add(this.PlayerId, this.Amount);
          }
          if (this.IsManagedClubBidFrom)
          {
            if (this.Processed == eBidStatus.ClubRejectedImportantPlayer)
            {
              TransferTrackingManager.TransferBidRejected(this);
              break;
            }
            if (this.PlayerRejected())
            {
              TransferTrackingManager.TransferBidAcceptedPlayerRejected(this);
              break;
            }
            if ((double) requiredBid != 0.0)
            {
              requiredBid = this.GenerateRequiredBid(requiredBid);
              if ((double) requiredBid - (double) requiredBid * 0.30000001192092896 < (double) this.Amount)
              {
                this.SuggestedAmount = (int) requiredBid;
                TransferTrackingManager.TransferBidRejected(this, requiredBid);
                if (!this.IsManagedClubBidFrom)
                  break;
                this.SuggestedAmount = 0;
                break;
              }
              TransferTrackingManager.TransferBidRejected(this);
              break;
            }
            TransferTrackingManager.TransferBidRejected(this);
            break;
          }
          if (this.Type == eType.Loan)
            Messages.DeleteLoanBidReceivedForPlayer(this.PlayerId, this.ClubBidFromId);
          else
            Messages.DeleteTransferBidReceivedForPlayerFromClub(this.PlayerId, this.ClubBidFromId);
          this.SuggestedAmount = (int) requiredBid;
          if (this.Processed == eBidStatus.BidCancelled)
            break;
          TransferTrackingManager.TransferBidRejected(this, (float) this.SuggestedAmount);
          break;
      }
    }
  }

  private void RejectUnmanagedClubContractOffer(eBidStatus reason)
  {
    this.UpdateStatus(reason);
    if (this.Type == eType.Loan)
      Messages.DeleteLoanBidReceivedForPlayer(this.PlayerId, this.ClubBidFromId);
    else
      Messages.DeleteTransferBidReceivedForPlayerFromClub(this.PlayerId, this.ClubBidFromId);
    if ((int) this.ClubBidToId != (int) Game.instance.CurrentManagedClubId)
      return;
    TransferTrackingManager.TransferBidAcceptedManagedPlayerRejected(this);
  }

  private float GenerateRequiredBid(float currentBid)
  {
    float num1 = currentBid;
    Game.instance.Random.SetSeed(Game.instance.Seed);
    float rand = (float) Game.instance.Random.GetRand(1.05, 1.2);
    float num2 = num1 * rand;
    float requiredBid;
    if ((double) num2 > 1000000.0)
      requiredBid = (float) MonetaryHelpers.toNearestUp((double) num2, 100000.0);
    else if ((double) num2 > 100000.0)
    {
      requiredBid = (float) MonetaryHelpers.toNearestUp((double) num2, 10000.0);
    }
    else
    {
      requiredBid = (float) MonetaryHelpers.toNearestUp((double) num2, 1000.0);
      if ((double) requiredBid == 0.0)
        requiredBid = 1000f;
    }
    return requiredBid;
  }

  private bool CanRevoke
  {
    get
    {
      bool canRevoke;
      switch (this.Processed)
      {
        case eBidStatus.RejectedHappyAtClub:
          canRevoke = false;
          break;
        case eBidStatus.RejectedClubRating:
          canRevoke = false;
          break;
        case eBidStatus.RejectedMoveCountry:
          canRevoke = false;
          break;
        case eBidStatus.PlayerRejectedClubRecentResults:
          canRevoke = false;
          break;
        case eBidStatus.ClubRejectedHadBetterOffer:
          canRevoke = false;
          break;
        case eBidStatus.PlayerRejectedUpset:
          canRevoke = false;
          break;
        default:
          canRevoke = true;
          break;
      }
      return canRevoke;
    }
  }

  private bool ChairmanConsiderOverRulingHighBidRejection()
  {
    bool flag = false;
    if (this.Amount >= this.playerData.Value * 2)
    {
      flag = this.CanRevoke;
      if (flag)
        this.ClubAcceptBid();
    }
    return flag;
  }

  public void ClubAcceptBid()
  {
    if (!this.IsManagedClubInvolved())
    {
      this.NewState = eBidStatus.AcceptedTransferSoon;
    }
    else
    {
      this.NewState = eBidStatus.Accepted;
      if (!this.IsManagedClubBidTo)
        return;
      this.RemoveUnsuccessfulBids();
    }
  }

  private void RemoveUnsuccessfulBids()
  {
    Messages.DeleteOffersReceivedForPlayer(this.PlayerId);
    TransfersController.instance.TransferBidManager.RemoveUnprocessedTransferBids(this.PlayerId);
    TransfersController.instance.TransferBidManager.AddBid(this);
  }

  public eContractRejectReason TryAcceptContractOffer()
  {
    if (this.playerData.IsFreeAgent && this.playerData.PreviousClubs.Contains(this.ClubBidFromId))
    {
      this.ContractInfo.RejectionReason = eContractRejectReason.OtherOffer;
    }
    else
    {
      this.ContractInfo.DemandedWages = this.playerData.GetAcceptableNewContractWage(this.ClubBidFromId, (int) this.ContractInfo.ContractLength);
      bool isTransferWanted = this.playerData.IsOwnedByManagedClub && (int) this.ClubBidFromId == (int) Game.instance.CurrentManagedClubId && !this.playerData.WillPlayerRenewContract();
      this.ContractInfo.RejectionReason = eContractRejectReason.Accepted;
      eContractRejectReason contractRejectReason1 = this.ContractInfo.WillAcceptWage(isTransferWanted);
      if (contractRejectReason1 != eContractRejectReason.Accepted)
        this.ContractInfo.RejectionReason = contractRejectReason1;
      eContractRejectReason contractRejectReason2 = this.playerData.WillAcceptSquadStatus(this.ContractInfo.SquadStatus, this.ClubBidFromId);
      if (contractRejectReason2 != eContractRejectReason.Accepted)
        this.ContractInfo.RejectionReason = contractRejectReason2;
      eContractRejectReason contractRejectReason3 = this.playerData.WillAcceptContractLength((int) this.ContractInfo.ContractLength);
      if (contractRejectReason3 != eContractRejectReason.Accepted)
        this.ContractInfo.RejectionReason = contractRejectReason3;
      if (this.ContractInfo.RejectionReason == eContractRejectReason.Accepted)
      {
        this.ManagedClubContractAccepted();
      }
      else
      {
        ++this.ContractInfo.NegotiationCount;
        this.RejectContractOffer(this.ContractInfo.RejectionReason, (int) this.playerData.GetRequestedNewContractWage(this.ClubBidFromId, (int) this.ContractInfo.ContractLength));
      }
    }
    return this.ContractInfo.RejectionReason;
  }

  private void TryAcceptUnmanagedClubContractOffer()
  {
    eBidStatus reason = this.playerData.ConsiderContractFromUnmanagedClub(this.ClubBidFromId);
    if (reason == eBidStatus.Accepted)
      this.AcceptContractOffer();
    else
      this.RejectUnmanagedClubContractOffer(reason);
  }

  private void ClubConsider(bool isLastDay)
  {
    if (this.IsManagedClubBidTo)
      this.CheckIfBidExpired(isLastDay);
    else if (this.IsManagedClubBidFrom)
    {
      if (this.TryReject())
        return;
      if (this.playerData.IsPlayerAvailable(this.ClubBidToId))
        this.ProcessBidForTransferListed();
      else
        this.ConsiderBidForNonListedPlayer();
    }
    else if (this.Processed == eBidStatus.Unprocessed)
      this.NewState = eBidStatus.UnmanagedConsidering;
  }

  private void RejectedTooLow()
  {
    if ((int) this.ClubBidToId != (int) Game.instance.CurrentManagedClubId)
      return;
    ++this.NegotiationCount;
    int rand = Game.instance.Random.GetRand(0, 3);
    double val2 = (double) this.SuggestedAmount / (double) this.Amount;
    if (this.NegotiationCount <= (short) 1)
    {
      switch (rand)
      {
        case 0:
          goto label_3;
        case 1:
          if (val2 <= 1.1)
          {
            TransfersController.instance.TransferBidManager.PlaceTransferBid(this.ClubBidFromId, this.playerData, (float) this.SuggestedAmount);
            return;
          }
          break;
      }
      if (val2 <= 1.2)
      {
        float num = (float) MonetaryHelpers.RoundMonetaryValue(Game.instance.Random.GetRand(1.0, Math.Min(1.1, val2)) * (double) this.Amount);
        TransfersController.instance.TransferBidManager.PlaceTransferBid(this.ClubBidFromId, this.playerData, (double) num < (double) this.SuggestedAmount ? num : (float) this.SuggestedAmount);
        return;
      }
      this.RejectTransferBid(eBidStatus.ClubRejectedNegotiationUnacceptable);
      return;
    }
label_3:
    this.RejectTransferBid(eBidStatus.ClubRejectedNoMoreNegotiations);
  }

  private void UnmanagedConsidering(bool isLastDay)
  {
    List<TransferBid> transferBidList = new List<TransferBid>()
    {
      this
    };
    List<TransferBid> transferBids = TransfersController.instance.TransferBidManager.TransferBids;
    int count1 = transferBids.Count;
    for (int index = 0; index < count1; ++index)
    {
      TransferBid transferBid = transferBids[index];
      if (this != transferBid && transferBid.PlayerId == this.PlayerId)
      {
        if (transferBid.Processed == eBidStatus.Accepted)
        {
          TransfersController.instance.TransferBidManager.RejectUnconsideredBidsForPlayer(this.PlayerId);
          transferBidList = (List<TransferBid>) null;
          break;
        }
        if (transferBid.Processed == eBidStatus.UnmanagedConsidering || transferBid.Processed == eBidStatus.Unprocessed)
        {
          if (!isLastDay && (transferBid.Processed == eBidStatus.Unprocessed || (Game.instance.CurrentDate - transferBid.Date).TotalSeconds < 86400.0))
          {
            transferBidList = (List<TransferBid>) null;
            break;
          }
          transferBidList.Add(transferBid);
        }
      }
    }
    if (transferBidList == null || transferBidList.Count <= 0)
      return;
    int count2 = transferBidList.Count;
    int index1 = 0;
    int num = 0;
    bool flag = false;
    if (this.playerData.IsOnTransferList)
      TransfersController.instance.LoanManager.RejectAllLoanBidsForPlayer(this.PlayerId);
    else if ((this.playerData.IsOnLoanList || this.playerData.IsOnLoan) && TransfersController.instance.LoanManager.getUnprocessedLoanBidCountForPlayer(this.PlayerId) > 0)
    {
      for (int index2 = 0; index2 < count2; ++index2)
        transferBidList[index2].RejectTransferBid(eBidStatus.ClubRejectedNoReasonGiven);
      flag = true;
    }
    if (count2 > 1 && !flag)
    {
      for (int index3 = 0; index3 < count2; ++index3)
      {
        if (transferBidList[index3].Amount >= num)
        {
          num = transferBidList[index3].Amount;
          index1 = index3;
        }
      }
      transferBidList[index1].ClubAcceptBid();
      for (int index4 = 0; index4 < count2; ++index4)
      {
        if (index4 != index1)
          transferBidList[index4].RejectTransferBid(eBidStatus.ClubRejectedHadBetterOffer);
      }
    }
    else
    {
      if (flag)
        return;
      if (!this.IsManagedClubBidFrom && Game.instance.Random.GetRand(3) == 0)
        this.RejectTransferBid(eBidStatus.ClubRejectedImportantPlayer);
      else
        this.ClubAcceptBid();
    }
  }

  public bool Process(bool isLastDay)
  {
    bool flag = false;
    switch (this.Processed)
    {
      case eBidStatus.Unprocessed:
        this.ClubConsider(isLastDay);
        break;
      case eBidStatus.AcceptedTransferSoon:
        this.NewState = eBidStatus.AcceptedTransferNow;
        break;
      case eBidStatus.AcceptedTransferNow:
        if (this.CanBeCompleted())
          this.CompleteTransfer();
        flag = true;
        break;
      case eBidStatus.ClubRejectedBidTooLow:
        this.RejectedTooLow();
        break;
      case eBidStatus.UnmanagedConsidering:
        this.UnmanagedConsidering(isLastDay);
        break;
    }
    return flag;
  }

  private void CheckIfBidExpired(bool isLastDay)
  {
    if (!isLastDay && (Game.instance.CurrentDate - this.Date).TotalSeconds < 1209600.0)
      return;
    this.RejectTransferBid(eBidStatus.ClubRejectedDeadlinePassed);
  }

  internal bool TryReject(int requiredBidAmount = 0)
  {
    if (TransfersController.instance.PlayerOnBlackList(this.PlayerId))
    {
      this.UpdateStatus(eBidStatus.PlayerRejectedUpset);
      return true;
    }
    if (this.playerData.YearsToRetirement <= 0)
    {
      this.UpdateStatus(eBidStatus.PlayerRejectedRetiringSoon);
      return true;
    }
    if (Game.clubData(this.ClubBidFromId).AreBitterRivals(this.ClubBidToId))
    {
      this.UpdateStatus(eBidStatus.ClubRejectedSellToRivals);
      return true;
    }
    if (!this.ClubBidToData.squad.CheckCanSparePlayerFromPosition(this.playerData.PositionMask, (int) this.ClubBidToData.Reputation))
    {
      this.UpdateStatus(eBidStatus.PlayerRejectedNoReplacement);
      return true;
    }
    int num = requiredBidAmount;
    if (num == 0)
      num = this.playerData.RequiredTransferBidAmount(false);
    if (this.Amount >= num)
      return false;
    this.UpdateStatus(eBidStatus.ClubRejectedBidTooLow);
    return true;
  }

  private void ConsiderBidForNonListedPlayer()
  {
    if (this.TryReject() || !this.playerData.IsWillingToTransferToClub(this.ClubBidFromId))
      return;
    this.NewState = eBidStatus.UnmanagedConsidering;
    if (this.AreOtherClubsInterestedInPlayer)
      this.TryMakeRivalBid();
    else
      this.RejectTransferBid(eBidStatus.RejectedClubRating);
  }

  private void TryMakeRivalBid()
  {
    if (!TransfersController.instance.TransferBidManager.CanMakeBidForPlayer(this.PlayerId))
      return;
    InterestedUnmanagedClubsForPlayer unmanagedClubsForPlayer = new InterestedUnmanagedClubsForPlayer();
    unmanagedClubsForPlayer.Process(this.playerData, true);
    for (int index = 0; index < unmanagedClubsForPlayer.ClubsInterested.Count; ++index)
    {
      Club club = unmanagedClubsForPlayer.ClubsInterested[index];
      if (!TransfersController.instance.TransferBidManager.ClubsHaveHadRivalBids((int) Game.instance.CurrentManagedClubId, (int) club.ID) && this.playerData.IsOnTransferList && club.CompareWithClub(this.ClubBidToData) > (short) 0)
      {
        TransfersController.instance.TransferBidManager.PlaceTransferBid(club.ID, this.playerData, (float) this.playerData.RequiredTransferBidAmount());
        break;
      }
    }
  }

  private bool AreOtherClubsInterestedInPlayer
  {
    get
    {
      bool interestedInPlayer = this.playerData.CacheRating > (byte) 80 /*0x50*/ || !this.playerData.InDecline && this.playerData.SupposedPotential > (byte) 87;
      if (interestedInPlayer)
        interestedInPlayer = Game.instance.Random.GetRand(1) == 0;
      if (!interestedInPlayer)
        interestedInPlayer = Game.instance.Random.GetRand(5) == 0;
      return interestedInPlayer;
    }
  }

  private bool CanBeCompleted()
  {
    if (this.ClubBidFromData.Association.IsOutsideOfTransferWindow)
      return this.SendBidCancelled(eBidStatus.ClubRejectedDeadlinePassed);
    return !this.playerData.IsDaysInjuredGreaterThan(7) || this.SendBidCancelled(eBidStatus.NegotiationsBrokeDownInjury);
  }

  private bool SendBidCancelled(eBidStatus reason)
  {
    this.NewState = reason;
    if (this.playerData.IsOnShortList)
      TransferTrackingManager.TransferShortlistBidCancelled(this);
    if (this.playerData.CacheRating >= (byte) 90)
      TransferTrackingManager.UnmanagedTransferCancelled(this);
    return false;
  }

  private void ProcessBidForTransferListed()
  {
    int requiredBid = this.playerData.RequiredTransferBidAmount();
    if (this.Amount >= requiredBid)
    {
      if (this.playerData.IsWillingToTransferToClub(this.ClubBidFromId))
        this.ClubAcceptBid();
      else
        this.RejectTransferBid(eBidStatus.RejectedClubRating);
    }
    else
      this.RejectTransferBid(eBidStatus.ClubRejectedBidTooLow, (float) requiredBid);
  }

  internal void CompleteTransfer(bool undisclosedCandidate = false)
  {
    this.NewState = eBidStatus.AcceptedFinalised;
    if (this.playerData.IsOnShortList)
      TransferTrackingManager.TransferShortlistBidCompleted(this);
    if (this.playerData.CacheRating >= (byte) 90)
      TransferTrackingManager.UnmanagedTransferCompleted(this);
    TransferPlayer transferPlayer = new TransferPlayer((TransferBase) this, this.playerData.GenerateNewContractForUnmanagedClub(this.ClubBidFromData));
    if (undisclosedCandidate)
      transferPlayer.CompletePossibleUndisclosedDeal();
    else
      transferPlayer.CompleteDeal();
  }

  internal void RejectUnconsideredBidsForPlayer(int playerId)
  {
    if (playerId != this.PlayerId)
      return;
    switch (this.Processed)
    {
      case eBidStatus.Unprocessed:
      case eBidStatus.UnmanagedConsidering:
        this.RejectTransferBid(eBidStatus.ClubRejectedHadBetterOffer);
        break;
    }
  }

  public bool IsUnprocessedBidForPlayerFromClub(int playerId, short clubId)
  {
    return (int) this.ClubBidFromId == (int) clubId && this.IsUnprocessedBidForPlayer(playerId);
  }

  public bool IsUnprocessedBidForPlayer(int playerId)
  {
    bool flag = false;
    if (this.PlayerId == playerId)
    {
      if (this.BidInProgress)
        flag = true;
      if (this.Processed == eBidStatus.ClubRejectedBidTooLow && this.SuggestedAmount != 0 || this.Processed == eBidStatus.PlayerRejectedContract && this.ContractInfo.DemandedWages != 0)
        flag = true;
    }
    return flag;
  }

  internal void RejectIfTookTooLongToRespond()
  {
    if ((Game.instance.CurrentDate - this.Date).TotalSeconds <= 1814400.0)
      return;
    if (this.ContractInfo == null)
      this.ContractInfo = new ContractInfo();
    this.ContractInfo.Initialise();
    this.RejectContractOffer(eContractRejectReason.TookTooLong);
  }

  internal void TryCompleteContractOffer()
  {
    if ((int) this.ClubBidFromId == (int) Game.instance.CurrentManagedClubId)
    {
      if (this.ManagedClubBalanceSufficient)
      {
        this.AcceptContractOffer();
      }
      else
      {
        this.NewState = eBidStatus.InsufficientFunds;
        TransferTrackingManager.TransferFailedLackOfFunds(this);
      }
    }
    else
    {
      Game.instance.g_PlayerData.TryGetValue(this.PlayerId, out PlayerData _);
      this.ContractInfo.GenerateContractFromUnmanagedClub((TransferBase) this);
      this.ContractInfo.ConsiderWage();
      if (this.ContractInfo.RejectionReason == eContractRejectReason.Accepted)
        this.ManagedClubContractAccepted();
      else
        this.RejectContractOffer(this.ContractInfo.RejectionReason, this.ContractInfo.DemandedWages);
    }
  }

  private bool ShouldTransferNextWindow(bool sendMessage = false)
  {
    if (this.ClubBidFromData == null || this.ClubBidFromData.Association.IsTransferWindowOpen)
      return false;
    this.Date = this.ClubBidFromData.Association.NextTransferWindowStartDate;
    if (this.Date != DateTime.MinValue && !this.IsManagedClubBidFrom)
      this.ContractInfo.GenerateContractFromUnmanagedClub((TransferBase) this);
    TransfersController.instance.CreatePendingTransfer(this, sendMessage);
    return true;
  }

  private bool IsUnattachedPlayer => this.Type == eType.FreeAgent || this.Type == eType.Respawn;

  public void AcceptContractOffer()
  {
    if (this.Type == eType.NewContract)
      this.playerData.AcceptContractOffer(this);
    else if (this.IsUnattachedPlayer || !this.ShouldTransferNextWindow())
    {
      if (!this.IsManagedClubBidFrom)
        this.ContractInfo.GenerateContractFromUnmanagedClub((TransferBase) this);
      new TransferPlayer((TransferBase) this, this.ContractInfo).CompleteDeal();
      TransferTrackingManager.TransferContractAccepted(this);
      ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
      if (this.IsManagedClubBidTo)
        currentManagedClub.PlayerLeftClub(this.playerData, this.Amount);
      if (this.IsManagedClubBidFrom)
        currentManagedClub.BoughtPlayer(this.playerData, this.Amount, this.ContractInfo.SigningFee);
    }
    this.NewState = eBidStatus.AcceptedFinalised;
  }

  public void RejectContractOffer(
    eContractRejectReason reason,
    int demandedWages = 0,
    short preferredClub = 0)
  {
    this.NewState = eBidStatus.PlayerRejectedContract;
    this.ContractInfo.DemandedWages = demandedWages;
    TransferTrackingManager.TransferContractRejected(this, demandedWages, reason);
  }

  internal bool IsBidToManagedClubUnprocessed
  {
    get
    {
      return (this.Processed == eBidStatus.Unprocessed || this.Processed == eBidStatus.ClubRejectedBidTooLow) && (int) this.ClubBidToId == (int) Game.instance.CurrentManagedClubId;
    }
  }

  internal bool HasPlayerSignedContractRecently(int playerId)
  {
    return this.PlayerId == playerId && this.Type == eType.NewContract && (this.Processed == eBidStatus.Accepted || this.Processed == eBidStatus.AcceptedFinalised) && (Game.instance.CurrentDate - this.Date).Days < 180;
  }

  public bool ManagedClubBalanceSufficient
  {
    get
    {
      return Math.Round(Game.instance.CurrentManagedClub.Balance) - (double) (this.Amount + this.ContractInfo.SigningFee) >= 0.0;
    }
  }

  internal void SendWithdrawMessage()
  {
    if (this.Type == eType.NewContract)
      TransferTrackingManager.TransferRenewedContractWithdrawn(this);
    else if (this.Processed == eBidStatus.Accepted || this.Processed == eBidStatus.PlayerRejectedContract)
      TransferTrackingManager.TransferContractWithdrawn(this);
    else
      TransferTrackingManager.TransferBidWithdrawn(this, this.IsManagedClubBidFrom);
  }

  internal void Withdraw(int msgType)
  {
    Messages.DeleteMessagesForWithdrawnBid(this.PlayerId);
    switch (msgType)
    {
      case 0:
        if (this.Processed != eBidStatus.Unprocessed && this.Processed != eBidStatus.UnmanagedConsidering)
          break;
        TransferTrackingManager.TransferContractCancelled(this);
        break;
      case 1:
        this.SendWithdrawMessage();
        break;
    }
  }

  internal void ProcessAccepted()
  {
    if (this.IsManagedClubBidTo && this.Type != eType.NewContract)
      this.TryAcceptUnmanagedClubContractOffer();
    else if (this.ContractInfo != null && this.Type == eType.NewContract)
    {
      int num = (int) this.TryAcceptContractOffer();
    }
    else if (this.ContractInfo != null)
      TransfersController.instance.TransferBidManager.ProcessContractOffersForPlayer(this);
    else
      this.RejectIfTookTooLongToRespond();
  }

  internal void WonAuction()
  {
    if (this.IsManagedClubBidFrom)
    {
      this.AddManagedClubSuccessfulBid();
    }
    else
    {
      if (!this.HasClubOfferBeenAccepted)
        return;
      if (this.IsManagedClubBidTo || Game.instance.RandomRange(1, 100) > 90)
      {
        this.AddNonManagedClubSuccessfulBid();
      }
      else
      {
        int num = Game.instance.RandomRange(1, 100);
        if (num >= 70)
        {
          if (num < 85)
          {
            this.Processed = eBidStatus.RejectedHappyAtClub;
            MessageManager.TransferBidAcceptedPlayerRejected(this);
          }
          else
          {
            this.Processed = eBidStatus.PlayerRejectedLoyalToClub;
            MessageManager.TransferBidAcceptedPlayerRejected(this);
          }
        }
        else
        {
          this.Processed = eBidStatus.PlayerRejectedContract;
          MessageManager.TransferBidAcceptedPlayerRejected(this);
        }
      }
    }
  }

  internal void AddNonManagedClubSuccessfulBid()
  {
    TransfersController.instance.TransferBidManager.AddBid(this);
    if (this.ShouldTransferNextWindow(true))
      return;
    this.CompleteTransfer(true);
  }

  internal void AddManagedClubSuccessfulBid()
  {
    TransfersController.instance.TransferBidManager.AddBid(this);
    this.ClubAcceptBid();
    this.Process(false);
  }

  internal void ConsiderInformingUserIfRelevant()
  {
    if (this.playerData.IsOnShortList)
      TransferTrackingManager.TransferShortlistBidRecieved(this);
    if (this.playerData.RatingQuick < (byte) 90)
      return;
    TransferTrackingManager.UnmanagedTransferBidPlaced(this);
  }

  internal void ClearAmountIfCancelled()
  {
    if (this.Processed != eBidStatus.BidCancelled)
      return;
    this.Amount = 0;
  }

  internal void Cancel() => this.Processed = eBidStatus.BidCancelled;

  internal void PlayerFailedToAgreeContract() => this.Processed = eBidStatus.PlayerRejectedContract;

  public bool WasReceivedInLastDays(int days)
  {
    return (Game.instance.CurrentDate - this.Date).TotalDays <= (double) days;
  }
}
