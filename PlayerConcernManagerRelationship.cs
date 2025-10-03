// Decompiled with JetBrains decompiler
// Type: PlayerConcernManagerRelationship
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerConcernManagerRelationship : PlayerConcern
{
  private const int HappyMoraleMultiplier = 0;
  private const int UnHappyMoraleMultiplier = -6;

  public override int MinValue => 0;

  public override int MaxValue => 1;

  public override ConcernType PlayerConcernType => ConcernType.ManagerRelationship;

  public void Process(PlayerData playerData)
  {
    if (playerData.ConcernsManagedClub.ManagerRelationship.IsConcerned)
      return;
    PlayerMemory playerMemory = playerData.ConcernsManagedClub.PlayerMemory;
    if (playerMemory.BrokenPromiseCount <= 3 && playerMemory.RefusalCount <= 7)
      return;
    this.IncreaseConcern(playerData);
  }

  public override string GetReasonTextID(PlayerData playerData)
  {
    return ConcernReasonFactory.Create(ConcernReasonType.ManagerFallOut).GetTextID((int) this.GetConcern(), playerData);
  }

  protected override int GetMoraleEffectMultiplier(PlayerData playerData)
  {
    return !this.IsConcerned ? 0 : -6;
  }
}
