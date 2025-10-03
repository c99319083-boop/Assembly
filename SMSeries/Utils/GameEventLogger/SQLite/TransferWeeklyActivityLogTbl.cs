// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferWeeklyActivityLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferWeeklyActivityLogTbl : DataServiceTbl
{
  public TransferWeeklyActivityLogRec TransferWeeklyActivityLogRec { get; } = new TransferWeeklyActivityLogRec();

  public TransferWeeklyActivityLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TransferWeeklyActivityLogRec>();
  }

  public void AddItem(int divisionId, WeeklyActivity weeklyActivity)
  {
    this.TransferWeeklyActivityLogRec.Add(divisionId, weeklyActivity);
    this.dbConnection.Insert((object) this.TransferWeeklyActivityLogRec);
  }
}
