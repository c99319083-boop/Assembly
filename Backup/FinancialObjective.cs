// Decompiled with JetBrains decompiler
// Type: FinancialObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
[DebuggerDisplay("Type: {ObjType}-{SubType} | Length: {Length} | Claimed: {Claimed}")]
public class FinancialObjective : ClubObjectivesData
{
  public float PercentageAmount;
  public double AmountNeeded;
  public double CurrentAmount;

  private void Initialise(ClubObjectiveSubType objectiveType, ClubObjectiveLength objectiveLength)
  {
    this.SubType = objectiveType;
    this.Length = objectiveLength;
    this.SetUp();
    this.SetObjectiveTimeSpan();
    this.SetUniqueProperties();
  }

  public static FinancialObjective CreateWithPercentage(
    ClubObjectiveSubType type,
    ClubObjectiveLength length,
    float percentage)
  {
    FinancialObjective withPercentage = new FinancialObjective();
    withPercentage.PercentageAmount = percentage;
    withPercentage.Initialise(type, length);
    return withPercentage;
  }

  public static FinancialObjective CreateWithAmount(
    ClubObjectiveSubType type,
    ClubObjectiveLength length,
    double amount)
  {
    FinancialObjective withAmount = new FinancialObjective();
    withAmount.AmountNeeded = amount;
    withAmount.Initialise(type, length);
    return withAmount;
  }

