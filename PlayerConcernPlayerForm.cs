// Decompiled with JetBrains decompiler
// Type: PlayerConcernPlayerForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernPlayerForm : PlayerConcern
{
  protected const int MinAppearances = 2;
  private const int HappyMoraleMultiplier = 1;
  private const int UnHappyMoraleMultiplier = -3;

  public override int MinValue => -3;

  public override int MaxValue => 3;

  public override ConcernType PlayerConcernType => ConcernType.PlayerForm;

  public void Process(PlayerData playerData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    this.SetConcern(playerData, this.CalcSeasonFormHappiness(playerData));
  }

  protected void SetConcern(PlayerData playerData, PlayerConcernSummary concern)
  {
    switch (concern)
    {
      case PlayerConcernSummary.VeryHappy:
      case PlayerConcernSummary.Happy:
        if (this.WasRecentHappinessLevelIncrease())
          break;
        this.IncreaseHappiness(playerData);
        this.UpdateLastLevelChange();
        break;
      case PlayerConcernSummary.Unhappy:
      case PlayerConcernSummary.VeryUnhappy:
        if (this.WasRecentConcernLevelIncrease())
          break;
        this.IncreaseConcern(playerData);
        this.UpdateLastLevelChange();
        break;
      default:
        this.DecreaseHappiness(playerData);
        this.ReduceConcern(playerData);
        break;
    }
  }

  protected virtual bool WasRecentHappinessLevelIncrease() => false;

  protected virtual bool WasRecentConcernLevelIncrease() => false;

  protected virtual void UpdateLastLevelChange()
  {
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.PlayerForm).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 1 : -3;
  }

  public PlayerConcernSummary CalcSeasonFormHappiness(PlayerData playerData)
  {
    return this.GetFormHappiness(playerData, playerData.CareerStats.AveragePerformanceCurrentSeason());
  }

  protected PlayerConcernSummary GetFormHappiness(PlayerData playerData, float averagePerformance)
  {
    if ((double) averagePerformance >= 8.0)
      return PlayerConcernSummary.Happy;
    return (double) averagePerformance != 0.0 && (double) averagePerformance < (double) playerData.GetPerformanceExpectation() ? PlayerConcernSummary.Unhappy : PlayerConcernSummary.Indifferent;
  }

  protected void Debug(PlayerData playerData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, (sbyte) 0, (sbyte) 0).ToString());
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return (PlayerConcernChangeDebug) new PlayerFormConcernChangeDebug(playerData, change, concern)
    {
      IsHappy = this.CalcSeasonFormHappiness(playerData),
      AverageRating = playerData.CareerStats.AveragePerformanceCurrentSeason()
    };
  }
}
