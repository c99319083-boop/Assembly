// Decompiled with JetBrains decompiler
// Type: LoanBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LoanBid : TransferBase
{
  public eBidStatus Processed { get; set; }

  public short Duration { get; set; }

  public ContractInfo Contract { get; set; }

  public LoanBid() => this.Type = eType.Loan;

  public void Withdraw(int msgType)
  {
    switch (msgType)
    {
      case 0:
        MessageManager.LoanContractCancelled(this);
        break;
      case 1:
        if (this.Processed == eBidStatus.LoanBidAccepted)
        {
          MessageManager.LoanContractWithdrawn(this);
          break;
        }
        MessageManager.LoanBidWithdrawn(this);
        break;
    }
    Messages.DeleteLoanBidReceivedForPlayer(this.PlayerId, this.ClubBidFromId);
  }

  internal void Reject()
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    if ((int) this.ClubBidFromId == (int) currentManagedClubId || (int) this.ClubBidToId == (int) currentManagedClubId)
      MessageManager.LoanBidRejected(this);
    Messages.DeleteLoanBidReceivedForPlayer(this.PlayerId, this.ClubBidFromId);
    this.Processed = eBidStatus.LoanBidRejected;
  }

  internal bool UnprocessedForClub(int clubId)
  {
    return (int) this.ClubBidToId == clubId && this.Processed == eBidStatus.Unprocessed;
  }

  internal void Accept()
  {
    if ((int) this.ClubBidToId != (int) Game.instance.CurrentManagedClubId && (int) this.ClubBidFromId != (int) Game.instance.CurrentManagedClubId)
    {
      this.Processed = eBidStatus.AcceptedTransferSoon;
    }
    else
    {
      this.Processed = eBidStatus.LoanBidAccepted;
      EventManager.Instance.Trigger<OnOutgoingLoanBidCompleteEvent>(new OnOutgoingLoanBidCompleteEvent(this));
      if ((int) this.ClubBidToId != (int) Game.instance.CurrentManagedClubId)
        return;
      TransfersController.instance.TransferBidManager.RemoveUnprocessedTransferBids(this.PlayerId);
      MessageManager.LoanBidAcceptedPlayerDeciding(this);
      Messages.DeleteOffersReceivedForPlayer(this.PlayerId, true);
    }
  }

  internal bool IsForPlayerFromClub(int playerId, int clubId)
  {
    return this.PlayerId == playerId && (int) this.ClubBidFromId == clubId && this.Processed == eBidStatus.Unprocessed;
  }

  internal bool IsUnprocessedBid(int playerId, int clubId)
  {
    return this.PlayerId == playerId && (int) this.ClubBidToId == clubId && this.Processed == eBidStatus.Unprocessed;
  }

  internal bool IsLoanInFromClub(int clubId)
  {
    if ((int) this.ClubBidFromId == clubId)
    {
      switch (this.Processed)
      {
        case eBidStatus.Unprocessed:
        case eBidStatus.AcceptedTransferSoon:
        case eBidStatus.LoanBidAccepted:
          return true;
      }
    }
    return false;
  }

  private void RejectBid(eBidStatus reason)
  {
    this.Processed = reason;
    if (this.IsLoanToBuyBid)
      MessageManager.LoanToBuyRejected(this);
    else
      MessageManager.LoanBidRejected(this);
  }

  internal bool IsUnprocessedForPlayerFromCLub(int playerId, int clubIdFrom = -1)
  {
    return (this.Processed == eBidStatus.Unprocessed || this.Processed == eBidStatus.LoanBidAccepted) && this.PlayerId == playerId && (clubIdFrom == -1 || (int) this.ClubBidFromId == clubIdFrom || (int) this.ClubBidToId == clubIdFrom);
  }

  private void AcceptBid()
  {
    if (this.Contract == null)
      this.Contract = new ContractInfo()
      {
        SquadStatus = ePlayerSquadStatus.None
      };
    this.Processed = eBidStatus.AcceptedFinalised;
    this.AddLoanReturn();
    new TransferPlayer((TransferBase) this, this.Contract).CompleteDeal();
    Game.instance.CurrentManagedClub.AddPlayer(this.playerData, true);
    if (this.IsLoanToBuyBid)
      MessageManager.LoanToBuyBidAccepted(this);
    else
      MessageManager.LoanBidAccepted(this);
  }

  private void AddLoanReturn()
  {
    LoanReturn loanReturn = new LoanReturn();
    loanReturn.UserToNonClubLoanCreate(this);
    TransfersController.instance.HistoryManager.AddLoan((TransferBase) loanReturn);
    TransfersController.instance.LoanManager.ReturnManager.AddReturnDate(loanReturn);
  }

  internal void AcceptContractOffer()
  {
    LoanReturn playersLoanEnd = TransfersController.instance.LoanManager.ReturnManager.GetPlayersLoanEnd(this.playerData.Id);
    if (playersLoanEnd != null || (int) this.playerData.ClubId != (int) this.ClubBidToId)
    {
      DebugSM.LogError("Tried to loan out a former player who has left the club, or player is already on loan");
      this.Processed = eBidStatus.LoanBidRejected;
    }
    else
    {
      if (playersLoanEnd == null)
        this.AddLoanReturn();
      TransferPlayer transferPlayer = new TransferPlayer();
      transferPlayer.Copy((TransferBase) this);
      transferPlayer.CompleteDeal();
      MessageManager.LoanContractAccepted(this);
      ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
      if ((int) this.ClubBidToId == (int) currentManagedClub.ClubID)
        currentManagedClub.PlayerGoOnLoan(this.playerData);
      else if ((int) this.ClubBidFromId == (int) currentManagedClub.ClubID)
        currentManagedClub.PlayerInOnLoan(this.playerData, this.Contract);
      this.Processed = eBidStatus.AcceptedFinalised;
    }
  }

  internal bool Process(short managedClubId, bool isLastDay)
  {
    switch (this.Processed)
    {
      case eBidStatus.Unprocessed:
        if ((int) this.ClubBidToId == (int) managedClubId)
        {
          if (isLastDay || (Game.instance.CurrentDate - this.Date).TotalSeconds > 1209600.0)
            return false;
          break;
        }
        if ((int) this.ClubBidFromId == (int) managedClubId)
        {
          this.ConsiderBidFromUserClub();
          break;
        }
        break;
      case eBidStatus.LoanBidAccepted:
        this.acceptContractOffer();
        break;
    }
    return true;
  }

  private void acceptContractOffer()
  {
    if (this.ClubBidFromData.Association.IsOutsideOfTransferWindow)
      this.Reject();
    else
      this.AcceptContractOffer();
  }

  private void ConsiderBidFromUserClub()
  {
    eBidStatus reason;
    if (TransfersController.instance.TransferBidManager.UnprocessedBidCountForPlayer(this.PlayerId) != 0)
    {
      reason = eBidStatus.LoanBidRejected;
    }
    else
    {
      reason = this.ClubBidToData.ConsiderLoanBid(this.playerData, this.ClubBidFromId);
      if (reason == eBidStatus.LoanBidAccepted && this.IsLoanToBuyBid && !this.playerData.IsLoanOptionToBuyCandidate)
        reason = eBidStatus.LoanBidToBuyRejected;
      if (reason == eBidStatus.LoanBidAccepted)
        reason = this.playerData.ConsiderLoanBid(this.ClubBidFromId);
    }
    if (reason == eBidStatus.LoanBidAccepted)
      this.AcceptBid();
    else
      this.RejectBid(reason);
  }
}
