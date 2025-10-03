// Decompiled with JetBrains decompiler
// Type: ManagedClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class ManagedClub
{
  private const double IncomeTaxCap = 1500000.0;
  private const int IncomeTaxRate = 10;
  public static System.Action OnManageNewClub;
  public static Action<Sponsor> OnSignSponsor;
  public static System.Action OnPlayerAddedToShortList;
  public static Action<int> OnPlayerRemovedFromShortList;
  public static Action<PlayerData> OnPlayerAdded;
  public static Action<PlayerData> OnPlayerRemoved;
  public static System.Action OnCashBalanceChanged;
  private double balance;
  private TeamCohesion teamCohesion;

  public static void CashBalanceChanged()
  {
    System.Action cashBalanceChanged = ManagedClub.OnCashBalanceChanged;
    if (cashBalanceChanged == null)
      return;
    cashBalanceChanged();
  }

  public short ClubID { get; set; } = -1;

  public Club Club => Game.clubData(this.ClubID);

  public CountryAssociationID AssociationID { get; set; }

  public Association Association => Game.instance.g_association[this.AssociationID];

  public double StartBalance { get; set; }

  public double Balance
  {
    get => this.balance;
    set
    {
      this.balance = value;
      System.Action cashBalanceChanged = ManagedClub.OnCashBalanceChanged;
      if (cashBalanceChanged == null)
        return;
      cashBalanceChanged();
    }
  }

  public Dictionary<int, double> BalanceLog { get; set; } = new Dictionary<int, double>();

  public List<global::BalanceSheet> BalanceSheet { get; set; } = new List<global::BalanceSheet>();

  public int CurrentBalanceSheet { get; set; }

  public int TicketPrice { get; set; }

  public int TvMoney { get; set; }

  public int Attendance { get; set; }

  public byte expectedLeaguePos { get; set; }

  public List<Sponsor> AvailableSponsors { get; set; } = new List<Sponsor>();

  public Sponsor CurrentSponsor { get; set; } = new Sponsor();

  public DateTime DateSponsorTaken { get; set; }

  public DateTime NextSponsorPayment { get; set; }

  public Dictionary<CompetitionID, int> ContinentalCupPrizeMoney { get; set; } = new Dictionary<CompetitionID, int>();

  public Dictionary<CompetitionID, int> DomesticCupPrizeMoney { get; set; } = new Dictionary<CompetitionID, int>();

  public bool sacked { get; set; }

  public bool ScoutKeepersWarned { get; set; }

  public bool ScoutDefendersWarned { get; set; }

  public bool ScoutMidfieldersWarned { get; set; }

  public bool ScoutForwardsWarned { get; set; }

  public DateTime LatestFirstFixtureDate { get; set; }

  public DateTime LatestFixturePlayedDate { get; set; }

  public cTactics currentTactics { get; set; } = new cTactics(inst: new cTactics.Instructions());

  public TeamCohesion TeamCohesion
  {
    get => this.teamCohesion ?? (this.teamCohesion = new TeamCohesion(this.currentTactics));
  }

  public Dictionary<int, PlayerStatusInfo> PlayerStatus { get; set; } = new Dictionary<int, PlayerStatusInfo>();

  public Dictionary<int, global::PlayerShortlist> PlayerShortlist { get; set; } = new Dictionary<int, global::PlayerShortlist>();

  public MatchdayType MatchdayType { get; set; } = MatchdayType.Full3D;

  public int MessageCounter { get; set; }

  public List<Message> messages { get; set; } = new List<Message>();

  public List<Message> newsMessages { get; set; } = new List<Message>();

  public int SponsorSeasonID { get; set; }

  public int PlayerOfTheYearId { get; set; } = -1;

  public PlayerPerformanceManager PerformanceManager { get; set; } = new PlayerPerformanceManager();

  public CreatedClubData CacData { get; set; } = new CreatedClubData();

  public LoanToBuyDeadlineManager LoanToBuyDeadlineManager { get; } = new LoanToBuyDeadlineManager();

  public bool AssignedInitialTactics { get; set; }

  public List<int> PlayersLoanedOutOnTakeover { get; set; } = new List<int>();

  public void Init(short clubID, PlayerSquad playerSquad = null, bool takeover = false)
  {
    Club club = Game.instance.g_ClubData[(int) clubID];
    PlayerPrefs.DeleteKey("spotlightseed");
    PlayerPrefs.DeleteKey("spotlightseedYouth");
    if (clubID == (short) -1)
    {
      this.ClubID = (short) -1;
      this.AssociationID = CountryAssociationID.NoAssociation;
      this.Balance = 0.0;
      this.StartBalance = 0.0;
      this.PlayerStatus = new Dictionary<int, PlayerStatusInfo>();
    }
    else
    {
      if (playerSquad == null)
        playerSquad = club.squad;
      this.ClubID = clubID;
      this.AssociationID = club.AssociationId;
      this.PlayerStatus = new Dictionary<int, PlayerStatusInfo>();
      for (int key = 0; key < playerSquad.Count; ++key)
      {
        PlayerData playerData = playerSquad[key];
        PlayerStatusInfo.Init(this.PlayerStatus, playerData, (byte) (key + 1), false);
        playerData.Contract.Wage = (int) ValueModifierController.ApplyModifier(ModifierType.WageNegotiator, (double) playerData.Contract.Wage);
      }
      SortableClubPlayerList sortableListStatic = playerSquad.GetPlayersAsSortableListStatic();
      sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingDesc));
      for (int key = 0; key < sortableListStatic.Count; ++key)
      {
        if (key < 25)
          this.PlayerStatus[sortableListStatic[key].Id].firstTeam = true;
      }
      this.currentTactics.inst.formationid = TacticsController.GetInstance().GetValidFormation(club.TeamFormation);
      foreach (int loanedOutPlayerId in club.squad.LoanedOutPlayerIds)
        this.PlayersLoanedOutOnTakeover.Add(loanedOutPlayerId);
      club.RefreshAfterSquadChange();
      Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClubId].squad.HealthCheck();
      this.PlayerOfTheYearId = -1;
      this.PerformanceManager.Reset();
      this.LoanToBuyDeadlineManager.Reset();
      Team team = Game.instance.g_tm[0];
      team.teamID = clubID;
      team.TeamType = 0;
      team.aim = 1;
      team.PickClubTeam(club, (int) this.currentTactics.inst.formationid, 0, eCompetitionType.None, CompetitionID.None, true, true);
      Team.PickClubTactics(team, 0, false, 0);
      TacticsController.Instance = (TacticsController) null;
      TacticsController.ResetTacticsController();
      this.AssignedInitialTactics = false;
      for (int index = 0; index < 18; ++index)
        this.currentTactics.lineUp[index] = team.lineup[index];
      for (int index = 0; index < 11; ++index)
      {
        this.currentTactics.inst.plyrinst[index] = 0;
        this.currentTactics.inst.playerRoles[index] = new cTactics.TacticsRole(0);
      }
      cTactics currentTactics = this.currentTactics;
      this.teamCohesion = new TeamCohesion(this.currentTactics);
      currentTactics.inst.tacklingstyle.value = team.tacklingstyle;
      currentTactics.inst.mentality.value = team.mentality;
      currentTactics.inst.passingstyleid.value = team.passingstyleid;
      currentTactics.inst.attackingstyle.value = team.attackingstyle;
      currentTactics.inst.tempoid.value = team.tempoid;
      currentTactics.inst.pressingid.value = team.pressingid;
      currentTactics.inst.counterattack = team.counterattack;
      currentTactics.inst.menbehindball = team.menbehindball;
      currentTactics.inst.tightmarking = team.tightmarking;
      currentTactics.inst.playoffside = team.playoffside;
      currentTactics.inst.useplaymaker = team.useplaymaker;
      currentTactics.inst.usetargetman = team.usetargetman;
      currentTactics.inst.captain.value = team.captain;
      currentTactics.inst.penaltytaker.value = team.penaltytaker;
      currentTactics.inst.deadballtakerleft.value = team.deadballtakerleft;
      currentTactics.inst.deadballtakerright.value = team.deadballtakerleft;
      currentTactics.inst.cornertakerleft.value = team.cornertakerleft;
      currentTactics.inst.cornertakerright.value = team.cornertakerleft;
      currentTactics.inst.captainid = this.currentTactics.lineUp[(int) this.currentTactics.inst.captain.value];
      currentTactics.inst.penaltytakerid = currentTactics.lineUp[(int) currentTactics.inst.penaltytaker.value];
      currentTactics.inst.deadballtakerleftid = currentTactics.lineUp[(int) currentTactics.inst.deadballtakerleft.value];
      currentTactics.inst.deadballtakerrightid = currentTactics.lineUp[(int) currentTactics.inst.deadballtakerright.value];
      currentTactics.inst.cornertakerleftid = currentTactics.lineUp[(int) currentTactics.inst.cornertakerleft.value];
      currentTactics.inst.cornertakerrightid = currentTactics.lineUp[(int) currentTactics.inst.cornertakerright.value];
      currentTactics.inst.width.value = team.width;
      currentTactics.inst.creativity.value = team.creativity;
      currentTactics.inst.backline.value = team.backline;
      currentTactics.inst.attforwards.value = team.attforwards;
      currentTactics.inst.attmidfielders.value = team.attmidfielders;
      currentTactics.inst.attwingers.value = team.attwingers;
      currentTactics.inst.attbuildupplay.value = team.attbuildUpPlay;
      currentTactics.inst.workrateid.value = team.workrate;
      currentTactics.inst.timewasting.value = team.timeWasting;
      currentTactics.inst.sweeperKeeper = team.sweeperKeeper;
      currentTactics.inst.formationFluidityid.value = team.formationFluidity;
      this.BalanceSheet.Clear();
      this.BalanceSheet.Add(new global::BalanceSheet());
      this.CurrentBalanceSheet = 0;
      this.BalanceSheet[0].Date = Game.instance.CurrentDate;
      this.BalanceSheet[0].SeasonTicketReceipts = Game.CurrentUserClub.BalanceSheet[0].SeasonTicketReceipts;
      this.BalanceLog.Clear();
      this.TicketPrice = Economy.CalcClubTicketPrice(club);
      this.Attendance = Economy.CalcClubAttendance(club);
      this.TvMoney = Economy.CalcWeeklyTvMoney(club);
      this.StartBalance = (double) Economy.CalcStartBalance(club);
      this.Balance = this.StartBalance;
      this.expectedLeaguePos = (byte) ClubAmbition.GetExpectedLeaguePosition(clubID);
      Game.instance.g_matchday_nextfix = (Fixture) null;
      Game.instance.Matchday.FlowPosition = FlowPosition.Off;
      if (takeover)
      {
        this.CreatePlayerContractWarnings();
        MessageManager.NewAppointment(this.ClubID, (int) this.Balance);
        List<LoanReturn> loanReturnList = TransfersController.instance.LoanManager.ReturnManager.LoanedOutByClub((int) this.ClubID);
        if (loanReturnList.Count<LoanReturn>() > 0)
          MessageManager.LoanedOutPlayers(loanReturnList);
        this.Balance = Math.Max(this.Balance, 0.0);
      }
      System.Action onManageNewClub = ManagedClub.OnManageNewClub;
      if (onManageNewClub == null)
        return;
      onManageNewClub();
    }
  }

  internal void RemoveTransferRejectionMessagesForPlayer(PlayerData playerData)
  {
    for (int index = this.newsMessages.Count - 1; index >= 0; --index)
    {
      Message newsMessage = this.newsMessages[index];
      if (newsMessage.TemplateID == MessageId.Unmanaged_Transfer_Bid_Rejected && playerData.Id == newsMessage.Player.PlayerId)
        this.newsMessages.RemoveAt(index);
    }
  }

  public void NewSeason()
  {
    if (this.ClubID == (short) -1)
      return;
    this.CreatePlayerContractWarnings();
    Club currentUserClubData = Game.CurrentUserClubData;
    CountryAssociationID associationId = currentUserClubData.AssociationId;
    this.expectedLeaguePos = (byte) ClubAmbition.GetExpectedLeaguePosition(this.ClubID);
    this.TicketPrice = Economy.CalcClubTicketPrice(currentUserClubData);
    this.Attendance = Economy.CalcClubAttendance(currentUserClubData);
    this.TvMoney = Economy.CalcWeeklyTvMoney(currentUserClubData);
    this.StartBalance = this.Balance;
    int currentBalanceSheet = this.CurrentBalanceSheet;
    this.CurrentBalanceSheet = 0;
    this.BalanceSheet = new List<global::BalanceSheet>();
    this.BalanceSheet.Add(new global::BalanceSheet());
    this.BalanceLog = new Dictionary<int, double>();
    int amount = Economy.CalcSeasonTicketSales(currentUserClubData);
    this.BalanceSheet[this.CurrentBalanceSheet].SeasonTicketReceipts = (double) amount;
    this.Balance += this.BalanceSheet[this.CurrentBalanceSheet].SeasonTicketReceipts;
    this.BalanceSheet[this.CurrentBalanceSheet].Date = Game.instance.CurrentDate;
    AnalyticsController.TrackCashInEvent("SeasonTickets", (double) amount);
    if (!Game.instance.g_association.ContainsKey(associationId))
      return;
    List<Cup> cups = Game.instance.g_season.Cups;
    int count1 = cups.Count;
    for (int index1 = 0; index1 < count1; ++index1)
    {
      Cup cup = cups[index1];
      if (cup != null && cup.AssocID == associationId && cup.InCup.IndexOf(this.ClubID) != -1)
      {
        List<Fixture> fixture = cup.Turn[(int) cup.CurrentRound].Fixture;
        bool flag = false;
        int count2 = fixture.Count;
        for (int index2 = 0; index2 < count2; ++index2)
        {
          int num = -1;
          if ((int) fixture[index2].HomeTeamID == (int) this.ClubID)
            num = 0;
          else if ((int) fixture[index2].AwayTeamID == (int) this.ClubID)
            num = 1;
          if (num != -1)
          {
            flag = true;
            MessageManager.CupDrawn(fixture[index2], cup);
            break;
          }
        }
        if (!flag)
          MessageManager.CupByeRecieved(cup);
      }
    }
  }

  internal void WeeklyBalanceSheetUpdate()
  {
    global::BalanceSheet lastWeek;
    if (this.BalanceSheet == null || this.BalanceSheet.Count <= 0)
    {
      lastWeek = (global::BalanceSheet) null;
    }
    else
    {
      List<global::BalanceSheet> balanceSheet = this.BalanceSheet;
      lastWeek = balanceSheet[balanceSheet.Count - 1];
    }
    global::BalanceSheet weeklyBalance = this.CalculateWeeklyBalance(Game.CurrentUserClubData, this.BalanceSheet, lastWeek);
    this.BalanceSheet.Add(weeklyBalance);
    double totalOutgoings = weeklyBalance.CalculateTotalOutgoings();
    this.Balance -= totalOutgoings;
    AnalyticsController.LogCashOutEvent(totalOutgoings, "weeklyExpenses");
    double totalIncome = weeklyBalance.CalculateTotalIncome();
    this.Balance += totalIncome;
    AnalyticsController.TrackCashInEvent("WeeklyBalanceUpdate", totalIncome);
    ++this.CurrentBalanceSheet;
    this.CheckSponsorContract();
  }

  internal global::BalanceSheet CalculateWeeklyBalance(
    Club clubData,
    List<global::BalanceSheet> yearsFinances,
    global::BalanceSheet lastWeek = null)
  {
    bool fixturesRemain = FixtureListHelpers.GetNextFixtureForTeam(clubData.ID) != null;
    global::BalanceSheet weeklyBalanceSheet = this.GenerateWeeklyBalanceSheet(clubData, fixturesRemain);
    if (fixturesRemain && lastWeek != null)
    {
      double incomeTax = this.CalculateIncomeTax(yearsFinances, lastWeek);
      if (incomeTax > 0.0)
        weeklyBalanceSheet.Administration += incomeTax;
    }
    return weeklyBalanceSheet;
  }

  internal global::BalanceSheet GenerateWeeklyBalanceSheet(Club clubData, bool fixturesRemain)
  {
    int wages = clubData.Wages;
    double num1 = (double) (Game.instance.Random.GetRand() % 3) * 0.01;
    global::BalanceSheet weeklyBalanceSheet = new global::BalanceSheet()
    {
      Date = Game.instance.CurrentDate,
      PlayerWages = (double) wages,
      StaffWages = (double) (wages / 3),
      TrainingGround = (double) wages * (0.01 + num1),
      YouthAcademy = (double) wages * (0.02 + num1),
      Administration = (double) wages * (0.005 + num1),
      Overheads = (double) wages * (0.003 + num1)
    };
    double num2 = (double) (Game.instance.Random.GetRand() % 5) * 0.01 - 0.02;
    float num3 = Economy.CalcClubTicketPricePrecise(clubData);
    int attendance = clubData.Attendance;
    double num4 = ValueModifierController.ApplyModifier(ModifierType.Merchandise, (double) attendance * (double) num3 * (0.15 + num2) * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 30)));
    weeklyBalanceSheet.Merchandise += num4 / 100.0 * (double) FinanceConfig.MerchSplit;
    weeklyBalanceSheet.Hospitality += num4 / 100.0 * (double) FinanceConfig.HospitalitySplit;
    if (fixturesRemain)
      weeklyBalanceSheet.OtherIncome += (double) attendance * (double) num3 * (0.06 + num2);
    else
      weeklyBalanceSheet.TVRevenue += (double) Economy.CalcWeeklyTvMoney(clubData);
    return weeklyBalanceSheet;
  }

  private double CalculateIncomeTax(List<global::BalanceSheet> finances, global::BalanceSheet lastWeek)
  {
    double num = 0.0;
    double incomeTax = 0.0;
    foreach (global::BalanceSheet finance in finances)
      num += finance.GateReceipts + finance.Merchandise + finance.OtherIncome + finance.PrizeMoney + finance.SeasonTicketReceipts + finance.Sponsor + finance.TransfersIn + finance.TVRevenue;
    if (num > 1500000.0)
      incomeTax = lastWeek.CalculateTotalIncome() / 10.0;
    return incomeTax;
  }

  internal void UpdateContCupBalanceSheet(int prizeMoney, CompetitionID compid)
  {
    if (this.ContinentalCupPrizeMoney.ContainsKey(compid))
      this.ContinentalCupPrizeMoney[compid] += prizeMoney;
    else
      this.ContinentalCupPrizeMoney.Add(compid, prizeMoney);
  }

  internal void UpdateDomCupBalanceSheet(int prizeMoney, CompetitionID compid)
  {
    if (this.DomesticCupPrizeMoney.ContainsKey(compid))
      this.DomesticCupPrizeMoney[compid] += prizeMoney;
    else
      this.DomesticCupPrizeMoney.Add(compid, prizeMoney);
  }

  internal void CheckSponsorContract()
  {
    if (!(Game.instance.CurrentDate >= this.DateSponsorTaken.AddYears(this.CurrentSponsor.Seasons)))
      return;
    this.CurrentSponsor = new Sponsor();
  }

  public void SignSponsor(Sponsor sponsor)
  {
    this.CurrentSponsor = sponsor;
    this.DateSponsorTaken = Game.instance.CurrentDate;
    this.PaySponsorMoney();
    this.SendSignSponsorMessage();
    EventManager.Instance.Trigger<OnSignSponsorEvent>(new OnSignSponsorEvent(sponsor));
    Action<Sponsor> onSignSponsor = ManagedClub.OnSignSponsor;
    if (onSignSponsor == null)
      return;
    onSignSponsor(sponsor);
  }

  internal bool ShouldPaySponsorMoney()
  {
    return this.CurrentSponsor.ID != 0 && Game.instance.CurrentDate >= this.NextSponsorPayment;
  }

  public void IncreaseBalance(string source, double cashAmount)
  {
    this.Balance += cashAmount;
    this.BalanceSheet[this.CurrentBalanceSheet].CashInjection += cashAmount;
    AnalyticsController.TrackCashInEvent(source, cashAmount);
    Save.SaveData();
  }

  public void PaySponsorMoney()
  {
    switch (this.CurrentSponsor.PayFrequency)
    {
      case Sponsor.PaymentFrequency.Weekly:
        this.BalanceSheet[this.CurrentBalanceSheet].Sponsor += (double) this.GetWeeklySponsorMoney();
        this.Balance += (double) this.GetWeeklySponsorMoney();
        AnalyticsController.TrackCashInEvent("WeeklySponsor", (double) this.GetWeeklySponsorMoney());
        this.NextSponsorPayment = Game.instance.CurrentDate.AddDays(7.0);
        break;
      case Sponsor.PaymentFrequency.Monthly:
        this.BalanceSheet[this.CurrentBalanceSheet].Sponsor += (double) this.GetMonthlySponsorMoney();
        this.Balance += (double) this.GetMonthlySponsorMoney();
        AnalyticsController.TrackCashInEvent("MonthlySponsor", (double) this.GetMonthlySponsorMoney());
        this.NextSponsorPayment = Game.instance.CurrentDate.AddMonths(1);
        break;
      case Sponsor.PaymentFrequency.Annual:
        this.BalanceSheet[this.CurrentBalanceSheet].Sponsor += (double) this.GetAnnualSponsorMoney();
        this.Balance += (double) this.GetAnnualSponsorMoney();
        AnalyticsController.TrackCashInEvent("AnnualSponsor", (double) this.GetAnnualSponsorMoney());
        this.NextSponsorPayment = Game.instance.CurrentDate.AddYears(1);
        break;
    }
  }

  public int GetAnnualSponsorMoney() => this.CurrentSponsor.GetPerSeasonAmount();

  public int GetMonthlySponsorMoney() => this.CurrentSponsor.GetPerSeasonAmount() / 12;

  public int GetWeeklySponsorMoney() => this.CurrentSponsor.GetPerSeasonAmount() / 52;

  private global::BalanceSheet currentBalanceSheet()
  {
    if (this.BalanceSheet.Count >= this.CurrentBalanceSheet)
      return this.BalanceSheet[this.CurrentBalanceSheet];
    List<global::BalanceSheet> balanceSheet = this.BalanceSheet;
    return balanceSheet[balanceSheet.Count - 1];
  }

  public void SetUpgradedStadiumValues()
  {
    StadiumPiece constructionPiece = Game.instance.CurrentFacilities.GetUnderConstructionPiece();
    if (constructionPiece != null)
    {
      int num = StadiumStaticData.GetStadiumPieceCapacity(constructionPiece.pieceLevel, constructionPiece.pieceLocation) - StadiumStaticData.GetStadiumPieceCapacity(Game.instance.g_PrevStandLevel, constructionPiece.pieceLocation);
      for (int index = 0; index < Stadium.yourStadium.Length; ++index)
        Stadium.yourStadium[index].underConstruction = false;
      Game.instance.CurrentFacilities.AddedStadiumSeats += num;
    }
    Game.instance.g_BuildingSeats = 0;
    Game.instance.g_StadiumUpgradeInProgress = false;
    this.Attendance = Economy.CalcClubAttendance(Game.CurrentUserClubData);
    ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumCapacity);
    ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumLong);
    Game.instance.ManagedClubProfile.CheckInvestorObjective();
    EventManager.Instance.Trigger<OnStadiumUpgradedEvent>(new OnStadiumUpgradedEvent());
  }

  public void PayPlayerSigninFee(int signingFee)
  {
    this.currentBalanceSheet().TransfersOut += (double) signingFee;
    this.Balance -= (double) signingFee;
    AnalyticsController.LogCashOutEvent((double) signingFee, "playerSigningFee");
  }

  public void ReceivedPlayerTransferFee(int transferFee)
  {
    this.currentBalanceSheet().TransfersIn += (double) transferFee;
    this.Balance += (double) transferFee;
    AnalyticsController.TrackCashInEvent("TransferFee", (double) transferFee);
  }

  public void PayPlayerTransferFee(int amount, int signingFee = 0)
  {
    if (amount > 0)
      this.currentBalanceSheet().TransfersOut += (double) amount;
    if (signingFee > 0)
      this.currentBalanceSheet().TransfersOut += (double) signingFee;
    this.Balance -= (double) (amount + signingFee);
    AnalyticsController.LogCashOutEvent((double) (amount + signingFee), "transferFee");
  }

  public void UpdateBalanceLog()
  {
    DateTime currentDate = Game.instance.CurrentDate;
    int year = currentDate.Year;
    currentDate = Game.instance.CurrentDate;
    int month = currentDate.Month;
    int num = DateTime.DaysInMonth(year, month);
    if (Game.instance.CurrentDate.Day != num || this.BalanceLog.ContainsKey(Game.instance.CurrentDate.Month))
      return;
    this.BalanceLog.Add(Game.instance.CurrentDate.Month, this.Balance);
  }

  public List<double> GetMonthlyIncomeForSeason()
  {
    List<double> monthlyIncomeForSeason = new List<double>();
    int num = -1;
    int index1 = -1;
    for (int index2 = 0; index2 < this.BalanceSheet.Count; ++index2)
    {
      if (this.BalanceSheet[index2].Date.Month != num)
      {
        monthlyIncomeForSeason.Add(0.0);
        num = this.BalanceSheet[index2].Date.Month;
        ++index1;
      }
      monthlyIncomeForSeason[index1] = monthlyIncomeForSeason[index1] + this.BalanceSheet[index2].CashInjection + this.BalanceSheet[index2].GateReceipts + this.BalanceSheet[index2].Hospitality + this.BalanceSheet[index2].Merchandise + this.BalanceSheet[index2].OtherIncome + this.BalanceSheet[index2].PrizeMoney + this.BalanceSheet[index2].SeasonTicketReceipts + this.BalanceSheet[index2].Sponsor + this.BalanceSheet[index2].TransfersOut + this.BalanceSheet[index2].TVRevenue;
    }
    return monthlyIncomeForSeason;
  }

  public List<double> GetMonthlyOutgoingsForSeason()
  {
    List<double> outgoingsForSeason = new List<double>();
    int num = -1;
    int index1 = -1;
    for (int index2 = 0; index2 < this.BalanceSheet.Count; ++index2)
    {
      if (this.BalanceSheet[index2].Date.Month != num)
      {
        outgoingsForSeason.Add(0.0);
        num = this.BalanceSheet[index2].Date.Month;
        ++index1;
      }
      outgoingsForSeason[index1] = outgoingsForSeason[index1] + this.BalanceSheet[index2].Administration + this.BalanceSheet[index2].GroundMaintenance + this.BalanceSheet[index2].OtherOutgoings + this.BalanceSheet[index2].Overheads + this.BalanceSheet[index2].PlayerWages + this.BalanceSheet[index2].StaffWages + this.BalanceSheet[index2].TrainingGround + this.BalanceSheet[index2].TransfersIn + this.BalanceSheet[index2].YouthAcademy;
    }
    return outgoingsForSeason;
  }

  public void AddTransferInAmount(int amount)
  {
    this.BalanceSheet[this.CurrentBalanceSheet].TransfersIn += (double) amount;
    this.Balance += (double) amount;
    AnalyticsController.TrackCashInEvent("TransferInAmount", (double) amount);
  }

  public void DeductSigningFeeAmount(int amount)
  {
    this.BalanceSheet[this.CurrentBalanceSheet].TransfersOut += (double) amount;
    this.Balance -= (double) amount;
    AnalyticsController.LogCashOutEvent((double) amount, "signingFee");
  }

  public void SoldPlayer(PlayerData playerData, int amount)
  {
    playerData.RemoveInvalidPlayersFromClubLineup();
    if (amount > 0)
      this.AddTransferInAmount(amount);
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.TransferOut);
  }

  public void BoughtPlayer(int amount, int signingFee)
  {
    this.BalanceSheet[this.CurrentBalanceSheet].TransfersOut += (double) amount;
    this.BalanceSheet[this.CurrentBalanceSheet].TransfersOut += (double) signingFee;
    this.Balance -= (double) (amount + signingFee);
    AnalyticsController.LogCashOutEvent((double) (amount + signingFee), "boughtPlayer");
  }

  internal void BoughtPlayer(PlayerData playerData, int amount, int signingFee)
  {
    this.AddPlayer(playerData, true);
    this.PayPlayerTransferFee(amount, signingFee);
    this.CheckPositionWarningFlags(playerData.Position);
  }

  public void AddPlayer(PlayerData playerData, bool isTransfer)
  {
    PlayerStatusInfo.Init(this.PlayerStatus, playerData, (byte) 0, isTransfer);
    if (isTransfer)
    {
      playerData.SetFirstTeam();
      EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.TransferIn);
    }
    playerData.RemoveFromShortList();
    this.LoanToBuyDeadlineManager.Remove(playerData);
    Action<PlayerData> onPlayerAdded = ManagedClub.OnPlayerAdded;
    if (onPlayerAdded == null)
      return;
    onPlayerAdded(playerData);
  }

  public void RemovePlayer(PlayerData playerData)
  {
    this.PerformanceManager.RemovePlayer(playerData.Id);
    this.SwapDepartingPlayerFromLineup(playerData, false);
    Messages.DeleteAllMessagesForPlayer(playerData.Id);
    Action<PlayerData> onPlayerRemoved = ManagedClub.OnPlayerRemoved;
    if (onPlayerRemoved == null)
      return;
    onPlayerRemoved(playerData);
  }

  public void CheckPositionWarningFlags(int pos)
  {
    if (!this.ScoutKeepersWarned && !this.ScoutDefendersWarned && !this.ScoutMidfieldersWarned && !this.ScoutForwardsWarned)
      return;
    if ((pos & 1) != 0)
      this.ScoutKeepersWarned = false;
    if ((pos & 126) != 0)
      this.ScoutDefendersWarned = false;
    if ((pos & 8176) != 0)
      this.ScoutMidfieldersWarned = false;
    if ((pos & 57344 /*0xE000*/) == 0)
      return;
    this.ScoutForwardsWarned = false;
  }

  internal void UpdateRevenueAmounts()
  {
    Club club = Game.clubData(this.ClubID);
    this.TicketPrice = Economy.CalcClubTicketPrice(club);
    this.TvMoney = Economy.CalcWeeklyTvMoney(club);
  }

  public void ScoutsWarned(int pos, bool warn)
  {
    if ((pos & 1) != 0)
      this.ScoutKeepersWarned = warn;
    if ((pos & 126) != 0)
      this.ScoutDefendersWarned = warn;
    if ((pos & 8176) != 0)
      this.ScoutMidfieldersWarned = warn;
    if ((pos & 57344 /*0xE000*/) == 0)
      return;
    this.ScoutForwardsWarned = warn;
  }

  public void SwapDepartingPlayerFromLineup(PlayerData playerData, bool createMsg = true, int GK = -1)
  {
    int index = Array.IndexOf<int>(this.currentTactics.lineUp, playerData.Id);
    if (index == -1)
      return;
    int playerId1 = Team.PickBestReplacementPlayer(playerData);
    if (playerId1 != -1)
    {
      if (createMsg)
        MessageManager.TransferCausedLineupChange(playerData.Id);
      this.currentTactics.lineUp[index] = playerId1;
      PlayerData removedSubPlayerData = Game.playerData(playerId1);
      removedSubPlayerData.SetFirstTeam();
      Team.replaceSubstitutePlayer(removedSubPlayerData, playerData);
    }
    else if (GK != -1)
    {
      int playerId2 = GK;
      this.currentTactics.lineUp[index] = playerId2;
      PlayerData removedSubPlayerData = Game.playerData(playerId2);
      removedSubPlayerData.SetFirstTeam();
      Team.replaceSubstitutePlayer(removedSubPlayerData, playerData);
    }
    else
    {
      int managedClub = PlayerRespawnController.GiveRespawnToManagedClub(this.ClubID, playerData.Position);
      PlayerData playerData1 = Game.playerData(managedClub);
      this.currentTactics.lineUp[index] = managedClub;
      playerData1.SetFirstTeam();
    }
  }

  public void CreatePlayerContractWarnings()
  {
    if (!(Game.instance.CurrentDate.Date == Player.NextContractExpiryWarningDate))
      return;
    DateTime contractExpiryDate = Player.GetNextContractExpiryDate();
    List<int> Players = new List<int>();
    foreach (PlayerData playerData in Game.CurrentUserClubData.squad.AllPlayersData)
    {
      if (playerData.Contract.ExpiryDate.Date == contractExpiryDate.Date)
        Players.Add(playerData.Id);
    }
    if (Players.Count <= 0)
      return;
    MessageManager.ContractExpiry(Players);
  }

  public List<int> GetUnderPerformingPlayer()
  {
    List<int> source = new List<int>();
    int[] lineUp = this.currentTactics.lineUp;
    Dictionary<int, float> underPerformingRatings = new Dictionary<int, float>();
    float num = 8f;
    for (int index = 0; index < lineUp.Length; ++index)
    {
      PlayerData playerData = Game.playerData(lineUp[index]);
      StatContainer currentSeasonStats = playerData.CareerStats.CurrentSeasonStats;
      float averagePerformance = currentSeasonStats.GetAveragePerformance();
      if (currentSeasonStats.GetStat(StatType.Appearances) > 2 && (double) averagePerformance < (double) num && !source.Contains(playerData.Id))
      {
        source.Add(playerData.Id);
        underPerformingRatings.Add(playerData.Id, averagePerformance);
      }
    }
    source.Sort((Comparison<int>) ((b, a) => underPerformingRatings[a].CompareTo(underPerformingRatings[b])));
    return source.Count != 0 ? source.Take<int>(4).ToList<int>() : (List<int>) null;
  }

  public int GetKeyPlayer()
  {
    int keyPlayer = -1;
    int[] lineUp = this.currentTactics.lineUp;
    byte num = 0;
    for (int index = 0; index < 11; ++index)
    {
      int playerId = lineUp[index];
      if (playerId != -1)
      {
        byte ratingQuick = Game.playerData(playerId).RatingQuick;
        if ((int) ratingQuick > (int) num)
        {
          num = ratingQuick;
          keyPlayer = playerId;
        }
      }
    }
    return keyPlayer;
  }

  public void SendPlayerRetirementWarningMessages()
  {
    List<int> IDs = new List<int>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (player.StatusInfo.RetirementWarned)
        IDs.Add(player.Id);
    }
    if (IDs.Count <= 0)
      return;
    MessageManager.PlayerRetiringSoon(IDs);
  }

  public static double GetManagedClubProfits()
  {
    List<global::BalanceSheet> balanceSheet1 = Game.CurrentUserClub.BalanceSheet;
    double num1 = 0.0;
    double num2 = 0.0;
    foreach (global::BalanceSheet balanceSheet2 in balanceSheet1)
    {
      num1 += balanceSheet2.GroundMaintenance + balanceSheet2.PlayerWages + balanceSheet2.OtherOutgoings + balanceSheet2.StaffWages + balanceSheet2.TrainingGround + balanceSheet2.YouthAcademy + balanceSheet2.Administration + balanceSheet2.Overheads + balanceSheet2.TransfersOut;
      num2 += balanceSheet2.Merchandise + balanceSheet2.GateReceipts + balanceSheet2.SeasonTicketReceipts + balanceSheet2.Sponsor + balanceSheet2.TVRevenue + balanceSheet2.OtherIncome + balanceSheet2.TransfersIn + balanceSheet2.CashInjection;
    }
    return num2 - num1;
  }

  public static double GetManagedClubPercentProfit()
  {
    FinanceReport financeReport = new FinanceReport();
    return financeReport.OutgoingsDetail.SeasonOutgoings != 0.0 ? Math.Round((financeReport.IncomeDetail.SeasonIncome - financeReport.OutgoingsDetail.SeasonOutgoings) / financeReport.OutgoingsDetail.SeasonOutgoings * 100.0, 2, MidpointRounding.AwayFromZero) : 0.0;
  }

  internal void AddPlayerPerformance(FixturePlayer fixturePlayer, Fixture fixture)
  {
    this.PerformanceManager.AddPlayerPerformance(fixturePlayer.Id, new PlayerPerformanceItem()
    {
      MinutesPlayed = (int) fixturePlayer.TimePlayed,
      Performance = (int) fixturePlayer.performance,
      GoalsScored = fixture.goalsForPlayer(fixturePlayer.Id),
      Date = fixture.Time,
      CompetitionType = fixture.competitiontype
    });
  }

  internal void PostMatch(Fixture fixture)
  {
    RandomEvent.ClearOldMessages();
    this.RemoveLastOpponentScoutMessages();
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.PostMatch);
    EventSystemController.UpdateMatchSpecificEvents(fixture);
    this.InternationalManagementAdvisoryMessage();
    PlayerConcernsScheduler.Instance.AddToPriorityQueue(ConcernType.PlayerForm, Game.GetCurrentUserClubID());
    PlayerConcernsScheduler.Instance.AddToPriorityQueue(ConcernType.GameTime, Game.GetCurrentUserClubID());
  }

  internal void FirstGameNotifications()
  {
    if (Game.CurrentUserClubData.NumberOfGamesPlayedThisSeason != (short) 1)
      return;
    NotificationController.Instance.CancelNotificationByType(201);
    NotificationController.Instance.CancelNotificationByType(301);
    NotificationController.Instance.CancelNotificationByType(5);
    NotificationController.Instance.ScheduleNotification(NotificationController.NotificationTime.SixHours, "Soccer Manager 2026", Translation.GetText("push-notification-transfer-window-open-2"), 302);
  }

  private void InternationalManagementAdvisoryMessage()
  {
    DateTime leagueFixtureDate = Game.CurrentUserClubData.GetFirstLeagueFixtureDate();
    if (!(Game.instance.CurrentDate.Date == leagueFixtureDate.Date))
      return;
    MessageManager.InternationalManagementFirstAdvisory();
    MessageManager.WorldCupPointToProveNews(Game.instance.CurrentDate);
  }

  internal void RemoveLastOpponentScoutMessages()
  {
    for (int index = 0; index < this.messages.Count; ++index)
    {
      if (this.messages[index].Type == eMessageType.ScoutNextOpposition)
        this.messages.RemoveAt(index);
    }
  }

  internal void BudgetAllocated(
    bool isAssociationsOutsideOfTransferWindow,
    DateTime currentTransferWindowEndDate)
  {
    if (Season.IsFirstSeason(Game.instance.g_season.SeasonID))
      return;
    if (isAssociationsOutsideOfTransferWindow)
    {
      int index = Game.instance.CurrentManagedClub.BalanceSheet.Count<global::BalanceSheet>() - 1;
      MessageManager.BudgetAllocatedForSeason(currentTransferWindowEndDate, this.TvMoney, (int) this.BalanceSheet[index].SeasonTicketReceipts, currentTransferWindowEndDate, 1);
    }
    else
    {
      int index = Game.instance.CurrentManagedClub.BalanceSheet.Count<global::BalanceSheet>() - 1;
      MessageManager.BudgetAllocatedForSeason(currentTransferWindowEndDate, this.TvMoney, (int) this.BalanceSheet[index].SeasonTicketReceipts, currentTransferWindowEndDate, 0);
    }
  }

  internal void PlayerLeftClub(PlayerData playerData, int Amount)
  {
    playerData.RemoveInvalidPlayersFromClubLineup();
    this.CheckPositionWarningFlags(playerData.Position);
    this.ReceivedPlayerTransferFee(Amount);
  }

  public bool MaxSquadSizeReached()
  {
    return Game.instance.g_ClubData[(int) Game.GetCurrentUserClubID()].squad.Count == 150;
  }

  public void PlayerGoOnLoan(PlayerData playerData)
  {
    playerData.RemoveInvalidPlayersFromClubLineup();
    this.ScoutsWarned(playerData.Position, false);
    Game.instance.g_trainingManager.StartLoanReport(playerData.Id);
  }

  public void PlayerInOnLoan(PlayerData playerData, ContractInfo contract)
  {
    this.AddPlayer(playerData, true);
    this.DeductSigningFeeAmount(contract.SigningFee);
  }

  internal bool CanBeRecalledFromLoan(PlayerData playerData)
  {
    return !GlobalCachedRemoteConfig.EconomyBTest || !Season.IsFirstSeason() || !this.PlayersLoanedOutOnTakeover.Contains(playerData.Id) || (Season.NextSeasonStartDate - Game.instance.CurrentDate).Days <= 90;
  }

  public bool TerminatePlayerLoan(PlayerData playerData)
  {
    int num = TransfersController.instance.LoanManager.ReturnManager.TerminatePlayerLoan(playerData) ? 1 : 0;
    if (num == 0)
      return num != 0;
    CrashReportLogging.Log($"Terminating Loan For Player {playerData.Id}");
    this.SwapDepartingPlayerFromLineup(playerData);
    return num != 0;
  }

  public void AddToShortlist(int playerDataId)
  {
    if (this.PlayerShortlist.ContainsKey(playerDataId))
      return;
    this.PlayerShortlist.Add(playerDataId, new global::PlayerShortlist()
    {
      date = Game.instance.CurrentDate,
      notes = "Blah blah blah"
    });
    EventManager.Instance.Trigger<OnPlayerAddedToShortlistEvent>(new OnPlayerAddedToShortlistEvent(Game.playerData(playerDataId)));
    System.Action addedToShortList = ManagedClub.OnPlayerAddedToShortList;
    if (addedToShortList == null)
      return;
    addedToShortList();
  }

  public void RemoveFromShortlist(int playerId)
  {
    if (!this.PlayerShortlist.ContainsKey(playerId))
      return;
    this.PlayerShortlist.Remove(playerId);
    Action<int> removedFromShortList = ManagedClub.OnPlayerRemovedFromShortList;
    if (removedFromShortList == null)
      return;
    removedFromShortList(playerId);
  }

  public void ReleasePlayer(PlayerData playerData)
  {
    double cashSpent = playerData.ReleaseCompensationAmount;
    if (Game.instance.g_youthManager.IsPlayerInYouthAcademy(playerData.Id))
      cashSpent = 0.0;
    this.BalanceSheet[this.CurrentBalanceSheet].TransfersOut += cashSpent;
    this.Balance -= cashSpent;
    Club.SetSquadNoAvailablity(this.ClubID, playerData.SquadNo, true);
    playerData.SquadNo = (byte) 0;
    AnalyticsController.LogCashOutEvent(cashSpent, "releasePlayer");
    this.RemovePlayer(playerData);
  }

  public void GenerateSponsors()
  {
    this.AvailableSponsors.Clear();
    this.SponsorSeasonID = Game.instance.g_season.FindCurrentSeasonID();
    for (int index = 0; index < 4; ++index)
    {
      int id = index + 1;
      Sponsor sponsor = new Sponsor();
      sponsor.GenerateSponsor(id);
      this.AvailableSponsors.Add(sponsor);
    }
  }

  public void SendSignSponsorMessage()
  {
    if (this.CurrentSponsor.Seasons == 1)
    {
      if (this.CurrentSponsor.PayFrequency == Sponsor.PaymentFrequency.Monthly)
        MessageManager.SponsorDealSingleSeasonMonthly(this.CurrentSponsor.ID, this.DateSponsorTaken.AddYears(1), 11, this.CurrentSponsor.GetPerSeasonAmount() / 12, this.DateSponsorTaken);
      else
        MessageManager.SponsorDealSingleSeasonLumpSum(this.CurrentSponsor.ID, this.DateSponsorTaken.AddYears(1), this.CurrentSponsor.GetPerSeasonAmount());
    }
    else if (this.CurrentSponsor.PayFrequency == Sponsor.PaymentFrequency.Monthly)
    {
      int num = 24;
      MessageManager.SponsorDealMultiSeasonMonthly(this.CurrentSponsor.ID, this.DateSponsorTaken.AddYears(2), this.CurrentSponsor.GetPerSeasonAmount() / 12, num - 1);
    }
    else
      MessageManager.SponsorDealMultiSeasonLumpSum(this.CurrentSponsor.ID, this.DateSponsorTaken.AddYears(2), this.CurrentSponsor.GetPerSeasonAmount(), this.DateSponsorTaken.AddYears(1));
  }

  public List<Message> GetRecentMessages(int messageCount)
  {
    List<Message> recentMessages = new List<Message>();
    for (int index = this.messages.Count - 1; index >= 0; --index)
    {
      if (recentMessages.Count < messageCount)
        recentMessages.Add(this.messages[index]);
    }
    return recentMessages;
  }

  public void ResetForNewManager()
  {
    this.sacked = false;
    this.CurrentSponsor = new Sponsor();
    this.AvailableSponsors = new List<Sponsor>();
    this.NextSponsorPayment = new DateTime();
    this.DateSponsorTaken = new DateTime();
    this.DomesticCupPrizeMoney = new Dictionary<CompetitionID, int>();
    this.ContinentalCupPrizeMoney = new Dictionary<CompetitionID, int>();
  }

  public void TryGenerateInternationalDutyMessage(DateTime returnDate)
  {
    List<int> players = new List<int>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (player.IsOnInternationalDuty)
        players.Add(player.Id);
    }
    if (players.Count <= 0)
      return;
    MessageManager.PlayersOnInternationalDuty(players, returnDate);
  }

  public void AddMessage(Message msg)
  {
    switch (msg.Type)
    {
      case eMessageType.Club:
        this.messages.Add(msg);
        break;
      case eMessageType.News:
        this.newsMessages.Add(msg);
        break;
      case eMessageType.Both:
        this.AddBothMessages(msg);
        break;
      case eMessageType.Event:
        this.messages.Add(msg);
        break;
    }
  }

  private void AddBothMessages(Message msg)
  {
    this.messages.Add(msg);
    this.newsMessages.Add(msg);
  }
}
