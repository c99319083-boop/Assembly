// Decompiled with JetBrains decompiler
// Type: BalanceSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class BalanceSheet
{
  public DateTime Date;
  public double PlayerWages;
  public double SeasonTicketReceipts;
  public double TVRevenue;
  public double Sponsor;
  public double Merchandise;
  public double Hospitality;
  public double GateReceipts;
  public double CashInjection;
  public double TransfersIn;
  public double PrizeMoney;
  public double OtherIncome;
  public double GroundMaintenance;
  public double TransfersOut;
  public double OtherOutgoings;
  public double StaffWages;
  public double TrainingGround;
  public double YouthAcademy;
  public double Administration;
  public double Overheads;

  public double Total => this.CalculateTotalIncome() - this.CalculateTotalOutgoings();

  public void AddSheet(BalanceSheet balanceSheet)
  {
    this.Administration += balanceSheet.Administration;
    this.CashInjection += balanceSheet.CashInjection;
    this.GateReceipts += balanceSheet.GateReceipts;
    this.GroundMaintenance += balanceSheet.GroundMaintenance;
    this.Hospitality += balanceSheet.Hospitality;
    this.Merchandise += balanceSheet.Merchandise;
    this.OtherIncome += balanceSheet.OtherIncome;
    this.OtherOutgoings += balanceSheet.OtherOutgoings;
    this.Overheads += balanceSheet.Overheads;
    this.PlayerWages += balanceSheet.PlayerWages;
    this.PrizeMoney += balanceSheet.PrizeMoney;
    this.SeasonTicketReceipts += balanceSheet.SeasonTicketReceipts;
    this.Sponsor += balanceSheet.Sponsor;
    this.StaffWages += balanceSheet.StaffWages;
    this.TrainingGround += balanceSheet.TrainingGround;
    this.TransfersIn += balanceSheet.TransfersIn;
    this.TransfersOut += balanceSheet.TransfersOut;
    this.TVRevenue += balanceSheet.TVRevenue;
    this.YouthAcademy += balanceSheet.YouthAcademy;
  }

  public void UpdateCommercialIncome(
    double ticketMoney,
    double hospMoney,
    double tvMoney,
    double merchMoney)
  {
    this.GateReceipts += ticketMoney;
    this.Hospitality += hospMoney * 4.0;
    this.TVRevenue += tvMoney * 4.0;
    this.Merchandise += merchMoney * 4.0;
  }

  public void UpdateWageBill(double wageBill)
  {
    this.PlayerWages += wageBill;
    this.StaffWages += wageBill / 3.0;
    this.TrainingGround += wageBill * 0.01;
    this.YouthAcademy += wageBill * 0.02;
    this.Administration += wageBill * 0.005;
    this.Overheads += wageBill * 0.003;
  }

  public double CalculateTotalIncome()
  {
    return this.SeasonTicketReceipts + this.GateReceipts + this.TVRevenue + this.Merchandise + this.Hospitality + this.Sponsor + this.PrizeMoney + this.CashInjection + this.TransfersIn + this.OtherIncome;
  }

  public double CalculateTotalOutgoings()
  {
    return this.PlayerWages + this.GroundMaintenance + this.TrainingGround + this.YouthAcademy + this.OtherOutgoings + this.Administration + this.StaffWages + this.Overheads + this.TransfersOut;
  }
}
