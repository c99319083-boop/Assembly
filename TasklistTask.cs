// Decompiled with JetBrains decompiler
// Type: TasklistTask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.PromoEvents;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("{Type} Task")]
public class TasklistTask
{
  public TaskType Type;
  public int ScreenID;
  public bool HasDrawn;
  public bool RemoveOnClick;
  public bool typeHasInboxMessage;
  public int OptionalData = -1;

  public TasklistTask()
  {
  }

  public TasklistTask(TaskType type, int screenID, bool removeOnClick, int optionalData)
  {
    this.Type = type;
    this.ScreenID = screenID;
    this.RemoveOnClick = removeOnClick;
    this.typeHasInboxMessage = this.TypeHasInboxMessage(type);
    this.OptionalData = optionalData;
  }

  private bool TypeHasInboxMessage(TaskType type)
  {
    switch (type)
    {
      case TaskType.MediaQuestion:
      case TaskType.TransferOffer:
      case TaskType.CompRoundProgression:
      case TaskType.CompCompletion:
      case TaskType.PlayerMonthAward:
      case TaskType.LoanOffer:
      case TaskType.LoanReport:
        return true;
      default:
        return false;
    }
  }

  public string GetImagePath(TaskType type)
  {
    string imagePath;
    switch (type)
    {
      case TaskType.ScoutReturned:
      case TaskType.ScoutAvailable:
        imagePath = "icon_scout";
        break;
      case TaskType.TrainingAvailable:
        imagePath = PromoEventConfig.IsEventActive(EventTypeID.DoubleTraining) ? "icon_training_gold" : "icon_training";
        break;
      case TaskType.FacilityUpgradeComplete:
        imagePath = "icon_upgrade_complete";
        break;
      case TaskType.YouthIntake:
        imagePath = "icon_youth";
        break;
      case TaskType.SignSponsor:
        imagePath = "icon_club_zone";
        break;
      case TaskType.MoraleChange:
        imagePath = "icon_moralechange";
        break;
      case TaskType.PlayerMessageResponse:
        imagePath = "icon_concern_change";
        break;
      case TaskType.PlayerAnnouncement:
        imagePath = "icon_player_retire";
        break;
      case TaskType.PlayerRandomIncident:
        imagePath = "icon_player_random_incident";
        break;
      case TaskType.MediaQuestion:
        imagePath = "icon_player_media";
        break;
      case TaskType.TransferOffer:
      case TaskType.ContractNegotiation:
      case TaskType.LoanOffer:
        imagePath = "icon_transfers";
        break;
      case TaskType.TransferBidAccepted:
        imagePath = "icon_transfers_accepted";
        break;
      case TaskType.Suspension:
        imagePath = "Inbox_Suspension";
        break;
      case TaskType.Injury:
        imagePath = "Inbox_Injured";
        break;
      case TaskType.KeyPlayerLeft:
        imagePath = "icon_player_retire";
        break;
      case TaskType.BoardConfidenceChange:
      case TaskType.ObjectiveReminder:
      case TaskType.NewJobsAvailable:
        imagePath = "icon_manager";
        break;
      case TaskType.ObjectiveComplete:
        imagePath = "icon_manager_tick";
        break;
      case TaskType.CompProgression:
      case TaskType.CompCompletion:
        imagePath = "icon_comp_complete";
        break;
      case TaskType.CompRoundProgression:
        imagePath = "icon_comp_prog";
        break;
      case TaskType.TeamMonthAward:
      case TaskType.PlayerMonthAward:
        imagePath = "icon_player_award";
        break;
      case TaskType.NxGen:
      case TaskType.Goal50:
        imagePath = "icon_league";
        break;
      case TaskType.ManagerPointsAvailable:
        imagePath = "icon_manager_points";
        break;
      case TaskType.ManagerLevelUp:
        imagePath = "icon_manager_level_up";
        break;
      case TaskType.LowFinances:
        imagePath = "icon_finances";
        break;
      case TaskType.RandomGameEvent:
        imagePath = "icon_inbox";
        break;
      case TaskType.LoanReport:
        imagePath = "icon_loan_response";
        break;
      default:
        imagePath = (string) null;
        break;
    }
    return imagePath;
  }

