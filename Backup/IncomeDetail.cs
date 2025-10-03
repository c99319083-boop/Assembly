// Decompiled with JetBrains decompiler
// Type: IncomeDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class IncomeDetail
{
  internal double SeasonTickets { get; set; }

  internal double GateReceipts { get; set; }

  internal double TvRevenue { get; set; }

  internal double Sponsors { get; set; }

  internal double Merch { get; set; }

  internal double Transfers { get; set; }

  internal double CashInj { get; set; }

  internal double Prize { get; set; }

  internal double Other { get; set; }

  internal double WeeklyIncome { get; set; }

  internal double SeasonIncome { get; set; }

  internal void AssignWeeklyIncome(BalanceSheet balanceSheet)
  {
    this.WeeklyIncome = balanceSheet.SeasonTicketReceipts + balanceSheet.GateReceipts + balanceSheet.TVRevenue + balanceSheet.Sponsor + balanceSheet.Hospitality + balanceSheet.Merchandise + balanceSheet.TransfersIn + balanceSheet.CashInjection + balanceSheet.PrizeMoney + balanceSheet.OtherIncome;
  }

  internal void AssignSeasonIncome()
  {
    this.SeasonIncome = this.SeasonTickets + this.GateReceipts + this.TvRevenue + this.Sponsors + this.Merch + this.Transfers + this.CashInj + this.Prize + this.Other;
  }
}
