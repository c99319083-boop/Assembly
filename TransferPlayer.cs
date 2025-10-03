// Decompiled with JetBrains decompiler
// Type: TransferPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferPlayer : TransferBase
{
  private const int UndisclosedChance = 15;
  internal ePlayerSquadStatus PreviousSquadStatus;
  internal ePlayerWantsTransferReason TransferWantedReason;
  private bool IsRecordTransferFee;
  private bool RefreshClubSquadStatusEnabled = true;

  internal ContractInfo ContractInfo { get; set; } = new ContractInfo();

  internal TransferPlayer()
  {
  }

  internal TransferPlayer(TransferBase transferBase, ContractInfo contractInfoInfo)
  {
    this.ContractInfo = contractInfoInfo;
    this.Copy(transferBase);
  }

  internal void DisableRefreshClubSquadStatus() => this.RefreshClubSquadStatusEnabled = false;

  internal void MarkAsRecordTransferFee() => this.IsRecordTransferFee = true;

  private bool ShouldRejectAllOtherBids
  {
    get
    {
      return this.playerData.IsOnLoan && this.Type != eType.Loan && this.Type != eType.Respawn && this.Type != eType.FreeAgent;
    }
  }

  public bool CompleteDeal(string goldProductName = "")
  {
    this.ValidateClubIds();
    if (this.ShouldRejectAllOtherBids)
    {
      TransfersController.instance.TransferBidManager.RejectAllBidsForPlayer(this.ClubBidToId, this.playerData.Id, this.Type);
      return false;
    }
    TransfersController.instance.HistoryManager.AddTransfer((TransferBase) this);
    if (this.ClubBidFromId < (short) -1)
    {
      CrashReportLogging.Log($"CompleteDeal(). The clubID data is bad for {this.playerData.Name}({this.playerData.Id.ToString()}). ClubId is: {this.ClubBidFromId.ToString()}");
      UnityEngine.Debug.LogError((object) "CompleteDeal() invalid clubId");
    }
    this.PreviousSquadStatus = this.playerData.SquadStatus;
    this.TransferWantedReason = this.playerData.TransferWantedReason;
    this.playerData.ClubId = this.ClubBidFromId;
    if (this.ClubBidToId != (short) -1)
      this.RemoveFromOldClub();
    if (this.ClubBidFromData != null)
      this.ProcessToClub();
    else if (this.Type == eType.FreeAgent)
      this.ReleasePlayer();
    this.ClubBidToData?.PlayerLeftClub(this.playerData, this.Type);
    this.ProcessBidFromUserClub(goldProductName);
    TransfersController.instance.RemoveFromTransferAvailabilityLists(this.playerData.Id);
    this.ProcessBidToUserClub(goldProductName);
    if (this.ClubBidFromId != (short) -1 && this.ClubBidToId != (short) -1)
    {
      CountryAssociationID clubAssociationId = Game.CurrentUserClubAssociationID;
      int num1 = (int) clubAssociationId;
      CountryAssociationID? associationId = this.ClubBidToData?.AssociationId;
      int valueOrDefault1 = (int) associationId.GetValueOrDefault();
      if (num1 == valueOrDefault1 & associationId.HasValue)
      {
        int num2 = (int) clubAssociationId;
        associationId = this.ClubBidFromData?.AssociationId;
        int valueOrDefault2 = (int) associationId.GetValueOrDefault();
        if (!(num2 == valueOrDefault2 & associationId.HasValue) && Game.instance.g_injuredPlayers.Injuries.TryGetValue(this.playerData.Id, out InjuredPlayer _))
          Game.instance.g_injuredPlayers.Recovered(this.playerData.Id);
      }
    }
    this.playerData.TransferedToClub();
    this.ProcessSquadStatus();
    Game.instance.CurrentManagedClub.RemoveTransferRejectionMessagesForPlayer(this.playerData);
    return true;
  }

  private void ProcessBidToUserClub(string goldProductName)
  {
    if ((int) Game.GetCurrentUserClubID() != (int) this.ClubBidToId)
      return;
    Game.CurrentUserClub.RemovePlayer(this.playerData);
    if (this.Type == eType.LoanReturn || this.Type == eType.Respawn)
      return;
    ObjectivesController.Instance.UpdateObjectivesPostPlayerSold(this.playerData, this.ClubBidToId);
    FirebaseEventLogger.TrackPlayerSoldTransfer(this.playerData, this.ClubBidFromId, this.ClubBidToId, this.Amount, goldProductName, this.Type);
  }

  private void ProcessBidFromUserClub(string goldProductName)
  {
    if ((int) Game.GetCurrentUserClubID() != (int) this.ClubBidFromId)
      return;
    Game.instance.CurrentManagedClub.AddPlayer(this.playerData, true);
    if (this.ContractInfo != null)
      this.playerData.AgreeContractSquadStatus(this.ContractInfo.SquadStatus);
    if (this.Type != eType.LoanReturn && this.Type != eType.Respawn)
    {
      if (this.IsRecordTransferFee)
        ObjectivesController.Instance.UpdateClubObjectiveDynamically(ClubObjectiveSubType.BreakTransferRecord);
      ObjectivesController.Instance.UpdateObjectivesPostPlayerPurchase(this.Type);
      FirebaseEventLogger.TrackPlayerSignedTransfer(this.playerData, this.ClubBidFromId, this.ClubBidToId, this.Amount, goldProductName, this.Type);
    }
    EventManager.Instance.Trigger<OnUserSignedPlayerEvent>(new OnUserSignedPlayerEvent(this));
  }

  private void ValidateClubIds()
  {
    int clubId = (int) this.playerData.ClubId;
    Club clubBidToData = this.ClubBidToData;
    int num1 = clubBidToData != null ? (int) clubBidToData.ID : -1;
    int num2 = this.playerData.IsFreeAgent ? 1 : 0;
  }

  private void ProcessToClub()
  {
    this.AddToNewClub();
    switch (this.Type)
    {
      case eType.Transfer:
        this.Date = Game.instance.CurrentDate;
        this.ClubBidFromData.SignedPlayer(this);
        this.ClubBidToData.SoldPlayer(this);
        this.HandleUserBuyPlayerActions();
        this.playerData.PreviousClubs.Add(this.ClubBidToId);
        break;
      case eType.Loan:
        this.playerData.LeaveOnLoan(this.ClubBidToData);
        break;
      case eType.Respawn:
        this.ClubBidFromData.SignedPlayer(this);
        TransfersController.instance.FreeAgentManager.Remove(this.playerData.Id);
        break;
      case eType.FreeAgent:
        this.ClubBidFromData.SignedPlayer(this);
        TransfersController.instance.FreeAgentManager.Remove(this.playerData.Id);
        this.HandleSignYoungPlayer(this.playerData.Age);
        break;
    }
  }

  private void AddToNewClub()
  {
    eType type = this.Type;
    eSquadAction action;
    switch (type)
    {
      case eType.Transfer:
        action = eSquadAction.Bought;
        break;
      case eType.Loan:
        action = eSquadAction.LoanedIn;
        break;
      case eType.Respawn:
        action = eSquadAction.Respawned;
        break;
      case eType.Retired:
        action = eSquadAction.Retired;
        break;
      case eType.FreeAgent:
        action = eSquadAction.FreeIn;
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) type);
        break;
    }
    this.ClubBidFromData.squad.AddPlayer(this.playerData, action);
  }

  private void RemoveFromOldClub()
  {
    eSquadAction action;
    switch (this.Type)
    {
      case eType.Transfer:
        action = eSquadAction.Sold;
        break;
      case eType.Loan:
        action = eSquadAction.LoanedOut;
        break;
      case eType.Retired:
        action = eSquadAction.Retired;
        break;
      default:
        action = eSquadAction.FreeOut;
        break;
    }
    this.ClubBidToData.RemovePlayer(this.playerData, action);
  }

  private void ReleasePlayer()
  {
    this.playerData.Contract.Expire();
    TransfersController.instance.ReleasePlayer(new Transfer((TransferBase) this), false);
    if (!Game.instance.CurrentManagedClub.PlayerShortlist.ContainsKey(this.playerData.Id))
      return;
    MessageManager.PlayerLeavesFreeAgent(this.playerData.Id);
  }

  internal void MakeUnmanagedClubOfferForFreeAgent(int playerId)
  {
    this.UpdatePlayerId(playerId);
    this.ContractInfo = this.playerData.GenerateNewContractForUnmanagedClub(this.ClubBidFromData);
    this.CompleteDeal();
  }

  private void HandleUserBuyPlayerActions()
  {
    if ((int) this.ClubBidFromId == (int) Game.GetCurrentUserClubID())
    {
      this.HandleSignYoungPlayer(this.playerData.Age);
      Game.instance.ManagedClubProfile.CheckRecordSigning(this.Amount, this.playerData.Id);
      CrashReportLogging.Log($"Signed Player {this.playerData.Id}");
    }
    if ((int) this.ClubBidToId != (int) Game.GetCurrentUserClubID())
      return;
    Game.instance.ManagedClubProfile.CheckRecordSigningReceived(this.Amount, this.playerData.Id);
    CrashReportLogging.Log($"Sold Player {this.playerData.Id}");
  }

  private void HandleSignYoungPlayer(int age)
  {
    if ((int) this.ClubBidFromId != (int) Game.GetCurrentUserClubID() || age > 22)
      return;
    Game.instance.ManagedClubProfile.CheckSignPlayersObjectives();
  }

  private void ProcessSquadStatus()
  {
    if (this.Type == eType.Respawn)
    {
      this.playerData.SquadStatus = ePlayerSquadStatus.Youngster;
    }
    else
    {
      if (!this.RefreshClubSquadStatusEnabled)
        return;
      this.ClubBidFromData?.RefreshAfterSquadChange();
      this.ClubBidToData?.RefreshAfterSquadChange();
    }
  }

  public void TransferRespawnToClub(short clubId)
  {
    this.Type = eType.Respawn;
    this.ClubBidFromId = clubId;
    this.ContractInfo.GenerateContractFromUnmanagedClub((TransferBase) this);
    this.CompleteDeal();
  }

  public bool CompletePossibleUndisclosedDeal(bool refreshClub = true)
  {
    if (Game.instance.Random.GetRand(0, 100) < 15)
      this.IsUndisclosed = true;
    return this.CompleteDeal();
  }
}
