// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsGameTimeLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsGameTimeLogTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  [Conditional("LOG_PLAYER_CONCERNS")]
  public void CreateTable() => this.dbConnection.CreateTable<ConcernsGameTimeLogRec>();

  [Conditional("LOG_PLAYER_CONCERNS")]
  public void AddItem(PlayerGameTimeConcernChangeDebug log)
  {
    this.dbConnection.Insert((object) new ConcernsGameTimeLogRec(log));
  }
}
