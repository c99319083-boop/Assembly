// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerInternationalHiringLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerInternationalHiringLogTbl : DataServiceTbl
{
  private string dbCommand = "Insert Into InternationalManagerHiringLog (Date, TeamName, ManagerName, Age, ManagerNationality, ManagerRating) Values (?,?,?,?,?,?)";

  public ManagerInternationalHiringLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<InternationalManagerHiringLog>();
  }

  [Conditional("LOG_MANAGER")]
  public void AddItem(ManagerData managerData, string teamName)
  {
    this.dbConnection.Execute(this.dbCommand, (object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) teamName, (object) managerData.Name, (object) managerData.Age, (object) managerData.Nationality, (object) managerData.Rating);
  }
}
