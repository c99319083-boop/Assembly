// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.StatsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Linq;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class StatsController
{
  public string Seperator = "--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";

  internal DateTime lastSeasonEnd { get; set; }

  internal DateTime DateNow { get; set; }

  internal string HowLong { get; set; }

  internal double TotalTime { get; set; }

  internal TransferStatsTotals TransferTotals { get; set; } = new TransferStatsTotals();

  internal TransferStatsTotals TransferOverallTotals { get; set; } = new TransferStatsTotals();

  internal ManagerStatsController ManagerStatsController { get; set; } = new ManagerStatsController();

  public int TransfersThisSeason => this.TransferTotals.Transfers;

  public int FreeSignedThisSeason => this.TransferTotals.FreeSigned;

  public int FreeAgentsThisSeason => this.TransferTotals.FreeAgents;

  public int RepawnsThisSeason => this.TransferTotals.Respawns;

  internal void ClearStats() => this.TransferTotals.ClearStats();

  public void UpdateTime()
  {
    this.DateNow = DateTime.Now;
    this.HowLong = "     ";
    if (this.lastSeasonEnd.Year != 1)
    {
      this.TotalTime += (this.DateNow - this.lastSeasonEnd).TotalSeconds;
      this.HowLong = (this.DateNow - this.lastSeasonEnd).ToString("g").Substring(2, 5);
    }
    this.lastSeasonEnd = this.DateNow;
  }

  public void AddToOverall()
  {
    this.TransferOverallTotals.Add(this.TransferTotals);
    this.ManagerStatsController.AddToOverall();
  }

  public void Header()
  {
  }

  public void OutputToConsole(int playerWithClubSize, int freeAgentListSize)
  {
    $"| {this.lastSeasonEnd.ToLongTimeString()} | {this.HowLong} | {Game.instance.CurrentDate.ToShortDateString()} | {$"   {this.TransfersThisSeason:D4}   | "}{$"  {this.FreeSignedThisSeason:D4}   | "}{$"   {this.FreeAgentsThisSeason:D4}   | "}{$"{Game.instance.g_PlayerData.Count} | {playerWithClubSize} | {freeAgentListSize:D4} | "}{$"{Game.instance.g_PlayerData.Values.Count<PlayerData>((Func<PlayerData, bool>) (x => x.IsRetired)):D5} |"}{$" {this.RepawnsThisSeason:D4}  || "}{$" {this.ManagerStatsController.ManagerSeasonTotals.Hires:D4} |"}{$" {this.ManagerStatsController.ManagerSeasonTotals.Sacks:D4} |"}{$" {this.ManagerStatsController.ManagerSeasonTotals.Resigns:D4} |"}{$" {this.ManagerStatsController.ManagerSeasonTotals.Retires:D4} |"}{$" {this.ManagerStatsController.ManagerOverallTotals.Respawns:D4} |"}{$" {this.ManagerStatsController.ManagerOverallTotals.Poachings:D4}  |"}{$" {Game.instance.ManagerController.ManagerDataList.Count:D5} |"}{$" {Game.instance.ManagerController.HiringScheduler.ClubsLookingForManager.Count:D4}  |"}{$"  {Game.instance.ManagedClubProfile.BoardConfidence}  |"}{$"  {Game.instance.ManagedClubProfile.BoardConfidence}  |"}";
    this.OutputExtraInfo();
  }

  internal void OutputTotalsToConsole()
  {
  }

  private void OutputExtraInfo()
  {
  }
}
