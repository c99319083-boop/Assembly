// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerSqlLogging
{
  internal ManagerSeasonLogTbl ManagerSeasonLogTbl { get; set; }

  internal ManagerActivityLogTbl ManagerActivityLogTbl { get; set; }

  internal ManagerInternationalHiringLogTbl ManagerInternationalHiringLogTbl { get; set; }

  internal ManagerCareerLogTbl ManagerCareerLogTbl { get; set; }

  [Conditional("LOG_MANAGER")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.ManagerSeasonLogTbl = new ManagerSeasonLogTbl(dbConnection);
    this.ManagerActivityLogTbl = new ManagerActivityLogTbl(dbConnection);
    this.ManagerInternationalHiringLogTbl = new ManagerInternationalHiringLogTbl(dbConnection);
    this.ManagerCareerLogTbl = new ManagerCareerLogTbl(dbConnection);
  }

  public void EndSeason()
  {
    foreach (ManagerData manager in Game.instance.ManagerController.ManagerDataList.Values)
      this.ManagerSeasonLogTbl.AddItem(manager);
  }

  public void Hired(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Hires;
  }

  public void Poached(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Poachings;
  }

  public void Resigned(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Resigns;
  }

  public void Respawned(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Respawns;
  }

  public void Retired(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Retires;
  }

  public void Sacked(ManagerData managerData)
  {
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.ManagerStatsController.ManagerSeasonTotals.Sacks;
  }
}
