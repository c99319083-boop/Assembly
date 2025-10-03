// Decompiled with JetBrains decompiler
// Type: FinanceProjectionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class FinanceProjectionsScreen : MonoBehaviour
{
  private List<BalanceSheet> allValues = new List<BalanceSheet>();

  public FinanceReport FinanceReport { get; set; }

  public void DrawScreen(FinanceReport financeReport)
  {
    this.FinanceReport = financeReport;
    this.allValues = financeReport.FullSeasonBalanceSheet;
    this.TranslateProjectionHeaders();
  }

  private void TranslateProjectionHeaders()
  {
    this.transform.Find("ContentHeader/Finances/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("finances").ToUpper();
    this.transform.Find("ContentHeader/Profit/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("income").ToUpper();
    this.transform.Find("ContentHeader/Loss/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("expenditure").ToUpper();
    this.transform.Find("ContentHeader/Blank/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("total").ToUpper();
    this.transform.Find("Ticket/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("ticket-revenue");
    this.transform.Find("Commercial/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("commercial");
    this.transform.Find("PrizeMoney/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("prize-money");
    this.transform.Find("CashInjection/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("cash-injection");
    this.transform.Find("Wages/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("player-wages");
    this.transform.Find("Facilities/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("facilities");
    this.transform.Find("Admin/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("administration");
    this.transform.Find("Transfers/Title/ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText("transfers");
    this.transform.Find("Total/Title/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Translation.GetText("total").ToUpper();
    this.DrawPredictionBreakdown();
  }

  private void DrawPredictionBreakdown() => this.DrawBreakdownBox(this.CalcTotals());

  private BalanceSheet CalcTotals()
  {
    BalanceSheet balanceSheet = new BalanceSheet();
    int index = 0;
    balanceSheet.Administration += this.allValues[index].Administration;
    balanceSheet.CashInjection += this.allValues[index].CashInjection;
    balanceSheet.GateReceipts += this.allValues[index].GateReceipts;
    balanceSheet.GroundMaintenance += this.allValues[index].GroundMaintenance;
    balanceSheet.Hospitality += this.allValues[index].Hospitality;
    balanceSheet.Merchandise += this.allValues[index].Merchandise;
    balanceSheet.OtherIncome += this.allValues[index].OtherIncome;
    balanceSheet.OtherOutgoings += this.allValues[index].OtherOutgoings;
    balanceSheet.Overheads += this.allValues[index].Overheads;
    balanceSheet.PlayerWages += this.allValues[index].PlayerWages;
    balanceSheet.PrizeMoney += this.allValues[index].PrizeMoney;
    balanceSheet.SeasonTicketReceipts += this.allValues[index].SeasonTicketReceipts;
    balanceSheet.Sponsor += this.allValues[index].Sponsor;
    balanceSheet.StaffWages += this.allValues[index].StaffWages;
    balanceSheet.TrainingGround += this.allValues[index].TrainingGround;
    balanceSheet.TransfersIn += this.allValues[index].TransfersIn;
    balanceSheet.TransfersOut += this.allValues[index].TransfersOut;
    balanceSheet.TVRevenue += this.allValues[index].TVRevenue;
    balanceSheet.YouthAcademy += this.allValues[index].YouthAcademy;
    foreach (Competition continentalCompetition in this.FinanceReport.PrizeMoneyDetail.ContinentalCompetitions)
    {
      if (continentalCompetition.ClubIDs.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID != CompetitionID.ClubWorldCup && continentalCompetition.ID != CompetitionID.UefaSuperCup)
        balanceSheet.PrizeMoney += Economy.GetTotalContCompWinnings(continentalCompetition.ID) / 2.0;
    }
    return balanceSheet;
  }

  private void DrawBreakdownBox(BalanceSheet balanceSheet)
  {
    this.transform.Find("Ticket/Income/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.SeasonTicketReceipts + balanceSheet.GateReceipts);
    this.transform.Find("Commercial/Income/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.TVRevenue + balanceSheet.Merchandise + balanceSheet.Hospitality + balanceSheet.Sponsor);
    this.transform.Find("PrizeMoney/Income/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.PrizeMoney);
    this.transform.Find("CashInjection/Income/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.CashInjection);
    this.transform.Find("Wages/Outgoings/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.PlayerWages);
    this.transform.Find("Facilities/Outgoings/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.GroundMaintenance + balanceSheet.TrainingGround + balanceSheet.YouthAcademy + balanceSheet.OtherOutgoings);
    this.transform.Find("Admin/Outgoings/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.Administration + balanceSheet.StaffWages + balanceSheet.Overheads);
    this.transform.Find("Transfers/Income/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.TransfersIn);
    this.transform.Find("Transfers/Outgoings/ContentTextGray").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(balanceSheet.TransfersOut);
    double totalIncome = balanceSheet.CalculateTotalIncome();
    double totalOutgoings = balanceSheet.CalculateTotalOutgoings();
    double num = totalIncome - totalOutgoings;
    this.transform.Find("Total/Income/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(totalIncome);
    this.transform.Find("Total/Outgoings/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(totalOutgoings);
    this.transform.Find("Total/Outgoings (1)/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(num);
    this.transform.Find("Total/Outgoings (1)/ContentTextBlue").GetComponent<TextMeshProUGUI>().color = (Color) (num > 0.0 ? Constants.attributeGreenColour : Constants.attributeRedColour);
  }
}
