// Decompiled with JetBrains decompiler
// Type: WeightForHeightRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class WeightForHeightRec
{
  [PrimaryKey]
  public int Height { get; set; }

  public int MinWeight { get; set; } = 999;

  public int MaxWeight { get; set; }

  public int CountGoalkeeper { get; set; }

  public int CountOutfield { get; set; }
}
