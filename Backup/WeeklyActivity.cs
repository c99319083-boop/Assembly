// Decompiled with JetBrains decompiler
// Type: WeeklyActivity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class WeeklyActivity
{
  internal PlayerActivity Transfers { get; } = new PlayerActivity();

  internal PlayerActivity Loans { get; } = new PlayerActivity();

  internal int RespawnsAllocated { get; set; }

  internal int FreeAgentListSize { get; set; }

  internal void Reset()
  {
    this.Transfers.Reset();
    this.Loans.Reset();
    this.RespawnsAllocated = this.FreeAgentListSize = 0;
  }
}
