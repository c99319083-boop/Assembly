// Decompiled with JetBrains decompiler
// Type: MinMaxAvgValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class MinMaxAvgValue : AverageValue
{
  private int minValue { get; set; } = int.MaxValue;

  public int MinValue
  {
    get => this.minValue == int.MaxValue ? 0 : this.minValue;
    set => this.minValue = Math.Min(this.minValue, value);
  }

  private int maxValue { get; set; }

  public int MaxValue
  {
    get => this.maxValue;
    set => this.maxValue = Math.Max(this.maxValue, value);
  }

  public void Initialise(int min, int max, float avg)
  {
    this.MinValue = min;
    this.MaxValue = max;
    this.Add(avg);
  }

  public void AddValue(int value)
  {
    this.Add(value);
    this.MinValue = value;
    this.MaxValue = value;
  }

  public bool IsInRange(int value) => value >= this.MinValue && value <= this.MaxValue;
}
