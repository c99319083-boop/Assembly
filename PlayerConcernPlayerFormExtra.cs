// Decompiled with JetBrains decompiler
// Type: PlayerConcernPlayerFormExtra
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerConcernPlayerFormExtra : PlayerConcernPlayerForm
{
  private const int MinDaysBetweenLevelChange = 28;
  private const int NumDaysPreviousFixtures = -31;

  protected DateTime RecentFormDate => Game.instance.CurrentDate.AddDays(-31.0);

  public DateTime LastLevelChange { get; set; }

  public new void Process(PlayerData playerData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    PlayerConcernSummary concern = this.CalcRecentFormHappiness(playerData);
    this.SetConcern(playerData, concern);
  }

  protected override void UpdateLastLevelChange()
  {
    this.LastLevelChange = Game.instance.CurrentDate;
  }

  protected override bool WasRecentHappinessLevelIncrease() => this.IsHappy && this.WasRecentChange;

  protected override bool WasRecentConcernLevelIncrease()
  {
    return this.IsConcerned && this.WasRecentChange;
  }

  private bool WasRecentChange => (Game.instance.CurrentDate - this.LastLevelChange).Days < 28;

  public PlayerConcernSummary CalcRecentFormHappiness(PlayerData playerData)
  {
    float averagePerformance = playerData.GetAveragePerformance(this.RecentFormDate);
    PlayerConcernSummary playerConcernSummary = this.GetFormHappiness(playerData, averagePerformance);
    switch (playerConcernSummary)
    {
      case PlayerConcernSummary.Unhappy:
      case PlayerConcernSummary.VeryUnhappy:
        if (this.RandomChanceToAvoidConcern(playerData))
        {
          playerConcernSummary = PlayerConcernSummary.Indifferent;
          break;
        }
        break;
    }
    return playerConcernSummary;
  }

  protected void Debug(PlayerData playerData, DateTime fromDate)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, fromDate).ToString());
  }

  private PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    DateTime fromDate,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return (PlayerConcernChangeDebug) new PlayerFormConcernChangeDebug(playerData, change, concern)
    {
      IsHappy = this.CalcRecentFormHappiness(playerData),
      AverageRating = playerData.GetAveragePerformance(fromDate)
    };
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return this.CreateDebugObject(playerData, this.RecentFormDate, change, concern);
  }
}
