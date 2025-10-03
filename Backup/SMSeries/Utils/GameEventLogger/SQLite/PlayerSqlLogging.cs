// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerSqlLogging
{
  internal PlayerAwardLogTbl playerAwardLogTbl { get; set; }

  internal FreeAgentSignedLogTbl FreeAgentSignedSignedLogTbl { get; set; }

  internal FreeAgentReleasedLogTbl FreeAgentReleasedLogTbl { get; set; }

  internal PlayerInjuryLogTbl playerInjuryLogTbl { get; set; }

  internal PlayerContractRenewalLogTbl PlayerContractRenewalLogTbl { get; set; }

  internal PlayerTransferLogTbl playerTransferLogTbl { get; set; }

  internal PlayerRatingLogTbl playerRatingLogTbl { get; set; }

  internal PlayerAgeLogTbl playerAgeLogTbl { get; set; }

  internal PlayerStatusLogTbl PlayerStatusLogTbl { get; set; }

  [Conditional("LOG_PLAYER")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.playerAwardLogTbl = new PlayerAwardLogTbl(dbConnection);
    this.playerTransferLogTbl = new PlayerTransferLogTbl(dbConnection);
    this.FreeAgentSignedSignedLogTbl = new FreeAgentSignedLogTbl(dbConnection);
    this.FreeAgentReleasedLogTbl = new FreeAgentReleasedLogTbl(dbConnection);
    this.PlayerContractRenewalLogTbl = new PlayerContractRenewalLogTbl(dbConnection);
    this.playerInjuryLogTbl = new PlayerInjuryLogTbl(dbConnection);
    this.playerRatingLogTbl = new PlayerRatingLogTbl(dbConnection);
    this.playerAgeLogTbl = new PlayerAgeLogTbl(dbConnection);
    this.PlayerStatusLogTbl = new PlayerStatusLogTbl(dbConnection);
  }

  [Conditional("LOG_PLAYER")]
  internal void EndSeason()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      int num = playerData.IsRetired ? 1 : 0;
    }
  }

  [Conditional("LOG_PLAYER")]
  private void EndOfSeasonLogPlayer(PlayerData playerData)
  {
  }
}
