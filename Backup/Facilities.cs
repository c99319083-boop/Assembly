// Decompiled with JetBrains decompiler
// Type: Facilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class Facilities
{
  public const int MaxFacilityLevel = 10;

  public static Facility GetFacilityConstantFromScreenID(int screenID)
  {
    switch (screenID)
    {
      case 13:
      case 67:
      case 68:
      case 69:
        return Facility.Training;
      case 20:
      case 64 /*0x40*/:
      case 65:
      case 66:
        return Facility.Scouting;
      case 41:
      case 62:
      case 63 /*0x3F*/:
      case 72:
        return Facility.YouthAcademy;
      case 73:
      case 74:
      case 75:
      case 102:
        return Facility.ClubZone;
      default:
        return Facility.ClubZone;
    }
  }

  public static double CalcTotalClubzoneBonus()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    int num1 = Economy.CalcClubAttendance(currentUserClubData, false);
    double num2 = (double) (Economy.CalcClubTicketPrice(currentUserClubData, false) * num1 * 20);
    double num3 = (double) (Economy.CalcClubTicketPrice(currentUserClubData) * num1 * 20) - num2;
    double num4 = (double) (Economy.CalcWeeklyTvMoney(currentUserClubData, false) * 52);
    double num5 = (double) (Economy.CalcWeeklyTvMoney(currentUserClubData) * 52);
    double num6 = num3 + (num5 - num4);
    double num7 = (double) (Economy.GetMerchEstimate(currentUserClubData, false) * 52);
    double num8 = (double) (Economy.GetMerchEstimate(currentUserClubData) * 52);
    double num9 = num6 + (num8 - num7);
    double num10 = (double) (Economy.GetHospitalityEstimate(currentUserClubData, false) * 52);
    double num11 = (double) (Economy.GetHospitalityEstimate(currentUserClubData) * 52);
    return num9 + (num11 - num10);
  }

  public static void ProcessUpgrades()
  {
    for (int index = Game.instance.FacilityManager.FacilityUnlocksInProgress.Count - 1; index >= 0; --index)
    {
      FacilityUnlock unlock = Game.instance.FacilityManager.FacilityUnlocksInProgress[index];
      DateTime currentDate = Game.instance.CurrentDate;
      if (currentDate.Date == unlock.UnlockDate.Date)
      {
        Facilities.UpgradeFacility(unlock.FacilityID);
      }
      else
      {
        DateTime date1 = unlock.UnlockDate.Date;
        currentDate = Game.instance.CurrentDate;
        DateTime date2 = currentDate.Date;
        if ((date1 - date2).Days <= 7)
          NotificationController.Instance.ScheduleFacilityFinishSoonNotification(unlock);
      }
    }
  }

  public static void UpgradeFacility(Facility tree)
  {
    Game.instance.CurrentFacilities.FacilityLevels[tree]++;
    if (Game.instance.CurrentFacilities.FacilityLevels[tree] > FacilitiesConstants.CONST_FACILITY_TECH_TREES[tree].Levels.Count)
      Game.instance.CurrentFacilities.FacilityLevels[tree] = FacilitiesConstants.CONST_FACILITY_TECH_TREES[tree].Levels.Count;
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.FacilityComplete);
    Facilities.RemoveFacilityFromInProgress(tree);
    if ((UnityEngine.Object) UI.GetInstance().facilities3DPrefab != (UnityEngine.Object) null && UI.GetInstance().facilities3DPrefab.activeSelf)
      UI.GetInstance().Facilities3D.CheckForUpdatedModels();
    if (tree == Facility.Training)
      Game.instance.g_trainingManager.SetDrillsAvailable();
    ObjectivesController.Instance.UpdateObjectivesPostFacilityUpgrade(tree);
    App.SaveNextContinue = true;
    Save.SaveData(Save.CurrentSlot, false);
    EventManager.Instance.Trigger<OnFacilityUpgradedEvent>(new OnFacilityUpgradedEvent(tree));
    Facilities.SendUpgradeCompleteTask(tree);
  }

  private static void SendUpgradeCompleteTask(Facility tree)
  {
    int screenID = 0;
    switch (tree)
    {
      case Facility.ClubZone:
        screenID = 102;
        break;
      case Facility.YouthAcademy:
        screenID = 41;
        break;
      case Facility.Training:
        screenID = 13;
        break;
      case Facility.Scouting:
        screenID = 20;
        break;
    }
    TasklistManager.CreateTask(TaskType.FacilityUpgradeComplete, true, screenID);
  }

  public static string GetAnalyticsName(Facility tree)
  {
    switch (tree)
    {
      case Facility.ClubZone:
        return "clubZone";
      case Facility.YouthAcademy:
        return "youth";
      case Facility.Training:
        return "training";
      case Facility.Scouting:
        return "scout";
      default:
        return string.Empty;
    }
  }

  public static void RemoveFacilityFromInProgress(Facility id)
  {
    bool flag = false;
    for (int index = Game.instance.FacilityManager.FacilityUnlocksInProgress.Count - 1; index >= 0; --index)
    {
      FacilityUnlock facilityUnlock = Game.instance.FacilityManager.FacilityUnlocksInProgress[index];
      if (facilityUnlock.FacilityID == id)
        Game.instance.FacilityManager.FacilityUnlocksInProgress.RemoveAt(index);
      else if (facilityUnlock.FacilityID != id && (facilityUnlock.UnlockDate.Date - Game.instance.CurrentDate.Date).Days <= 7)
        flag = true;
    }
    if (flag)
      return;
    NotificationController.Instance.CancelNotificationByType(6);
  }

  public static string GetUpgradeName(byte facilityUpgrade)
  {
    switch (facilityUpgrade)
    {
      case 0:
        return Translation.GetText("training-drills");
      case 1:
        return Translation.GetText("training-capacity");
      case 2:
        return Translation.GetText("training-type-goalkeeping");
      case 3:
        return Translation.GetText("defending");
      case 4:
        return Translation.GetText("attacking");
      case 5:
        return Translation.GetText("technical");
      case 6:
        return Translation.GetText("tactical");
      case 7:
        return Translation.GetText("attr-type-physical");
      case 10:
        return Translation.GetText("youth-intake-size");
      case 11:
        return Translation.GetText("youth-intake-freq");
      case 12:
        return Translation.GetText("youth-upgrade-quality");
      case 14:
        return Translation.GetText("youth-per-intake");
      case 15:
        return Translation.GetText("facilities-capacity");
      case 16 /*0x10*/:
        return Translation.GetText("compatibility");
      case 18:
        return Translation.GetText("potential-accuracy");
      case 19:
        return Translation.GetText("youth-training");
      case 20:
        return Translation.GetText("number-of-scouts");
      case 21:
        return Translation.GetText("report-return-time");
      case 22:
        return Translation.GetText("nations-selectable");
      case 23:
        return Translation.GetText("positions-selectable");
      case 24:
        return Translation.GetText("results-returned");
      case 25:
        return Translation.GetText("base-rating");
      case 26:
        return Translation.GetText("potential-accuracy");
      case 27:
        return Translation.GetText("compatibility-accuracy");
      case 28:
        return Translation.GetText("ticket-price");
      case 29:
        return Translation.GetText("tv-revenue");
      case 30:
        return Translation.GetText("merchandise");
      case 32 /*0x20*/:
        return Translation.GetText("hospitality");
      case 34:
        return Translation.GetText("injury-prevention");
      case 35:
        return Translation.GetText("injury-recovery");
      case 36:
        return Translation.GetText("coach-report-title");
      default:
        return "UNKNOWN";
    }
  }

  public static string GetUpgradeIncreaseString(byte facilityUpgrade)
  {
    switch (facilityUpgrade)
    {
      case 0:
        return Translation.GetText("per-week");
      case 1:
        return Translation.GetText("search-Players").ToLower();
      case 2:
      case 3:
      case 4:
      case 5:
      case 6:
      case 7:
        return $"+{FacilitiesConfig.TRAINING_DRILL_EFFECT.ToString()}%";
      case 10:
      case 14:
        return Translation.GetText("search-Players").ToLower();
      case 11:
        return Translation.GetText("weeks").ToLower();
      case 12:
        return "+" + FacilitiesConfig.YOUTH_ABILITY_INCREASE.ToString();
      case 16 /*0x10*/:
        return $"+{FacilitiesConfig.YOUTH_COMPATIBLITY_EFFECT.ToString()}%";
      case 18:
        return FacilitiesConfig.RANGE_DECREASE_AMOUNT.ToString();
      case 19:
        return $"+{FacilitiesConfig.YOUTH_TRAINING_EFFECT.ToString()}%";
      case 21:
        return Translation.GetText("days").ToLower();
      case 24:
        return Translation.GetText("search-Players").ToLower();
      case 25:
        return FacilitiesConfig.RANGE_DECREASE_AMOUNT.ToString();
      case 26:
        return FacilitiesConfig.RANGE_DECREASE_AMOUNT.ToString();
      case 27:
        return $"+{FacilitiesConfig.YOUTH_COMPATIBLITY_EFFECT.ToString()}%";
      case 28:
        return $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.CalcNextLevelTicketIncome())} {Translation.GetText("per-season")}";
      case 29:
        return $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.CalcNextLevelTVIncome())} {Translation.GetText("per-season")}";
      case 30:
        return $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.GetNextLevelMerchIncome())} {Translation.GetText("per-season")}";
      case 32 /*0x20*/:
        return $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.GetNextLevelHospitalityIncome())} {Translation.GetText("per-season")}";
      case 34:
        return $"+{FacilitiesConfig.CLUB_INJURY_PREVENTION_EFFECT.ToString()}%";
      case 35:
        return $"+{FacilitiesConfig.CLUB_INJURY_RECOVERY_EFFECT.ToString()}%";
      case 36:
        return "+" + FacilitiesConfig.SCOUTING_COACH_EFFECT.ToString();
      default:
        return "";
    }
  }

  public static bool ShowStarForUpgrade(byte facilityUpgrade)
  {
    switch (facilityUpgrade)
    {
      case 12:
      case 16 /*0x10*/:
      case 18:
      case 19:
      case 26:
      case 27:
        return true;
      default:
        return false;
    }
  }

  public static int GetTrainingDrillsAmount(int level)
  {
    int upgradeIncrease = Facilities.GetUpgradeIncrease((byte) 0, level);
    if (ManagerTraitsController.Instance.UserHasTrait(TraitId.EfficientTraining))
      ++upgradeIncrease;
    return upgradeIncrease;
  }

  public static int GetTrainingCapacity(int level)
  {
    return FacilitiesConfig.TRAINING_CAPACITY_BASE_AMOUNT + Facilities.GetUpgradeIncrease((byte) 1, level);
  }

  public static int GetScoutReturnTime(int level)
  {
    return FacilitiesConfig.SCOUT_REPORT_RETURN_TIME_BASE_AMOUNT + Facilities.GetUpgradeIncrease((byte) 21, level);
  }

  public static int GetValueForNonStarUpgrade(byte facilityUpgrade, int level)
  {
    switch (facilityUpgrade)
    {
      case 0:
        return Facilities.GetTrainingDrillsAmount(level);
      case 1:
        return Facilities.GetTrainingCapacity(level);
      case 10:
        return YouthAcademy.GetIntakeSize(level);
      case 11:
        return YouthAcademy.GetYouthIntakeWeeks(level);
      case 14:
        return YouthAcademy.GetPerIntakeAmount(level);
      case 15:
        return YouthAcademy.GetCapacity(level);
      case 20:
        return Scouting.GetNoOfScouts(level);
      case 21:
        return Scouting.GetScoutReportReturnTime(level);
      case 22:
        return Scouting.GetNationsSelectable(level);
      case 23:
        return Scouting.GetPositionsSelectable(level);
      case 24:
        return Scouting.GetResultsAmount(level);
      default:
        DebugSM.LogError("Error, facility upgrade not found: " + Facilities.GetUpgradeName(facilityUpgrade));
        return 0;
    }
  }

  public static bool ShouldUpgradeShowStarRating(byte facilityUpgrade)
  {
    switch (facilityUpgrade)
    {
      case 0:
      case 1:
      case 10:
      case 11:
      case 14:
      case 15:
      case 20:
      case 21:
      case 22:
      case 23:
      case 24:
        return false;
      case 2:
      case 3:
      case 4:
      case 5:
      case 6:
      case 7:
      case 12:
      case 16 /*0x10*/:
      case 18:
      case 19:
      case 25:
      case 26:
      case 27:
      case 28:
      case 29:
      case 30:
      case 32 /*0x20*/:
      case 34:
      case 35:
      case 36:
        return true;
      default:
        return false;
    }
  }

  public static int GetUpgradeIncrease(byte facilityUpgrade, int level)
  {
    switch (facilityUpgrade)
    {
      case 0:
        if (level < (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_1)
          return FacilitiesConfig.TRAINING_DRILLS_BASE_AMOUNT;
        if (level >= (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels[(int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels[(int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels[(int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels[(int) FacilitiesConfig.TRAINING_DRILL_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels[9].Benefits[facilityUpgrade];
      case 1:
        return level * 2;
      case 10:
        if (level < (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_SIZE_LEVEL_BENEFIT_5 - 1].Benefits[facilityUpgrade];
      case 11:
        return level * -2;
      case 14:
        if (level < (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_INTAKE_PER_LEVEL_BENEFIT_5 - 1].Benefits[facilityUpgrade];
      case 15:
        if (level < (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels[(int) FacilitiesConfig.YOUTH_CAPACITY_LEVEL_BENEFIT_5 - 1].Benefits[facilityUpgrade];
      case 20:
        if (level < (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[9].Benefits[facilityUpgrade];
      case 21:
        return level;
      case 22:
        if (level < (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_4 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_NATION_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade];
      case 23:
        if (level < (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_4 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_POSITION_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade];
      case 24:
        if (level < (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_1)
          return 0;
        if (level >= (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_1 && level < (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_2)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_1 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_2 && level < (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_3)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_2 - 1].Benefits[facilityUpgrade];
        if (level >= (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_3 && level < (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_4)
          return (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_3 - 1].Benefits[facilityUpgrade];
        return level >= (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_4 && level < (int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_5 ? (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[(int) FacilitiesConfig.SCOUT_RESULTS_LEVEL_BENEFIT_4 - 1].Benefits[facilityUpgrade] : (int) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels[9].Benefits[facilityUpgrade];
      default:
        DebugSM.LogError($"Error: no facility upgrade found for ID: {facilityUpgrade.ToString()}. Try GetUpgradeLevel() instead.");
        return 0;
    }
  }

  public static float GetClubzoneRevenueIncrease(byte facilityUpgrade)
  {
    return (float) Facilities.GetUpgradeLevel((int) facilityUpgrade) * FacilitiesConfig.CLUB_REVENUE_INCREASE;
  }

  public static float GetNextLevelClubzoneRevenueIncrease(byte facilityUpgrade)
  {
    return (float) (Facilities.GetUpgradeLevel((int) facilityUpgrade) + 1) * FacilitiesConfig.CLUB_REVENUE_INCREASE;
  }

  public static float GetClubzoneInjuryPrevention()
  {
    return (float) Facilities.GetUpgradeLevel(34) * FacilitiesConfig.CLUB_INJURY_PREVENTION_EFFECT;
  }

  public static float GetClubzoneInjuryRecovery()
  {
    return (float) Facilities.GetUpgradeLevel(35) * FacilitiesConfig.CLUB_INJURY_RECOVERY_EFFECT;
  }

  public static int GetUpgradeLevel(int facilityUpgrade)
  {
    switch (facilityUpgrade)
    {
      case 2:
      case 4:
      case 6:
        return Convert.ToInt32(Math.Ceiling((Decimal) Facilities.GetFacilityLevel(Facility.Training) / 2M));
      case 3:
      case 5:
      case 7:
        return Convert.ToInt32(Math.Floor((Decimal) Facilities.GetFacilityLevel(Facility.Training) / 2M));
      case 12:
        return Facilities.GetFacilityLevel(Facility.YouthAcademy);
      case 16 /*0x10*/:
      case 18:
        return Convert.ToInt32(Math.Floor((Decimal) Facilities.GetFacilityLevel(Facility.YouthAcademy) / 2M));
      case 19:
        return Convert.ToInt32(Math.Ceiling((Decimal) Facilities.GetFacilityLevel(Facility.YouthAcademy) / 2M));
      case 25:
      case 27:
        return Convert.ToInt32(Math.Ceiling((Decimal) Facilities.GetFacilityLevel(Facility.Scouting) / 2M));
      case 26:
      case 36:
        return Convert.ToInt32(Math.Floor((Decimal) Facilities.GetFacilityLevel(Facility.Scouting) / 2M));
      case 28:
      case 29:
      case 30:
      case 32 /*0x20*/:
      case 34:
      case 35:
        return Facilities.GetFacilityLevel(Facility.ClubZone);
      default:
        DebugSM.LogError($"Error: no upgrade level foundfor ID: {facilityUpgrade.ToString()}. Try GetUpgradeIncrease() instead.");
        return 0;
    }
  }

  public static int GetFacilityLevel(Facility id)
  {
    return Game.instance.g_ClubFacilities.Count == 0 ? 0 : Game.instance.CurrentFacilities.FacilityLevels[id];
  }

  public static FacilityLevel GetNextLevel(Facility id)
  {
    int facilityLevel = Game.instance.CurrentFacilities.FacilityLevels[id];
    return facilityLevel == FacilitiesConstants.CONST_FACILITY_TECH_TREES[id].Levels.Count ? (FacilityLevel) null : FacilitiesConstants.CONST_FACILITY_TECH_TREES[id].Levels[facilityLevel];
  }

  public static int GetNextLevelCost(Facility facilityID, int upgradeLevel)
  {
    return facilityID == Facility.ClubZone ? (int) ((double) (Economy.GetNextLevelHospitalityIncome() + Economy.GetNextLevelMerchIncome() + Economy.CalcNextLevelTicketIncome() + Economy.CalcNextLevelTVIncome()) * 0.75) : (int) ((double) FacilitiesConfig.FACILITY_UPGRADE_COST * (Math.Pow((double) upgradeLevel, 1.1) / (Math.Pow(99.0, 9.0) / Math.Pow((double) Game.CurrentUserClubData.AverageRating, 9.0))));
  }

  public static int GetNumLevels(Facility facilityID)
  {
    return FacilitiesConstants.CONST_FACILITY_TECH_TREES[facilityID].Levels.Count;
  }

  public static bool IsFacilityInProgress(Facility id)
  {
    for (int index = 0; index < Game.instance.FacilityManager.FacilityUnlocksInProgress.Count; ++index)
    {
      if (Game.instance.FacilityManager.FacilityUnlocksInProgress[index].FacilityID == id)
        return true;
    }
    return false;
  }

  public static FacilityUnlock GetUnlockInProgress(Facility id)
  {
    for (int index = 0; index < Game.instance.FacilityManager.FacilityUnlocksInProgress.Count; ++index)
    {
      if (Game.instance.FacilityManager.FacilityUnlocksInProgress[index].FacilityID == id)
        return Game.instance.FacilityManager.FacilityUnlocksInProgress[index];
    }
    return (FacilityUnlock) null;
  }

  public static string GetFacilityName(Facility facilityID)
  {
    switch (facilityID)
    {
      case Facility.ClubZone:
        return Translation.GetText("club-zone");
      case Facility.YouthAcademy:
        return Translation.GetText("youth-academy");
      case Facility.Training:
        return Translation.GetText("training");
      case Facility.Scouting:
        return Translation.GetText("facilities-name-scouting-network");
      default:
        return Translation.GetText("unknown");
    }
  }

  public static int GetFacilitiesBlobCount()
  {
    return Scouting.GetNumScoutingBlobs() + Training.GetNumTraingingBlobs();
  }

  public static void ResetFacilities()
  {
    Scouting.ResetScouts();
    Game.instance.FacilityManager = new FacilityManager();
  }
}
