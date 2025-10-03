// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TrophyEventLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TrophyEventLogTbl : DataServiceTbl
{
  private TrophyEventLogRec TrophyEventLogRec = new TrophyEventLogRec();

  public TrophyEventLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TrophyEventLogRec>();
    this.Command.CreateInsertCommand("TrophyEventLogRec (Season, Event, Club, Assoc, League, CupId");
  }

  [Conditional("LOG_COMPETITION")]
  public void AddItem(
    TrophyEvent trophyEvent,
    string clubName,
    string assocName,
    string leagueName,
    int cupId = 0)
  {
    this.TrophyEventLogRec.AddItem(this.Command, trophyEvent, clubName, assocName, leagueName, cupId);
  }
}
