// Decompiled with JetBrains decompiler
// Type: PlayerConcernGameTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerConcernGameTime : PlayerConcern
{
  private const int MinDaysBetweenLevelChange = 30;
  private const int HappyMoraleMultiplier = 1;
  private const int UnHappyMoraleMultiplier = -3;

  public DateTime LastLevelChange { get; set; }

  public override int MinValue => -1;

  public override int MaxValue => 3;

  public override ConcernType PlayerConcernType => ConcernType.GameTime;

  private bool WasRecentConcernLevelIncrease
  {
    get => this.IsConcerned && (Game.instance.CurrentDate - this.LastLevelChange).Days < 30;
  }

  public void Process(PlayerData playerData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    float minutesForPlayer = GameTimeConcernsCalculator.GetMinExpectedRatioOfMinutesForPlayer(playerData);
    double actualGameTimeRatio1 = (double) GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData);
    float actualGameTimeRatio2 = GameTimeConcernsCalculator.GetRecentActualGameTimeRatio(playerData);
    bool flag1 = actualGameTimeRatio1 < (double) minutesForPlayer && (double) actualGameTimeRatio2 < (double) minutesForPlayer;
    bool flag2 = actualGameTimeRatio1 > (double) minutesForPlayer + 0.1 || (double) actualGameTimeRatio2 > (double) minutesForPlayer + 0.25;
    bool flag3 = GameTimeConcernsCalculator.EnoughGamesForTooLittleGameTime(playerData);
    if (flag2)
      this.IncreaseHappiness(playerData);
    else if (flag1 & flag3 && !this.IsConcernPaused(playerData) && !this.RandomChanceToAvoidConcern(playerData) && !playerData.StatusInfo.IsInstantPurchase)
    {
      if (this.WasRecentConcernLevelIncrease)
        return;
      this.IncreaseConcern(playerData);
      this.UpdateLastLevelChange();
    }
    else
    {
      if (flag1)
        return;
      this.ReduceConcern(playerData);
      if (flag2)
        return;
      this.DecreaseHappiness(playerData);
    }
  }

  public void UpdateLastLevelChange() => this.UpdateLastLevelChange(Game.instance.CurrentDate);

  public void UpdateLastLevelChange(DateTime newDate) => this.LastLevelChange = newDate;

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.GameTimeLowForSquadStatus).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 1 : -3;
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
    return (PlayerConcernChangeDebug) new PlayerGameTimeConcernChangeDebug(playerData, change, concern)
    {
      IsGameTimeTooLow = GameTimeConcernsCalculator.IsGameTimeTooLowForSquadStatus(playerData),
      SquadStatus = playerData.SquadStatus.ToString(),
      ExpectedGameTime = GameTimeConcernsCalculator.GetMinExpectedRatioOfMinutesForPlayer(playerData),
      ActualGameTime = GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData),
      RecentGameTime = GameTimeConcernsCalculator.GetRecentActualGameTimeRatio(playerData)
    };
  }

  public enum ConcernLevel
  {
    AngryAtLackOfInvolvement = 3,
  }
}
