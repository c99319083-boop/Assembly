// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerConcernsSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerConcernsSqlLogging
{
  private SquadStatusLogTbl SquadStatusLogTbl { get; set; }

  private PlayerHiddenDataLogTbl PlayerHiddenDataLogTbl { get; set; }

  private ConcernsSquadStatusLogTbl ConcernsSquadStatusLogTbl { get; set; }

  private ConcernsGameTimeLogTbl ConcernsGameTimeLogTbl { get; set; }

  private ConcernsClubStatusLogTbl ConcernsClubStatusLogTbl { get; set; }

  private ConcernsContractWageLogTbl ConcernsContractWageLogTbl { get; set; }

  [Conditional("LOG_PLAYER_CONCERNS")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.SquadStatusLogTbl = new SquadStatusLogTbl(dbConnection);
    this.PlayerHiddenDataLogTbl = new PlayerHiddenDataLogTbl(dbConnection);
    this.ConcernsSquadStatusLogTbl = new ConcernsSquadStatusLogTbl(dbConnection);
    this.ConcernsGameTimeLogTbl = new ConcernsGameTimeLogTbl(dbConnection);
    this.ConcernsClubStatusLogTbl = new ConcernsClubStatusLogTbl(dbConnection);
    this.ConcernsContractWageLogTbl = new ConcernsContractWageLogTbl(dbConnection);
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  internal void AddSquadStatusItem(PlayerSquadStatusConcernChangeDebug concern)
  {
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  internal void AddConcernsGameTimeItem(PlayerGameTimeConcernChangeDebug concern)
  {
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  internal void AddConcernsContractWageItem(PlayerContractWageConcernChangeDebug concern)
  {
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  internal void AddConcernsClubStatusItem(PlayerClubStatusConcernChangeDebug concern)
  {
  }
}
