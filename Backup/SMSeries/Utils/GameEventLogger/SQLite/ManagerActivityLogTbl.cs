// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerActivityLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerActivityLogTbl : DataServiceTbl
{
  public ManagerActivityLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection = connection;
    this.dbConnection.CreateTable<ManagerActivityLogRec>();
    this.Command.CreateInsertCommand("ManagerActivityLogRec (Date, Reason, Name, Age, Rating, WeeksAtClub, ClubName,\r\n\t\t\t\t\t\t\t\t\tClubTransferTier, ManagerTier, LeaguePosition, LeagueName, AssociationName");
  }

  [Conditional("LOG_MANAGER")]
  public void AddItem(ManagerActivityLogRec log)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Sacks;
    log.AddItem(this.Command);
  }
}
