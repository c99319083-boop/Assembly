// Decompiled with JetBrains decompiler
// Type: ConcernsQueueJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ConcernsQueueJob
{
  public short ClubID { get; set; }

  public DateTime RunDate { get; set; } = DateTime.MinValue;

  public ConcernsQueueJob()
  {
  }

  public ConcernsQueueJob(short clubID) => this.ClubID = clubID;

  public ConcernsQueueJob(short clubID, DateTime runDate)
  {
    this.ClubID = clubID;
    this.RunDate = runDate.Date;
  }
}
