// Decompiled with JetBrains decompiler
// Type: PlayerConcernClubStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernClubStatus : PlayerConcern
{
  private const int HappyMoraleMultiplier = 1;
  private const int UnHappyMoraleMultiplier = -3;

  public override int MinValue => -2;

  public override int MaxValue => 2;

  public override ConcernType PlayerConcernType => ConcernType.ClubStatus;

  public void Process(PlayerData playerData, ClubStatusConcernData concernData)
  {
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData, concernData);
    PlayerConcernSummary happinessWithClubStatus = this.GetHappinessWithClubStatus(playerData, concernData);
    bool flag = this.IsConcernPaused(playerData);
    switch (happinessWithClubStatus)
    {
      case PlayerConcernSummary.VeryHappy:
        this.UpdateConcern(playerData, (sbyte) -2);
        break;
      case PlayerConcernSummary.Happy:
        this.UpdateConcern(playerData, (sbyte) -1);
        break;
      case PlayerConcernSummary.Indifferent:
        this.UpdateConcern(playerData, (sbyte) 0);
        break;
      case PlayerConcernSummary.Unhappy:
        if (flag)
          break;
        this.UpdateConcern(playerData, (sbyte) 1);
        break;
      case PlayerConcernSummary.VeryUnhappy:
        if (flag)
          break;
        this.UpdateConcern(playerData, (sbyte) 2);
        break;
    }
  }

  private PlayerConcernSummary GetHappinessWithClubStatus(
    PlayerData playerData,
    ClubStatusConcernData concernData)
  {
    PlayerConcernSummary isHappy1 = playerData.IsHappyWithClubStatus(playerData.ClubId);
    PlayerConcernSummary isHappy2 = this.LowerIfRelegated(playerData, concernData, isHappy1);
    PlayerConcernSummary isHappy3 = this.IncreaseIfTransferBanned(playerData, isHappy2);
    PlayerConcernSummary isHappy4 = this.LowerForLoyalty(playerData, isHappy3);
    PlayerConcernSummary isHappy5 = this.LowerForColourCode(playerData, isHappy4);
    PlayerConcernSummary happiness = this.AdjustDecisionIfSpotlightPlayer(playerData, isHappy5);
    return this.RandomChanceToAdjustUnhappiness(playerData, happiness);
  }

  private PlayerConcernSummary LowerIfRelegated(
    PlayerData playerData,
    ClubStatusConcernData concernData,
    PlayerConcernSummary isHappy)
  {
    if (concernData.WasRelegated && concernData.TopPlayers.Contains(playerData))
    {
      if (playerData.Ambition == AttributeDiscreteValue.High)
        isHappy = PlayerConcernSummary.VeryUnhappy;
      else if (playerData.Loyalty != AttributeDiscreteValue.High && Game.Rand.Next(0, 2) == 1)
        isHappy = PlayerConcernSummary.VeryUnhappy;
    }
    return isHappy;
  }

  private PlayerConcernSummary IncreaseIfTransferBanned(
    PlayerData playerData,
    PlayerConcernSummary isHappy)
  {
    if (playerData.IsTransferBanned && (isHappy == PlayerConcernSummary.Unhappy || isHappy == PlayerConcernSummary.VeryUnhappy))
      isHappy = PlayerConcernSummary.Indifferent;
    return isHappy;
  }

  private PlayerConcernSummary LowerForLoyalty(PlayerData playerData, PlayerConcernSummary isHappy)
  {
    if (isHappy == PlayerConcernSummary.VeryHappy && playerData.Loyalty != AttributeDiscreteValue.High)
      isHappy = PlayerConcernSummary.Happy;
    return isHappy;
  }

  private PlayerConcernSummary LowerForColourCode(
    PlayerData playerData,
    PlayerConcernSummary isHappy)
  {
    if ((isHappy == PlayerConcernSummary.VeryHappy || isHappy == PlayerConcernSummary.Happy) && RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData) != RGYBCompatibility.High)
      isHappy = PlayerConcernSummary.Indifferent;
    return isHappy;
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.ClubStatusTooLow).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 1 : -3;
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    return this.CreateDebugObject(playerData, new ClubStatusConcernData(playerData.ClubId), change, concern);
  }

  protected PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    ClubStatusConcernData concernData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    short clubId = playerData.ClubId;
    PlayerClubStatusConcernChangeDebug debugObject = new PlayerClubStatusConcernChangeDebug(playerData, change, concern)
    {
      OverallHappiness = this.GetHappinessWithClubStatus(playerData, concernData),
      HappyWithClubStatus = playerData.IsHappyWithClubStatus(clubId)
    };
    debugObject.HappyAfterRelegation = this.LowerIfRelegated(playerData, concernData, debugObject.HappyWithClubStatus);
    debugObject.HappyAfterTransferBan = this.IncreaseIfTransferBanned(playerData, debugObject.HappyWithClubStatus);
    debugObject.HappyAfterLoyalty = this.LowerForLoyalty(playerData, debugObject.HappyAfterTransferBan);
    debugObject.HappyAfterColourCode = this.LowerForColourCode(playerData, debugObject.HappyAfterLoyalty);
    debugObject.HappyAfterSpotlight = this.AdjustDecisionIfSpotlightPlayer(playerData, debugObject.HappyAfterColourCode);
    debugObject.DesiredClubAverageRatingDiff = playerData.CompareActualToDesiredClubRatingDiff(clubId);
    debugObject.PlayerRating = (int) playerData.RatingQuick;
    debugObject.PlayerPotential = (int) playerData.SupposedPotential;
    debugObject.ClubAverageRating = (int) playerData.ClubData.AverageRating;
    debugObject.WasRelegated = concernData.WasRelegated;
    return (PlayerConcernChangeDebug) debugObject;
  }

  private void Debug(PlayerData playerData, ClubStatusConcernData concernData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, concernData).ToString());
  }

  public enum ConcernLevel
  {
    VeryHappyWithClubStatus = -2, // 0xFFFFFFFE
    HappyWithClubStatus = -1, // 0xFFFFFFFF
    IndifferentWithClubStatus = 0,
    UnhappyWithClubStatus = 1,
    VeryUnhappyWithClubStatus = 2,
  }
}
