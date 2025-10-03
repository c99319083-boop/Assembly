// Decompiled with JetBrains decompiler
// Type: TasklistManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TasklistManager
{
  public static System.Action OnTaskCreated;
  public static Action<TaskType> OnDeleteTask;
  public static Action<TaskType> OnDeleteAllTasksOfType;

  public static void TryRemoveTask(TaskType taskType)
  {
    if (!TasklistManager.ContainsType(taskType))
      return;
    TasklistManager.RemoveTask(taskType);
  }

  public static void RemoveTask(TaskType taskType)
  {
    App.instance.TasklistTasks.Remove(TasklistManager.GetTaskOfType(taskType));
    Action<TaskType> onDeleteTask = TasklistManager.OnDeleteTask;
    if (onDeleteTask == null)
      return;
    onDeleteTask(taskType);
  }

  public static void RemoveAllTaskOfType(TaskType taskType)
  {
    App.instance.TasklistTasks.RemoveAll((Predicate<TasklistTask>) (x => x.Type == taskType));
    Action<TaskType> deleteAllTasksOfType = TasklistManager.OnDeleteAllTasksOfType;
    if (deleteAllTasksOfType == null)
      return;
    deleteAllTasksOfType(taskType);
  }

  public static bool HasTasks => App.instance.TasklistTasks.Count > 0;

  public static bool HasObjectivesTask
  {
    get
    {
      return TasklistManager.ContainsType(TaskType.ObjectiveReminder) || TasklistManager.ContainsType(TaskType.ObjectiveComplete);
    }
  }

  public static bool ContainsType(TaskType type)
  {
    List<TasklistTask> tasklistTasks = App.instance.TasklistTasks;
    for (int index = 0; index < tasklistTasks.Count; ++index)
    {
      if (tasklistTasks[index].Type == type)
        return true;
    }
    return false;
  }

  public static void CreateStartingTasks()
  {
    TasklistManager.CreateTask(TaskType.TrainingAvailable, false, 67);
    TasklistManager.CreateTask(TaskType.ScoutAvailable, false, 64 /*0x40*/);
    TasklistManager.CreateTask(TaskType.SignSponsor, false, 74);
  }

  public static void CreateObjectiveTask(TaskType type)
  {
    if (TasklistManager.HasObjectivesTask)
      return;
    TasklistManager.CreateTask(type, true, 53);
  }

  public static void CreateTask(TaskType type, bool removeOnClick, int screenID, int optionalData = -1)
  {
    if (TasklistManager.GetTaskOfType(type) != null)
      return;
    App.instance.TasklistTasks.Add(new TasklistTask(type, screenID, removeOnClick, optionalData));
    System.Action onTaskCreated = TasklistManager.OnTaskCreated;
    if (onTaskCreated == null)
      return;
    onTaskCreated();
  }

  public static void CheckForMessageID(int messageID)
  {
    for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
    {
      if (App.instance.TasklistTasks[index].typeHasInboxMessage && App.instance.TasklistTasks[index].OptionalData == messageID)
      {
        TasklistManager.RemoveTask(App.instance.TasklistTasks[index].Type);
        break;
      }
    }
  }

  public static void Refresh()
  {
    TasklistManager.RemoveOldTasks();
    TasklistManager.CreateNewTasks();
  }

  public static void ResetTasksAfterMatch()
  {
    for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
      App.instance.TasklistTasks[index].HasDrawn = false;
  }

  public static void RemoveOldInboxTasks()
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.OrderBy<Message, DateTime>((Func<Message, DateTime>) (x => x.Date)).ToList<Message>();
    List<TasklistTask> tasklistTaskList = new List<TasklistTask>();
    for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
    {
      TasklistTask task = App.instance.TasklistTasks[index];
      if (task.ScreenID == 26 && list.FirstOrDefault<Message>((Func<Message, bool>) (x => x.MessageId == task.OptionalData)) == null)
        tasklistTaskList.Add(task);
    }
    foreach (TasklistTask tasklistTask in tasklistTaskList)
      App.instance.TasklistTasks.Remove(tasklistTask);
  }

  public static TasklistTask GetTaskOfType(TaskType type)
  {
    for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
    {
      if (App.instance.TasklistTasks[index].Type == type)
        return App.instance.TasklistTasks[index];
    }
    return (TasklistTask) null;
  }

  private static bool CreateNewTasks()
  {
    bool newTasks = false;
    if (TasklistManager.CheckForNewTransferTasks())
      newTasks = true;
    if (TasklistManager.CheckForNewTrainingTasks())
      newTasks = true;
    return newTasks;
  }

  private static bool CheckForNewTransferTasks()
  {
    bool flag = false;
    int num = 0;
    int club = TransfersController.instance.TransferBidManager.UnprocessedBidCountToClub(Game.GetCurrentUserClubID());
    for (int index = App.instance.TasklistTasks.Count - 1; index >= 0; --index)
    {
      if (App.instance.TasklistTasks[index].Type == TaskType.ContractNegotiation)
        ++num;
    }
    if (club != 0)
    {
      if (num > 0)
      {
        if (num < club)
        {
          for (int index = num; index < club; ++index)
          {
            TasklistManager.CreateTask(TaskType.ContractNegotiation, false, 26);
            flag = true;
          }
        }
      }
      else
      {
        for (int index = 0; index < club; ++index)
        {
          TasklistManager.CreateTask(TaskType.ContractNegotiation, false, 26);
          flag = true;
        }
      }
    }
    return flag;
  }

  private static bool CheckForNewTrainingTasks()
  {
    bool flag = false;
    if (Game.instance.g_trainingManager.IsTrainingAvailable() && !TasklistManager.ContainsType(TaskType.TrainingAvailable))
    {
      TasklistManager.CreateTask(TaskType.TrainingAvailable, false, 67);
      flag = true;
    }
    return flag;
  }

  private static bool RemoveOldTasks()
  {
    bool flag = false;
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int club = TransfersController.instance.TransferBidManager.UnprocessedBidCountToClub(Game.GetCurrentUserClubID());
    for (int index1 = App.instance.TasklistTasks.Count - 1; index1 >= 0; --index1)
    {
      TasklistTask tasklistTask = App.instance.TasklistTasks[index1];
      if (tasklistTask.Type == TaskType.TransferOffer)
        ++num1;
      if (tasklistTask.Type == TaskType.ContractNegotiation)
        ++num3;
      if (tasklistTask.Type == TaskType.LoanOffer)
        ++num2;
      if (TasklistManager.TypeHasInboxMessage(tasklistTask.Type))
      {
        Message message = (Message) null;
        for (int index2 = 0; index2 < Game.instance.CurrentManagedClub.messages.Count; ++index2)
        {
          if (Game.instance.CurrentManagedClub.messages[index2].MessageId == tasklistTask.OptionalData)
            message = Game.instance.CurrentManagedClub.messages[index2];
        }
        if (message == null)
        {
          TasklistManager.RemoveTask(tasklistTask.Type);
          flag = true;
        }
      }
    }
    if (club == 0)
    {
      if (num1 > 0)
      {
        for (int index = 0; index < num1; ++index)
        {
          TasklistManager.RemoveTask(TaskType.TransferOffer);
          flag = true;
        }
      }
    }
    else if (num1 > 0 && num1 > club)
    {
      for (int index = club; index < num1; ++index)
      {
        TasklistManager.RemoveTask(TaskType.TransferOffer);
        flag = true;
      }
    }
    int bidCountFromClub = TransfersController.instance.LoanManager.GetWaitingLoanBidCountFromClub((int) Game.GetCurrentUserClubID());
    if (bidCountFromClub == 0)
    {
      if (num2 > 0)
      {
        for (int index = 0; index < num2; ++index)
        {
          TasklistManager.RemoveTask(TaskType.LoanOffer);
          flag = true;
        }
      }
    }
    else if (num2 > 0 && num2 > bidCountFromClub)
    {
      for (int index = bidCountFromClub; index < num2; ++index)
      {
        TasklistManager.RemoveTask(TaskType.LoanOffer);
        flag = true;
      }
    }
    int num4 = TransfersController.instance.TransferBidManager.WaitingContractsCountFromClub(Game.GetCurrentUserClubID());
    if (num4 == 0)
    {
      if (num3 > 0)
      {
        for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
        {
          if (App.instance.TasklistTasks[index].Type == TaskType.ContractNegotiation)
          {
            TasklistManager.RemoveTask(TaskType.ContractNegotiation);
            flag = true;
          }
        }
      }
    }
    else if (num3 > 0 && num3 > num4)
    {
      for (int index = num4; index < num3; ++index)
      {
        TasklistManager.RemoveTask(TaskType.ContractNegotiation);
        flag = true;
      }
    }
    return flag;
  }

  private static bool TypeHasInboxMessage(TaskType type)
  {
    bool flag;
    switch (type)
    {
      case TaskType.MediaQuestion:
      case TaskType.TransferOffer:
      case TaskType.CompRoundProgression:
      case TaskType.CompCompletion:
      case TaskType.PlayerMonthAward:
      case TaskType.LoanOffer:
      case TaskType.LoanReport:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }
}
