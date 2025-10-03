// Decompiled with JetBrains decompiler
// Type: LoanReturn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class LoanReturn : TransferBase
{
  public DateTime ReturnDate { get; set; } = DateTime.MinValue;

  public LoanReturn() => this.Type = eType.LoanReturn;

  internal bool IsLoanedOutByClub(int clubId) => (int) this.ClubBidToId == clubId;

  internal bool IsLoanForPlayer(int playerId)
  {
    return this.ReturnDate > Game.instance.CurrentDate && this.PlayerId == playerId;
  }

  public LoanReturn(TransferBase transfer)
  {
    this.Copy(transfer);
    this.Type = eType.LoanReturn;
    this.CalculateLoanReturnDate();
    this.playerData.Contract.EnsureNotExpireBeforeYears(this.ReturnDate);
  }

  internal void UserToNonClubLoanCreate(LoanBid bid)
  {
    this.Copy((TransferBase) bid);
    this.Type = eType.LoanReturn;
    this.ReturnDate = bid.Date;
    if (this.ReturnDate < Game.instance.CurrentDate)
      this.CalculateLoanReturnDate();
    this.playerData.Contract.EnsureNotExpireBeforeYears(this.ReturnDate);
  }

  internal void RecallPlayerFromLoan()
  {
    this.EndPrematurely();
    MessageManager.PlayerRecalledFromLoan(this.PlayerId, this);
    this.LoanCompleted();
  }

  internal void TerminatePlayerLoan()
  {
    this.EndPrematurely();
    this.LoanCompleted();
  }

  private void EndPrematurely()
  {
    this.PayTerminationFee();
    this.Amount = 0;
    this.Date = Game.instance.CurrentDate;
    this.Process();
  }

  internal void LoanCompleted()
  {
    TransfersController.instance.PendingTransferList.RemovePendingTransfer(this.playerData);
  }

  internal void Process()
  {
    if (!(this.Date <= Game.instance.CurrentDate))
      return;
    this.playerData.ReturnFromLoan(this.ClubBidToId, true);
    this.ClubBidToData.PlayerReturnFromLoan(this.playerData);
    this.playerData.TransferedToClub();
    this.ClubBidFromData.PlayerLeaveFromLoan(this.playerData);
    TransfersController.instance.LoanManager.RemovePlayerFromLoanList(this.playerData.Id);
    TransfersController.instance.LoanManager.RemoveLoanBidForPlayer(this.playerData);
    if (!this.IsManagedClubBidFrom || !this.IsLoanToBuyBid)
      return;
    Game.CurrentUserClub.LoanToBuyDeadlineManager.Add(this);
  }

  internal void PayTerminationFee()
  {
    if (this.IsManagedClubBidFrom)
      Game.instance.CurrentManagedClub.PayPlayerTransferFee(this.playerData.LoanTerminationCost);
    if (!this.IsManagedClubBidTo)
      return;
    Game.instance.CurrentManagedClub.PayPlayerTransferFee(this.playerData.LoanTerminationCost);
  }

  public void CalculateLoanReturnDate()
  {
    this.ReturnDate = DateTime.MinValue;
    DateTime currentDate = Game.instance.CurrentDate;
    byte seasonOneEnd = LeagueData.GetLeagueData(this.ClubBidFromData.LeagueID).SeasonOneEnd;
    DateTime nthDayOfMonth = TimeDateHelpers.GetNthDayOfMonth(1, DayOfWeek.Saturday, (int) seasonOneEnd, currentDate.Year);
    this.ReturnDate = nthDayOfMonth < currentDate ? TimeDateHelpers.GetNthDayOfMonth(1, DayOfWeek.Saturday, (int) seasonOneEnd, currentDate.Year + 1) : nthDayOfMonth;
    DateTime returnDate = this.ReturnDate;
    this.ReturnDate = returnDate.AddHours(9.0);
    returnDate = this.ReturnDate;
    if (returnDate.Year == currentDate.Year)
    {
      returnDate = this.ReturnDate;
      this.ReturnDate = returnDate.AddYears(1);
    }
    this.Date = this.ReturnDate;
  }

  internal void SetupPreGameLoan()
  {
    if (this.ReturnDate == DateTime.MinValue)
    {
      this.CalculateLoanReturnDate();
      this.playerData.LoanParentClubId = this.ClubBidToId;
    }
    TransfersController.instance.HistoryManager.AddLoan((TransferBase) this);
  }

  internal void ActionLoan()
  {
    if (this.ClubBidFromId < (short) -1)
    {
      CrashReportLogging.Log($"ActionLoan(). The clubID data is bad for {this.playerData.Name}({this.playerData.Id.ToString()}). ClubId is: {this.ClubBidFromId.ToString()}");
      UnityEngine.Debug.LogError((object) "ActionLoan() invalid clubId");
    }
    this.playerData.ClubId = this.ClubBidFromId;
    this.ClubBidToData.squad.RemovePlayer(this.playerData, eSquadAction.LoanedOut);
    this.ClubBidFromData.squad.AddPlayer(this.playerData, eSquadAction.LoanedIn);
    this.ClubBidFromData.SetSquadNoAvailability(this.playerData.SquadNo, false);
  }
}
