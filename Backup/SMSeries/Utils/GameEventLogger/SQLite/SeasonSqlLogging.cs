// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonSqlLogging
{
  internal SeasonEndLogTbl SeasonEndLogTbl { get; set; }

  internal SeasonTransferTierLogTbl SeasonTransferTierLogTbl { get; set; }

  private SeasonLeagueOverallLogTbl SeasonLeagueOverallLogTbl { get; set; }

  private SeasonCountryLogTbl SeasonCountryLogTbl { get; set; }

  [Conditional("LOG_SEASON")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.SeasonEndLogTbl = new SeasonEndLogTbl(dbConnection);
    this.SeasonLeagueOverallLogTbl = new SeasonLeagueOverallLogTbl(dbConnection);
    this.SeasonTransferTierLogTbl = new SeasonTransferTierLogTbl(dbConnection);
    this.SeasonCountryLogTbl = new SeasonCountryLogTbl(dbConnection);
  }

  [Conditional("LOG_SEASON")]
  public void AddStats()
  {
    this.SeasonCountryLogTbl.AddCountries();
    this.SeasonLeagueOverallLogTbl.AddStats(this.SeasonTransferTierLogTbl);
    this.SeasonTransferTierLogTbl.Commit();
  }
}
