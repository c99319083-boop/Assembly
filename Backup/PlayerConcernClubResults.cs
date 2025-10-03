// Decompiled with JetBrains decompiler
// Type: PlayerConcernClubResults
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerConcernClubResults : PlayerConcern
{
  public const float GoodPointsPerGameAverage = 2.25f;
  private const int MinGamesPlayed = 10;
  private const int MinDaysBetweenLevelChange = 30;
  private const int HappyMoraleMultiplier = 1;
  private const int UnHappyMoraleMultiplier = -1;

  public DateTime LastLevelChange { get; set; }

  public override int MinValue => -2;

  public override int MaxValue => 3;

  public override ConcernType PlayerConcernType => ConcernType.ClubResults;

  private bool WasRecentHappinessLevelIncrease => this.IsHappy && this.WasRecentChange;

  private bool WasRecentConcernLevelIncrease => this.IsConcerned && this.WasRecentChange;

  private bool WasRecentChange => (Game.instance.CurrentDate - this.LastLevelChange).Days < 30;

  public void Process(PlayerData playerData, ClubResultsConcernData clubResultsConcernData)
  {
    if (clubResultsConcernData.NumGamesPlayed >= 10)
    {
      if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
        this.Debug(playerData, clubResultsConcernData);
      int num = this.IsGoodLeaguePosition(playerData, clubResultsConcernData) ? 1 : 0;
      bool flag = this.IsAcceptableLeaguePosition(playerData, clubResultsConcernData);
      if (num != 0)
      {
        if (this.WasRecentHappinessLevelIncrease)
          return;
        this.IncreaseHappiness(playerData);
        this.UpdateLastLevelChange();
      }
      else if (flag)
      {
        if ((double) clubResultsConcernData.RecentPointsPerGame < 2.25)
          this.DecreaseHappiness(playerData);
        this.ReduceConcern(playerData);
      }
      else
      {
        if ((double) clubResultsConcernData.RecentPointsPerGame >= 2.25 || this.WasRecentConcernLevelIncrease)
          return;
        if (!this.RandomChanceToAvoidConcern(playerData))
        {
          this.IncreaseConcern(playerData);
          this.UpdateLastLevelChange();
        }
        else
        {
          this.DecreaseHappiness(playerData);
          this.ReduceConcern(playerData);
        }
      }
    }
    else
      this.UpdateConcern(playerData, (sbyte) 0);
  }

  private void UpdateLastLevelChange() => this.LastLevelChange = Game.instance.CurrentDate;

  private bool IsAcceptableLeaguePosition(PlayerData playerData, ClubResultsConcernData leagueData)
  {
    int positionDifference = this.GetAcceptableLeaguePositionDifference(playerData);
    int num = leagueData.PredictedLeaguePos + positionDifference;
    return leagueData.ActualLeaguePosition <= num;
  }

  private int GetAcceptableLeaguePositionDifference(PlayerData playerData)
  {
    return (int) Math.Ceiling((double) (this.GetAcceptableDiffForAmbition(playerData) + this.GetAcceptableDiffForHandlingPressure(playerData) + this.GetAcceptableDiffForColourCode(playerData)) / 3.0);
  }

  private int GetAcceptableDiffForAmbition(PlayerData playerData)
  {
    switch (playerData.Ambition)
    {
      case AttributeDiscreteValue.Low:
        return 8;
      case AttributeDiscreteValue.Medium:
        return 4;
      default:
        return 0;
    }
  }

  private int GetAcceptableDiffForHandlingPressure(PlayerData playerData)
  {
    switch (playerData.HandlingPressure)
    {
      case AttributeDiscreteValue.Low:
        return 0;
      case AttributeDiscreteValue.Medium:
        return 1;
      default:
        return 2;
    }
  }

  private int GetAcceptableDiffForColourCode(PlayerData playerData)
  {
    switch (RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData))
    {
      case RGYBCompatibility.Low:
        return 0;
      case RGYBCompatibility.Medium:
        return 1;
      default:
        return 2;
    }
  }

  private bool IsGoodLeaguePosition(PlayerData playerData, ClubResultsConcernData leagueData)
  {
    return leagueData.ActualLeaguePosition == 1 || leagueData.LeaguePositionDiff >= this.GetGreatLeaguePositionDifference(playerData);
  }

  private int GetGreatLeaguePositionDifference(PlayerData playerData)
  {
    return Math.Max(this.GreatLeaguePositionDiffForAmbition(playerData), this.GreatLeaguePositionDiffForColourCode(playerData));
  }

  private int GreatLeaguePositionDiffForAmbition(PlayerData playerData)
  {
    switch (playerData.Ambition)
    {
      case AttributeDiscreteValue.Low:
        return -1;
      case AttributeDiscreteValue.Medium:
        return 2;
      default:
        return 3;
    }
  }

  private int GreatLeaguePositionDiffForColourCode(PlayerData playerData)
  {
    switch (RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData))
    {
      case RGYBCompatibility.Low:
        return 8;
      case RGYBCompatibility.Medium:
        return 4;
      default:
        return 0;
    }
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.ClubResults).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 1 : -1;
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    ClubResultsConcernData leagueData = new ClubResultsConcernData(playerData.ClubId);
    return this.CreateDebugObject(playerData, leagueData, change, concern);
  }

  protected PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    ClubResultsConcernData leagueData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return (PlayerConcernChangeDebug) new PlayerClubResultsConcernChangeDebug(playerData, change, concern)
    {
      IsGreatLeaguePosition = this.IsGoodLeaguePosition(playerData, leagueData),
      GreatLeaguePositionDiff = this.GetGreatLeaguePositionDifference(playerData),
      IsAcceptableLeaguePosition = this.IsAcceptableLeaguePosition(playerData, leagueData),
      AcceptableLeaguePositionDiff = this.GetAcceptableLeaguePositionDifference(playerData),
      PredictedLeaguePosition = leagueData.PredictedLeaguePos,
      ActualLeaguePosition = leagueData.ActualLeaguePosition,
      RecentPointsPerGame = leagueData.RecentPointsPerGame
    };
  }

  protected void Debug(PlayerData playerData, ClubResultsConcernData leagueData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, leagueData).ToString());
  }
}
