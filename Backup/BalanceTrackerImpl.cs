// Decompiled with JetBrains decompiler
// Type: BalanceTrackerImpl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class BalanceTrackerImpl : IBalanceTracker
{
  private const int AssertPrecision = 2;

  public Dictionary<short, ClubBalanceTracker> ClubTrackers { get; private set; } = new Dictionary<short, ClubBalanceTracker>();

  public void InitTeams()
  {
    this.ClubTrackers.Clear();
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      foreach (short clubId in league.ClubIdList)
      {
        Club clubData = Game.clubData(clubId);
        int num1 = Economy.CalcStartBalance(clubData);
        int num2 = num1 + Economy.CalcSeasonTicketSales(clubData);
        this.ClubTrackers.Add(clubData.ID, new ClubBalanceTracker()
        {
          ClubId = clubData.ID,
          Balance = (double) num1,
          StartBalance = (double) num1,
          StartBalanceWithSeasonTickets = (double) num2
        });
        this.ClubTrackers[clubData.ID].BalanceSheets.Add(new BalanceSheet());
      }
    }
    this.AssertBalanceSheets();
  }

  public Dictionary<short, ClubBalanceTracker> GetClubBalanceTrackers() => this.ClubTrackers;

  public void SetTeamInfo()
  {
    foreach (ClubBalanceTracker clubBalanceTracker in this.ClubTrackers.Values)
    {
      List<PlayerData> loanedOutPlayers = clubBalanceTracker.Club.squad.LoanedOutPlayers;
      clubBalanceTracker.NumPlayers = clubBalanceTracker.Club.squad.Count;
      clubBalanceTracker.SquadValue = clubBalanceTracker.Club.SquadValue;
      clubBalanceTracker.Top15Value = (double) clubBalanceTracker.Club.squad.Top15Value;
      clubBalanceTracker.NumLoanedOutPlayers = loanedOutPlayers.Count;
      clubBalanceTracker.LoanedOutPlayerValue = (double) loanedOutPlayers.Sum<PlayerData>((Func<PlayerData, int>) (x => x.Value));
    }
  }

  public void AddSeasonTicketSales()
  {
    foreach (ClubBalanceTracker clubBalanceTracker in this.ClubTrackers.Values)
    {
      int num = Economy.CalcSeasonTicketSales(clubBalanceTracker.Club);
      clubBalanceTracker.Balance += (double) num;
      List<BalanceSheet> balanceSheets = clubBalanceTracker.BalanceSheets;
      balanceSheets[balanceSheets.Count - 1].SeasonTicketReceipts += (double) num;
    }
    this.AssertBalanceSheets();
  }

  public void AddWeeklyBalanceSheet()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    foreach (ClubBalanceTracker clubBalanceTracker in this.ClubTrackers.Values)
    {
      BalanceSheet balanceSheet;
      if (clubBalanceTracker.BalanceSheets == null || clubBalanceTracker.BalanceSheets.Count <= 0)
      {
        balanceSheet = (BalanceSheet) null;
      }
      else
      {
        List<BalanceSheet> balanceSheets = clubBalanceTracker.BalanceSheets;
        balanceSheet = balanceSheets[balanceSheets.Count - 1];
      }
      BalanceSheet lastWeek = balanceSheet;
      BalanceSheet weeklyBalance = currentManagedClub.CalculateWeeklyBalance(clubBalanceTracker.Club, clubBalanceTracker.BalanceSheets, lastWeek);
      clubBalanceTracker.BalanceSheets.Add(weeklyBalance);
      clubBalanceTracker.Balance += weeklyBalance.Total;
    }
    this.AssertBalanceSheets();
  }

  public void AddPostMatchFinances(Fixture fixture)
  {
    for (int index = 0; index < 2; ++index)
    {
      short num = fixture.TeamID(index);
      if (this.ClubTrackers.ContainsKey(num))
      {
        bool isHomeMatch = index == 0;
        BalanceSheet postMatchFinances = Economy.GeneratePostMatchFinances(Game.clubData(num), isHomeMatch, fixture.attendance, fixture.competitiontype);
        ClubBalanceTracker clubTracker = this.ClubTrackers[num];
        clubTracker.Balance += postMatchFinances.Total;
        List<BalanceSheet> balanceSheets = clubTracker.BalanceSheets;
        balanceSheets[balanceSheets.Count - 1].AddSheet(postMatchFinances);
        if ((int) num == (int) Game.GetCurrentUserClubID())
          this.AssertBalanceSheets();
      }
    }
  }

  public void AddLeaguePhaseFinances(Competition continentalComp)
  {
    List<TeamStatistic> teamsOrderedByRank = continentalComp.LeaguePhase.GetTeamsOrderedByRank();
    for (int index = 0; index < teamsOrderedByRank.Count; ++index)
    {
      int teamRank = index + 1;
      int phaseFinishedPrize = continentalComp.LeaguePhase.GetLeaguePhaseFinishedPrize(continentalComp.ID, teamRank);
      this.AddPrizeMoney(teamsOrderedByRank[index].TeamID, (double) phaseFinishedPrize);
    }
  }

  public void AddAssociationPrizeMoneyForLeagues(Association association)
  {
    if (association.ID == CountryAssociationID.USA)
      return;
    foreach (ChosenLeague allLeague in association.GetAllLeagues())
    {
      int numClubs = (int) allLeague.NumClubs;
      for (int position = 1; position <= numClubs; ++position)
        this.AddPrizeMoney(allLeague.ClubIdAtLeaguePosition(position - 1), (double) Economy.GetPrizeMoney4League(allLeague.LeagueData, position));
    }
  }

  public void AddObjectivePrize(double prize)
  {
    ClubBalanceTracker clubTracker = this.ClubTrackers[Game.GetCurrentUserClubID()];
    clubTracker.Balance += prize;
    List<BalanceSheet> balanceSheets = clubTracker.BalanceSheets;
    balanceSheets[balanceSheets.Count - 1].PrizeMoney += prize;
    this.AssertBalanceSheets();
  }

  public void AddSeasonEndFinances()
  {
    DateTime dateTime = Game.instance.CurrentDate;
    DateTime date1 = dateTime.Date;
    dateTime = Game.instance.StartDate;
    DateTime date2 = dateTime.Date;
    if (date1 == date2)
      return;
    foreach (ClubBalanceTracker clubBalanceTracker in this.ClubTrackers.Values)
    {
      int num = Economy.CalcSeasonTicketSales(clubBalanceTracker.Club);
      clubBalanceTracker.Balance += (double) num;
      List<BalanceSheet> balanceSheets = clubBalanceTracker.BalanceSheets;
      balanceSheets[balanceSheets.Count - 1].SeasonTicketReceipts += (double) num;
    }
    int seasonsPlayedThisSave = App.instance.NumSeasonsPlayedThisSave;
  }

  public void AwardPrizeMoneyToClubs(List<short> clubIds, double prizeMoney)
  {
    foreach (short clubId in clubIds)
      this.AddPrizeMoney(clubId, prizeMoney);
  }

  public void AddPrizeForMatchWinner(Fixture fixture, int result, double prize)
  {
    if (result == 0)
      this.AddPrizeMoney(fixture.HomeTeamID, prize);
    else
      this.AddPrizeMoney(fixture.AwayTeamID, prize);
  }

  public void AddPrizeMoney(short clubId, double prizeMoney)
  {
    if (!this.ClubTrackers.ContainsKey(clubId))
      return;
    ClubBalanceTracker clubTracker = this.ClubTrackers[clubId];
    clubTracker.Balance += prizeMoney;
    List<BalanceSheet> balanceSheets = clubTracker.BalanceSheets;
    balanceSheets[balanceSheets.Count - 1].PrizeMoney += prizeMoney;
    if ((int) clubId != (int) Game.GetCurrentUserClubID())
      return;
    this.AssertBalanceSheets();
  }

  private void AssertBalanceSheets()
  {
    ManagedClub currentUserClub = Game.CurrentUserClub;
    List<BalanceSheet> balanceSheet1 = currentUserClub.BalanceSheet;
    BalanceSheet balanceSheet2 = balanceSheet1[balanceSheet1.Count - 1];
    List<BalanceSheet> balanceSheets = this.ClubTrackers[currentUserClub.ClubID].BalanceSheets;
    BalanceSheet balanceSheet3 = balanceSheets[balanceSheets.Count - 1];
    int seasonsPlayedThisSave = App.instance.NumSeasonsPlayedThisSave;
  }
}
