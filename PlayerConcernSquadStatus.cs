// Decompiled with JetBrains decompiler
// Type: PlayerConcernSquadStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernSquadStatus : PlayerConcern
{
  private static readonly (int Happy, int Concern) NotNeededMoraleMultiplier = (0, -5);
  private static readonly (int Happy, int Concern) TooLowMoraleMultiplier = (0, -3);

  public override int MinValue => 0;

  public override int MaxValue => 1;

  public override ConcernType PlayerConcernType => ConcernType.SquadStatus;

  public virtual void Process(PlayerData playerData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    if (this.HasSquadStatusConcern(playerData))
      this.IncreaseConcern(playerData);
    else
      this.ReduceConcern(playerData);
  }

  private bool HasSquadStatusConcern(PlayerData playerData)
  {
    return playerData.IsNotNeededByClub || !playerData.IsTransferBanned && !this.IsPlayerHappyWithSquadStatusForStageOfCareer(playerData);
  }

  protected bool IsPlayerHappyWithSquadStatusForStageOfCareer(PlayerData playerData)
  {
    return playerData.WillAcceptSquadStatus(playerData.SquadStatus, playerData.ClubId) == eContractRejectReason.Accepted;
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return playerData.IsNotNeededByClub ? ConcernReasonFactory.Create(ConcernReasonType.SquadStatusNotNeeded).GetTextID((int) this.GetConcern(), playerData) : ConcernReasonFactory.Create(ConcernReasonType.SquadStatusLowForAge).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return playerData.IsNotNeededByClub ? this.GetNotNeededMoraleEffect() : this.GetTooLowMoraleEffect();
  }

  protected int GetNotNeededMoraleEffect()
  {
    return !this.IsConcerned ? PlayerConcernSquadStatus.NotNeededMoraleMultiplier.Happy : PlayerConcernSquadStatus.NotNeededMoraleMultiplier.Concern;
  }

  protected int GetTooLowMoraleEffect()
  {
    return !this.IsConcerned ? PlayerConcernSquadStatus.TooLowMoraleMultiplier.Happy : PlayerConcernSquadStatus.TooLowMoraleMultiplier.Concern;
  }

  protected virtual void Debug(PlayerData playerData)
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
      ExpectedSquadStatus = "",
      ActualSquadStatus = playerData.SquadStatus.ToString(),
      IsGameTimeTooHigh = false,
      ActualGameTime = 0.0f,
      MaxGameTime = 0.0f
    };
  }
}
