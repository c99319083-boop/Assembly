// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsSquadStatusLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsSquadStatusLogTbl : DataServiceTbl
{
  public ConcernsSquadStatusLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ConcernsSquadStatusLogRec>();
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  public void AddItem(PlayerSquadStatusConcernChangeDebug log)
  {
    this.dbConnection.Insert((object) new ConcernsSquadStatusLogRec(log));
  }
}
