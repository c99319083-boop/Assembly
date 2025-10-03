// Decompiled with JetBrains decompiler
// Type: Economy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class Economy
{
  private static int GetEuropeanSuperCupPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.Final:
        return 4000000;
      case PrizeType.Winner:
        return 1000000;
      case PrizeType.MaxTotal:
        return 5000000;
      default:
        return 0;
    }
  }

  private static int GetChampionsLeaguePrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.QualifierLoss:
        return 4300000;
      case PrizeType.LeaguePhaseStartingFee:
        return 18000000;
      case PrizeType.LeaguePhaseWinMatch:
        return 2100000;
      case PrizeType.LeaguePhaseDrawMatch:
        return 700000;
      case PrizeType.LeaguePhaseFinishedRankShareAmount:
        return 275000;
      case PrizeType.LeaguePhaseTopTierRanked:
        return 2000000;
      case PrizeType.LeaguePhaseMidTierRanked:
        return 1000000;
      case PrizeType.RoundOf16:
        return 11000000;
      case PrizeType.QuarterFinal:
        return 12500000;
      case PrizeType.SemiFinal:
        return 15000000;
      case PrizeType.Final:
        return 18500000;
      case PrizeType.Winner:
        return 6500000;
      case PrizeType.MaxTotal:
        return 110000000;
      default:
        return 0;
    }
  }

  private static int GetEuropaLeaguePrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.LeaguePhaseStartingFee:
        return 4300000;
      case PrizeType.LeaguePhaseWinMatch:
        return 450000;
      case PrizeType.LeaguePhaseDrawMatch:
        return 150000;
      case PrizeType.LeaguePhaseFinishedRankShareAmount:
        return 75000;
      case PrizeType.LeaguePhaseTopTierRanked:
        return 600000;
      case PrizeType.LeaguePhaseMidTierRanked:
        return 300000;
      case PrizeType.RoundOf16:
        return 1750000;
      case PrizeType.QuarterFinal:
        return 2500000;
      case PrizeType.SemiFinal:
        return 4200000;
      case PrizeType.Final:
        return 7000000;
      case PrizeType.Winner:
        return 6000000;
      case PrizeType.MaxTotal:
        return 32700000;
      default:
        return 0;
    }
  }

  private static int GetEuropaConferenceLeaguePrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.LeaguePhaseStartingFee:
        return 3000000;
      case PrizeType.LeaguePhaseWinMatch:
        return 400000;
      case PrizeType.LeaguePhaseDrawMatch:
        return 133000;
      case PrizeType.LeaguePhaseFinishedRankShareAmount:
        return 28000;
      case PrizeType.LeaguePhaseTopTierRanked:
        return 400000;
      case PrizeType.LeaguePhaseMidTierRanked:
        return 200000;
      case PrizeType.RoundOf16:
        return 800000;
      case PrizeType.QuarterFinal:
        return 1300000;
      case PrizeType.SemiFinal:
        return 2500000;
      case PrizeType.Final:
        return 4000000;
      case PrizeType.Winner:
        return 3000000;
      case PrizeType.MaxTotal:
        return 18400000;
      default:
        return 0;
    }
  }

  private static int GetCopaLibertadoresPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.QualifierLoss:
        return 600000;
      case PrizeType.GroupStartingFee:
        return 3000000;
      case PrizeType.GroupMatchWin:
        return 300000;
      case PrizeType.RoundOf16:
        return 1250000;
      case PrizeType.QuarterFinal:
        return 1700000;
      case PrizeType.SemiFinal:
        return 2300000;
      case PrizeType.RunnerUp:
        return 7000000;
      case PrizeType.Winner:
        return 18000000;
      case PrizeType.MaxTotal:
        return 28000000;
      default:
        return 0;
    }
  }

  private static int GetCopaSudamericanaPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.RoundOf16:
        return 550000;
      case PrizeType.QuarterFinal:
        return 600000;
      case PrizeType.SemiFinal:
        return 800000;
      case PrizeType.RunnerUp:
        return 2000000;
      case PrizeType.Winner:
        return 5000000;
      case PrizeType.MaxTotal:
        return 7000000;
      default:
        return 0;
    }
  }

  private static int GetAFCPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.GroupTopTwo:
        return 77000;
      case PrizeType.GroupMatchDraw:
        return 7700;
      case PrizeType.GroupMatchWin:
        return 38500;
      case PrizeType.QuarterFinal:
        return 115500;
      case PrizeType.SemiFinal:
        return 192500;
      case PrizeType.RunnerUp:
        return 1540000;
      case PrizeType.Winner:
        return 3080000;
      case PrizeType.MaxTotal:
        return 4000000;
      default:
        return 0;
    }
  }

  private static int GetCONCACAFPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.SemiFinal:
        return 200000;
      case PrizeType.RunnerUp:
        return 300000;
      case PrizeType.Winner:
        return 500000;
      case PrizeType.MaxTotal:
        return 700000;
      default:
        return 0;
    }
  }

  private static int GetScotLeagueCupPrize(PrizeType trigger)
  {
    switch (trigger)
    {
      case PrizeType.SemiFinal:
        return 200000;
      case PrizeType.RunnerUp:
        return 200000;
      case PrizeType.Winner:
        return 400000;
      case PrizeType.MaxTotal:
        return 600000;
      default:
        return 0;
    }
  }

  public static double GetTotalContCompWinnings(CompetitionID compID)
  {
    switch (compID)
    {
      case CompetitionID.UefaChampionsLeague:
        return (double) Economy.GetChampionsLeaguePrize(PrizeType.MaxTotal);
      case CompetitionID.UefaEuropaLeague:
        return (double) Economy.GetEuropaLeaguePrize(PrizeType.MaxTotal);
      case CompetitionID.CopaLibertadores:
        return (double) Economy.GetCopaLibertadoresPrize(PrizeType.MaxTotal);
      case CompetitionID.AfcChampionsLeague:
        return (double) Economy.GetAFCPrize(PrizeType.MaxTotal);
      case CompetitionID.CopaSudamerica:
        return (double) Economy.GetCopaSudamericanaPrize(PrizeType.MaxTotal);
      case CompetitionID.UefaSuperCup:
        return (double) Economy.GetEuropeanSuperCupPrize(PrizeType.MaxTotal);
      case CompetitionID.NorthCentralAmerican:
        return (double) Economy.GetCONCACAFPrize(PrizeType.MaxTotal);
      case CompetitionID.UefaConferenceLeague:
        return (double) Economy.GetEuropaConferenceLeaguePrize(PrizeType.MaxTotal);
      default:
        return 0.0;
    }
  }

  public static List<BalanceSheet> GetFullSeasonBalanceSheets()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    Club currentUserClubData = Game.CurrentUserClubData;
    List<BalanceSheet> seasonBalanceSheets = new List<BalanceSheet>();
    BalanceSheet balanceSheet = new BalanceSheet();
    int attendance = currentUserClubData.Attendance;
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(currentUserClubId));
    int position = leagueFromSeason.LeaguePositionOfClub(currentUserClubId);
    int num1 = (int) leagueFromSeason.NumRounds * ((int) leagueFromSeason.NumClubs - 1) / 2;
    float num2 = Economy.CalcClubTicketPricePrecise(currentUserClubData);
    balanceSheet.GateReceipts = ((double) attendance - (double) (attendance / 100 * 20)) * (double) num2 * 1.6 * (double) num1;
    balanceSheet.Merchandise = (double) attendance * (double) num2 * 0.16 * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 30)) * (double) num1;
    balanceSheet.Merchandise = ValueModifierController.ApplyModifier(ModifierType.Merchandise, balanceSheet.Merchandise / 100.0 * (double) FinanceConfig.MerchSplit);
    balanceSheet.Hospitality = (double) attendance * (double) num2 * 0.16 * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 32 /*0x20*/)) * (double) num1;
    balanceSheet.Hospitality = balanceSheet.Hospitality / 100.0 * (double) FinanceConfig.HospitalitySplit;
    balanceSheet.TVRevenue = (double) (Economy.CalcWeeklyTvMoney(currentUserClubData) * num1 * 2);
    balanceSheet.PrizeMoney = (double) Economy.AwardPrizeMoney4League(position, false);
    if (Game.instance.CurrentManagedClub.CurrentSponsor.ID != 0)
      balanceSheet.Sponsor += (double) Game.instance.CurrentManagedClub.CurrentSponsor.GetPerSeasonAmount();
    double num3 = (double) (currentUserClubData.PlayerWages * 52);
    balanceSheet.PlayerWages += num3;
    balanceSheet.StaffWages += num3 / 3.0;
    balanceSheet.TrainingGround += num3 * 0.01;
    balanceSheet.YouthAcademy += num3 * 0.02;
    balanceSheet.Administration += num3 * 0.005;
    balanceSheet.Overheads += num3 * 0.003;
    ManagedClub managedClub = Game.instance.managedClub[Game.instance.g_currUser];
    for (int index = 0; index < managedClub.BalanceSheet.Count; ++index)
    {
      balanceSheet.OtherIncome += managedClub.BalanceSheet[index].OtherIncome;
      balanceSheet.OtherOutgoings += managedClub.BalanceSheet[index].OtherOutgoings;
      balanceSheet.TransfersOut += managedClub.BalanceSheet[index].TransfersOut;
      balanceSheet.TransfersIn += managedClub.BalanceSheet[index].TransfersIn;
    }
    seasonBalanceSheets.Add(balanceSheet);
    return seasonBalanceSheets;
  }

  public static List<double> GetIncomeProjection(Club clubData, int months)
  {
    List<double> incomeProjection = new List<double>();
    List<FixtureScheduleInfo> schedule = clubData.Schedule;
    int month1 = schedule[0].Date.Month;
    int month2 = schedule[schedule.Count - 1].Date.Month;
    int num1 = Economy.CalcClubTicketPrice(clubData);
    int attendance = clubData.Attendance;
    double num2 = (double) Economy.CalcSeasonTicketSales(clubData);
    int num3 = attendance / 100 * 20;
    double num4 = (double) (num1 * num3) * 1.6;
    double num5 = (double) Economy.CalcWeeklyTvMoney(clubData);
    double num6 = ((double) attendance * 0.23 * 2.0 + (double) Economy.GetMerchEstimate(clubData) + num5) * 4.0;
    double num7 = num6 + num4;
    for (int months1 = 0; months1 < months; ++months1)
    {
      DateTime dateTime = Game.instance.CurrentDate;
      dateTime = dateTime.AddMonths(months1);
      int month3 = dateTime.Month;
      if (month3 > month1 || month3 < month2)
        incomeProjection.Add(num7);
      else if (month3 == month1)
        incomeProjection.Add(num6 + num2);
      else
        incomeProjection.Add(num6);
    }
    return incomeProjection;
  }

  public static List<double> GetWageProjection(Club clubData, int months, DateTime date)
  {
    List<double> wageProjection = new List<double>();
    double wages = (double) clubData.Wages;
    List<int> intList = new List<int>();
    for (int months1 = 0; months1 < months; ++months1)
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) clubData.squad.Players)
      {
        if (player.Contract.ExpiryDate < date.AddMonths(months1) && !intList.Contains(player.Id))
        {
          wages -= (double) (player.Contract.Wage * 4);
          intList.Add(player.Id);
        }
      }
      wageProjection.Add(wages);
    }
    return wageProjection;
  }

  public static int CalcClubTicketPrice(Club club, bool facilityIncrease = true)
  {
    float averageRatingPrecise = club.AverageRatingPrecise;
    float ratingQuick = (float) LeagueData.GetRatingQuick(club.LeagueID);
    float num = (float) (Math.Pow((double) averageRatingPrecise, 4.0) * Math.Pow((double) ratingQuick, 3.0) * Math.Pow((double) averageRatingPrecise / (double) ratingQuick, 4.0) / FinanceConfig.TicketPriceBaseValue);
    if (facilityIncrease)
      num *= 1f + Facilities.GetClubzoneRevenueIncrease((byte) 28);
    return (int) num;
  }

  public static float CalcClubTicketPricePrecise(Club clubData, bool facilityIncrease = true)
  {
    float averageRatingPrecise = clubData.AverageRatingPrecise;
    float ratingQuick = (float) LeagueData.GetRatingQuick(clubData.LeagueID);
    float num = (float) (Math.Pow((double) averageRatingPrecise, 4.0) * Math.Pow((double) ratingQuick, 3.0) * Math.Pow((double) averageRatingPrecise / (double) ratingQuick, 4.0) / FinanceConfig.TicketPriceBaseValue);
    if (facilityIncrease)
      num *= 1f + Facilities.GetClubzoneRevenueIncrease((byte) 28);
    return num;
  }

  public static int CalcNextLevelTicketIncome()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    Club clubData = Game.instance.g_ClubData[(int) currentUserClubId];
    float averageRatingPrecise = clubData.AverageRatingPrecise;
    float ratingQuick = (float) LeagueData.GetRatingQuick(clubData.LeagueID);
    double num1 = Math.Pow((double) averageRatingPrecise, 4.0) * Math.Pow((double) ratingQuick, 3.0) * Math.Pow((double) averageRatingPrecise / (double) ratingQuick, 4.0) / FinanceConfig.TicketPriceBaseValue * (1.0 + (double) Facilities.GetNextLevelClubzoneRevenueIncrease((byte) 28));
    int num2 = Economy.CalcClubAttendance(clubData, false);
    double num3 = (double) num2;
    return (int) (num1 * num3 * 20.0 - (double) Economy.CalcClubTicketPricePrecise(clubData) * (double) num2 * 20.0);
  }

  public static int CalcMatchAttendance(Club homeClubData, Club awayClubData)
  {
    float stadiumSize = (float) Club.GetStadiumSize(homeClubData.ID);
    if ((int) homeClubData.ID == (int) Game.GetCurrentUserClubID() && Game.instance.g_StadiumUpgradeInProgress)
      stadiumSize -= (float) Game.instance.g_BuildingSeats;
    float fanbaseSize1 = (float) homeClubData.FanbaseSize;
    float fanbaseSize2 = (float) awayClubData.FanbaseSize;
    float num1 = (float) Game.instance.Random.GetRand(85, 90) / 100f;
    float num2 = (double) fanbaseSize2 * 0.1 <= (double) stadiumSize - (double) fanbaseSize1 ? fanbaseSize2 * 0.1f * num1 : (stadiumSize - fanbaseSize1) * num1;
    if ((double) num2 < 0.0)
      num2 = 0.0f;
    float num3 = (double) fanbaseSize1 <= (double) stadiumSize * 0.89999997615814209 ? fanbaseSize1 * num1 : stadiumSize * 0.9f;
    if ((double) num3 < 0.0)
      num3 = 0.0f;
    return (int) Math.Min(stadiumSize, (float) (int) ((double) num3 + (double) num2));
  }

  public static int CalcClubAttendance(Club clubData, bool random = true)
  {
    int stadiumSize = Club.GetStadiumSize(clubData.ID);
    float fanbaseSize = (float) clubData.FanbaseSize;
    float averageAttendance = (float) LeagueData.GetLeagueData(clubData.LeagueID).CalcAverageAttendance;
    float num1 = (float) Game.instance.Random.GetRand(85, 90);
    if (!random)
      num1 = 87.5f;
    float num2 = num1 / 100f;
    float num3 = (double) averageAttendance * 0.10000000149011612 <= (double) stadiumSize - (double) fanbaseSize ? averageAttendance * 0.1f : (float) stadiumSize - averageAttendance * 0.1f;
    return (int) Math.Min(((double) fanbaseSize <= (double) stadiumSize * 0.89999997615814209 ? fanbaseSize * num2 : (float) stadiumSize * 0.9f) + num3, (float) stadiumSize);
  }

  public static int CalcSponsorshipMoney(Club clubData)
  {
    double x = (double) clubData.AverageRatingPrecise / 92.0;
    int num1 = (int) clubData.Division + 1;
    float num2 = (float) Math.Pow(x, 18.0) * (float) FinanceConfig.SponsorshipBaseValue / (float) num1;
    if (GlobalCachedRemoteConfig.EconomyBTest)
    {
      double num3 = RemoteConfig.GetValue(RemoteKeys.SponsorMultiplier, 50.0);
      num2 *= (float) (num3 / 100.0);
    }
    return (int) num2;
  }

  public static int CalcWeeklyTvMoney(Club clubData, bool facilityIncrease = true)
  {
    eLeagueDataId leagueId = clubData.LeagueID;
    CountryAssociationID associationId = Game.instance.g_LeagueData[leagueId].AssociationID;
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      int ratingQuick = LeagueData.GetRatingQuick(key);
      if (Game.instance.g_LeagueData[key].AssociationID == associationId && (double) ratingQuick > (double) num1)
        num1 = (float) ratingQuick;
      if ((double) ratingQuick > (double) num2)
        num2 = (float) ratingQuick;
    }
    if ((double) num1 == 0.0)
      num1 = LeagueData.GetRatingQuick(leagueId) < (int) num2 ? num2 : (float) LeagueData.GetRatingQuick(leagueId);
    float ratingQuick1 = (float) LeagueData.GetRatingQuick(leagueId);
    float averageRatingPrecise = clubData.AverageRatingPrecise;
    double num3 = Math.Pow((double) ratingQuick1 / (double) LeagueData.GetTopLeagueRatingQuick(), 18.0) * FinanceConfig.TVMoneyBaseValue / (double) ((int) clubData.Division + 1) * Math.Pow((double) averageRatingPrecise / (double) ratingQuick1, 4.0) * Math.Pow((double) num1 / (double) num2, 6.0);
    return facilityIncrease ? (int) (num3 / 52.0 * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 29))) : (int) num3 / 52;
  }

  public static int CalcNextLevelTVIncome()
  {
    Club clubData = Game.clubData(Game.GetCurrentUserClubID());
    eLeagueDataId leagueId = clubData.LeagueID;
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      int ratingQuick = LeagueData.GetRatingQuick(key);
      if (Game.instance.g_LeagueData[key].AssociationID == Game.instance.g_LeagueData[leagueId].AssociationID && (double) ratingQuick > (double) num1)
        num1 = (float) ratingQuick;
      if ((double) ratingQuick > (double) num2)
        num2 = (float) ratingQuick;
    }
    if ((double) num1 == 0.0)
      num1 = LeagueData.GetRatingQuick(leagueId) < (int) num2 ? num2 : (float) LeagueData.GetRatingQuick(leagueId);
    float ratingQuick1 = (float) LeagueData.GetRatingQuick(leagueId);
    float averageRatingPrecise = clubData.AverageRatingPrecise;
    return (int) (Math.Pow((double) ratingQuick1 / (double) LeagueData.GetTopLeagueRatingQuick(), 18.0) * FinanceConfig.TVMoneyBaseValue / (double) ((int) clubData.Division + 1) * Math.Pow((double) averageRatingPrecise / (double) ratingQuick1, 4.0) * Math.Pow((double) num1 / (double) num2, 6.0) / 52.0 * (1.0 + (double) Facilities.GetNextLevelClubzoneRevenueIncrease((byte) 29))) * 52 - Economy.CalcWeeklyTvMoney(clubData) * 52;
  }

  public static int GetMerchEstimate(Club clubData, bool facilityIncrease = true)
  {
    double num = (double) (Economy.CalcClubAttendance(clubData, false) * Economy.CalcClubTicketPrice(clubData, false)) * 0.17 / 100.0 * (double) FinanceConfig.MerchSplit;
    if (facilityIncrease)
      num *= 1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 30);
    return (int) ValueModifierController.ApplyModifier(ModifierType.Merchandise, num);
  }

  public static int GetNextLevelMerchIncome()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    return (int) ValueModifierController.ApplyModifier(ModifierType.Merchandise, (double) (int) ((double) (Economy.CalcClubAttendance(currentUserClubData, false) * Economy.CalcClubTicketPrice(currentUserClubData, false)) * 0.17 / 100.0 * (double) FinanceConfig.MerchSplit * (1.0 + (double) Facilities.GetNextLevelClubzoneRevenueIncrease((byte) 30)) * 52.0)) - Economy.GetMerchEstimate(currentUserClubData) * 52;
  }

  public static int GetHospitalityEstimate(Club clubData, bool facilityIncrease = true)
  {
    double num = (double) (Economy.CalcClubAttendance(clubData, false) * Economy.CalcClubTicketPrice(clubData, false)) * 0.17 / 100.0 * (double) FinanceConfig.HospitalitySplit;
    return facilityIncrease ? (int) (num * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 30))) : (int) num;
  }

  public static int GetNextLevelHospitalityIncome()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    return (int) ((double) (Economy.CalcClubAttendance(currentUserClubData, false) * Economy.CalcClubTicketPrice(currentUserClubData, false)) * 0.17 / 100.0 * (double) FinanceConfig.HospitalitySplit * (1.0 + (double) Facilities.GetNextLevelClubzoneRevenueIncrease((byte) 32 /*0x20*/)) * 52.0) - Economy.GetHospitalityEstimate(currentUserClubData) * 52;
  }

  public static int CalcStartBalance(Club clubData)
  {
    int num1 = (int) ((double) (Economy.CalcWeeklyTvMoney(clubData) * 52 + Economy.CalcClubTicketPrice(clubData) * Economy.CalcClubAttendance(clubData, false) * 20) * 0.5);
    if (GlobalCachedRemoteConfig.EconomyBTest)
    {
      double num2 = RemoteConfig.GetValue(RemoteKeys.StartBalanceMultiplier, 50.0);
      num1 = (int) ((double) num1 * (num2 / 100.0));
    }
    return num1;
  }

  public static int GetStartBalanceManagerIncrease(Club clubData)
  {
    int num = (int) ((double) (Economy.CalcWeeklyTvMoney(clubData) * 52 + Economy.CalcClubTicketPrice(clubData) * Economy.CalcClubAttendance(clubData, false) * 20) * 0.5);
    return Economy.CalcStartBalance(clubData) - num;
  }

  public static int GetDisplayStartBalance(Club clubData)
  {
    return Economy.CalcStartBalance(clubData) + Economy.CalcSeasonTicketSales(clubData);
  }

  public static int CalcSeasonTicketSales(Club clubData)
  {
    LeagueData leagueData = Game.instance.g_LeagueData[clubData.LeagueID];
    int num1 = ((int) leagueData.NumClubs - 1) * (int) leagueData.NumRounds / 2;
    int num2 = 75;
    int num3 = 20;
    double attendance = (double) clubData.Attendance;
    float num4 = (float) Economy.CalcClubTicketPrice(clubData) / 100f * (float) num2;
    return (int) (attendance / 100.0 * (double) num3 * (double) num4) * num1;
  }

  public static int AwardPrizeMoney4League(int position, bool awardMoney = true)
  {
    int prizeMoney4League = Economy.GetPrizeMoney4League(Game.CurrentUserClubData.League, position);
    if (awardMoney)
    {
      Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].PrizeMoney += (double) prizeMoney4League;
      Game.instance.CurrentManagedClub.Balance += (double) prizeMoney4League;
      AnalyticsController.TrackCashInEvent("LeaguePrizeMoney", (double) prizeMoney4League);
    }
    return prizeMoney4League;
  }

  public static int GetPrizeMoney4League(LeagueData league, int position)
  {
    byte numClubs = Game.instance.g_LeagueData[league.Id].NumClubs;
    double rating = (double) LeagueData.GetRating(league.Id);
    int num1 = (int) league.Division;
    if (num1 >= 5)
      num1 = 10;
    double num2 = Math.Pow(rating / 99.0, 15.0) * (double) ((int) numClubs - position + 1);
    return (int) (FinanceConfig.LeagueBaseValue * (num2 / (double) numClubs) / (double) num1);
  }

  public static double GetPrizeMoney4Cup(Cup cup, int roundNum = -1)
  {
    int rating = LeagueData.GetRating(LeagueData.GetLeague(1, cup.AssocID).Id);
    double prizeMoney4Cup = FinanceConfig.CupBaseValue * Math.Pow((double) rating / 99.0, 20.0) / (double) cup.CupOrderIndex;
    if (roundNum == -1)
      roundNum = (int) cup.CurrentRound;
    int num1 = (int) cup.NumRounds - 1;
    int num2 = 0;
    while (num1 >= roundNum)
    {
      if (num2 != 0)
        prizeMoney4Cup /= 2.0;
      --num1;
      ++num2;
    }
    return prizeMoney4Cup;
  }

  public static double AwardPrizeMoney4Cup(Cup cup, int round = -1, bool award = true)
  {
    double prizeMoney4Cup = Economy.GetPrizeMoney4Cup(cup, round);
    if (award)
    {
      ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
      currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].PrizeMoney += prizeMoney4Cup;
      currentManagedClub.Balance += prizeMoney4Cup;
      currentManagedClub.UpdateDomCupBalanceSheet((int) prizeMoney4Cup, (CompetitionID) cup.CupDataID);
      AnalyticsController.TrackCashInEvent("CupPrizeMoney", prizeMoney4Cup);
    }
    return prizeMoney4Cup;
  }

  public static void AwardSpecificMoneyReward(int prizeMoneyReward, string source)
  {
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].PrizeMoney += (double) prizeMoneyReward;
    Game.instance.CurrentManagedClub.Balance += (double) prizeMoneyReward;
    AnalyticsController.TrackCashInEvent(source, (double) prizeMoneyReward);
  }

  public static double GetTotalWinningsForCup(Cup cup)
  {
    double totalWinningsForCup = 0.0;
    for (int round = 0; round < (int) cup.NumRounds; ++round)
      totalWinningsForCup += Economy.AwardPrizeMoney4Cup(cup, round, false);
    return totalWinningsForCup;
  }

  public static void AwardLeaguePhasePostMatchPrize(Fixture fixture, CompetitionID competitionID)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    if ((int) fixture.HomeTeamID != (int) currentUserClubId && (int) fixture.AwayTeamID != (int) currentUserClubId)
      return;
    if ((int) fixture.HomeTeamID == (int) currentUserClubId)
    {
      int prizeMoneyForClub = Economy.GetLeaguePhasePrizeMoneyForClub((int) fixture.homeActualScore, (int) fixture.awayActualScore, competitionID);
      Economy.ApplyPrizeMoneyToClubForContinentalCompetition(competitionID, prizeMoneyForClub);
    }
    else
    {
      if ((int) fixture.AwayTeamID != (int) currentUserClubId)
        return;
      int prizeMoneyForClub = Economy.GetLeaguePhasePrizeMoneyForClub((int) fixture.awayActualScore, (int) fixture.homeActualScore, competitionID);
      Economy.ApplyPrizeMoneyToClubForContinentalCompetition(competitionID, prizeMoneyForClub);
    }
  }

  private static int GetLeaguePhasePrizeMoneyForClub(
    int score,
    int opponentScore,
    CompetitionID competitionId)
  {
    if (score > opponentScore)
      return Economy.GetPrizeMoneyAmountForCompetition(competitionId, PrizeType.LeaguePhaseWinMatch);
    return score == opponentScore ? Economy.GetPrizeMoneyAmountForCompetition(competitionId, PrizeType.LeaguePhaseDrawMatch) : 0;
  }

  public static void AwardGroupStagePrizeMoneyForContinentalResult(
    Fixture fixture,
    CompetitionID competitionID)
  {
    if (fixture.CompetitionID == CompetitionID.CopaSudamerica)
      return;
    short currentUserClubId = Game.GetCurrentUserClubID();
    if ((int) fixture.HomeTeamID != (int) currentUserClubId && (int) fixture.AwayTeamID != (int) currentUserClubId)
      return;
    if ((int) fixture.HomeTeamID == (int) currentUserClubId)
    {
      int prizeMoneyForClub = Economy.GetGroupMatchPrizeMoneyForClub((int) fixture.homeActualScore, (int) fixture.awayActualScore, competitionID);
      Economy.ApplyPrizeMoneyToClubForContinentalCompetition(competitionID, prizeMoneyForClub);
    }
    else
    {
      if ((int) fixture.AwayTeamID != (int) currentUserClubId)
        return;
      int prizeMoneyForClub = Economy.GetGroupMatchPrizeMoneyForClub((int) fixture.awayActualScore, (int) fixture.homeActualScore, competitionID);
      Economy.ApplyPrizeMoneyToClubForContinentalCompetition(competitionID, prizeMoneyForClub);
    }
  }

  private static int GetGroupMatchPrizeMoneyForClub(
    int score,
    int opponentScore,
    CompetitionID competitionId)
  {
    if (score > opponentScore)
      return Economy.GetPrizeMoneyAmountForCompetition(competitionId, PrizeType.GroupMatchWin);
    return score == opponentScore ? Economy.GetPrizeMoneyAmountForCompetition(competitionId, PrizeType.GroupMatchDraw) : 0;
  }

  public static int GetPrizeMoneyAmountForCompetition(CompetitionID compid, PrizeType prizeType)
  {
    int amountForCompetition = 0;
    switch (compid)
    {
      case CompetitionID.UefaChampionsLeague:
        amountForCompetition = Economy.GetChampionsLeaguePrize(prizeType);
        break;
      case CompetitionID.UefaEuropaLeague:
        amountForCompetition = Economy.GetEuropaLeaguePrize(prizeType);
        break;
      case CompetitionID.CopaLibertadores:
        amountForCompetition = Economy.GetCopaLibertadoresPrize(prizeType);
        break;
      case CompetitionID.AfcChampionsLeague:
        amountForCompetition = Economy.GetAFCPrize(prizeType);
        break;
      case CompetitionID.CopaSudamerica:
        amountForCompetition = Economy.GetCopaSudamericanaPrize(prizeType);
        break;
      case CompetitionID.UefaSuperCup:
        amountForCompetition = Economy.GetEuropeanSuperCupPrize(PrizeType.MaxTotal);
        break;
      case CompetitionID.NorthCentralAmerican:
        amountForCompetition = Economy.GetCONCACAFPrize(prizeType);
        break;
      case CompetitionID.ScottishLeagueCup:
        amountForCompetition = Economy.GetScotLeagueCupPrize(prizeType);
        break;
      case CompetitionID.UefaConferenceLeague:
        amountForCompetition = Economy.GetEuropaConferenceLeaguePrize(prizeType);
        break;
    }
    return amountForCompetition;
  }

  public static int AwardPrizeMoneyForContinentalCompetition(
    CompetitionID compID,
    PrizeType prizeType)
  {
    int amountForCompetition = Economy.GetPrizeMoneyAmountForCompetition(compID, prizeType);
    Economy.ApplyPrizeMoneyToClubForContinentalCompetition(compID, amountForCompetition);
    return amountForCompetition;
  }

  public static void ApplyPrizeMoneyToClubForContinentalCompetition(
    CompetitionID compID,
    int prizeMoney)
  {
    if (prizeMoney <= 0)
      return;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].PrizeMoney += (double) prizeMoney;
    Game.instance.CurrentManagedClub.Balance += (double) prizeMoney;
    Game.instance.CurrentManagedClub.UpdateContCupBalanceSheet(prizeMoney, compID);
    AnalyticsController.TrackCashInEvent("ContinentalCupPrize", (double) prizeMoney);
  }

  public static void ApplyPostMatchFinances(
    bool isHomeMatch,
    int attendance,
    eCompetitionType competitiontype)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if (currentManagedClub.BalanceSheet == null || currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet] == null)
      return;
    BalanceSheet postMatchFinances = Economy.GeneratePostMatchFinances(Game.CurrentUserClubData, isHomeMatch, attendance, competitiontype);
    currentManagedClub.Balance += postMatchFinances.Total;
    AnalyticsController.TrackCashInEvent("PostMatch", postMatchFinances.Total);
    currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].AddSheet(postMatchFinances);
  }

  public static BalanceSheet GeneratePostMatchFinances(
    Club club,
    bool isHomeMatch,
    int attendance,
    eCompetitionType competitiontype)
  {
    BalanceSheet postMatchFinances = new BalanceSheet();
    if (isHomeMatch)
    {
      float num = Economy.CalcClubTicketPricePrecise(club);
      postMatchFinances.GateReceipts = ((double) attendance - (double) (attendance / 100 * 20)) * (double) num * 1.6;
      postMatchFinances.Merchandise = (double) attendance * (double) num * 0.16 * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 30));
      postMatchFinances.Merchandise = ValueModifierController.ApplyModifier(ModifierType.Merchandise, postMatchFinances.Merchandise / 100.0 * (double) FinanceConfig.MerchSplit);
      postMatchFinances.Hospitality = (double) attendance * (double) num * 0.16 * (1.0 + (double) Facilities.GetClubzoneRevenueIncrease((byte) 32 /*0x20*/));
      postMatchFinances.Hospitality = postMatchFinances.Hospitality / 100.0 * (double) FinanceConfig.HospitalitySplit;
      postMatchFinances.OtherIncome = (double) attendance * (double) num * 0.05;
      postMatchFinances.GroundMaintenance = postMatchFinances.GateReceipts / 10.0;
    }
    switch (competitiontype)
    {
      case eCompetitionType.League:
        postMatchFinances.TVRevenue = (double) Economy.CalcWeeklyTvMoney(club);
        break;
      case eCompetitionType.Cup:
        postMatchFinances.GateReceipts = (double) (attendance * Economy.CalcClubTicketPrice(club)) * 0.5;
        break;
    }
    return postMatchFinances;
  }
}
