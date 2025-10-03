// Decompiled with JetBrains decompiler
// Type: ClubObjectivesData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
[DebuggerDisplay("Type: {SubType}")]
public abstract class ClubObjectivesData
{
  protected const int IncreaseClubRatingAmount = 5;

  public bool Claimed { get; set; }

  public int ID { get; set; }

  public string Name { get; set; }

  public ClubObjectiveType ObjType { get; set; }

  public ClubObjectiveLength Length { get; set; }

  public ClubObjectiveSubType SubType { get; set; }

  public int StartSeasonID { get; set; }

  public int EndSeasonID { get; set; }

  public virtual void UpdateObjectiveProgress(bool endSeason = false)
  {
  }

  public virtual void UpdateObjectiveProgressDynamically(int amount)
  {
  }

  public virtual void ClearProgressIfIncomplete()
  {
  }

  public abstract void CheckObjectiveComplete();

  public abstract void CheckObjectiveEndSeason();

  public abstract void SetUniqueProperties();

  public abstract void SetClaimed();

  public abstract string GetCurrentAmountDisplayText();

  public abstract float GetPercentageCompletion();

  public abstract string GetTitle();

  public abstract double GetRequiredAmount();

  public abstract double GetCurrentAmount();

  public bool Completed { get; set; }

  public bool Failed { get; set; }

  public bool CompletedOrFailed => this.Completed || this.Failed;

  public bool Claimable
  {
    get
    {
      return this.Completed && !this.Failed && !this.Claimed && !PlayerPrefs.HasKey(ObjectivesController.Instance.GetClaimedObjectivePlayerPrefKey(this.SubType.ToString()));
    }
  }

  protected SeasonLog GetCurrentSeasonLog()
  {
    return Season.CreateOrGetSeasonLog(Game.CurrentUserClubAssociationID, Season.GetCurrentSeasonID());
  }

  public bool IsExpired() => Season.GetEndYear(Season.GetCurrentSeasonID()) >= this.EndSeasonID;

  public bool IsExpiredFreshSeason()
  {
    return Season.GetEndYear(Season.GetCurrentSeasonID()) > this.EndSeasonID;
  }

  public void SetUp()
  {
    this.Name = string.Empty;
    PlayerPrefs.DeleteKey(ObjectivesController.Instance.GetClaimedObjectivePlayerPrefKey(this.SubType.ToString()));
  }

  public void CompleteObjective()
  {
    if (this.CompletedOrFailed)
      return;
    this.Completed = true;
    TasklistManager.CreateObjectiveTask(TaskType.ObjectiveComplete);
    AnalyticsController.LogEvent("objectiveComplete", new Dictionary<string, string>()
    {
      {
        "objectiveType",
        ObjectivesController.Instance.GetObjectiveSection(this).ToString()
      },
      {
        "objectiveName",
        this.SubType.ToString()
      },
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "gameDate",
        FirebaseEventParam.GetGameDateParamValue()
      }
    });
    if (!App.instance.IsCreateClubSave)
      return;
    InvestorObjective investorObjective = Game.instance.ManagedClubProfile.CurInvestorObjective;
    if (investorObjective.Objective == null || investorObjective.Objective != this)
      return;
    investorObjective.PayCompletionReward();
  }

  public void FailObjective()
  {
    if (this.CompletedOrFailed)
      return;
    this.Failed = true;
    AnalyticsController.LogEvent("objectiveFailed", new Dictionary<string, string>()
    {
      {
        "objectiveType",
        ObjectivesController.Instance.GetObjectiveSection(this).ToString()
      },
      {
        "objectiveName",
        this.SubType.ToString()
      },
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "gameDate",
        FirebaseEventParam.GetGameDateParamValue()
      }
    });
  }

  public void SetObjectiveTimeSpan()
  {
    this.StartSeasonID = Season.GetStartYear(Season.GetCurrentSeasonID());
    this.EndSeasonID = this.Length == ClubObjectiveLength.Long ? this.StartSeasonID + 3 : this.StartSeasonID + 1;
  }
}
