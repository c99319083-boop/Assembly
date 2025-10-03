// Decompiled with JetBrains decompiler
// Type: PlayerMemory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerMemory
{
  public FixedLengthQueue<int> PastEvents { get; set; } = new FixedLengthQueue<int>();

  public int BrokenPromiseCount { get; set; }

  public int RefusalCount { get; set; }

  public void IncrementRefusalCount(int amount) => this.RefusalCount += amount;

  public void IncrementBrokenPromiseCount(int amount) => this.BrokenPromiseCount += amount;
}
