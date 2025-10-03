// Decompiled with JetBrains decompiler
// Type: FinanceReport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class FinanceReport
{
  public static FinanceReport StoredFinanceReport { get; set; }

  internal string SeasonHeader { get; set; }

  internal Season Season { get; set; }

  internal IncomeDetail IncomeDetail { get; } = new IncomeDetail();

  internal OutgoingsDetail OutgoingsDetail { get; } = new OutgoingsDetail();

  internal double SeasonTotal
  {
    get => this.IncomeDetail.SeasonIncome - this.OutgoingsDetail.SeasonOutgoings;
  }

  internal List<BalanceSheet> FullSeasonBalanceSheet { get; }

  internal BalanceSheet LatestSheet { get; }

  internal ClubZoneDetail ClubZoneDetail { get; set; } = new ClubZoneDetail();

  internal SponsorDetail SponsorDetail { get; set; } = new SponsorDetail();

  internal PrizeMoneyDetail PrizeMoneyDetail { get; set; } = new PrizeMoneyDetail();

  public FinanceReport(Season season = null)
  {
    this.Season = season ?? Game.instance.g_season;
    this.SeasonHeader = this.AssignReportSeasonDate(this.Season.SeasonID);
    this.FullSeasonBalanceSheet = Economy.GetFullSeasonBalanceSheets();
    this.LatestSheet = Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[Game.instance.managedClub[Game.instance.g_currUser].CurrentBalanceSheet];
    this.PopulateIncomeDetails();
    this.PopulateOutgoingDetails();
    this.ClubZoneDetail.Populate(Game.CurrentUserClubData, this.SponsorDetail.CurrentSponsor);
    this.PopulatePrizeMoneyDetails();
  }

  private void PopulateIncomeDetails()
  {
    for (int index = 0; index < Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet.Count; ++index)
    {
      this.IncomeDetail.SeasonTickets += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].SeasonTicketReceipts;
      this.IncomeDetail.GateReceipts += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].GateReceipts;
      this.IncomeDetail.TvRevenue += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].TVRevenue;
      this.IncomeDetail.Sponsors += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].Sponsor;
      this.IncomeDetail.Merch += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].Merchandise + Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].Hospitality;
      this.IncomeDetail.Transfers += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].TransfersIn;
      this.IncomeDetail.CashInj += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].CashInjection;
      this.IncomeDetail.Prize += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].PrizeMoney;
      this.IncomeDetail.Other += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].OtherIncome;
    }
    this.IncomeDetail.AssignWeeklyIncome(this.LatestSheet);
    this.IncomeDetail.AssignSeasonIncome();
  }

  private void PopulateOutgoingDetails()
  {
    for (int index = 0; index < Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet.Count; ++index)
    {
      this.OutgoingsDetail.PlayerWages += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].PlayerWages;
      this.OutgoingsDetail.StaffWages += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].StaffWages;
      this.OutgoingsDetail.Grounds += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].GroundMaintenance;
      this.OutgoingsDetail.Training += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].TrainingGround;
      this.OutgoingsDetail.Youth += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].YouthAcademy;
      this.OutgoingsDetail.Transfers += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].TransfersOut;
      this.OutgoingsDetail.Admin += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].Administration;
      this.OutgoingsDetail.Overhead += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].Overheads;
      this.OutgoingsDetail.Other += Game.instance.managedClub[Game.instance.g_currUser].BalanceSheet[index].OtherOutgoings;
    }
    this.OutgoingsDetail.AssignWeeklyOutgoings(this.LatestSheet);
    this.OutgoingsDetail.AssignSeasonOutgoings();
  }

  private void PopulatePrizeMoneyDetails()
  {
    this.PopulateLeagueBox();
    this.PopulateDomesticCupBox();
    this.PopulateContinentalCupBox();
  }

  private void PopulateLeagueBox()
  {
    this.PrizeMoneyDetail.LeagueBox.LeagueID = Club.GetLeagueDataId(Game.GetCurrentUserClubID());
    this.PrizeMoneyDetail.LeagueBox.League = LeagueList.GetLeagueFromSeason(this.PrizeMoneyDetail.LeagueBox.LeagueID);
    this.PrizeMoneyDetail.LeagueBox.CurrentPos = this.PrizeMoneyDetail.LeagueBox.League.LeaguePositionOfClub(Game.GetCurrentUserClubID());
    this.PrizeMoneyDetail.LeagueBox.WinPrize = Economy.AwardPrizeMoney4League(1, false);
    this.PrizeMoneyDetail.LeagueBox.CurrentPrize = Economy.AwardPrizeMoney4League(this.PrizeMoneyDetail.LeagueBox.CurrentPos, false);
  }

  private void PopulateDomesticCupBox()
  {
    this.PrizeMoneyDetail.DomesticCupBox.PrizeMoney = Game.instance.CurrentManagedClub.DomesticCupPrizeMoney;
    this.GetUserCupInfo();
  }

  private void GetUserCupInfo()
  {
    foreach (Cup cup in this.Season.Cups)
    {
      if (cup.AssocID == Game.CurrentUserClubAssociationID && cup.InCup.Contains(Game.GetCurrentUserClubID()))
      {
        this.PrizeMoneyDetail.DomesticCupBox.CupsInfo.Add(new CupInfo()
        {
          CupID = cup.CupDataID,
          CupName = CupData.GetName(cup.CupDataID).ToUpper(),
          CupRound = cup.GetRoundName((int) cup.CurrentRound),
          CupImage = TrophyImageController.GetInstance().GetCupTrophyImage(cup),
          Total = Economy.GetTotalWinningsForCup(cup)
        });
        break;
      }
    }
  }

  private void PopulateContinentalCupBox()
  {
    this.PrizeMoneyDetail.ContinentalCompetitions = Game.instance.g_competitions.Values.ToList<Competition>();
    this.PrizeMoneyDetail.ContinentalPrizeMoney = Game.instance.CurrentManagedClub.ContinentalCupPrizeMoney;
  }

  private string AssignReportSeasonDate(string seasonID)
  {
    int startYear = Season.GetStartYear(seasonID);
    int endYear = Season.GetEndYear(seasonID);
    return endYear == startYear ? $"{startYear}" : $"{startYear}/{endYear.ToString().Substring(2, 2)}";
  }

  public static BalanceSheet GetBalanceSheet(FinanceReport financeReport)
  {
    List<BalanceSheet> seasonBalanceSheet = financeReport.FullSeasonBalanceSheet;
    int index = 0;
    BalanceSheet balanceSheet = new BalanceSheet();
    balanceSheet.Administration += seasonBalanceSheet[index].Administration;
    balanceSheet.CashInjection += seasonBalanceSheet[index].CashInjection;
    balanceSheet.GateReceipts += seasonBalanceSheet[index].GateReceipts;
    balanceSheet.GroundMaintenance += seasonBalanceSheet[index].GroundMaintenance;
    balanceSheet.Hospitality += seasonBalanceSheet[index].Hospitality;
    balanceSheet.Merchandise += seasonBalanceSheet[index].Merchandise;
    balanceSheet.OtherIncome += seasonBalanceSheet[index].OtherIncome;
    balanceSheet.OtherOutgoings += seasonBalanceSheet[index].OtherOutgoings;
    balanceSheet.Overheads += seasonBalanceSheet[index].Overheads;
    balanceSheet.PlayerWages += seasonBalanceSheet[index].PlayerWages;
    balanceSheet.PrizeMoney += seasonBalanceSheet[index].PrizeMoney;
    balanceSheet.SeasonTicketReceipts += seasonBalanceSheet[index].SeasonTicketReceipts;
    balanceSheet.Sponsor += seasonBalanceSheet[index].Sponsor;
    balanceSheet.StaffWages += seasonBalanceSheet[index].StaffWages;
    balanceSheet.TrainingGround += seasonBalanceSheet[index].TrainingGround;
    balanceSheet.TransfersIn += seasonBalanceSheet[index].TransfersIn;
    balanceSheet.TransfersOut += seasonBalanceSheet[index].TransfersOut;
    balanceSheet.TVRevenue += seasonBalanceSheet[index].TVRevenue;
    balanceSheet.YouthAcademy += seasonBalanceSheet[index].YouthAcademy;
    foreach (Competition continentalCompetition in financeReport.PrizeMoneyDetail.ContinentalCompetitions)
    {
      if (continentalCompetition.ClubIDs.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.IsClubMode)
        balanceSheet.PrizeMoney += Economy.GetTotalContCompWinnings(continentalCompetition.ID) / 2.0;
    }
    return balanceSheet;
  }
}
