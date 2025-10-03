// Decompiled with JetBrains decompiler
// Type: RNG
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class RNG
{
  private Rand rand = new Rand(0);
  private byte[] buffer = new byte[8];

  public RNG()
  {
  }

  public RNG(int seed) => this.rand.setSeed(seed);

  public int GetSeed() => this.rand.getSeed();

  public void SetSeed(int seed) => this.rand.setSeed(seed);

  public int GetRand() => this.rand.Int(2147483646);

  public long GenerateRandomLong()
  {
    for (int index = 0; index < 8; ++index)
      this.buffer[index] = (byte) this.rand.Int(128 /*0x80*/);
    return BitConverter.ToInt64(this.buffer, 0);
  }

  public byte GetRandByteLessThan(int Value) => (byte) (this.rand.Int(int.MaxValue) % Value);

  public int GetRand(int min, int max) => max == 0 ? 0 : this.rand.Int(max - min + 1) + min;

  public int Range(int min, int max)
  {
    return max == 0 ? 0 : (int) this.rand.minMax((float) min, (float) max);
  }

  public double GetRand(double min, double max)
  {
    return max == 0.0 ? 0.0 : (double) this.rand.minMax((float) min, (float) max);
  }

  public int GetRand(int max) => max == 0 ? 0 : this.rand.Int(max);

  public float BellCurve(int n) => this.rand.bellCurve(n);
}
