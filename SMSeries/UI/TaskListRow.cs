// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TaskListRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TaskListRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Image image;

  public TaskType TaskType { get; private set; }

  public void Populate(TasklistTask task)
  {
    this.TaskType = task.Type;
    this.image.sprite = UnityEngine.Resources.Load<Sprite>(task.GetImagePath(task.Type));
    this.title.SetText(task.GetTaskLabelString(task.Type));
    this.GetComponent<Button>().onClick.RemoveAllListeners();
    this.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ButtonClicked(task)));
  }

  public void RefreshOnClick(TasklistTask task)
  {
    this.GetComponent<Button>().onClick.RemoveAllListeners();
    this.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ButtonClicked(task)));
  }

  private void ButtonClicked(TasklistTask task)
  {
    switch (task.Type)
    {
      case TaskType.TransferOffer:
        int messageByTemplateId1 = Messages.GetInboxMessageByTemplateId(MessageId.Transfer_Bid_Recieved);
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) messageByTemplateId1);
        break;
      case TaskType.ContractNegotiation:
        int messageByTemplateId2 = Messages.GetInboxMessageByTemplateId(MessageId.Transfer_Contract_Negotiations);
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) messageByTemplateId2);
        break;
      case TaskType.ObjectiveComplete:
      case TaskType.ObjectiveReminder:
        ModalController.Instance().ShowObjectivesModal();
        TasklistManager.RemoveTask(task.Type);
        break;
      case TaskType.TeamMonthAward:
        int month = Game.instance.CurrentDate.Month > 1 ? Game.instance.CurrentDate.Month - 1 : 12;
        ModalController.Instance().ShowTeamOfMonth(month, Game.CurrentUserClubData.LeagueID);
        global::UI.GetInstance().ChangeScreen(task.ScreenID);
        TasklistManager.RemoveTask(task.Type);
        break;
      case TaskType.PlayerMonthAward:
        int messageByTemplateId3 = Messages.GetInboxMessageByTemplateId(MessageId.Club_Player_Month, true);
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) messageByTemplateId3);
        global::UI.GetInstance().InboxScreen.RefreshMessage(messageByTemplateId3);
        TasklistManager.RemoveTask(task.Type);
        break;
      case TaskType.NxGen:
        ModalController.Instance().ShowTop50Modal(AwardType.NxGnU19);
        TasklistManager.RemoveTask(task.Type);
        break;
      case TaskType.Goal50:
        ModalController.Instance().ShowTop50Modal(AwardType.Goal50);
        TasklistManager.RemoveTask(task.Type);
        break;
      case TaskType.LoanOffer:
        int messageByTemplateId4 = Messages.GetInboxMessageByTemplateId(MessageId.Loan_Bid_Recieved);
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) messageByTemplateId4);
        break;
      case TaskType.RandomGameEvent:
        int eventMessageUnreadId = Messages.GetRandomEventMessageUnreadId();
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) eventMessageUnreadId);
        global::UI.GetInstance().InboxScreen.RefreshMessage(eventMessageUnreadId);
        break;
      case TaskType.LoanReport:
        int messageByTemplateId5 = Messages.GetInboxMessageByTemplateId(MessageId.Loan_Report);
        global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) messageByTemplateId5);
        break;
      default:
        if (task.ScreenID != -1)
        {
          if (task.OptionalData == -1)
            global::UI.GetInstance().ChangeScreen(task.ScreenID);
          else
            global::UI.GetInstance().ChangeScreen(task.ScreenID, (object) task.OptionalData);
        }
        if (global::UI.GetInstance().IsFacilityScreen(task.ScreenID))
          global::UI.GetInstance().Facilities3D.InstantlyJumpToPosition(global::UI.GetInstance().GetFacilityScreenType(task.ScreenID));
        if (task.Type == TaskType.ScoutReturned)
        {
          TasklistManager.RemoveAllTaskOfType(TaskType.ScoutReturned);
          break;
        }
        if (task.Type == TaskType.FacilityUpgradeComplete)
        {
          TasklistManager.RemoveAllTaskOfType(TaskType.FacilityUpgradeComplete);
          break;
        }
        if (!task.RemoveOnClick)
          break;
        TasklistManager.RemoveTask(task.Type);
        break;
    }
  }
}
