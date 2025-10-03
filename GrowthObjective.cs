// Decompiled with JetBrains decompiler
// Type: GrowthObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("Type: {ObjType}-{SubType} | Length: {Length} | Claimed: {Claimed}")]
public class GrowthObjective : ClubObjectivesData
{
  public float PercentageAmount { get; set; }

  public double AmountNeeded { get; set; }

  public double CurrentAmount { get; set; }

  public GrowthObjective()
  {
  }

  public GrowthObjective(
    ClubObjectiveSubType objectiveType,
    ClubObjectiveLength objectiveLength,
    double amountNeeded)
  {
    this.SubType = objectiveType;
    this.Length = objectiveLength;
    this.AmountNeeded = amountNeeded;
    this.SetUp();
    this.SetObjectiveTimeSpan();
    this.SetUniqueProperties();
  }

  public override string GetTitle()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.YoungPlayerMinsShort:
      case ClubObjectiveSubType.YoungPlayerMinsLong:
        return Translation.GetText("club-obj-youthtime").Replace("{number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.YoungPlayerDevelopment:
        return Translation.GetText("club-obj-youthgrow").Replace("{number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.SignYoungPlayersShort:
      case ClubObjectiveSubType.SignYoungPlayersLong:
        return Translation.GetText("club-obj-youthsign").Replace("{number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.FacilityUpgradeShort:
      case ClubObjectiveSubType.FacilityUpgradeLong:
        return Translation.GetText("club-obj-upfac").Replace("{number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.IncreaseClubValueShort:
        return Translation.GetText("club-obj-s-clubval").Replace("{number}", MonetaryHelpers.GetValueText(this.AmountNeeded));
      case ClubObjectiveSubType.IncreaseClubValueLong:
        return Translation.GetText("club-obj-clubval").Replace("{number}", MonetaryHelpers.GetValueText(this.AmountNeeded));
      case ClubObjectiveSubType.ReduceAverageSquadAge:
        return Translation.GetText("club-obj-squadage").Replace("{number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.InvestorIncreaseClubRating:
        return Translation.TemplateReplace(Translation.GetText("investor-objective-clubrating"), new Dictionary<string, string>()
        {
          {
            "x",
            this.AmountNeeded.ToString()
          }
        });
      case ClubObjectiveSubType.ManagerOfSeason:
        return Translation.GetText("objective-name-manager-of-season");
      case ClubObjectiveSubType.PlayMatches10:
      case ClubObjectiveSubType.PlayMatches25:
      case ClubObjectiveSubType.PlayMatches100:
      case ClubObjectiveSubType.PlayMatches250:
      case ClubObjectiveSubType.PlayMatches500:
      case ClubObjectiveSubType.PlayMatches1000:
        return Translation.GetText("objective-name-play-matches").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.WinMatches10:
      case ClubObjectiveSubType.WinMatches25:
      case ClubObjectiveSubType.WinMatches100:
      case ClubObjectiveSubType.WinMatches250:
      case ClubObjectiveSubType.WinMatches500:
      case ClubObjectiveSubType.WinMatches1000:
        return Translation.GetText("objective-name-win-matches").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.Score10:
      case ClubObjectiveSubType.Score50:
      case ClubObjectiveSubType.Score250:
      case ClubObjectiveSubType.Score750:
      case ClubObjectiveSubType.Score1500:
      case ClubObjectiveSubType.Score2500:
        return Translation.GetText("objective-name-score-goals").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.CleanSheets10:
      case ClubObjectiveSubType.CleanSheets25:
      case ClubObjectiveSubType.CleanSheets100:
      case ClubObjectiveSubType.CleanSheets250:
      case ClubObjectiveSubType.CleanSheets500:
      case ClubObjectiveSubType.CleanSheets1000:
        return Translation.GetText("objective-name-clean-sheets").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.RecruitPlayers10:
      case ClubObjectiveSubType.RecruitPlayers25:
      case ClubObjectiveSubType.RecruitPlayers100:
      case ClubObjectiveSubType.RecruitPlayers250:
      case ClubObjectiveSubType.RecruitPlayers500:
      case ClubObjectiveSubType.RecruitPlayers1000:
        return Translation.GetText("objective-name-recruit-players").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.TrainingSessions10:
      case ClubObjectiveSubType.TrainingSessions25:
      case ClubObjectiveSubType.TrainingSessions100:
      case ClubObjectiveSubType.TrainingSessions250:
      case ClubObjectiveSubType.TrainingSessions500:
      case ClubObjectiveSubType.TrainingSessions1000:
        return Translation.GetText("objective-name-training-sessions").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.PlayerGetsTeamMonth:
        return Translation.GetText("objective-name-player-gets-team-month");
      case ClubObjectiveSubType.ContractExtensionKeyPlayer:
        return Translation.GetText("objective-name-contract-extension-key-player");
      case ClubObjectiveSubType.LetGoUnhappyPlayer:
        return Translation.GetText("objective-name-let-go-unhappy-player");
      case ClubObjectiveSubType.PromoteYouth:
        return Translation.GetText("objective-name-promote-youth");
      case ClubObjectiveSubType.SignFreeAgent:
        return Translation.GetText("objective-name-sign-free-agent");
      case ClubObjectiveSubType.ManagerOfMonth:
        return Translation.GetText("objective-name-manager-of-month");
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
        return Translation.GetText("objective-name-season-goal-difference-plus").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.UndefeatedConsecutive5:
        return Translation.GetText("objective-name-undefeated-consecutive").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.BreakTransferRecord:
        return Translation.GetText("objective-name-break-transfer-record");
      case ClubObjectiveSubType.DominateTrophies:
        return Translation.GetText("objective-name-dominate-trophies").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.CupWinner:
        string upper1 = CupData.GetName((int) this.AmountNeeded).ToUpper();
        return Translation.GetText("international-expectation-win").Replace("{CompetitionName}", upper1);
      case ClubObjectiveSubType.Quadruple:
        return Translation.GetText("objective-name-quadruple");
      case ClubObjectiveSubType.Treble:
        return Translation.GetText("objective-name-treble");
      case ClubObjectiveSubType.RetainLeague:
        return Translation.GetText("objective-name-retain-league");
      case ClubObjectiveSubType.ThreeConsecutiveLeagues:
        return Translation.GetText("objective-name-consecutive-leagues").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.ScoreLeagueGoals:
        return Translation.GetText("objective-name-score-league-goals").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        return Translation.GetText("objective-name-concede-league-goals").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.CupRun:
        string upper2 = CupData.GetName((int) this.AmountNeeded).ToUpper();
        return Translation.GetText("objective-name-cup-run").Replace("{CompetitionName}", upper2);
      case ClubObjectiveSubType.BeatRivals:
        return Translation.GetText("objective-name-beat-rivals").Replace("{TeamName}", Club.GetName((short) this.AmountNeeded));
      default:
        return string.Empty;
    }
  }

  public override string GetCurrentAmountDisplayText()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.IncreaseClubValueShort:
      case ClubObjectiveSubType.IncreaseClubValueLong:
        return $"{MonetaryHelpers.GetValueText(this.CurrentAmount)} / {MonetaryHelpers.GetValueText(this.AmountNeeded)}";
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
        return $"{Translation.GetText("obj-current")} {this.GetLeagueGoalDifference()}";
      case ClubObjectiveSubType.CupWinner:
      case ClubObjectiveSubType.CupRun:
      case ClubObjectiveSubType.BeatRivals:
        return !this.Completed ? "0 / 1" : "1 / 1";
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        return $"{Translation.GetText("obj-current")} {this.CurrentAmount}";
      default:
        return $"{(this.CurrentAmount > this.AmountNeeded ? this.AmountNeeded : this.CurrentAmount).ToString()} / {this.AmountNeeded.ToString()}";
    }
  }

  private int GetLeagueGoalDifference()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    return LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(currentUserClubId)).LeagueTable.ItemForClub(currentUserClubId).GoalDifference;
  }

  public override void SetUniqueProperties()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.IncreaseClubValueShort:
      case ClubObjectiveSubType.IncreaseClubValueLong:
        this.CurrentAmount = Game.CurrentUserClubData.SquadValue;
        this.AmountNeeded = Math.Round(this.CurrentAmount + this.CurrentAmount * (double) this.PercentageAmount, 0, MidpointRounding.AwayFromZero);
        break;
      case ClubObjectiveSubType.InvestorIncreaseClubRating:
        this.CurrentAmount = (double) Game.CurrentUserClubData.squad.Top15AverageDisplayRating;
        this.AmountNeeded = this.CurrentAmount + 5.0;
        break;
    }
  }

  public override void UpdateObjectiveProgress(bool endSeason = false)
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    switch (this.SubType)
    {
      case ClubObjectiveSubType.YoungPlayerMinsShort:
      case ClubObjectiveSubType.YoungPlayerMinsLong:
        string seasonId = endSeason ? Season.GetPreviousSeasonID(Season.GetCurrentSeasonID()) : Season.GetCurrentSeasonID();
        double num = (double) currentUserClubData.YouthPlayedMinutes(seasonId) - this.CurrentAmount;
        if (num > 0.0)
          this.CurrentAmount += num;
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.IncreaseClubValueShort:
      case ClubObjectiveSubType.IncreaseClubValueLong:
        this.CurrentAmount = currentUserClubData.SquadValue;
        break;
      case ClubObjectiveSubType.ReduceAverageSquadAge:
        this.CurrentAmount = (double) currentUserClubData.AverageAge;
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.InvestorIncreaseClubRating:
        this.CurrentAmount = (double) currentUserClubData.squad.Top15AverageDisplayRating;
        this.CheckObjectiveComplete();
        break;
    }
  }

  public override void UpdateObjectiveProgressDynamically(int amount)
  {
    this.CurrentAmount += (double) amount;
    this.CheckObjectiveComplete();
  }

  public override void ClearProgressIfIncomplete()
  {
    if (this.Completed)
      return;
    this.CurrentAmount = 0.0;
  }

  public override void CheckObjectiveComplete()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceAverageSquadAge:
        break;
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
        break;
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        if (this.CurrentAmount < this.AmountNeeded)
          break;
        this.FailObjective();
        break;
      default:
        this.CompletedAmountExceededObjectiveIfRequired();
        break;
    }
  }

  public override void CheckObjectiveEndSeason()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.IncreaseClubValueShort:
      case ClubObjectiveSubType.IncreaseClubValueLong:
        this.CompletedAmountExceededObjectiveIfRequired();
        break;
      case ClubObjectiveSubType.ReduceAverageSquadAge:
        this.CheckAverageAgeObjective();
        break;
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
        this.CheckGoalDifferenceObjective();
        break;
      case ClubObjectiveSubType.DominateTrophies:
      case ClubObjectiveSubType.Quadruple:
      case ClubObjectiveSubType.Treble:
      case ClubObjectiveSubType.RetainLeague:
      case ClubObjectiveSubType.ThreeConsecutiveLeagues:
        this.UpdateLeagueWinCountEndSeason();
        break;
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        this.CheckLimitedThresholdObjectiveEndSeason();
        break;
    }
  }

  private void CompletedAmountExceededObjectiveIfRequired()
  {
    if (this.CurrentAmount < this.AmountNeeded || this.Completed)
      return;
    this.CompleteObjective();
  }

  private void CheckLimitedThresholdObjectiveEndSeason()
  {
    if (this.CurrentAmount > this.AmountNeeded || this.Completed)
      return;
    this.CompleteObjective();
  }

  public void UpdateLeagueWinCountEndSeason()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    this.CurrentAmount = currentUserClubData.ChosenLeague.LeagueTable.LeaguePositionOfClub(currentUserClubData.ID) == 1 ? this.CurrentAmount + 1.0 : this.CurrentAmount;
    this.CheckObjectiveComplete();
  }

  private void CheckAverageAgeObjective()
  {
    if (this.CurrentAmount <= this.AmountNeeded)
    {
      this.CompleteObjective();
    }
    else
    {
      if (Season.GetStartYear(Season.GetCurrentSeasonID()) < this.EndSeasonID)
        return;
      this.FailObjective();
    }
  }

  private void CheckGoalDifferenceObjective()
  {
    if ((double) this.GetLeagueGoalDifference() >= this.AmountNeeded)
      this.CompleteObjective();
    else
      this.FailObjective();
  }

  public override float GetPercentageCompletion()
  {
    return (float) (this.CurrentAmount / this.AmountNeeded * 100.0);
  }

  public void OnPlayerRatingIncrease(PlayerData playerData, int increaseAmount)
  {
    if (playerData.Age > 22)
      return;
    this.CurrentAmount += (double) increaseAmount;
  }

  public override double GetCurrentAmount()
  {
    return this.SubType == ClubObjectiveSubType.SeasonGoalDifferencePlus10 ? (double) this.GetLeagueGoalDifference() : this.CurrentAmount;
  }

  public override double GetRequiredAmount() => this.AmountNeeded;

  public override void SetClaimed() => this.Claimed = true;
}
