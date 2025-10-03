// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerSeasonLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerSeasonLogTbl : DataServiceTbl
{
  public ManagerSeasonLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ManagerSeasonLogRec>();
    this.Command.CreateInsertCommand("ManagerSeasonLogRec (Date, Name, DoB, Age, Rating, Status, ClubName,\r\n\t\t\t\t\t\t\t\t\tClubTransferTier, ClubManagerTier, LeagueName, AssociationName");
  }

  public void AddItem(ManagerData manager)
  {
    new ManagerSeasonLogRec(manager).AddItem(this.Command);
  }
}
