// Decompiled with JetBrains decompiler
// Type: IBalanceTracker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public interface IBalanceTracker
{
  void InitTeams();

  Dictionary<short, ClubBalanceTracker> GetClubBalanceTrackers();

  void SetTeamInfo();

  void AddSeasonTicketSales();

  void AddWeeklyBalanceSheet();

  void AddPostMatchFinances(Fixture fixture);

  void AddLeaguePhaseFinances(Competition continentalComp);

  void AddAssociationPrizeMoneyForLeagues(Association association);

  void AddPrizeMoney(short clubId, double prizeMoney);

  void AddObjectivePrize(double prize);

  void AddSeasonEndFinances();

  void AwardPrizeMoneyToClubs(List<short> clubIds, double prizeMoney);

  void AddPrizeForMatchWinner(Fixture fixture, int result, double prize);
}