  public override string GetTitle()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceWage:
        return Translation.GetText("club-obj-wagebill").Replace("{number}", MonetaryHelpers.GetValueText(this.AmountNeeded));
      case ClubObjectiveSubType.MaintainWage:
      case ClubObjectiveSubType.MaintainWageNew:
        return Translation.GetText("club-obj-wagemaintain").Replace("{number}", MonetaryHelpers.GetValueText(this.AmountNeeded));
      case ClubObjectiveSubType.Profit:
        return Translation.GetText("club-obj-s-profit").Replace("{number}", this.AmountNeeded.ToString() + "%");
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
      case ClubObjectiveSubType.UpgradeStadiumLong:
      case ClubObjectiveSubType.MaxStadiumCapacityShort:
      case ClubObjectiveSubType.MaxStadiumCapacityLong:
        return Translation.GetText("club-obj-stad-cap").Replace("{number}", string.Format("{0:#,###0}", (object) this.AmountNeeded));
      case ClubObjectiveSubType.ClubZoneUpgrade:
        return Translation.GetText("club-obj-s-upcz");
      case ClubObjectiveSubType.ProfitMaintain:
        return Translation.GetText("club-obj-l-profit").Replace("{number}", this.AmountNeeded.ToString() + "%");
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
        return Translation.GetText("club-obj-l-upczvar1");
      case ClubObjectiveSubType.MaintainSquadValue:
        return Translation.GetText("club-obj-squadval").Replace("{number}", MonetaryHelpers.GetValueText(this.AmountNeeded));
      case ClubObjectiveSubType.MaxClubZoneLong:
        return Translation.GetText("club-obj-l-upczvar2");
      case ClubObjectiveSubType.InvestorTrainingUpgrade:
        return Translation.TemplateReplace(Translation.GetText("investor-objective-facility"), new Dictionary<string, string>()
        {
          {
            "facility",
            Facilities.GetFacilityName(Facility.Training)
          },
          {
            "x",
            this.AmountNeeded.ToString()
          }
        });
      case ClubObjectiveSubType.InvestorYouthUpgrade:
        return Translation.TemplateReplace(Translation.GetText("investor-objective-facility"), new Dictionary<string, string>()
        {
          {
            "facility",
            Facilities.GetFacilityName(Facility.YouthAcademy)
          },
          {
            "x",
            this.AmountNeeded.ToString()
          }
        });
      case ClubObjectiveSubType.InvestorScoutingUpgrade:
        return Translation.TemplateReplace(Translation.GetText("investor-objective-facility"), new Dictionary<string, string>()
        {
          {
            "facility",
            Facilities.GetFacilityName(Facility.Scouting)
          },
          {
            "x",
            this.AmountNeeded.ToString()
          }
        });
      case ClubObjectiveSubType.InvestorClubZoneUpgrade:
        return Translation.TemplateReplace(Translation.GetText("investor-objective-facility"), new Dictionary<string, string>()
        {
          {
            "facility",
            Facilities.GetFacilityName(Facility.ClubZone)
          },
          {
            "x",
            this.AmountNeeded.ToString()
          }
        });
      case ClubObjectiveSubType.YouthUpgrade:
        return Translation.GetText("objective-name-youth-upgrade");
      case ClubObjectiveSubType.YouthUpgradeLong:
        return Translation.GetText("objective-name-youth-upgrade-long").Replace("{Number}", "3");
      case ClubObjectiveSubType.MaxYouthLong:
        return Translation.GetText("objective-name-max-youth-long");
      case ClubObjectiveSubType.TrainingUpgrade:
        return Translation.GetText("objective-name-training-upgrade");
      case ClubObjectiveSubType.TrainingUpgradeLong:
        return Translation.GetText("objective-name-training-upgrade-long").Replace("{Number}", "3");
      case ClubObjectiveSubType.MaxTrainingLong:
        return Translation.GetText("objective-name-max-training-long");
      case ClubObjectiveSubType.ScoutingUpgrade:
        return Translation.GetText("objective-name-scouting-upgrade");
      case ClubObjectiveSubType.ScoutingUpgradeLong:
        return Translation.GetText("objective-name-scouting-upgrade-long").Replace("{Number}", "3");
      case ClubObjectiveSubType.MaxScoutingLong:
        return Translation.GetText("objective-name-max-scouting-long");
      default:
        return string.Empty;
    }
  }

  public override string GetCurrentAmountDisplayText()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceWage:
      case ClubObjectiveSubType.MaintainWage:
      case ClubObjectiveSubType.MaintainSquadValue:
      case ClubObjectiveSubType.MaintainWageNew:
        return $"{MonetaryHelpers.GetValueText(this.CurrentAmount)} / {MonetaryHelpers.GetValueText(this.AmountNeeded)}";
      case ClubObjectiveSubType.Profit:
      case ClubObjectiveSubType.ProfitMaintain:
        return $"{Translation.GetText("obj-current")} {this.CurrentAmount}%";
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
      case ClubObjectiveSubType.UpgradeStadiumLong:
      case ClubObjectiveSubType.MaxStadiumCapacityShort:
      case ClubObjectiveSubType.MaxStadiumCapacityLong:
        return string.Format("{0:#,###} / {1:#,###}", (object) this.CurrentAmount, (object) this.AmountNeeded);
      case ClubObjectiveSubType.ClubZoneUpgrade:
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgrade:
        return !this.Completed ? "0 / 1" : "1 / 1";
      default:
        return $"{(this.CurrentAmount > this.AmountNeeded ? this.AmountNeeded : this.CurrentAmount).ToString()} / {this.AmountNeeded.ToString()}";
    }
  }

  public override void SetUniqueProperties()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceWage:
        this.SetReducedWageBill();
        break;
      case ClubObjectiveSubType.Profit:
      case ClubObjectiveSubType.ProfitMaintain:
        this.SetProfitAmount();
        break;
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
      case ClubObjectiveSubType.UpgradeStadiumLong:
        this.SetStadiumCapacity();
        break;
      case ClubObjectiveSubType.ClubZoneUpgrade:
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
      case ClubObjectiveSubType.MaxClubZoneLong:
        this.SetFacilityLevelCurrentAmount(Facility.ClubZone);
        break;
      case ClubObjectiveSubType.MaintainSquadValue:
        this.SetSquadValueObjective();
        break;
      case ClubObjectiveSubType.MaxStadiumCapacityShort:
      case ClubObjectiveSubType.MaxStadiumCapacityLong:
        this.SetStadiumCapacityMax();
        break;
      case ClubObjectiveSubType.MaintainWageNew:
        this.SetMaintanceWageBill();
        break;
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.YouthUpgradeLong:
      case ClubObjectiveSubType.MaxYouthLong:
        this.SetFacilityLevelCurrentAmount(Facility.YouthAcademy);
        break;
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.TrainingUpgradeLong:
      case ClubObjectiveSubType.MaxTrainingLong:
        this.SetFacilityLevelCurrentAmount(Facility.Training);
        break;
      case ClubObjectiveSubType.ScoutingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgradeLong:
      case ClubObjectiveSubType.MaxScoutingLong:
        this.SetFacilityLevelCurrentAmount(Facility.Scouting);
        break;
    }
  }

  private void SetReducedWageBill()
  {
    this.CurrentAmount = (double) (Game.CurrentUserClubData.Wages * 52);
    this.AmountNeeded = this.CurrentAmount - this.CurrentAmount * (double) this.PercentageAmount;
  }

  private void SetMaintanceWageBill()
  {
    this.CurrentAmount = (double) (Game.CurrentUserClubData.Wages * 52);
    this.AmountNeeded = this.CurrentAmount + this.CurrentAmount * (double) this.PercentageAmount;
  }

  private void SetProfitAmount()
  {
    this.CurrentAmount = ManagedClub.GetManagedClubPercentProfit();
    this.AmountNeeded = 10.0;
  }

  private void SetStadiumCapacity()
  {
    this.CurrentAmount = (double) Club.GetStadiumSize(Game.GetCurrentUserClubID());
    this.AmountNeeded = Math.Round(this.CurrentAmount + this.CurrentAmount * (double) this.PercentageAmount, 0, MidpointRounding.AwayFromZero);
  }

  private void SetStadiumCapacityMax()
  {
    this.CurrentAmount = (double) Club.GetStadiumSize(Game.GetCurrentUserClubID());
    this.AmountNeeded = 128000.0;
  }

  private void SetFacilityLevelCurrentAmount(Facility facilityType)
  {
    this.CurrentAmount = (double) Facilities.GetFacilityLevel(facilityType);
  }

  private void SetSquadValueObjective()
  {
    this.CurrentAmount = Game.CurrentUserClubData.SquadValue;
    this.AmountNeeded = Math.Round(this.CurrentAmount + this.CurrentAmount * (double) this.PercentageAmount, 0, MidpointRounding.AwayFromZero);
  }

  public override void UpdateObjectiveProgressDynamically(int amount)
  {
    this.UpdateObjectiveProgress(false);
  }

  public override void UpdateObjectiveProgress(bool endSeason = false)
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceWage:
      case ClubObjectiveSubType.MaintainWageNew:
        this.CurrentAmount = (double) (currentUserClubData.Wages * 52);
        break;
      case ClubObjectiveSubType.MaintainWage:
        this.CurrentAmount = Economy.GetIncomeProjection(Game.CurrentUserClubData, 12).Sum();
        break;
      case ClubObjectiveSubType.Profit:
      case ClubObjectiveSubType.ProfitMaintain:
        this.CurrentAmount = ManagedClub.GetManagedClubPercentProfit();
        break;
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
      case ClubObjectiveSubType.UpgradeStadiumLong:
      case ClubObjectiveSubType.MaxStadiumCapacityShort:
      case ClubObjectiveSubType.MaxStadiumCapacityLong:
        this.CurrentAmount = (double) Club.GetStadiumSize(currentUserClubData.ID);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.ClubZoneUpgrade:
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
      case ClubObjectiveSubType.MaxClubZoneLong:
      case ClubObjectiveSubType.InvestorClubZoneUpgrade:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.ClubZone);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.MaintainSquadValue:
        this.CurrentAmount = currentUserClubData.SquadValue;
        break;
      case ClubObjectiveSubType.InvestorTrainingUpgrade:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.Training);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.InvestorYouthUpgrade:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.Scouting);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.InvestorScoutingUpgrade:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.Scouting);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.YouthUpgradeLong:
      case ClubObjectiveSubType.MaxYouthLong:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.YouthAcademy);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.TrainingUpgradeLong:
      case ClubObjectiveSubType.MaxTrainingLong:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.Training);
        this.CheckObjectiveComplete();
        break;
      case ClubObjectiveSubType.ScoutingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgradeLong:
      case ClubObjectiveSubType.MaxScoutingLong:
        this.CurrentAmount = (double) Facilities.GetFacilityLevel(Facility.Scouting);
        this.CheckObjectiveComplete();
        break;
    }
  }

  public override void CheckObjectiveComplete()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.UpgradeStadiumCapacity:
      case ClubObjectiveSubType.ClubZoneUpgrade:
      case ClubObjectiveSubType.UpgradeStadiumLong:
      case ClubObjectiveSubType.ClubZoneUpgradeLong:
      case ClubObjectiveSubType.MaxStadiumCapacityShort:
      case ClubObjectiveSubType.MaxStadiumCapacityLong:
      case ClubObjectiveSubType.MaxClubZoneLong:
      case ClubObjectiveSubType.InvestorTrainingUpgrade:
      case ClubObjectiveSubType.InvestorYouthUpgrade:
      case ClubObjectiveSubType.InvestorScoutingUpgrade:
      case ClubObjectiveSubType.InvestorClubZoneUpgrade:
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.YouthUpgradeLong:
      case ClubObjectiveSubType.MaxYouthLong:
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.TrainingUpgradeLong:
      case ClubObjectiveSubType.MaxTrainingLong:
      case ClubObjectiveSubType.ScoutingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgradeLong:
      case ClubObjectiveSubType.MaxScoutingLong:
        if (this.CurrentAmount < this.AmountNeeded || this.Completed)
          break;
        this.CompleteObjective();
        break;
    }
  }

  public override void CheckObjectiveEndSeason()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.ReduceWage:
      case ClubObjectiveSubType.MaintainWage:
      case ClubObjectiveSubType.MaintainWageNew:
        this.CheckWageObjectives();
        break;
      case ClubObjectiveSubType.Profit:
      case ClubObjectiveSubType.ProfitMaintain:
      case ClubObjectiveSubType.MaintainSquadValue:
        if (this.CurrentAmount < this.AmountNeeded || this.Completed)
          break;
        this.CompleteObjective();
        break;
    }
  }

  private void CheckWageObjectives()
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

  public override float GetPercentageCompletion()
  {
    return (float) (this.CurrentAmount / this.AmountNeeded * 100.0);
  }

  public override double GetCurrentAmount() => this.CurrentAmount;

  public override double GetRequiredAmount() => this.AmountNeeded;

  public override void SetClaimed() => this.Claimed = true;
}
