// Decompiled with JetBrains decompiler
// Type: Rand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections.Generic;

#nullable disable
public class Rand
{
  public int seed = 1;
  private const int a = 16807;
  private const int m = 2147483647 /*0x7FFFFFFF*/;
  private const int q = 127773;
  private const int r = 2836;
  private int frig;

  public Rand(int seed) => this.seed = seed;

  public int Next()
  {
    this.seed = 16807 * (this.seed % 127773) - 2836 * (this.seed / 127773);
    if (this.seed <= 0)
    {
      if (this.seed < 0)
        this.seed += int.MaxValue;
      else
        this.seed = this.frig++;
    }
    return this.seed;
  }

  public int getSeed() => this.seed;

  public void setSeed(int seed) => this.seed = seed;

  public int Int(int max) => this.Next() % max;

  public float Float() => (float) this.Int(999999) / 1000000f;

  public int Toss(float chance = 0.5f) => (double) this.Float() < (double) chance ? 1 : -1;

  public int list(List<int> list) => list[this.Int(list.Count)];

  public float list(List<float> list) => list[this.Int(list.Count)];

  public string list(List<string> list) => list[this.Int(list.Count)];

  public float minMax(float min, float max) => min + this.Float() * (max - min);

  public float minMax(cRange range) => range.min + this.Float() * (range.max - range.min);

  public float bellCurve(int n)
  {
    float num = 0.0f;
    for (int index = 0; index < n; ++index)
      num += this.Float();
    return (float) ((double) num / (double) n - 0.5);
  }
}
