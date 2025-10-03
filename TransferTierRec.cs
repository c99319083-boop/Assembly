// Decompiled with JetBrains decompiler
// Type: TransferTierRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class TransferTierRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int MinimumSkill { get; set; }

  public int MaximumSkill { get; set; }

  public int MaximumSquadSize { get; set; }

  public int GoalkeeperCount { get; set; }

  public int DefenderCount { get; set; }

  public int MidfielderCount { get; set; }

  public int AttackerCount { get; set; }

  public int Under23Count { get; set; }

  public int Over30Count { get; set; }

  public int MinimumPotential { get; set; }

  public int MaximumPotential { get; set; }

  public int MaxU23Value { get; set; }

  public int MaxU30Value { get; set; }

  public int MaxO29Value { get; set; }

  public int MinSquadValue { get; set; }

  public int SeasonTransferBudget { get; set; }

  public int ClubManagerTier { get; set; }
}
