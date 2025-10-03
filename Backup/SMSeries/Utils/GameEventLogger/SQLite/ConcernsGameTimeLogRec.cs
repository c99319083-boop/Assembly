// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsGameTimeLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsGameTimeLogRec : ConcernsLogRec
{
  public bool IsGameTimeTooLow { get; set; }

  public string SquadStatus { get; set; }

  public float ExpectedGameTime { get; set; }

  public float ActualGameTime { get; set; }

  public float RecentGameTime { get; set; }

  public ConcernsGameTimeLogRec(PlayerGameTimeConcernChangeDebug log)
    : base((PlayerConcernChangeDebug) log)
  {
    this.IsGameTimeTooLow = log.IsGameTimeTooLow;
    this.SquadStatus = log.SquadStatus;
    this.ExpectedGameTime = log.ExpectedGameTime;
    this.ActualGameTime = log.ActualGameTime;
    this.RecentGameTime = log.RecentGameTime;
  }
}
