// Decompiled with JetBrains decompiler
// Type: TranslationExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using SMSeries.UI.CompetitionScreen.Stages;
using SMSeries.UI.CompetitionScreen.Tables;
using TMPro;
using UnityEngine;

#nullable disable
public static class TranslationExtensions
{
  public static void SetTextTranslated(this TMP_Text text, string translationKey)
  {
    text.SetText(Translation.GetText(translationKey));
  }

  public static string GetTranslation(this SceneController.QualityLevel quality)
  {
    string text;
    switch (quality)
    {
      case SceneController.QualityLevel.LOW:
        text = Translation.GetText("intensity-low");
        break;
      case SceneController.QualityLevel.MEDIUM:
        text = Translation.GetText("intensity-medium");
        break;
      case SceneController.QualityLevel.HIGH:
        text = Translation.GetText("intensity-high");
        break;
      default:
        text = Translation.GetText("");
        break;
    }
    return text;
  }

  public static string GetTranslation(this Game.DebugForceResults debugForceResults)
  {
    string translation;
    switch (debugForceResults)
    {
      case Game.DebugForceResults.OFF:
        translation = "OFF";
        break;
      case Game.DebugForceResults.WIN:
        translation = "ALWAYS WIN";
        break;
      case Game.DebugForceResults.LOSE:
        translation = "ALWAYS LOSE";
        break;
      default:
        translation = "ERROR";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this MatchdayType matchdayType)
  {
    string translation;
    switch (matchdayType)
    {
      case MatchdayType.EngineQuick:
        translation = "Quick Engine";
        break;
      case MatchdayType.Full3D:
        translation = "3D Pitch";
        break;
      default:
        translation = "ERROR";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this PlayerRatingState playerRatingState)
  {
    string translation;
    switch (playerRatingState)
    {
      case PlayerRatingState.INCREASING:
        translation = Translation.GetText("playergrowth-developing");
        break;
      case PlayerRatingState.PEAK:
        translation = Translation.GetText("playergrowth-peak");
        break;
      case PlayerRatingState.DECLINING:
        translation = Translation.GetText("playergrowth-declining");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this StatType statType)
  {
    string translation;
    switch (statType)
    {
      case StatType.Goal:
        translation = Translation.GetText("playerinfo-goal");
        break;
      case StatType.Assist:
        translation = Translation.GetText("playerinfo-assist");
        break;
      case StatType.Appearances:
        translation = Translation.GetText("appearances");
        break;
      case StatType.SubstituteAppearances:
        translation = Translation.GetText("");
        break;
      case StatType.Yellows:
        translation = Translation.GetText("playerinfo-yellowcard");
        break;
      case StatType.Reds:
        translation = Translation.GetText("playerinfo-redcard");
        break;
      case StatType.TotalPerformance:
        translation = Translation.GetText("");
        break;
      case StatType.ManOfTheMatch:
        translation = Translation.GetText("playerinfo-manofmatch");
        break;
      case StatType.MinutesPlayed:
        translation = Translation.GetText("minutes-played");
        break;
      case StatType.CleanSheets:
        translation = Translation.GetText("clean-sheets");
        break;
      case StatType.OwnGoals:
        translation = Translation.GetText("");
        break;
      case StatType.NotAvail:
        translation = Translation.GetText("");
        break;
      case StatType.AveragePerformance:
        translation = Translation.GetText("stats-page-avp");
        break;
      case StatType.TacklesMade:
        translation = Translation.GetText("tackles-made");
        break;
      case StatType.PassesMade:
        translation = Translation.GetText("passes-made");
        break;
      case StatType.PassesReceived:
        translation = Translation.GetText("passes-received");
        break;
      case StatType.Crosses:
        translation = Translation.GetText("crosses-stat");
        break;
      case StatType.Intercepts:
        translation = Translation.GetText("intercepts-stat");
        break;
      case StatType.ShotsOnGoal:
        translation = Translation.GetText("shots-on-target");
        break;
      case StatType.Clearances:
        translation = Translation.GetText("clearances-stat");
        break;
      case StatType.ChallengesWon:
        translation = Translation.GetText("challenges-won");
        break;
      case StatType.ChallengesLost:
        translation = Translation.GetText("challenges-lost");
        break;
      case StatType.Smothers:
        translation = Translation.GetText("smothers-stat");
        break;
      case StatType.FailedPasses:
        translation = Translation.GetText("");
        break;
      case StatType.PenaltiesTaken:
        translation = Translation.GetText("");
        break;
      case StatType.PenaltiesFaced:
        translation = Translation.GetText("");
        break;
      case StatType.Warnings:
        translation = Translation.GetText("");
        break;
      case StatType.Injuries:
        translation = Translation.GetText("injuries");
        break;
      case StatType.Injured:
        translation = Translation.GetText("playerinfo-injured");
        break;
      case StatType.FoulsWon:
        translation = Translation.GetText("fouls-won-stat");
        break;
      case StatType.FoulsConceded:
        translation = Translation.GetText("fouls-conceeded-stat");
        break;
      case StatType.Sprints:
        translation = Translation.GetText("sprints-stat");
        break;
      case StatType.Dribbles:
        translation = Translation.GetText("dribble-stat");
        break;
      case StatType.DistanceDribbled:
        translation = Translation.GetText("dribble-distance-stat");
        break;
      case StatType.GoalsConceded:
        translation = Translation.GetText("goals-conceded");
        break;
      case StatType.Max:
        translation = Translation.GetText("max");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this eTransferSearchStatus status)
  {
    string translation;
    switch (status)
    {
      case eTransferSearchStatus.Any:
        translation = Translation.GetText("any");
        break;
      case eTransferSearchStatus.NotListed:
        translation = Translation.GetText("not-listed");
        break;
      case eTransferSearchStatus.Listed:
        translation = Translation.GetText("transfer-listed");
        break;
      case eTransferSearchStatus.LoanListed:
        translation = Translation.GetText("loan-listed");
        break;
      case eTransferSearchStatus.FreeAgent:
        translation = Translation.GetText("free-agent");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this ChemistrySearchStatus status)
  {
    string translation;
    switch (status)
    {
      case ChemistrySearchStatus.Any:
        translation = Translation.GetText("any");
        break;
      case ChemistrySearchStatus.MediumOrHigh:
        translation = Translation.GetText("medium-or-high");
        break;
      case ChemistrySearchStatus.High:
        translation = Translation.GetText("high");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(
    this CompetitionStagesSubScreen.StageScreenType screenType)
  {
    string translation;
    switch (screenType)
    {
      case CompetitionStagesSubScreen.StageScreenType.Overview:
        translation = Translation.GetText("overview");
        break;
      case CompetitionStagesSubScreen.StageScreenType.Qualifying:
        translation = Translation.GetText("qualifiers");
        break;
      case CompetitionStagesSubScreen.StageScreenType.GroupStage:
        translation = Translation.GetText("group-stage");
        break;
      case CompetitionStagesSubScreen.StageScreenType.LeaguePhase:
        translation = Translation.GetText("league-stage");
        break;
      case CompetitionStagesSubScreen.StageScreenType.Knockout:
        translation = Translation.GetText("knockout-stage");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this Sponsor.PaymentFrequency type)
  {
    string translation;
    switch (type)
    {
      case Sponsor.PaymentFrequency.Weekly:
        translation = Translation.GetText("weekly");
        break;
      case Sponsor.PaymentFrequency.Monthly:
        translation = Translation.GetText("monthly");
        break;
      case Sponsor.PaymentFrequency.Annual:
        translation = Translation.GetText("per-season");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(
    this CompetitionTablesSubScreen.TableType tableType)
  {
    switch (tableType)
    {
      case CompetitionTablesSubScreen.TableType.Normal:
        return Translation.GetText("stats-normal");
      case CompetitionTablesSubScreen.TableType.HomeView:
        return Translation.GetText("home");
      case CompetitionTablesSubScreen.TableType.AwayView:
        return Translation.GetText("away-result");
      case CompetitionTablesSubScreen.TableType.DetailedView:
        return Translation.GetText("detailed");
      case CompetitionTablesSubScreen.TableType.AttendanceView:
        return Translation.GetText("attendance");
      case CompetitionTablesSubScreen.TableType.FormView:
        return Translation.GetText("Squad-Form");
      case CompetitionTablesSubScreen.TableType.QualifiedTeamsView:
        return Translation.GetText("qualified-teams");
      default:
        return "";
    }
  }

  public static string GetTranslation(this CameraMode cameraMode)
  {
    string translation;
    switch (cameraMode)
    {
      case CameraMode.TV:
        translation = Translation.GetText("tv");
        break;
      case CameraMode.Panoramic:
        translation = Translation.GetText("panoramic");
        break;
      case CameraMode.Overview:
        translation = Translation.GetText("overview");
        break;
      case CameraMode.Stand:
        translation = Translation.GetText("stand");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this FullScreenMode screenMode)
  {
    string translation;
    switch (screenMode)
    {
      case FullScreenMode.ExclusiveFullScreen:
        translation = Translation.GetText("screen-setting-exclusive");
        break;
      case FullScreenMode.FullScreenWindow:
        translation = Translation.GetText("screen-setting-fullscreen-windowed");
        break;
      case FullScreenMode.Windowed:
        translation = Translation.GetText("screen-setting-windowed");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this ShopProducts.ProductType productType)
  {
    string text;
    switch (productType)
    {
      case ShopProducts.ProductType.Gold:
        text = Translation.GetText("credits");
        break;
      case ShopProducts.ProductType.Cash:
        text = Translation.GetText("cash");
        break;
      case ShopProducts.ProductType.CashToken:
        text = Translation.GetText("cash-tokens");
        break;
      case ShopProducts.ProductType.Boosts:
        text = Translation.GetText("boosts");
        break;
      case ShopProducts.ProductType.Saves:
        text = Translation.GetText("save-slots");
        break;
      case ShopProducts.ProductType.Bundle:
        text = Translation.GetText("bundles");
        break;
      case ShopProducts.ProductType.UltimateEdition:
        text = Translation.GetText("iap-ultimate-edition");
        break;
      case ShopProducts.ProductType.EnhancedEdition:
        text = Translation.GetText("iap-adfree");
        break;
      case ShopProducts.ProductType.PreRegReward:
        text = Translation.GetText("pre-order-claim-title");
        break;
      case ShopProducts.ProductType.Kit:
        text = Translation.GetText("premium-kit");
        break;
      case ShopProducts.ProductType.Badge:
        text = Translation.GetText("premium-badge");
        break;
      case ShopProducts.ProductType.ManagerCosmetic:
        text = Translation.GetText("manager-cosmetic");
        break;
      default:
        text = Translation.GetText("unknown");
        break;
    }
    return text;
  }

  public static string GetTranslation(this Training.TrainingSession trainingSession)
  {
    string translation;
    switch (trainingSession)
    {
      case Training.TrainingSession.AVAILABLE:
        translation = Translation.GetText("status-available");
        break;
      case Training.TrainingSession.LOCKED:
        translation = Translation.GetText("locked");
        break;
      case Training.TrainingSession.ATTACKING:
        translation = Translation.GetText("attacking");
        break;
      case Training.TrainingSession.DEFENDING:
        translation = Translation.GetText("defending");
        break;
      case Training.TrainingSession.GOALKEEPING:
        translation = Translation.GetText("training-type-goalkeeping");
        break;
      case Training.TrainingSession.PHYSICAL:
        translation = Translation.GetText("attr-type-physical");
        break;
      case Training.TrainingSession.TECHNICAL:
        translation = Translation.GetText("technical");
        break;
      case Training.TrainingSession.TACTICAL:
        translation = Translation.GetText("tactical");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }

  public static string GetTranslation(this RGYBCompatibility rGYBCompatibility)
  {
    string translation;
    switch (rGYBCompatibility)
    {
      case RGYBCompatibility.Low:
        translation = Translation.GetText("low-squad-chemistry");
        break;
      case RGYBCompatibility.Medium:
        translation = Translation.GetText("medium-squad-chemistry");
        break;
      case RGYBCompatibility.High:
        translation = Translation.GetText("high-squad-chemistry");
        break;
      default:
        translation = "";
        break;
    }
    return translation;
  }
}
