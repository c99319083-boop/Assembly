// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonEndLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonEndLogTbl : DataServiceTbl
{
  public SeasonEndLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SeasonEndRec>();
    this.dbConnection.CreateTable<SeasonEndU23Rec>();
    this.dbConnection.CreateTable<SeasonTime>();
  }

  [Conditional("LOG_SEASON")]
  public void AddStats()
  {
    IEnumerable<PlayerData> source = Game.instance.g_PlayerData.Values.ToList<PlayerData>().Where<PlayerData>((Func<PlayerData, bool>) (x => !x.IsRetired && x.Age < 23));
    int num1 = Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x =>
    {
      if (x.IsRetired)
        return false;
      int age = x.Age;
      return age > 22 && age < 30;
    }));
    int num2 = source.Count<PlayerData>((Func<PlayerData, bool>) (x => !x.IsFreeAgent));
    int num3 = source.Count<PlayerData>((Func<PlayerData, bool>) (x => x.IsFreeAgent));
    int num4 = Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => !x.IsRetired && !x.IsFreeAgent));
    int num5 = Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => !x.IsRetired && x.IsFreeAgent));
    this.dbConnection.Insert((object) new SeasonEndRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      Time = DateTime.Now.ToShortTimeString(),
      PlayerWithClub = num4,
      FreeAgents = num5,
      RetPlayers = Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => x.IsRetired)),
      Players = Game.instance.g_PlayerData.Count,
      ActPlayers = (num4 + num5),
      ActPrimePlayers = num1,
      ClubsWithoutManagers = Game.instance.ManagerController.HiringScheduler.ClubsLookingForManager.Count
    });
    this.dbConnection.Insert((object) new SeasonEndU23Rec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      PlayerU23WithClub = num2,
      FreeAgentU23 = num3,
      ActU23Players = (num2 + num3)
    });
    SqlGameEventLoggerBackEnd.Instance.StatsController.AddToOverall();
    SqlGameEventLoggerBackEnd.Instance.StatsController.ClearStats();
  }

  [Conditional("LOG_SEASON")]
  private void OutputToConsole(int playerWithClubSize, int freeAgentListSize)
  {
    this.dbConnection.Execute("Insert Into SeasonTime (DateSeason, HowLong, Transfers, FreeSigned, FreeReleased, TotalPlayers, ClubPlayers ,FreePlayers, LoanedPlayers, RetiredPlayers) Values (?,?,?,?,?,?,?,?,?,?)", (object) SqlGameEventLoggerBackEnd.Instance.StatsController.lastSeasonEnd.ToLongTimeString(), (object) SqlGameEventLoggerBackEnd.Instance.StatsController.HowLong, (object) SqlGameEventLoggerBackEnd.Instance.StatsController.TransfersThisSeason, (object) SqlGameEventLoggerBackEnd.Instance.StatsController.FreeSignedThisSeason, (object) SqlGameEventLoggerBackEnd.Instance.StatsController.FreeAgentsThisSeason, (object) Game.instance.g_PlayerData.Count, (object) playerWithClubSize, (object) freeAgentListSize, (object) Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => x.IsOnLoan)), (object) Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => x.IsRetired)));
    SqlGameEventLoggerBackEnd.Instance.StatsController.UpdateTime();
    SqlGameEventLoggerBackEnd.Instance.StatsController.OutputToConsole(playerWithClubSize, freeAgentListSize);
  }
}
