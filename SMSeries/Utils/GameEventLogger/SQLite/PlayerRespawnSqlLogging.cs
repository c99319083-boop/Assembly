// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable enable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnSqlLogging
{
  internal PlayerRespawnForClubLogTbl? PlayerRespawnForClubLogTbl { get; set; }

  internal PlayerRespawnEmergencyForClubLogTbl? PlayerEmergencyRespawnForClubLogTbl { get; set; }

  internal PlayerRespawnedLogTbl? PlayerRespawnedLogTbl { get; set; }

  internal RespawnActivityTbl? RespawnActivityTbl { get; set; }

  internal PlayerRetireLogTbl? PlayerRetireLogTbl { get; set; }

  internal FreeAgentRespawnLogTbl? FreeAgentRespawnLogTbl { get; set; }

  [Conditional("LOG_PLAYER_RESPAWN")]
  internal void Open(
  #nullable disable
  SQLiteConnection dbConnection)
  {
    this.PlayerRespawnForClubLogTbl = new PlayerRespawnForClubLogTbl(dbConnection);
    this.PlayerEmergencyRespawnForClubLogTbl = new PlayerRespawnEmergencyForClubLogTbl(dbConnection);
    this.PlayerRespawnedLogTbl = new PlayerRespawnedLogTbl(dbConnection);
    this.RespawnActivityTbl = new RespawnActivityTbl(dbConnection);
    this.PlayerRetireLogTbl = new PlayerRetireLogTbl(dbConnection);
    this.FreeAgentRespawnLogTbl = new FreeAgentRespawnLogTbl(dbConnection);
  }
}
