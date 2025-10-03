// Decompiled with JetBrains decompiler
// Type: AverageValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AverageValue
{
  public float Total { get; set; }

  public int Counter { get; set; }

  public int Counter0 { get; set; }

  public void Reset()
  {
    this.Total = 0.0f;
    this.Counter = 0;
    this.Counter0 = 0;
  }

  public void Add(int amount) => this.Add((float) amount);

  public void Add(float amount)
  {
    this.Total += amount;
    ++this.Counter;
    if ((double) amount != 0.0)
      return;
    ++this.Counter0;
  }

  public void AddIfNotZero(float amount)
  {
    if ((double) amount == 0.0)
      return;
    this.Total += amount;
    ++this.Counter;
  }

  public float Calculate
  {
    get
    {
      float calculate = 0.0f;
      if (this.Counter > 0)
        calculate = this.Total / (float) this.Counter;
      return calculate;
    }
  }

  public void RemoveOne(float amount)
  {
    --this.Counter;
    this.Total -= amount;
  }
}
