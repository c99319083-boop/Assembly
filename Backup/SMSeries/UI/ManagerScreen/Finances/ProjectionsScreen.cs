// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.ProjectionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class ProjectionsScreen : MonoBehaviour
{
  [SerializeField]
  private ProjectionsRow ticketRevenue;
  [SerializeField]
  private ProjectionsRow commercial;
  [SerializeField]
  private ProjectionsRow prizeMoney;
  [SerializeField]
  private ProjectionsRow cashInjection;
  [SerializeField]
  private ProjectionsRow playerWages;
  [SerializeField]
  private ProjectionsRow facilities;
  [SerializeField]
  private ProjectionsRow administration;
  [SerializeField]
  private ProjectionsRow transfers;
  [SerializeField]
  private ProjectionsRow total;

  public void Populate(BalanceSheet balanceSheet)
  {
    this.ticketRevenue.Populate(balanceSheet.SeasonTicketReceipts + balanceSheet.GateReceipts, 0.0, 0.0);
    this.commercial.Populate(balanceSheet.TVRevenue + balanceSheet.Merchandise + balanceSheet.Hospitality + balanceSheet.Sponsor, 0.0, 0.0);
    this.prizeMoney.Populate(balanceSheet.PrizeMoney, 0.0, 0.0);
    this.cashInjection.Populate(balanceSheet.CashInjection, 0.0, 0.0);
    this.playerWages.Populate(0.0, balanceSheet.PlayerWages, 0.0);
    this.facilities.Populate(0.0, balanceSheet.GroundMaintenance + balanceSheet.TrainingGround + balanceSheet.YouthAcademy + balanceSheet.OtherOutgoings, 0.0);
    this.administration.Populate(0.0, balanceSheet.Administration + balanceSheet.StaffWages + balanceSheet.Overheads, 0.0);
    this.transfers.Populate(balanceSheet.TransfersIn, balanceSheet.TransfersOut, 0.0);
    double totalIncome = balanceSheet.CalculateTotalIncome();
    double totalOutgoings = balanceSheet.CalculateTotalOutgoings();
    double total = totalIncome - totalOutgoings;
    this.total.Populate(totalIncome, totalOutgoings, total);
  }
}
