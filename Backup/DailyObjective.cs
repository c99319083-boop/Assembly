// Decompiled with JetBrains decompiler
// Type: DailyObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class DailyObjective : GrowthObjective
{
  public static System.Action ProgressUpdated;

  public DateTime day { get; set; }

  public DailyObjective(ClubObjectiveSubType objectiveType, double amountNeeded = 1.0)
  {
    this.day = CustomerDataController.Instance.ServerTime.Date;
    this.SubType = objectiveType;
    this.AmountNeeded = amountNeeded;
  }

  public override void UpdateObjectiveProgressDynamically(int amount)
  {
    base.UpdateObjectiveProgressDynamically(amount);
    System.Action progressUpdated = DailyObjective.ProgressUpdated;
    if (progressUpdated == null)
      return;
    progressUpdated();
  }

  public void Complete()
  {
    this.CurrentAmount = this.AmountNeeded;
    this.CompleteObjective();
    System.Action progressUpdated = DailyObjective.ProgressUpdated;
    if (progressUpdated == null)
      return;
    progressUpdated();
  }

  public override string GetTitle()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.DailyScore5:
        return Translation.GetText("objective-name-daily-score").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailySubs3:
        return Translation.GetText("objective-name-daily-subs").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyScoreDefenders3:
        return Translation.GetText("objective-name-daily-score-defenders").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyScoreMidfielders3:
        return Translation.GetText("objective-name-daily-score-midfielders").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyPlay5:
        return Translation.GetText("objective-name-daily-play").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyCleanSheet:
        return Translation.GetText("objective-name-daily-clean-sheet");
      case ClubObjectiveSubType.DailyWin2:
        return Translation.GetText("objective-name-daily-win").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyBoostFitness3:
        return Translation.GetText("objective-name-daily-boost-fitness").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyBoostMorale3:
        return Translation.GetText("objective-name-daily-boost-morale").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyBoostChemistry3:
        return Translation.GetText("objective-name-daily-boost-chemistry").Replace("{Number}", this.AmountNeeded.ToString());
      case ClubObjectiveSubType.DailyAssignSetPieceTaker:
        return Translation.GetText("objective-name-daily-assign-set-piece-taker");
      case ClubObjectiveSubType.DailyScoutAssignment:
        return Translation.GetText("objective-name-daily-scout-assignment");
      case ClubObjectiveSubType.DailyScoutAssignmentContinent:
        CountryData countryData = Game.instance.g_CountryData.Values[(int) this.AmountNeeded];
        return Translation.GetText("objective-name-daily-scout-assignment-continent").Replace("{Continent}", countryData.Name);
      case ClubObjectiveSubType.DailyTraining:
        return Translation.GetText("objective-name-daily-training");
      case ClubObjectiveSubType.DailyShortlist:
        return Translation.GetText("objective-name-daily-shortlist");
      case ClubObjectiveSubType.DailyWinPossession60:
        return Translation.GetText("objective-name-daily-win-possession").Replace("{Percentage}", this.AmountNeeded.ToString() + "%");
      case ClubObjectiveSubType.DailyWinShots8:
        return Translation.GetText("objective-name-daily-win-shots").Replace("{Number}", this.AmountNeeded.ToString());
      default:
        return string.Empty;
    }
  }

  public override string GetCurrentAmountDisplayText()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.DailyScoutAssignmentContinent:
      case ClubObjectiveSubType.DailyWinPossession60:
        return !this.Completed ? "0 / 1" : "1 / 1";
      default:
        return base.GetCurrentAmountDisplayText();
    }
  }

  public override void SetClaimed()
  {
    this.Claimed = true;
    System.Action progressUpdated = DailyObjective.ProgressUpdated;
    if (progressUpdated == null)
      return;
    progressUpdated();
  }
}
