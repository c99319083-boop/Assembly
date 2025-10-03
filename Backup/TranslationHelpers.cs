// Decompiled with JetBrains decompiler
// Type: TranslationHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class TranslationHelpers : MonoBehaviour
{
  public static string GetManagedInternationalExpectation(InternationalTeam internationalTeam)
  {
    Competition competition;
    if (!internationalTeam.TryGetCurrentOrNextCompetition(out competition))
      return Translation.GetText("no-current-comp");
    string originalString = "";
    switch (internationalTeam.CurrentExpectation)
    {
      case InternationalTeam.CompetitionResult.WIN:
        originalString = "international-expectation-win";
        break;
      case InternationalTeam.CompetitionResult.FINAL:
        originalString = "international-expectation-final";
        break;
      case InternationalTeam.CompetitionResult.SEMI:
        originalString = "international-expectation-semi";
        break;
      case InternationalTeam.CompetitionResult.QUARTER:
        originalString = "international-expectation-quarter";
        break;
      case InternationalTeam.CompetitionResult.R16:
        originalString = "international-expectation-r16";
        break;
      case InternationalTeam.CompetitionResult.GROUP:
        originalString = "international-expectation-group";
        break;
    }
    return Translation.SingularReplace(originalString, competition.Name);
  }

  public static string GetInternationalExpectation(InternationalTeam internationalTeam)
  {
    string originalString = "";
    string name = Competition.GetName(Competition.GetCompetitionForInternationalTeam(internationalTeam.ContinentID));
    switch (internationalTeam.CurrentExpectation)
    {
      case InternationalTeam.CompetitionResult.WIN:
        originalString = "international-expectation-win";
        break;
      case InternationalTeam.CompetitionResult.FINAL:
        originalString = "international-expectation-final";
        break;
      case InternationalTeam.CompetitionResult.SEMI:
        originalString = "international-expectation-semi";
        break;
      case InternationalTeam.CompetitionResult.QUARTER:
        originalString = "international-expectation-quarter";
        break;
      case InternationalTeam.CompetitionResult.R16:
        originalString = "international-expectation-r16";
        break;
      case InternationalTeam.CompetitionResult.GROUP:
        originalString = "international-expectation-group";
        break;
    }
    return Translation.SingularReplace(originalString, name);
  }

  public static string GetBidStatusString(PlayerData playerData, eBidStatus bidStatus)
  {
    if (bidStatus == eBidStatus.LoanBidAccepted)
      return "";
    string bidStatusString = Translation.GetText("loan-not-available");
    if (bidStatus != eBidStatus.RejectedMoveCountry)
    {
      if (bidStatus != eBidStatus.LoanBidRejectedBitterRivals)
      {
        if (bidStatus == eBidStatus.LoanBidRejectedRatingForClub)
          bidStatusString = Translation.TemplateReplace(Translation.GetText("loan-offer-weakclub2"), new Dictionary<string, string>()
          {
            {
              "Club From Name",
              playerData.ClubData.Name
            },
            {
              "Player Name",
              playerData.ShortName
            }
          });
      }
      else
        bidStatusString = Translation.SingularReplace("loan-offer-rival1", playerData.ShortName);
    }
    else
      bidStatusString = Translation.SingularReplace("loan-offer-overseas2", playerData.ShortName);
    return bidStatusString;
  }

  public static string GetSquadErrorCodeString(SquadErrorCode errorCode, PlayerData playerData = null)
  {
    if (errorCode == SquadErrorCode.TooManyInjuredSuspendedPlayers)
      return $"{Translation.GetText("too-many-injuries")} {Translation.GetText("too-many-suspensions")}";
    if (errorCode == SquadErrorCode.SquadSelectionLocked)
      return Translation.SingularReplace("msg-wn-squad-confirmed-title", Game.CurrentUserManagedAssociation?.Data.Name);
    if (errorCode == SquadErrorCode.InternationalRetired)
      return Translation.SingularReplace("international-retired", playerData.Name);
    string key;
    switch (errorCode - 1)
    {
      case SquadErrorCode.OK:
        key = "too-many-players";
        break;
      case SquadErrorCode.TooManyPlayers:
        key = "not-enough-players";
        break;
      case SquadErrorCode.NotEnoughPlayers:
        key = "not-enough-keepers";
        break;
      case SquadErrorCode.TooManyInjuredSuspendedPlayers:
        key = "too-many-injuries";
        break;
      case SquadErrorCode.TooManyInjuredPlayers:
        key = "too-many-suspensions";
        break;
      default:
        key = "";
        break;
    }
    return Translation.GetText(key);
  }

  public static string GetSquadWarningCodeString(SquadWarningCode warningCode)
  {
    string warningCodeString;
    switch (warningCode)
    {
      case SquadWarningCode.LowOnDefenders:
        warningCodeString = Translation.GetText("low-defenders");
        break;
      case SquadWarningCode.LowOnMidfielders:
        warningCodeString = Translation.GetText("low-midfielders");
        break;
      case SquadWarningCode.LowOnForwards:
        warningCodeString = Translation.GetText("low-forwards");
        break;
      default:
        warningCodeString = "";
        break;
    }
    return warningCodeString;
  }

  public static string GetManagerTypeString(ManagerType managerType)
  {
    string managerTypeString;
    switch (managerType)
    {
      case ManagerType.SuitManager:
        managerTypeString = Translation.GetText("mantype-suit");
        break;
      case ManagerType.TacticalManager:
        managerTypeString = Translation.GetText("mantype-tact");
        break;
      case ManagerType.TrainingManager:
        managerTypeString = Translation.GetText("mantype-train");
        break;
      case ManagerType.Unselected:
        managerTypeString = Translation.GetText("unselected");
        break;
      default:
        managerTypeString = "";
        break;
    }
    return managerTypeString;
  }

  public static string GetTallyAmount(long amount)
  {
    return Translation.SingularReplace("amount-tally", amount.ToString());
  }
}
