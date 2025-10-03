// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FixtureSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FixtureSqlLogging
{
  internal FixtureTableManager fixtureTableManager { get; set; }

  internal FixtureLogTbl FixtureLogTbl { get; set; }

  [Conditional("LOG_COMPETITION")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.fixtureTableManager = new FixtureTableManager();
    this.fixtureTableManager.OpenAndCreateTables(dbConnection);
    this.FixtureLogTbl = new FixtureLogTbl(dbConnection);
  }
}
