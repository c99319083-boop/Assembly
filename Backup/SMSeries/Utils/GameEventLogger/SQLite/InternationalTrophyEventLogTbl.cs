// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.InternationalTrophyEventLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class InternationalTrophyEventLogTbl : DataServiceTbl
{
  private InternationalTrophyEventLogRec InternationalTrophyEventLogRec = new InternationalTrophyEventLogRec();

  public InternationalTrophyEventLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<InternationalTrophyEventLogRec>();
    this.Command.CreateInsertCommand("InternationalTrophyEventLogRec (season, Competition, Host, Winner, RunnerUp");
  }

  [Conditional("LOG_COMPETITION")]
  public void AddItem(string compName, string hostName, string winnerName, string runnerUpName)
  {
    this.Command.AddRow((object) Season.GetCurrentSeasonID(), (object) compName, (object) hostName, (object) winnerName, (object) runnerUpName);
  }
}
