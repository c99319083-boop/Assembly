// Decompiled with JetBrains decompiler
// Type: Training
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.PromoEvents;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Training
{
  private static Training _instance;
  public const byte MaxInjuriesPerClub = 5;
  public const byte InjurySeriousProportion = 10;
  public const byte InjuryVerySeriousProportion = 20;
  public const byte InjuryChance = 50;
  private const int MaxWeeklyDeclineDelay = 6;
  public static int ATTRIBUTE_ALTERATION_CAP = TrainingConfig.AttributeCap;
  public static float cohesionWeeklyDecreaseAmount = 0.01f;
  public static Dictionary<Training.TrainingSession, int> DrillFitnessBoosts = new Dictionary<Training.TrainingSession, int>()
  {
    {
      Training.TrainingSession.ATTACKING,
      2
    },
    {
      Training.TrainingSession.DEFENDING,
      2
    },
    {
      Training.TrainingSession.GOALKEEPING,
      1
    },
    {
      Training.TrainingSession.PHYSICAL,
      5
    },
    {
      Training.TrainingSession.TACTICAL,
      1
    },
    {
      Training.TrainingSession.TECHNICAL,
      2
    }
  };

  public static bool Process()
  {
    Training instance = Training.GetInstance();
    instance.AddMissingTrainingPlayers();
    instance.RunTrainingDrills();
    Training.LogFirebaseEvents();
    TasklistManager.TryRemoveTask(TaskType.TrainingAvailable);
    return Training.CanTrainingBeRun();
  }

  private static void LogFirebaseEvents()
  {
    Training.TrainingDrillData trainingDrillData = new Training.TrainingDrillData();
    foreach (Training.TrainingSession session in Game.instance.g_trainingManager.Sessions)
    {
      switch (session)
      {
        case Training.TrainingSession.ATTACKING:
          ++trainingDrillData.Attacking;
          continue;
        case Training.TrainingSession.DEFENDING:
          ++trainingDrillData.Defending;
          continue;
        case Training.TrainingSession.GOALKEEPING:
          ++trainingDrillData.GoalKeeping;
          continue;
        case Training.TrainingSession.PHYSICAL:
          ++trainingDrillData.Physical;
          continue;
        case Training.TrainingSession.TECHNICAL:
          ++trainingDrillData.Technical;
          continue;
        case Training.TrainingSession.TACTICAL:
          ++trainingDrillData.Tactical;
          continue;
        default:
          continue;
      }
    }
    string str = "";
    foreach (KeyValuePair<string, int> keyValuePair in trainingDrillData.TrainingSession)
    {
      if (keyValuePair.Value > 0)
      {
        for (int index = 0; index < keyValuePair.Value; ++index)
          str = $"{str}{keyValuePair.Key}, ";
      }
    }
    AnalyticsController.LogEvent("trainingSession", new Dictionary<string, string>()
    {
      {
        "drillTypes",
        str
      },
      {
        "trainingLevel",
        Facilities.GetFacilityLevel(Facility.Training).ToString()
      }
    });
  }

  public static byte GetSessionConstant(Training.TrainingSession type)
  {
    byte sessionConstant;
    switch (type)
    {
      case Training.TrainingSession.ATTACKING:
        sessionConstant = (byte) 4;
        break;
      case Training.TrainingSession.DEFENDING:
        sessionConstant = (byte) 3;
        break;
      case Training.TrainingSession.GOALKEEPING:
        sessionConstant = (byte) 2;
        break;
      case Training.TrainingSession.PHYSICAL:
        sessionConstant = (byte) 7;
        break;
      case Training.TrainingSession.TECHNICAL:
        sessionConstant = (byte) 5;
        break;
      case Training.TrainingSession.TACTICAL:
        sessionConstant = (byte) 6;
        break;
      default:
        sessionConstant = (byte) 0;
        break;
    }
    return sessionConstant;
  }

  public static int GetSessionFitnessIncrease(Training.TrainingSession type)
  {
    return Training.DrillFitnessBoosts.ContainsKey(type) ? Training.DrillFitnessBoosts[type] : 0;
  }

  public static float GetTrainingInjuryPronePercentage()
  {
    float num1 = (float) ValueModifierController.ApplyModifier(ModifierType.InjuryPrevention, (double) (100f - TrainingConfig.InjuryChance));
    float injuryPrevention = Facilities.GetClubzoneInjuryPrevention();
    float num2 = num1 / 100f * injuryPrevention;
    return num1 - num2;
  }

  public static float GetCapacityDecrease()
  {
    int num = Game.CurrentUserClubData.NumPlayers - Facilities.GetValueForNonStarUpgrade((byte) 1, Facilities.GetFacilityLevel(Facility.Training));
    if (num <= 0)
      return 0.0f;
    float capacityDecrease = (float) num * TrainingConfig.CapacityPenaltyPerc;
    if ((double) capacityDecrease > 50.0)
      capacityDecrease = 50f;
    return capacityDecrease;
  }

  public static float GetTrainingIncrease(
    PlayerData playerData,
    Dictionary<Training.TrainingSession, int> sessionAmounts)
  {
    float increaseDaysAmount = TrainingConfig.IncreaseDaysAmount;
    float amount1 = Training.ApplyPositionSessionMod(Helpers.GetPlayerBasicPosition(playerData.Position), increaseDaysAmount, sessionAmounts);
    float amount2 = Training.ApplyCapacityMod(Training.ApplyMoraleMod(playerData, amount1));
    float originalValue = Training.ApplyYouthTrainingMod(playerData, amount2);
    UnlockedManagerTraitData trait;
    if (playerData.IsYouthPlayer && ManagerTraitsController.Instance.TryGetTrait(TraitId.NextGeneration, out trait))
      originalValue = Helpers.ApplyPercentageModifier(originalValue, trait.CurrentLevelData.AffectAmount);
    if (playerData.IsYouthPlayer && ManagerTraitsController.Instance.TryGetTrait(TraitId.NurtureTalent, out trait))
      originalValue = Helpers.ApplyPercentageModifier(originalValue, trait.CurrentLevelData.AffectAmount);
    return originalValue;
  }

  private static float ApplyCapacityMod(float amount)
  {
    return amount * Game.instance.g_trainingManager.CapacityPen;
  }

  private static float ApplyMoraleMod(PlayerData playerData, float amount)
  {
    float num = 1f;
    if ((int) playerData.Morale <= TrainingConfig.MoraleLevelDecrease)
      num -= (float) TrainingConfig.MoraleDecreasePerc / 100f;
    return amount * num;
  }

  private static float ApplyPositionSessionMod(
    BasicPosition pos,
    float amount,
    Dictionary<Training.TrainingSession, int> sessionAmounts)
  {
    switch (pos)
    {
      case BasicPosition.Keeper:
        return (float) ValueModifierController.ApplyModifier(ModifierType.TrainingGK, (double) amount * (1.0 + (double) Training.GetDrillIncrease((byte) 2) * (double) sessionAmounts[Training.TrainingSession.GOALKEEPING] / 100.0));
      case BasicPosition.Defender:
        return (float) ValueModifierController.ApplyModifier(ModifierType.TrainingDef, (double) amount * (1.0 + (double) Training.GetDrillIncrease((byte) 3) * (double) sessionAmounts[Training.TrainingSession.DEFENDING] / 100.0));
      case BasicPosition.Midfielder:
        return (float) ValueModifierController.ApplyModifier(ModifierType.TrainingMid, (double) amount * (1.0 + (double) Training.GetDrillIncrease((byte) 5) * (double) sessionAmounts[Training.TrainingSession.TECHNICAL] / 100.0));
      case BasicPosition.Forward:
        return (float) ValueModifierController.ApplyModifier(ModifierType.TrainingAtt, (double) amount * (1.0 + (double) Training.GetDrillIncrease((byte) 4) * (double) sessionAmounts[Training.TrainingSession.ATTACKING] / 100.0));
      default:
        return TrainingConfig.IncreaseDaysAmount;
    }
  }

  private static float ApplyYouthTrainingMod(PlayerData playerData, float amount)
  {
    if (!playerData.IsYouthPlayer)
    {
      if (Game.instance.g_trainingManager.DebugYouthTraining == 0)
      {
        int stat = playerData.CareerStats.CurrentSeasonStats.Stats[8];
        if (Game.instance.g_trainingManager.TotalGameTime > 0)
        {
          float num = (float) (stat / Game.instance.g_trainingManager.TotalGameTime * 100);
          if ((double) num >= (double) TrainingConfig.YouthGameTimeHighAmount)
            amount *= TrainingConfig.YouthGameTimeHighBoost;
          else if ((double) num >= (double) TrainingConfig.YouthGameTimeLowAmount)
            amount *= TrainingConfig.YouthGameTimeLowBoost;
          amount *= (float) (0.75 + 0.05 * (double) Facilities.GetUpgradeLevel(19));
        }
      }
      else
        amount = Training.UseDebugYouthAmount(amount);
    }
    return amount;
  }

  private static float UseDebugYouthAmount(float amount)
  {
    float num;
    switch (Game.instance.g_trainingManager.DebugYouthTraining)
    {
      case 1:
        num = amount * TrainingConfig.YouthGameTimeLowBoost;
        break;
      case 2:
        num = amount * TrainingConfig.YouthGameTimeHighBoost;
        break;
      default:
        num = amount;
        break;
    }
    return num;
  }

  public static void ApplyTeamChemistryIncrease(float perc, PlayerData playerData)
  {
    playerData.TeamCohesion.AlterTrainingCohesion(perc);
  }

  private static int GetPlayerTrainingChemistryIncrease(
    Dictionary<Training.TrainingSession, int> sessionAmounts,
    PlayerData playerData)
  {
    float cohesionPercentage = Training.GetCohesionPercentage(sessionAmounts);
    PlayerTeamCohesion teamCohesion = playerData.TeamCohesion;
    int num = (int) ((double) teamCohesion.Total * (double) cohesionPercentage) - teamCohesion.Total;
    if (PromoEventConfig.IsEventActive(EventTypeID.DoubleTraining))
      num *= 2;
    return MathSM.Clamp<int>(num, 1, PlayerTeamCohesion.PercentageDistribution.Training);
  }

  public static void ApplyLoanedOutPlayerIncrease(PlayerData playerData)
  {
    Game.instance.g_trainingManager.TryAddTrainingPlayer(playerData);
    Game.instance.g_trainingManager.TrainingPlayer[playerData.Id].DaysIncrease += 7f;
  }

  public static void ApplyTeamChemistryDecreaseWeekly(PlayerData playerData)
  {
    float num = (float) playerData.TeamCohesion.Total * Training.cohesionWeeklyDecreaseAmount;
    playerData.TeamCohesion.AlterTrainingCohesion(0.0f - num);
  }

  public void ApplyTrainingIncrease(float days, PlayerData playerData)
  {
    TrainingPlayer player = Game.instance.g_trainingManager.TrainingPlayer[playerData.Id];
    switch (playerData.RatingState)
    {
      case PlayerRatingState.INCREASING:
        this.AddPlayerTrainingIncreasing(days, player);
        break;
      case PlayerRatingState.PEAK:
        this.AddPlayerTrainingPeak(days, player);
        break;
      case PlayerRatingState.DECLINING:
        this.AddPlayerTrainingDeclining(days, player);
        break;
    }
  }

  private void AddPlayerTrainingIncreasing(float days, TrainingPlayer player)
  {
    player.DaysIncrease += days;
    float num = days - TrainingConfig.IncreaseDaysAmount;
    if ((double) num < 0.0)
      num = 0.0f;
    player.DeclineDelay += num;
    ++Game.instance.g_trainingManager.LastReportSummary.ImprovedPlayersAmount;
  }

  private void AddPlayerTrainingPeak(float days, TrainingPlayer player)
  {
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.PeakPlayers, out trait))
      days = Math.Max(0.0f, Helpers.ApplyPercentageModifier(days, trait.CurrentLevelData.AffectAmount));
    player.DeclineDelay += days;
    ++Game.instance.g_trainingManager.LastReportSummary.PlayersAtPeakAmount;
  }

  private void AddPlayerTrainingDeclining(float days, TrainingPlayer player)
  {
    if (!Game.instance.g_trainingManager.IsTrainingAvailable())
      return;
    float num1 = days - TrainingConfig.IncreaseDaysAmount;
    if ((double) num1 < 0.0)
      num1 = 0.0f;
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.Longevity, out trait))
      num1 = Math.Max(0.0f, Helpers.ApplyPercentageModifier(num1, trait.CurrentLevelData.AffectAmount));
    float num2 = Math.Min(num1, 6f);
    player.DeclineDecrease += num2;
    ++Game.instance.g_trainingManager.LastReportSummary.PlayersPastPeakAmount;
  }

  public static void ResetTraining() => Game.instance.g_trainingManager.ResetSessions();

  public static Training GetInstance()
  {
    if (Training._instance != null)
      return Training._instance;
    Training._instance = new Training();
    return Training._instance;
  }

  public void AddMissingTrainingPlayers()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!Game.instance.g_trainingManager.TrainingPlayer.ContainsKey(player.Id))
        Training.AddTrainingPlayer(player);
    }
  }

  public static int GetNumTraingingBlobs()
  {
    int numTraingingBlobs = 0;
    if (Training.CanTrainingBeRun())
      numTraingingBlobs = 1;
    foreach (int key in Game.instance.FacilityManager.FacilityBlobs.Keys)
    {
      if (Game.instance.FacilityManager.FacilityBlobs[key] == Facility.Training)
        ++numTraingingBlobs;
    }
    return numTraingingBlobs;
  }

  public static bool CanTrainingBeRun() => Game.instance.g_trainingManager.IsTrainingAvailable();

  public void RunTrainingDrills()
  {
    if (!PlayerPrefs.HasKey("prefanalyticsruntraining"))
      PlayerPrefs.SetInt("prefanalyticsruntraining", 1);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!Game.instance.g_trainingManager.TrainingPlayer.ContainsKey(player.Id))
        Training.AddTrainingPlayer(player);
    }
    this.ProcessTrainingDrills();
    Game.CurrentUserClubData.squad.RefreshPlayerCachedRatings();
    ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.YoungPlayerDevelopment);
  }

  public static void AddTrainingPlayer(PlayerData playerData)
  {
    Game.instance.g_trainingManager.TryAddTrainingPlayer(playerData);
  }

  public static float GetProjectedCohesionIncreaseForPlayer(PlayerData playerData)
  {
    float chemistryIncrease = (float) Training.GetPlayerTrainingChemistryIncrease(TrainingManager.GetIncreaseAmounts(), playerData);
    return MathSM.Clamp<float>(playerData.TeamCohesion.TrainingAmount + chemistryIncrease, 0.0f, (float) PlayerTeamCohesion.PercentageDistribution.Training);
  }

  private static float GetCohesionPercentage(
    Dictionary<Training.TrainingSession, int> sessionAmounts)
  {
    float cohesionPercentage = 1f;
    if (sessionAmounts[Training.TrainingSession.TACTICAL] > 0)
    {
      float num = (float) Facilities.GetUpgradeLevel(6) * FacilitiesConfig.TRAINING_DRILL_EFFECT + FacilitiesConfig.TRAINING_DRILL_EFFECT;
      cohesionPercentage = (float) (1.0 + (double) sessionAmounts[Training.TrainingSession.TACTICAL] * (double) num / 100.0);
    }
    return cohesionPercentage;
  }

  private void ProcessTrainingDrills()
  {
    Game.instance.g_trainingManager.LastReportSummary = new TrainingReportSummary();
    List<PlayerData> playerDataList = new List<PlayerData>();
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!player.IsInjured)
        playerDataList.Add(player);
      else
        ++num;
      player.StatusInfo.PreTrainingRating = player.DisplayRatingPrecise;
      player.StatusInfo.PreTrainingCohesion = player.TeamCohesion.Total;
      player.StatusInfo.PreTrainingFitness = player.StatusInfo.Fitness;
    }
    Game.instance.g_trainingManager.LastReportSummary.InjuredPlayers = num;
    int trainingIncrease1 = Game.instance.g_trainingManager.IsTrainingAvailable() ? Game.instance.g_trainingManager.GetFitnessIncrease() : -1;
    Game.instance.g_trainingManager.LastReportSummary.FitnessIncrease = trainingIncrease1;
    if (trainingIncrease1 != -1)
      Game.CurrentUserClubData.squad.ProcessTrainingFitness(trainingIncrease1);
    TrainingManager.CalcTotalGameTime();
    TrainingManager.CalcCapacityPen();
    Dictionary<Training.TrainingSession, int> increaseAmounts = TrainingManager.GetIncreaseAmounts();
    bool flag = increaseAmounts[Training.TrainingSession.TACTICAL] > 0;
    for (int index = 0; index < playerDataList.Count; ++index)
    {
      PlayerData playerData = playerDataList[index];
      int displayRating1 = playerData.DisplayRating;
      float trainingIncrease2 = Training.GetTrainingIncrease(playerData, increaseAmounts);
      if (PromoEventConfig.IsEventActive(EventTypeID.DoubleTraining))
        trainingIncrease2 *= 2f;
      if (flag)
        Training.ApplyTeamChemistryIncrease((float) Training.GetPlayerTrainingChemistryIncrease(increaseAmounts, playerData), playerData);
      this.ApplyTrainingIncrease(trainingIncrease2, playerData);
      int displayRating2 = playerData.DisplayRating;
      if (displayRating2 > displayRating1)
        Game.instance.ManagedClubProfile.PlayerRatingIncrease(playerData, displayRating2 - displayRating1);
    }
  }

  public static float GetDrillIncreaseForSession(Training.TrainingSession trainingSession)
  {
    bool flag = PromoEventConfig.IsEventActive(EventTypeID.DoubleTraining);
    int num = flag ? 2 : 1;
    if (VersionControl.IsBeforeVersion(Save.buildVersion, VersionControl.GameVersion.SM26))
      num = flag ? 4 : 2;
    float increaseForSession;
    switch (trainingSession)
    {
      case Training.TrainingSession.ATTACKING:
        increaseForSession = Training.GetDrillIncrease((byte) 4) * (float) num;
        break;
      case Training.TrainingSession.DEFENDING:
        increaseForSession = Training.GetDrillIncrease((byte) 3) * (float) num;
        break;
      case Training.TrainingSession.GOALKEEPING:
        increaseForSession = Training.GetDrillIncrease((byte) 2) * (float) num;
        break;
      case Training.TrainingSession.PHYSICAL:
        increaseForSession = Training.GetDrillIncrease((byte) 7) * (float) num;
        break;
      case Training.TrainingSession.TECHNICAL:
        increaseForSession = Training.GetDrillIncrease((byte) 5) * (float) num;
        break;
      case Training.TrainingSession.TACTICAL:
        increaseForSession = Training.GetDrillIncrease((byte) 6) * (float) num;
        break;
      default:
        increaseForSession = 0.0f;
        break;
    }
    return increaseForSession;
  }

  public static float GetDrillIncrease(byte facilityUpgrade)
  {
    int num = 0;
    switch (facilityUpgrade)
    {
      case 2:
      case 4:
      case 6:
        num = Convert.ToInt32(Math.Ceiling((Decimal) Facilities.GetFacilityLevel(Facility.Training) / 2M));
        break;
      case 3:
      case 5:
      case 7:
        num = Convert.ToInt32(Math.Floor((Decimal) Facilities.GetFacilityLevel(Facility.Training) / 2M));
        break;
      case 19:
        num = Convert.ToInt32(Math.Ceiling((Decimal) Facilities.GetFacilityLevel(Facility.YouthAcademy) / 2M));
        break;
    }
    float drillIncrease = (float) num * FacilitiesConfig.TRAINING_DRILL_EFFECT + FacilitiesConfig.TRAINING_DRILL_EFFECT;
    TraitId traitId;
    switch (facilityUpgrade)
    {
      case 2:
        traitId = TraitId.GoalkeeperCoach;
        break;
      case 3:
        traitId = TraitId.DefendingCoach;
        break;
      case 4:
        traitId = TraitId.AttackingCoach;
        break;
      case 5:
        traitId = TraitId.TechnicalCoach;
        break;
      case 6:
        traitId = TraitId.TacticalCoach;
        break;
      case 7:
        traitId = TraitId.PhysicalCoach;
        break;
      default:
        traitId = TraitId.None;
        break;
    }
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(traitId, out trait))
      drillIncrease *= Helpers.ApplyPercentageModifier(1f, trait.CurrentLevelData.AffectAmount);
    return drillIncrease;
  }

  private struct TrainingDrillData
  {
    public int Attacking { get; set; }

    public int Defending { get; set; }

    public int GoalKeeping { get; set; }

    public int Physical { get; set; }

    public int Technical { get; set; }

    public int Tactical { get; set; }

    public Dictionary<string, int> TrainingSession
    {
      get
      {
        return new Dictionary<string, int>()
        {
          {
            "attacking",
            this.Attacking
          },
          {
            "defending",
            this.Defending
          },
          {
            "goalkeeping",
            this.GoalKeeping
          },
          {
            "physical",
            this.Physical
          },
          {
            "tactical",
            this.Technical
          },
          {
            "technical",
            this.Tactical
          }
        };
      }
    }
  }

  public enum TrainingSession
  {
    AVAILABLE,
    LOCKED,
    ATTACKING,
    DEFENDING,
    GOALKEEPING,
    PHYSICAL,
    TECHNICAL,
    TACTICAL,
  }
}
