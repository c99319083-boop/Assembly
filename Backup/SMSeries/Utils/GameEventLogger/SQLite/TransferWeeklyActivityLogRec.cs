// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferWeeklyActivityLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferWeeklyActivityLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string date { get; set; }

  public int DivisionId { get; set; }

  public string DivisionName { get; set; }

  public int TransferBidsFrom { get; set; }

  public int TransferBidsTo { get; set; }

  public int TransfersFrom { get; set; }

  public int TransfersTo { get; set; }

  public int LoanBidsFrom { get; set; }

  public int LoanBidsTo { get; set; }

  public int LoanFrom { get; set; }

  public int LoanTo { get; set; }

  public int RespawnsAllocated { get; set; }

  public void Add(int divisionId, WeeklyActivity weeklyActivity)
  {
    this.date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.DivisionId = divisionId;
    this.DivisionName = LeagueData.GetName((eLeagueDataId) divisionId);
    this.TransferBidsFrom = weeklyActivity.Transfers.BidsFrom;
    this.TransferBidsTo = weeklyActivity.Transfers.BidsTo;
    this.TransfersFrom = weeklyActivity.Transfers.TransfersFrom;
    this.TransfersTo = weeklyActivity.Transfers.TransfersTo;
    this.LoanBidsFrom = weeklyActivity.Loans.BidsFrom;
    this.LoanBidsTo = weeklyActivity.Loans.BidsTo;
    this.LoanFrom = weeklyActivity.Loans.TransfersFrom;
    this.LoanTo = weeklyActivity.Loans.TransfersTo;
    this.RespawnsAllocated = weeklyActivity.RespawnsAllocated;
  }
}