  public string GetTaskLabelString(TaskType type)
  {
    string taskLabelString;
    switch (type)
    {
      case TaskType.ScoutReturned:
        taskLabelString = Translation.GetText("scout-report");
        break;
      case TaskType.ScoutAvailable:
        taskLabelString = Translation.GetText("scout-assign");
        break;
      case TaskType.TrainingAvailable:
        taskLabelString = Translation.GetText("training");
        break;
      case TaskType.FacilityUpgradeComplete:
        taskLabelString = Translation.GetText("facilities");
        break;
      case TaskType.YouthIntake:
        taskLabelString = Translation.GetText("youth");
        break;
      case TaskType.SignSponsor:
        taskLabelString = Translation.GetText("sponsor");
        break;
      case TaskType.MoraleChange:
        taskLabelString = Translation.GetText("Squad-Morale");
        break;
      case TaskType.PlayerMessageResponse:
        taskLabelString = Translation.GetText("message-modal-title");
        break;
      case TaskType.PlayerAnnouncement:
        taskLabelString = Translation.GetText("retired");
        break;
      case TaskType.PlayerRandomIncident:
        taskLabelString = Translation.GetText("incident");
        break;
      case TaskType.MediaQuestion:
        taskLabelString = Translation.GetText("media");
        break;
      case TaskType.TransferOffer:
        taskLabelString = Translation.GetText("transfer-bid");
        break;
      case TaskType.TransferBidAccepted:
        taskLabelString = Translation.GetText("bid-accepted");
        break;
      case TaskType.ContractNegotiation:
        taskLabelString = Translation.GetText("contract");
        break;
      case TaskType.Suspension:
        taskLabelString = Translation.GetText("suspension");
        break;
      case TaskType.Injury:
        taskLabelString = Translation.GetText("injury");
        break;
      case TaskType.KeyPlayerLeft:
        taskLabelString = Translation.GetText("player-left-club");
        break;
      case TaskType.BoardConfidenceChange:
        taskLabelString = Translation.GetText("board");
        break;
      case TaskType.ObjectiveComplete:
      case TaskType.ObjectiveReminder:
        taskLabelString = Translation.GetText("objectives");
        break;
      case TaskType.NewJobsAvailable:
        taskLabelString = Translation.GetText("msg-job-offer-title");
        break;
      case TaskType.CompProgression:
      case TaskType.CompRoundProgression:
      case TaskType.CompCompletion:
        taskLabelString = Translation.GetText("competitions");
        break;
      case TaskType.TeamMonthAward:
        taskLabelString = Translation.GetText("award-totm");
        break;
      case TaskType.PlayerMonthAward:
        taskLabelString = Translation.GetText("award-potm");
        break;
      case TaskType.NxGen:
        taskLabelString = Translation.GetText("wonderkids");
        break;
      case TaskType.Goal50:
        taskLabelString = Translation.GetText("top50");
        break;
      case TaskType.ManagerPointsAvailable:
        taskLabelString = Translation.GetText("manager-points");
        break;
      case TaskType.ManagerLevelUp:
        taskLabelString = Translation.GetText("manager-level");
        break;
      case TaskType.LowFinances:
        taskLabelString = Translation.GetText("faq-8-t");
        break;
      case TaskType.LoanOffer:
        taskLabelString = Translation.GetText("loan-bid");
        break;
      case TaskType.RandomGameEvent:
        taskLabelString = Translation.GetText("event");
        break;
      case TaskType.LoanReport:
        taskLabelString = Translation.GetText("loan-report");
        break;
      default:
        taskLabelString = "";
        break;
    }
    return taskLabelString;
  }
}
