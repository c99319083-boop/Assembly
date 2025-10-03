// Decompiled with JetBrains decompiler
// Type: ClubBalanceTracker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubBalanceTracker
{
  public short ClubId;
  public double Balance;
  public double StartBalance;
  public double StartBalanceWithSeasonTickets;
  public int NumPlayers;
  public double SquadValue;
  public double Top15Value;
  public int NumLoanedOutPlayers;
  public double LoanedOutPlayerValue;

  public List<BalanceSheet> BalanceSheets { get; set; } = new List<BalanceSheet>();

  public Club Club => Game.clubData(this.ClubId);

  public double TotalIncome()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.CalculateTotalIncome())).Sum();
  }

  public double TotalExpenditure()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.CalculateTotalOutgoings())).Sum();
  }

  public double TotalPlayerWages()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.PlayerWages)).Sum();
  }

  public double TotalSeasonTicketReceipts()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.SeasonTicketReceipts)).Sum();
  }

  public double TotalTVRevenue()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.TVRevenue)).Sum();
  }

  public double TotalSponsor()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.Sponsor)).Sum();
  }

  public double TotalMerchandise()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.Merchandise)).Sum();
  }

  public double TotalHospitality()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.Hospitality)).Sum();
  }

  public double TotalGateReceipts()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.GateReceipts)).Sum();
  }

  public double TotalCashInjection()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.CashInjection)).Sum();
  }

  public double TotalPrizeMoney()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.PrizeMoney)).Sum();
  }

  public double TotalOtherIncome()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.OtherIncome)).Sum();
  }

  public double TotalGroundMaintenance()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.GroundMaintenance)).Sum();
  }

  public double TotalOtherOutgoings()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.OtherOutgoings)).Sum();
  }

  public double TotalStaffWages()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.StaffWages)).Sum();
  }

  public double TotalTrainingGround()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.TrainingGround)).Sum();
  }

  public double TotalYouthAcademy()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.YouthAcademy)).Sum();
  }

  public double TotalAdministration()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.Administration)).Sum();
  }

  public double TotalOverheads()
  {
    return this.BalanceSheets.Select<BalanceSheet, double>((Func<BalanceSheet, double>) (x => x.Overheads)).Sum();
  }
}
