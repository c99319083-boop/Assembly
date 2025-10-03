// Decompiled with JetBrains decompiler
// Type: CumulativeIntList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class CumulativeIntList
{
  private List<Tuple<long, int>> IntList { get; set; } = new List<Tuple<long, int>>();

  private long Total { get; set; }

  internal void Add(int value)
  {
    this.Total += (long) value;
    this.IntList.Add(new Tuple<long, int>(this.Total, value));
  }

  internal int WeightedRandomIndex()
  {
    int num1 = 0;
    long num2 = Game.instance.Random.GenerateRandomLong() % this.Total;
    for (int index = 0; index < this.IntList.Count; ++index)
    {
      if (this.IntList[index].Item1 >= num2)
      {
        num1 = index;
        break;
      }
    }
    return num1;
  }
}
