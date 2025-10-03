// Decompiled with JetBrains decompiler
// Type: SMProfiler.MemoryTracker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMProfiler;

public class MemoryTracker
{
  private ulong _min;
  private ulong _max;
  private ulong _count;
  private ulong _total;
  private bool _reachedMaxAverage;

  public string Name { get; private set; }

  public ulong Average => this._count <= 0UL ? 0UL : this._total / this._count;

  public MemoryReadings MinReadings { get; private set; }

  public MemoryReadings MaxReadings { get; private set; }

  public MemoryTracker(string _name)
  {
    this.Name = _name;
    this.Reset();
  }

  public void Add(ulong reading, MemoryReadings readings)
  {
    if (reading == 0UL)
      return;
    if (reading < this._min)
    {
      this.MinReadings = readings;
      this._min = reading;
    }
    if (reading > this._max)
    {
      this.MaxReadings = readings;
      this._max = reading;
    }
    if (this._reachedMaxAverage)
      return;
    if (this._total + reading < this._total)
    {
      this._reachedMaxAverage = true;
    }
    else
    {
      this._total += reading;
      ++this._count;
    }
  }

  public void Reset()
  {
    this._max = 0UL;
    this._min = ulong.MaxValue;
    this._count = 0UL;
    this._total = 0UL;
    this._reachedMaxAverage = false;
  }
}
