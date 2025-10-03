// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.DetailsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class DetailsScreen : MonoBehaviour
{
  [Header("Income")]
  [SerializeField]
  private DetailsRow seasonTicketReceipts;
  [SerializeField]
  private DetailsRow gateReceipts;
  [SerializeField]
  private DetailsRow tvRevenue;
  [SerializeField]
  private DetailsRow sponsor;
  [SerializeField]
  private DetailsRow merchandise;
  [SerializeField]
  private DetailsRow transferMoneyIn;
  [SerializeField]
  private DetailsRow cashInjection;
  [SerializeField]
  private DetailsRow prizeMoney;
  [SerializeField]
  private DetailsRow otherIncome;
  [SerializeField]
  private DetailsRow totalIncome;
  [Header("Expenditure")]
  [SerializeField]
  private DetailsRow playerWages;
  [SerializeField]
  private DetailsRow staffWages;
  [SerializeField]
  private DetailsRow groundMaintenance;
  [SerializeField]
  private DetailsRow trainingGround;
  [SerializeField]
  private DetailsRow youthAcademy;
  [SerializeField]
  private DetailsRow transferMoneyOut;
  [SerializeField]
  private DetailsRow administration;
  [SerializeField]
  private DetailsRow overheads;
  [SerializeField]
  private DetailsRow otherOutgoings;
  [SerializeField]
  private DetailsRow totalOutgoings;

  public void Populate(FinanceReport financeReport)
  {
    BalanceSheet latestSheet = financeReport.LatestSheet;
    IncomeDetail incomeDetail = financeReport.IncomeDetail;
    this.seasonTicketReceipts.Populate(latestSheet.SeasonTicketReceipts, incomeDetail.SeasonTickets);
    this.gateReceipts.Populate(latestSheet.GateReceipts, incomeDetail.GateReceipts);
    this.tvRevenue.Populate(latestSheet.TVRevenue, incomeDetail.TvRevenue);
    this.sponsor.Populate(latestSheet.Sponsor, incomeDetail.Sponsors);
    this.merchandise.Populate(latestSheet.Merchandise + latestSheet.Hospitality, incomeDetail.Merch);
    this.transferMoneyIn.Populate(latestSheet.TransfersIn, incomeDetail.Transfers);
    this.cashInjection.Populate(latestSheet.CashInjection, incomeDetail.CashInj);
    this.prizeMoney.Populate(latestSheet.PrizeMoney, incomeDetail.Prize);
    this.otherIncome.Populate(latestSheet.OtherIncome, incomeDetail.Other);
    this.totalIncome.Populate(incomeDetail.WeeklyIncome, incomeDetail.SeasonIncome);
    OutgoingsDetail outgoingsDetail = financeReport.OutgoingsDetail;
    this.playerWages.Populate(latestSheet.PlayerWages, outgoingsDetail.PlayerWages);
    this.staffWages.Populate(latestSheet.StaffWages, outgoingsDetail.StaffWages);
    this.groundMaintenance.Populate(latestSheet.GroundMaintenance, outgoingsDetail.Grounds);
    this.trainingGround.Populate(latestSheet.TrainingGround, outgoingsDetail.Training);
    this.youthAcademy.Populate(latestSheet.YouthAcademy, outgoingsDetail.Youth);
    this.transferMoneyOut.Populate(latestSheet.TransfersOut, outgoingsDetail.Transfers);
    this.administration.Populate(latestSheet.Administration, outgoingsDetail.Admin);
    this.overheads.Populate(latestSheet.Overheads, outgoingsDetail.Overhead);
    this.otherOutgoings.Populate(latestSheet.OtherOutgoings, outgoingsDetail.Other);
    this.totalOutgoings.Populate(outgoingsDetail.WeeklyOutgoings, outgoingsDetail.SeasonOutgoings);
  }
}
