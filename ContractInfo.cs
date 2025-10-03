// Decompiled with JetBrains decompiler
// Type: ContractInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ContractInfo : PlayerContract
{
  public byte ContractLength { get; set; }

  public int SigningFee { get; set; }

  public int DemandedWages { get; set; }

  public short NegotiationCount { get; set; }

  public ePlayerSquadStatus SquadStatus { get; set; }

  internal eContractRejectReason RejectionReason { get; set; } = eContractRejectReason.Accepted;

  public static ContractInfo GetDefaultNewContractDemands(PlayerData playerData)
  {
    ContractInfo contractObj = new ContractInfo();
    if (playerData.MinimumContractOfferLength > playerData.MaximumContractOfferLength)
    {
      contractObj = (ContractInfo) null;
    }
    else
    {
      short currentUserClubId = Game.GetCurrentUserClubID();
      bool isContractRenewal = (int) playerData.ClubId == (int) currentUserClubId;
      byte newContractLength = (byte) playerData.CalculateExpectedNewContractLength(isContractRenewal);
      ContractInfo.RecalculateContract(playerData, contractObj, newContractLength);
      List<ePlayerSquadStatus> availableSquadStatuses = PlayerSquadStatus.GetAvailableSquadStatuses(playerData, PlayerSquadStatus.Mode.TransferBid);
      contractObj.SquadStatus = playerData.GetExpectedSquadStatusForClub(currentUserClubId);
      if (!availableSquadStatuses.Contains(contractObj.SquadStatus))
        contractObj.SquadStatus = availableSquadStatuses[availableSquadStatuses.Count - 1];
    }
    return contractObj;
  }

  private static void RecalculateContract(
    PlayerData playerData,
    ContractInfo contractObj,
    byte contractLength)
  {
    contractObj.DemandedWages = playerData.GenerateNewContractWages(contractLength);
    contractObj.ContractLength = contractLength;
  }

  public ContractInfo() => this.Initialise();

  public void Initialise()
  {
    this.Expire();
    this.SigningFee = 0;
    this.DemandedWages = -1;
    this.NegotiationCount = (short) 0;
    this.ContractLength = (byte) 3;
    this.RejectionReason = eContractRejectReason.Accepted;
  }

  internal void GenerateContractFromUnmanagedClub(TransferBase transferBase)
  {
    int forUnmanagedClub = this.GenerateNewLengthForUnmanagedClub(2, transferBase.playerData.Age);
    this.Generate(transferBase.playerData, transferBase.ClubBidFromData, forUnmanagedClub);
    this.SquadStatus = ePlayerSquadStatus.None;
  }

  internal void ConsiderWage()
  {
    if (this.Wage < this.DemandedWages)
    {
      this.RejectionReason = eContractRejectReason.Wages;
      if ((double) this.Wage <= (double) this.DemandedWages * 0.5)
      {
        this.RejectionReason = eContractRejectReason.Insulted;
      }
      else
      {
        if (this.NegotiationCount <= (short) 3)
          return;
        this.RejectionReason = eContractRejectReason.Negotiations;
      }
    }
    else
      this.RejectionReason = eContractRejectReason.Accepted;
  }

  public eContractRejectReason WillAcceptWage(bool isTransferWanted)
  {
    if ((double) this.Wage <= (double) this.DemandedWages * 0.5)
      return eContractRejectReason.Insulted;
    return isTransferWanted && this.Wage < this.DemandedWages * 2 || this.Wage < this.DemandedWages ? eContractRejectReason.Wages : eContractRejectReason.Accepted;
  }

  internal void AddNegotiation(Negotiation negotiation)
  {
    ++this.NegotiationCount;
    this.Wage = negotiation.WagesPerWeek;
    this.SigningFee = negotiation.SigningFee;
    this.ContractLength = (byte) negotiation.ContractLength;
    this.ExpiryDate = negotiation.ContractExpiry;
    this.SquadStatus = negotiation.SquadStatus;
  }

  internal double GetNegotiationWageForUserManager(PlayerData playerData)
  {
    this.GenerateNewContractWages(playerData, Game.CurrentUserClubData, this.LengthMultiplier((int) this.ContractLength));
    this.DemandedWages = this.Wage;
    Game.instance.Random.SetSeed(playerData.Id + Game.instance.Seed);
    return Game.instance.Random.GetRand((double) this.Wage * 1.1, (double) this.Wage * 1.25).Round(100);
  }
}
