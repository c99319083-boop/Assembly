// Decompiled with JetBrains decompiler
// Type: BalanceTracker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
public class BalanceTracker
{
  public static IBalanceTracker Instance { get; set; }

  [Conditional("TRACK_BALANCE")]
  public static void Init(IBalanceTracker instance)
  {
    BalanceTracker.Instance = instance;
    BalanceTracker.Instance?.InitTeams();
  }

  public static Dictionary<short, ClubBalanceTracker> GetClubTrackers()
  {
    return BalanceTracker.Instance?.GetClubBalanceTrackers();
  }

  [Conditional("TRACK_BALANCE")]
  public static void SetTeamInfo() => BalanceTracker.Instance?.SetTeamInfo();

  [Conditional("TRACK_BALANCE")]
  public static void AddSeasonTicketSales() => BalanceTracker.Instance?.AddSeasonTicketSales();

  [Conditional("TRACK_BALANCE")]
  public static void AddWeeklyBalanceSheet() => BalanceTracker.Instance?.AddWeeklyBalanceSheet();

  [Conditional("TRACK_BALANCE")]
  public static void AddPostMatchFinances(Fixture fixture)
  {
    BalanceTracker.Instance?.AddPostMatchFinances(fixture);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddLeaguePhaseFinances(Competition continentalComp)
  {
    BalanceTracker.Instance?.AddLeaguePhaseFinances(continentalComp);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddAssociationPrizeMoneyForLeagues(Association association)
  {
    BalanceTracker.Instance?.AddAssociationPrizeMoneyForLeagues(association);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddObjectivePrize(double prize)
  {
    BalanceTracker.Instance?.AddObjectivePrize(prize);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddSeasonEndFinances() => BalanceTracker.Instance?.AddSeasonEndFinances();

  [Conditional("TRACK_BALANCE")]
  public static void AwardPrizeMoneyToClubs(List<short> clubIds, double prizeMoney)
  {
    BalanceTracker.Instance?.AwardPrizeMoneyToClubs(clubIds, prizeMoney);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddPrizeMoney(short clubId, double prizeMoney)
  {
    BalanceTracker.Instance?.AddPrizeMoney(clubId, prizeMoney);
  }

  [Conditional("TRACK_BALANCE")]
  public static void AddPrizeForMatchWinner(Fixture fixture, int result, double prize)
  {
    BalanceTracker.Instance?.AddPrizeForMatchWinner(fixture, result, prize);
  }
}
