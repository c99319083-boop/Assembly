// Decompiled with JetBrains decompiler
// Type: TransferTier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferTier
{
  public int Id { get; set; }

  public SquadComposition SquadComposition { get; set; }

  public MinMaxAvgValue Skill { get; set; }

  public MinMaxAvgValue Potential { get; set; }

  public int MaximumSquadSize { get; set; }

  public int GoalkeeperCount { get; set; }

  public int DefenderCount { get; set; }

  public int MidfielderCount { get; set; }

  public int AttackerCount { get; set; }

  public int Under23Count { get; set; }

  public int Over30Count { get; set; }

  public int Under23Value { get; set; }

  public int Under30Value { get; set; }

  public int Over29Value { get; set; }

  public int MinSquadValue { get; set; }

  public int SeasonTransferBudget { get; set; }

  public int LowestValuePlayer { get; set; }

  public int HighestValuePlayer { get; set; }

  public int MaximumPotential => this.Potential.MaxValue;

  public int MinimumPotential => this.Potential.MinValue;

  public int MaximumSkill => this.Skill.MaxValue;

  public int MinimumSkill => this.Skill.MinValue;

  public ManagerTier ClubManagerTier { get; set; }

  public TransferTier(
    TransferTierRec transferTierRec,
    SquadCompositionRec squadCompositionRec,
    SquadU21CompositionRec squadU21CompositionRec)
  {
    this.Id = transferTierRec.Id;
    this.Skill = new MinMaxAvgValue()
    {
      MinValue = transferTierRec.MinimumSkill,
      MaxValue = transferTierRec.MaximumSkill
    };
    this.Potential = new MinMaxAvgValue()
    {
      MinValue = transferTierRec.MinimumPotential,
      MaxValue = transferTierRec.MaximumPotential
    };
    this.MaximumSquadSize = transferTierRec.MaximumSquadSize;
    this.GoalkeeperCount = transferTierRec.GoalkeeperCount;
    this.DefenderCount = transferTierRec.DefenderCount;
    this.MidfielderCount = transferTierRec.MidfielderCount;
    this.AttackerCount = transferTierRec.AttackerCount;
    this.Under23Count = transferTierRec.Under23Count;
    this.Over30Count = transferTierRec.Over30Count;
    this.Under23Value = transferTierRec.MaxU23Value;
    this.Under30Value = transferTierRec.MaxU30Value;
    this.Over29Value = transferTierRec.MaxO29Value;
    this.MinSquadValue = transferTierRec.MinSquadValue;
    this.SeasonTransferBudget = transferTierRec.SeasonTransferBudget;
    this.ClubManagerTier = new ManagerTier()
    {
      MinManagerRating = transferTierRec.ClubManagerTier
    };
    this.SquadComposition = new SquadComposition(squadCompositionRec, squadU21CompositionRec);
  }

  internal bool RespawnIsSuitable(PlayerData playerData, Club clubData)
  {
    return this.Potential.IsInRange((int) playerData.SupposedPotential) || (int) playerData.SupposedPotential >= this.MinimumPotential && clubData.IsClubForTopRespawns;
  }

  public byte RandomPotential
  {
    get => (byte) Game.instance.Random.Range(this.MinimumPotential, this.MaximumPotential);
  }
}
