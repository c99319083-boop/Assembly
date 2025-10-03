// Decompiled with JetBrains decompiler
// Type: PlayerConcernSquadStatusExtra
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernSquadStatusExtra : PlayerConcernSquadStatus
{
  private static readonly (int Happy, int Concern) HighGameTimeMoraleMultiplier = (0, -2);

  public ConcernReasonType ConcernReason { get; set; }

  public override void Reset()
  {
    this.Concern = (sbyte) 0;
    this.ConcernReason = ConcernReasonType.Null;
  }

  public override void Process(PlayerData playerData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    if (this.HasSquadStatusConcern(playerData) && !playerData.StatusInfo.IsInstantPurchase && !this.RandomChanceToAvoidConcern(playerData))
      this.IncreaseConcern(playerData);
    else
      this.ReduceConcern(playerData);
  }

  private bool HasSquadStatusConcern(PlayerData playerData)
  {
    if (playerData.IsNotNeededByClub)
    {
      this.ConcernReason = ConcernReasonType.SquadStatusNotNeeded;
      return true;
    }
    if (playerData.IsTransferBanned && PlayerSquadStatus.Compare(playerData.SquadStatus, playerData.StatusInfo.ExpectedSquadStatus) >= 0)
      return false;
    if (!this.IsPlayerHappyWithSquadStatusForStageOfCareer(playerData))
    {
      this.ConcernReason = ConcernReasonType.SquadStatusLowForAge;
      return true;
    }
    if (GameTimeConcernsCalculator.EnoughGamesForTooMuchGameTime(playerData) && GameTimeConcernsCalculator.IsGameTimeTooHighForSquadStatus(playerData) && PlayerSquadStatus.Compare(playerData.SquadStatus, ePlayerSquadStatus.Rotation) < 0)
    {
      this.ConcernReason = ConcernReasonType.GameTimeHighForSquadStatus;
      return true;
    }
    if (!playerData.IsOnTransferList)
      return false;
    this.ConcernReason = ConcernReasonType.SquadStatusTransferListed;
    return true;
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(this.ConcernReason).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return this.ConcernReason == ConcernReasonType.GameTimeHighForSquadStatus ? (!this.IsConcerned ? PlayerConcernSquadStatusExtra.HighGameTimeMoraleMultiplier.Happy : PlayerConcernSquadStatusExtra.HighGameTimeMoraleMultiplier.Concern) : (playerData.IsNotNeededByClub || this.ConcernReason == ConcernReasonType.SquadStatusTransferListed ? this.GetNotNeededMoraleEffect() : this.GetTooLowMoraleEffect());
  }

  protected override void Debug(PlayerData playerData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, (sbyte) 0, (sbyte) 0).ToString());
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return (PlayerConcernChangeDebug) new PlayerSquadStatusConcernChangeDebug(playerData, change, concern)
    {
      IsTransferBanned = playerData.IsTransferBanned,
      IsNotNeeded = (playerData.SquadStatus == ePlayerSquadStatus.NotNeeded),
      HappyWithSquadStatus = this.IsPlayerHappyWithSquadStatusForStageOfCareer(playerData),
      ExpectedSquadStatus = Game.instance.CurrentManagedClub.PlayerStatus[playerData.Id].ExpectedSquadStatus.ToString(),
      ActualSquadStatus = playerData.SquadStatus.ToString(),
      IsGameTimeTooHigh = (GameTimeConcernsCalculator.EnoughGamesForTooLittleGameTime(playerData) && GameTimeConcernsCalculator.IsGameTimeTooHighForSquadStatus(playerData)),
      ActualGameTime = GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData),
      MaxGameTime = GameTimeConcernsCalculator.GetMaxExpectedRatioOfMinutesForPlayer(playerData),
      IsSpotlightSigning = playerData.StatusInfo.IsInstantPurchase
    };
  }
}
