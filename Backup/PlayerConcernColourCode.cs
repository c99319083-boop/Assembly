// Decompiled with JetBrains decompiler
// Type: PlayerConcernColourCode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernColourCode : PlayerConcern
{
  private const int HappyMoraleMultiplier = 1;
  private const int UnHappyMoraleMultiplier = -2;

  public override int MinValue => -1;

  public override int MaxValue => 1;

  public override ConcernType PlayerConcernType => ConcernType.ColourCode;

  public void Process(PlayerData playerData)
  {
    if (playerData.IsTransferBanned)
      return;
    int id = playerData.Id;
    if (PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      this.Debug(playerData);
    switch (this.GetColourCodeHappiness(playerData))
    {
      case PlayerConcernSummary.Happy:
        this.UpdateConcern(playerData, (sbyte) -1);
        break;
      case PlayerConcernSummary.Indifferent:
        this.UpdateConcern(playerData, (sbyte) 0);
        break;
      case PlayerConcernSummary.Unhappy:
        this.UpdateConcern(playerData, (sbyte) 1);
        break;
    }
  }

  private PlayerConcernSummary GetColourCodeHappiness(PlayerData playerData)
  {
    PlayerConcernSummary happinessFromColour = this.GetHappinessFromColour(playerData);
    PlayerConcernSummary happiness = this.AdjustDecisionIfSpotlightPlayer(playerData, happinessFromColour);
    return this.RandomChanceToAdjustUnhappiness(playerData, happiness);
  }

  private PlayerConcernSummary GetHappinessFromColour(PlayerData playerData)
  {
    switch (RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData))
    {
      case RGYBCompatibility.Low:
        return PlayerConcernSummary.Unhappy;
      case RGYBCompatibility.Medium:
        return PlayerConcernSummary.Indifferent;
      default:
        return PlayerConcernSummary.Happy;
    }
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.ColourCode).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change = 0,
    sbyte concern = 0)
  {
    PlayerColourCodeConcernChangeDebug debugObject = new PlayerColourCodeConcernChangeDebug(playerData.Id, change, concern)
    {
      IsHappy = this.GetColourCodeHappiness(playerData),
      HappinessAfterColourCode = this.GetHappinessFromColour(playerData)
    };
    debugObject.HappinessAfterSpotlight = this.AdjustDecisionIfSpotlightPlayer(playerData, debugObject.HappinessAfterColourCode);
    return (PlayerConcernChangeDebug) debugObject;
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 1 : -2;
  }

  private void Debug(PlayerData playerData)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, (sbyte) 0, (sbyte) 0).ToString());
  }

  private enum ConcernLevel
  {
    GoodFitWithClub = -1, // 0xFFFFFFFF
    OkFitWithClub = 0,
    BadFitWithClub = 1,
  }
}
