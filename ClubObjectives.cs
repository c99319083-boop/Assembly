// Decompiled with JetBrains decompiler
// Type: ClubObjectives
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubObjectives
{
  public const double LeaguePercentOfTopClubs = 0.4;
  public const double LeaguePercentOfMidToTopClubs = 0.6;
  public const double LeaguePercentOfLowToTopClubs = 0.8;
  public const int NumLeagueTitleChallengers = 3;

  public static void AddCompetitionObjective(ClubObjectiveSubType objectiveType)
  {
    switch (objectiveType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
      case ClubObjectiveSubType.FinishTopPercent:
      case ClubObjectiveSubType.PlayOffsShort:
      case ClubObjectiveSubType.PromotedShort:
      case ClubObjectiveSubType.AvoidRelegation:
        ClubObjectives.AddObjective((ClubObjectivesData) new CompClubObjective(objectiveType, ClubObjectiveLength.Short));
        break;
      default:
        ClubObjectives.AddObjective((ClubObjectivesData) new CompClubObjective(objectiveType, ClubObjectiveLength.Long));
        break;
    }
  }

  public static FinancialObjective GetNewFinancialObjective(ClubObjectiveSubType objectiveType)
  {
    switch (objectiveType)
    {
      case ClubObjectiveSubType.ReduceWage:
      case ClubObjectiveSubType.Profit:
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
        return FinancialObjective.CreateWithPercentage(objectiveType, ClubObjectiveLength.Short, 0.1f);
      case ClubObjectiveSubType.ClubZoneUpgrade:
        int amount1 = Facilities.GetFacilityLevel(Facility.ClubZone) + 1;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Short, (double) amount1);
      case ClubObjectiveSubType.ProfitMaintain:
        return FinancialObjective.CreateWithPercentage(objectiveType, ClubObjectiveLength.Long, 0.1f);
      case ClubObjectiveSubType.UpgradeStadiumLong:
        return FinancialObjective.CreateWithPercentage(objectiveType, ClubObjectiveLength.Long, 0.5f);
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
        int amount2 = Facilities.GetFacilityLevel(Facility.ClubZone) + 3;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Long, (double) amount2);
      case ClubObjectiveSubType.MaintainSquadValue:
        return FinancialObjective.CreateWithPercentage(objectiveType, ClubObjectiveLength.Long, 0.25f);
      case ClubObjectiveSubType.MaxClubZoneLong:
      case ClubObjectiveSubType.MaxYouthLong:
      case ClubObjectiveSubType.MaxTrainingLong:
      case ClubObjectiveSubType.MaxScoutingLong:
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Long, 10.0);
      case ClubObjectiveSubType.YouthUpgrade:
        int amount3 = Facilities.GetFacilityLevel(Facility.YouthAcademy) + 1;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Short, (double) amount3);
      case ClubObjectiveSubType.YouthUpgradeLong:
        int amount4 = Facilities.GetFacilityLevel(Facility.YouthAcademy) + 3;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Long, (double) amount4);
      case ClubObjectiveSubType.TrainingUpgrade:
        int amount5 = Facilities.GetFacilityLevel(Facility.Training) + 1;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Short, (double) amount5);
      case ClubObjectiveSubType.TrainingUpgradeLong:
        int amount6 = Facilities.GetFacilityLevel(Facility.Training) + 3;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Long, (double) amount6);
      case ClubObjectiveSubType.ScoutingUpgrade:
        int amount7 = Facilities.GetFacilityLevel(Facility.Scouting) + 1;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Short, (double) amount7);
      case ClubObjectiveSubType.ScoutingUpgradeLong:
        int amount8 = Facilities.GetFacilityLevel(Facility.Scouting) + 3;
        return FinancialObjective.CreateWithAmount(objectiveType, ClubObjectiveLength.Long, (double) amount8);
      default:
        throw new ArgumentOutOfRangeException(nameof (objectiveType), (object) objectiveType, "Unsupported financial objective type");
    }
  }

  public static void AddFinancialObjective(ClubObjectiveSubType objectiveType)
  {
    ClubObjectives.AddObjective((ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(objectiveType));
  }

  private static GrowthObjective GetNewGrowthObjective(ClubObjectiveSubType objectiveType)
  {
    switch (objectiveType)
    {
      case ClubObjectiveSubType.YoungPlayerMinsShort:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 2500.0);
      case ClubObjectiveSubType.YoungPlayerDevelopment:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 10.0);
      case ClubObjectiveSubType.SignYoungPlayersShort:
      case ClubObjectiveSubType.DominateTrophies:
      case ClubObjectiveSubType.Treble:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 3.0);
      case ClubObjectiveSubType.SignYoungPlayersLong:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 10.0);
      case ClubObjectiveSubType.IncreaseClubValueShort:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 0.1);
      case ClubObjectiveSubType.IncreaseClubValueLong:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 0.25);
      case ClubObjectiveSubType.YoungPlayerMinsLong:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 7500.0);
      case ClubObjectiveSubType.InvestorIncreaseClubRating:
      case ClubObjectiveSubType.UndefeatedConsecutive5:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 5.0);
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgrade:
      case ClubObjectiveSubType.ManagerOfSeason:
      case ClubObjectiveSubType.PlayerGetsTeamMonth:
      case ClubObjectiveSubType.ContractExtensionKeyPlayer:
      case ClubObjectiveSubType.LetGoUnhappyPlayer:
      case ClubObjectiveSubType.PromoteYouth:
      case ClubObjectiveSubType.SignFreeAgent:
      case ClubObjectiveSubType.ManagerOfMonth:
      case ClubObjectiveSubType.BreakTransferRecord:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 1.0);
      case ClubObjectiveSubType.MaxYouthLong:
      case ClubObjectiveSubType.MaxTrainingLong:
      case ClubObjectiveSubType.MaxScoutingLong:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 1.0);
      case ClubObjectiveSubType.PlayMatches10:
      case ClubObjectiveSubType.WinMatches10:
      case ClubObjectiveSubType.Score10:
      case ClubObjectiveSubType.CleanSheets10:
      case ClubObjectiveSubType.RecruitPlayers10:
      case ClubObjectiveSubType.TrainingSessions10:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 10.0);
      case ClubObjectiveSubType.PlayMatches25:
      case ClubObjectiveSubType.WinMatches25:
      case ClubObjectiveSubType.CleanSheets25:
      case ClubObjectiveSubType.RecruitPlayers25:
      case ClubObjectiveSubType.TrainingSessions25:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 25.0);
      case ClubObjectiveSubType.PlayMatches100:
      case ClubObjectiveSubType.WinMatches100:
      case ClubObjectiveSubType.CleanSheets100:
      case ClubObjectiveSubType.RecruitPlayers100:
      case ClubObjectiveSubType.TrainingSessions100:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 100.0);
      case ClubObjectiveSubType.PlayMatches250:
      case ClubObjectiveSubType.WinMatches250:
      case ClubObjectiveSubType.CleanSheets250:
      case ClubObjectiveSubType.RecruitPlayers250:
      case ClubObjectiveSubType.TrainingSessions250:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 250.0);
      case ClubObjectiveSubType.PlayMatches500:
      case ClubObjectiveSubType.WinMatches500:
      case ClubObjectiveSubType.CleanSheets500:
      case ClubObjectiveSubType.RecruitPlayers500:
      case ClubObjectiveSubType.TrainingSessions500:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 500.0);
      case ClubObjectiveSubType.PlayMatches1000:
      case ClubObjectiveSubType.WinMatches1000:
      case ClubObjectiveSubType.CleanSheets1000:
      case ClubObjectiveSubType.RecruitPlayers1000:
      case ClubObjectiveSubType.TrainingSessions1000:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 1000.0);
      case ClubObjectiveSubType.Score50:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 50.0);
      case ClubObjectiveSubType.Score250:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 250.0);
      case ClubObjectiveSubType.Score750:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 750.0);
      case ClubObjectiveSubType.Score1500:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 1500.0);
      case ClubObjectiveSubType.Score2500:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 2500.0);
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 10.0);
      case ClubObjectiveSubType.CupWinner:
      case ClubObjectiveSubType.CupRun:
        short firstCupIdForCountry = CupData.GetFirstCupIDForCountry(Game.CurrentUserClubAssociationID);
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, (double) firstCupIdForCountry);
      case ClubObjectiveSubType.Quadruple:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 4.0);
      case ClubObjectiveSubType.RetainLeague:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 2.0);
      case ClubObjectiveSubType.ThreeConsecutiveLeagues:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Long, 3.0);
      case ClubObjectiveSubType.ScoreLeagueGoals:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 30.0);
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        return new GrowthObjective(objectiveType, ClubObjectiveLength.Short, 20.0);
      case ClubObjectiveSubType.BeatRivals:
        return ClubObjectives.GetRivalsObjective();
      default:
        throw new ArgumentOutOfRangeException(nameof (objectiveType), (object) objectiveType, "Unsupported growth objective type");
    }
  }

  public static void AddGrowthObjective(ClubObjectiveSubType objectiveType)
  {
    ClubObjectives.AddObjective((ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(objectiveType));
  }

  private static GrowthObjective GetRivalsObjective()
  {
    List<short> bitterLeagueRivals = Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClub.ClubID].GetListBitterLeagueRivals();
    if (bitterLeagueRivals.Count <= 0)
      return (GrowthObjective) null;
    int index = new Random().Next(bitterLeagueRivals.Count);
    return new GrowthObjective(ClubObjectiveSubType.BeatRivals, ClubObjectiveLength.Short, (double) bitterLeagueRivals[index]);
  }

  private static void AddObjective(ClubObjectivesData objective)
  {
    if (objective == null || Game.instance.ManagedClubProfile.ObjectivesList.TryGetObjective(objective.SubType, out ClubObjectivesData _))
      return;
    Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives.Add(objective);
  }

  public static void RemoveObjective(ClubObjectivesData objective)
  {
    if (objective == null)
      return;
    Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives.Remove(objective);
  }

  public static ClubObjectivesData InsertNextMilestoneForClaimedObjective(
    ClubObjectivesData claimedObjective)
  {
    ClubObjectivesData claimedObjective1 = ClubObjectives.GetNextMilestoneForClaimedObjective(claimedObjective.SubType);
    claimedObjective1?.UpdateObjectiveProgressDynamically((int) claimedObjective.GetCurrentAmount());
    ClubObjectives.AddObjective(claimedObjective1);
    return claimedObjective1;
  }

  public static ClubObjectivesData GetNextMilestoneForClaimedObjective(
    ClubObjectiveSubType claimedObjectiveType)
  {
    switch (claimedObjectiveType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RetainLeague);
      case ClubObjectiveSubType.ClubZoneUpgrade:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.ClubZoneUpgradeLong);
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.MaxClubZoneLong);
      case ClubObjectiveSubType.YouthUpgrade:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.YouthUpgradeLong);
      case ClubObjectiveSubType.YouthUpgradeLong:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.MaxYouthLong);
      case ClubObjectiveSubType.TrainingUpgrade:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.TrainingUpgradeLong);
      case ClubObjectiveSubType.TrainingUpgradeLong:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.MaxTrainingLong);
      case ClubObjectiveSubType.ScoutingUpgrade:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.ScoutingUpgradeLong);
      case ClubObjectiveSubType.ScoutingUpgradeLong:
        return (ClubObjectivesData) ClubObjectives.GetNewFinancialObjective(ClubObjectiveSubType.MaxScoutingLong);
      case ClubObjectiveSubType.PlayMatches10:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.PlayMatches25);
      case ClubObjectiveSubType.PlayMatches25:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.PlayMatches100);
      case ClubObjectiveSubType.PlayMatches100:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.PlayMatches250);
      case ClubObjectiveSubType.PlayMatches250:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.PlayMatches500);
      case ClubObjectiveSubType.PlayMatches500:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.PlayMatches1000);
      case ClubObjectiveSubType.WinMatches10:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.WinMatches25);
      case ClubObjectiveSubType.WinMatches25:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.WinMatches100);
      case ClubObjectiveSubType.WinMatches100:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.WinMatches250);
      case ClubObjectiveSubType.WinMatches250:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.WinMatches500);
      case ClubObjectiveSubType.WinMatches500:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.WinMatches1000);
      case ClubObjectiveSubType.Score10:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.Score50);
      case ClubObjectiveSubType.Score50:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.Score250);
      case ClubObjectiveSubType.Score250:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.Score750);
      case ClubObjectiveSubType.Score750:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.Score1500);
      case ClubObjectiveSubType.Score1500:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.Score2500);
      case ClubObjectiveSubType.CleanSheets10:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.CleanSheets25);
      case ClubObjectiveSubType.CleanSheets25:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.CleanSheets100);
      case ClubObjectiveSubType.CleanSheets100:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.CleanSheets250);
      case ClubObjectiveSubType.CleanSheets250:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.CleanSheets500);
      case ClubObjectiveSubType.CleanSheets500:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.CleanSheets1000);
      case ClubObjectiveSubType.RecruitPlayers10:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RecruitPlayers25);
      case ClubObjectiveSubType.RecruitPlayers25:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RecruitPlayers100);
      case ClubObjectiveSubType.RecruitPlayers100:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RecruitPlayers250);
      case ClubObjectiveSubType.RecruitPlayers250:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RecruitPlayers500);
      case ClubObjectiveSubType.RecruitPlayers500:
        return (ClubObjectivesData) ClubObjectives.GetNewGrowthObjective(ClubObjectiveSubType.RecruitPlayers1000);
      default:
        return (ClubObjectivesData) null;
    }
  }

  public static OverallObjective SetSeasonObjective()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    int predictedLeaguePosition = currentUserClubData.PredictedLeaguePosition;
    int count = LeagueList.GetLeagueFromSeason(currentUserClubData.LeagueID).PredictedStandings.Count;
    int num1 = (int) Math.Ceiling(0.4 * (double) count);
    int num2 = (int) Math.Ceiling(0.6 * (double) count);
    int num3 = (int) Math.Ceiling(0.8 * (double) count);
    if (predictedLeaguePosition <= 3)
      return OverallObjective.ChallengeForTitle;
    if (predictedLeaguePosition <= num1)
      return OverallObjective.Playoffs;
    if (predictedLeaguePosition <= num2)
      return OverallObjective.TopHalfTable;
    return predictedLeaguePosition <= num3 ? OverallObjective.MidTable : OverallObjective.BattleRelegation;
  }

  public static void PopulateClubObjectives(OverallObjective overallObjective)
  {
    ClubObjectives.PopulateCompObjectives(overallObjective);
    ClubObjectives.PopulateFinancialObjectives();
    ClubObjectives.PopulateGrowthObjectives(overallObjective);
  }

  public static void PopulateCompObjectives(OverallObjective overallObjective)
  {
    if ((Game.CurrentUserClubData.Division == (byte) 0 ? 1 : (Game.CurrentUserClubAssociation.NumberOfDivisions == 1 ? 1 : 0)) != 0)
    {
      switch (overallObjective)
      {
        case OverallObjective.ChallengeForTitle:
          if (ObjectivesController.Instance.GetActiveClubObjective(ClubObjectiveSubType.RetainLeague) == null)
            ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.WinLeagueShort);
          if (!ClubObjectives.IsTopInContinent(20))
            break;
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.WinContComp);
          break;
        case OverallObjective.Playoffs:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.FinishTopPercent);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.QualifyCont);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.WinLeagueLong);
          break;
        case OverallObjective.TopHalfTable:
        case OverallObjective.MidTable:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.FinishTopPercent);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.WinLeagueLong);
          break;
        case OverallObjective.BattleRelegation:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.MaintainLeagueStatus);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.AvoidRelegation);
          break;
      }
    }
    else
    {
      switch (overallObjective)
      {
        case OverallObjective.ChallengeForTitle:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.PromotedShort);
          break;
        case OverallObjective.Playoffs:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.PromotedShort);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.PlayOffsShort);
          break;
        case OverallObjective.TopHalfTable:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.PromotedLong);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.FinishTopPercent);
          break;
        case OverallObjective.MidTable:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.FinishTopPercent);
          break;
        default:
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.AvoidRelegation);
          ClubObjectives.AddCompetitionObjective(ClubObjectiveSubType.MaintainLeagueStatus);
          break;
      }
    }
  }

  private static bool IsTopInContinent(int percent)
  {
    Continent continentId = Game.CurrentUserClubCountryData.ContinentId;
    List<short> source = new List<short>();
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null && countryData.ContinentId == continentId)
        source.AddRange((IEnumerable<short>) Game.instance.g_association[countryData.ID].GetTopDivisionClubs());
    }
    List<short> list = source.OrderByDescending<short, byte>((Func<short, byte>) (i => Game.clubData(i).AverageRating)).ToList<short>();
    int num = list.Count * percent / 100;
    return list.IndexOf(Game.GetCurrentUserClubID()) <= num;
  }

  private static void AddUpgradeObjectiveIfRequired(
    Facility facilityType,
    ClubObjectiveSubType objectiveType)
  {
    if (10 - Facilities.GetFacilityLevel(facilityType) <= 3)
      return;
    ClubObjectives.AddFinancialObjective(objectiveType);
  }

  private static void PopulateFinancialObjectives()
  {
    ClubObjectivesList clubObjectivesList = new ClubObjectivesList();
    int stadiumSize = Club.GetStadiumSize(Game.GetCurrentUserClubID());
    if ((double) stadiumSize < 115200.0)
    {
      double num1 = (double) stadiumSize * 0.5;
      double num2 = (double) stadiumSize * 0.1;
      if ((double) stadiumSize + num2 < 128000.0)
        ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.UpgradeStadiumCapacity);
      if ((double) stadiumSize + num1 < 128000.0)
        ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.UpgradeStadiumLong);
    }
    Club currentUserClubData = Game.CurrentUserClubData;
    double num = Economy.GetIncomeProjection(currentUserClubData, 12).Sum();
    if (Economy.GetWageProjection(currentUserClubData, 12, Game.instance.CurrentDate).Sum() > num)
      ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.ReduceWage);
    ClubObjectives.AddUpgradeObjectiveIfRequired(Facility.ClubZone, ClubObjectiveSubType.ClubZoneUpgrade);
    ClubObjectives.AddUpgradeObjectiveIfRequired(Facility.YouthAcademy, ClubObjectiveSubType.YouthUpgrade);
    ClubObjectives.AddUpgradeObjectiveIfRequired(Facility.Training, ClubObjectiveSubType.TrainingUpgrade);
    ClubObjectives.AddUpgradeObjectiveIfRequired(Facility.Scouting, ClubObjectiveSubType.ScoutingUpgrade);
    ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.Profit);
    ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.ProfitMaintain);
    ClubObjectives.AddFinancialObjective(ClubObjectiveSubType.MaintainSquadValue);
  }

  private static void PopulateGrowthObjectives(OverallObjective overallObjective)
  {
    if (overallObjective == OverallObjective.ChallengeForTitle)
    {
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ThreeConsecutiveLeagues);
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.CupWinner);
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.Quadruple);
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.Treble);
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.DominateTrophies);
    }
    else
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.CupRun);
    if (!Season.IsFirstSeason())
      ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.BreakTransferRecord);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.InvestorIncreaseClubRating);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.YoungPlayerMinsShort);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.YoungPlayerDevelopment);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.SignYoungPlayersShort);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.IncreaseClubValueShort);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.SignYoungPlayersLong);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.YoungPlayerMinsLong);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.IncreaseClubValueLong);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ManagerOfSeason);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.PlayMatches10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.WinMatches10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.Score10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.CleanSheets10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.RecruitPlayers10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.TrainingSessions10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.PlayerGetsTeamMonth);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ContractExtensionKeyPlayer);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.LetGoUnhappyPlayer);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.PromoteYouth);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.SignFreeAgent);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ManagerOfMonth);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.SeasonGoalDifferencePlus10);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.UndefeatedConsecutive5);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ScoreLeagueGoals);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.ConcedeLeagueGoals);
    ClubObjectives.AddGrowthObjective(ClubObjectiveSubType.BeatRivals);
  }
}
