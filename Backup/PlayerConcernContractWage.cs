// Decompiled with JetBrains decompiler
// Type: PlayerConcernContractWage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernContractWage : PlayerConcern
{
  private const int HappyMoraleMultiplier = 2;
  private const int UnHappyMoraleMultiplier = -2;
  private const sbyte DelightedWithWage = -1;
  private const sbyte IndifferentWithWage = 0;
  private const float MaxWageShortfall = 0.1f;
  private const float AboveExpectedWage = 1.1f;

  public override int MinValue => -1;

  public override int MaxValue => 3;

  public override ConcernType PlayerConcernType => ConcernType.ContractWage;

  public void Process(PlayerData playerData)
  {
    if (playerData.IsTransferBanned)
      return;
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    int num = (int) playerData.ClubId == (int) Game.instance.CurrentManagedClubId ? 1 : 0;
    bool flag = false;
    PlayerConcernSummary happinessWithWage = this.GetHappinessWithWage(playerData);
    PlayerConcernSummary adjustUnhappiness = this.RandomChanceToAdjustUnhappiness(playerData, happinessWithWage);
    if (num != 0)
      flag = PlayerConcernContractWage.HasRecentlySignedContract(playerData);
    switch (adjustUnhappiness)
    {
      case PlayerConcernSummary.Happy:
        this.UpdateConcern(playerData, (sbyte) -1);
        break;
      case PlayerConcernSummary.Unhappy:
        if (this.IsConcernPaused(playerData) || flag)
          break;
        this.IncreaseConcern(playerData);
        break;
      default:
        this.UpdateConcern(playerData, (sbyte) 0);
        break;
    }
  }

  public static bool HasRecentlySignedContract(PlayerData playerData)
  {
    if (!playerData.CanExtendContract)
      return true;
    foreach (TransferBid transferBid in TransfersController.GetInstance().TransferBidManager.TransferBids)
    {
      if (transferBid.PlayerId == playerData.Id && transferBid.Type == eType.NewContract && (transferBid.Processed == eBidStatus.Accepted || transferBid.Processed == eBidStatus.AcceptedFinalised) && (Game.instance.CurrentDate - transferBid.Date).Days < 180)
        return true;
    }
    return false;
  }

  private PlayerConcernSummary GetHappinessWithWage(PlayerData playerData)
  {
    int wage = playerData.Contract.Wage;
    int expectedWage = this.GetExpectedWage(playerData);
    if ((double) wage < (double) this.GetMinAcceptableWage(playerData, expectedWage) && expectedWage - wage >= 1000)
      return PlayerConcernSummary.Unhappy;
    return (double) wage >= (double) this.GetAboveExpectedWage(expectedWage) ? PlayerConcernSummary.Happy : PlayerConcernSummary.Indifferent;
  }

  public int GetExpectedWage(PlayerData playerData, int contractLength = -1)
  {
    if (contractLength == -1)
      contractLength = (int) playerData.Contract.YearsLeft - 1;
    return new PlayerContract(playerData, Game.clubData(playerData.ClubId)).Wage;
  }

  private float GetMinAcceptableWage(PlayerData playerData, int expectedWage)
  {
    return !playerData.Concerns.ClubStatus.IsConcerned ? (float) expectedWage * (float) (1.0 - (double) playerData.LoyaltyValue / 10.0 * 0.10000000149011612) : (float) expectedWage;
  }

  private float GetAboveExpectedWage(int expectedWage) => (float) expectedWage * 1.1f;

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.ContractWage).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 2 : -2;
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    PlayerContractWageConcernChangeDebug debugObject = new PlayerContractWageConcernChangeDebug(playerData.Id, change, concern)
    {
      IsHappy = this.GetHappinessWithWage(playerData),
      CurrentWage = playerData.Contract.Wage,
      ExpectedWage = this.GetExpectedWage(playerData)
    };
    debugObject.AcceptableWage = this.GetMinAcceptableWage(playerData, debugObject.ExpectedWage);
    debugObject.AboveExpectedWage = this.GetAboveExpectedWage(debugObject.ExpectedWage);
    return (PlayerConcernChangeDebug) debugObject;
  }

  private void Debug(PlayerData playerData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, (sbyte) 0, (sbyte) 0).ToString());
  }
}
