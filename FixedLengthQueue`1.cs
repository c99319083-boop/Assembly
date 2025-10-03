// Decompiled with JetBrains decompiler
// Type: FixedLengthQueue`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FixedLengthQueue<T> : Queue<T>
{
  public int Limit { get; set; } = 10;

  public FixedLengthQueue()
  {
  }

  public FixedLengthQueue(int limit)
    : base(limit)
  {
    this.Limit = limit;
  }

  public new void Enqueue(T item)
  {
    this.CheckLimit();
    base.Enqueue(item);
  }

  protected virtual void CheckLimit()
  {
    while (this.Count >= this.Limit)
      this.Dequeue();
  }
}
