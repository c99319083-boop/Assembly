// Decompiled with JetBrains decompiler
// Type: WeightForHeight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class WeightForHeight
{
  private CumulativeIntList GoalkeeperHeights { get; set; }

  private CumulativeIntList OutfieldPlayerHeights { get; set; }

  private List<WeightForHeightRec> weightForHeightRecs { get; set; }

  public void Initialise()
  {
    this.weightForHeightRecs = Game.instance.sqLiteDataService.WeightForHeightTbl.GetItems().ToList<WeightForHeightRec>();
    this.GoalkeeperHeights = new CumulativeIntList();
    this.OutfieldPlayerHeights = new CumulativeIntList();
    foreach (WeightForHeightRec weightForHeightRec in this.weightForHeightRecs)
    {
      this.GoalkeeperHeights.Add(weightForHeightRec.CountGoalkeeper);
      this.OutfieldPlayerHeights.Add(weightForHeightRec.CountOutfield);
    }
  }

  private (int height, int weight) RandomWeightForHeight(int heightId)
  {
    return (this.weightForHeightRecs[heightId].Height, Game.instance.RandomRange(this.weightForHeightRecs[heightId].MinWeight, this.weightForHeightRecs[heightId].MaxWeight));
  }

  public (int height, int weight) GenerateGoalkeeper()
  {
    return this.RandomWeightForHeight(this.GoalkeeperHeights.WeightedRandomIndex());
  }

  public (int height, int weight) GenerateOutfieldPlayer()
  {
    return this.RandomWeightForHeight(this.OutfieldPlayerHeights.WeightedRandomIndex());
  }
}
