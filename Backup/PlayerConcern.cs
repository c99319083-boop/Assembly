// Decompiled with JetBrains decompiler
// Type: PlayerConcern
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public abstract class PlayerConcern : IPlayerConcernDebug, IMoraleHandler
{
  public sbyte Concern { get; set; }

  public abstract int MinValue { get; }

  public abstract int MaxValue { get; }

  public abstract ConcernType PlayerConcernType { get; }

  public abstract string GetReasonTextID(PlayerData playerData);

  public bool IsConcerned => this.Concern > (sbyte) 0;

  public bool IsHappy => this.Concern < (sbyte) 0;

  protected abstract int GetMoraleEffectMultiplier(PlayerData playerData);

  protected virtual PlayerConcernChangeDebug CreateDebugObject(
    PlayerData playerData,
    sbyte change,
    sbyte concern)
  {
    return (PlayerConcernChangeDebug) null;
  }

  public sbyte GetConcern() => this.Concern;

  public bool IsMaxLevelConcern => (int) this.Concern == this.MaxValue;

  public void UpdateConcern(PlayerData playerData, sbyte newVal)
  {
    if ((int) newVal < this.MinValue || (int) newVal > this.MaxValue)
      return;
    sbyte concern = this.Concern;
    this.Concern = newVal;
    if ((int) concern == (int) this.Concern)
      return;
    this.OnConcernChange(playerData, (int) this.Concern - (int) concern);
    if ((int) playerData.ClubId != (int) Game.GetCurrentUserClubID())
      return;
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.ConcernChange);
  }

  protected bool RandomChanceToAvoidConcern(PlayerData playerData)
  {
    if ((int) playerData.ClubId != (int) Game.GetCurrentUserClubID())
      return false;
    int seed = (playerData.Id * 10 + (int) playerData.ClubId * 100 + Game.instance.CurrentDate.Year * 10) % 32768 /*0x8000*/;
    Game.instance.Random.SetSeed(seed);
    double rand = Game.instance.Random.GetRand(0.0, 1.0);
    double originalValue = ValueModifierController.ApplyModifier(ModifierType.ManManagement, 1.0);
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.TrustTheSystem, out trait))
      originalValue = (double) Helpers.ApplyPercentageModifier((float) originalValue, trait.CurrentLevelData.AffectAmount);
    double num = originalValue;
    return rand >= num;
  }

  public void IncreaseConcern(PlayerData playerData)
  {
    if (this.Concern < (sbyte) 0)
      this.UpdateConcern(playerData, (sbyte) 1);
    else
      this.UpdateConcern(playerData, (sbyte) ((int) this.Concern + 1));
  }

  public void ReduceConcern(PlayerData playerData)
  {
    if (this.Concern <= (sbyte) 0)
      return;
    this.UpdateConcern(playerData, (sbyte) ((int) this.Concern - 1));
  }

  protected void IncreaseHappiness(PlayerData playerData)
  {
    if (this.Concern > (sbyte) 0)
      this.UpdateConcern(playerData, (sbyte) -1);
    else
      this.UpdateConcern(playerData, (sbyte) ((int) this.Concern - 1));
  }

  protected void DecreaseHappiness(PlayerData playerData)
  {
    if (this.Concern >= (sbyte) 0)
      return;
    this.UpdateConcern(playerData, (sbyte) ((int) this.Concern + 1));
  }

  private void OnConcernChange(PlayerData playerData, int change)
  {
    PlayerConcernsManager.OnConcernChange(playerData, this, change);
    if (!PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this))
      return;
    this.CreateLog(playerData, change);
  }

  public void PauseConcernUntil(PlayerData playerData, DateTime pauseUntil)
  {
    playerData.PauseConcernUntil(this.PlayerConcernType, pauseUntil);
  }

  public bool IsConcernPaused(PlayerData playerData)
  {
    return playerData.IsConcernPaused(this.PlayerConcernType);
  }

  public int GetMoraleEffect(PlayerData playerData)
  {
    return this.GetMoraleEffectMultiplier(playerData) * (int) Math.Abs(this.GetConcern());
  }

  protected PlayerConcernSummary AdjustDecisionIfSpotlightPlayer(
    PlayerData playerData,
    PlayerConcernSummary isHappy)
  {
    if ((isHappy == PlayerConcernSummary.VeryUnhappy || isHappy == PlayerConcernSummary.Unhappy) && (int) playerData.ClubId == (int) Game.GetCurrentUserClubID() && playerData.StatusInfo.IsInstantPurchase)
      isHappy = PlayerConcernSummary.Indifferent;
    return isHappy;
  }

  protected PlayerConcernSummary RandomChanceToAdjustUnhappiness(
    PlayerData playerData,
    PlayerConcernSummary happiness)
  {
    if ((happiness == PlayerConcernSummary.VeryUnhappy || happiness == PlayerConcernSummary.Unhappy) && this.RandomChanceToAvoidConcern(playerData))
      happiness = PlayerConcernSummary.Indifferent;
    return happiness;
  }

  private void CreateLog(PlayerData playerData, int change)
  {
    if (!PlayerConcernsDebugger.Instance.IsLoggable((IPlayerConcernDebug) this, playerData))
      return;
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, this.CreateDebugObject(playerData, (sbyte) change, this.Concern).ToString());
  }

  public virtual void Reset() => this.Concern = (sbyte) 0;
}
