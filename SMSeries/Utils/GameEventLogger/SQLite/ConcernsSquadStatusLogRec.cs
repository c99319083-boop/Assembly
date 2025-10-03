// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsSquadStatusLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsSquadStatusLogRec : ConcernsLogRec
{
  public string ActualSquadStatus { get; set; }

  public string ExpectedSquadStatus { get; set; }

  public bool IsGameTimeTooLow { get; set; }

  public bool IsGameTimeTooHigh { get; set; }

  public float ActualGameTimeRatio { get; set; }

  public ConcernsSquadStatusLogRec(PlayerSquadStatusConcernChangeDebug log)
    : base((PlayerConcernChangeDebug) log)
  {
    this.ActualSquadStatus = log.ActualSquadStatus;
    this.ExpectedSquadStatus = log.ExpectedSquadStatus;
    this.IsGameTimeTooHigh = log.IsGameTimeTooHigh;
    this.ActualGameTimeRatio = log.ActualGameTime;
  }
}
