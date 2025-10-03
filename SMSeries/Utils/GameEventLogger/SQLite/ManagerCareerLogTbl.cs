// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerCareerLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerCareerLogTbl : DataServiceTbl
{
  public ManagerCareerLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ManagerCareerLogRec>();
    this.Command.CreateInsertCommand("ManagerCareerLogRec (StartDate, EndDate, WeeksAtClub, ManagerName, Age,\r\n\t\t                            ManagerNationality, ClubName, ManagerRating, ClubTransferTier, ClubManagerTier, AssociationName, LeagueName");
  }

  [Conditional("LOG_MANAGER")]
  public void AddItem(ManagerCareerLogRec log) => log.AddItem(this.Command);
}
