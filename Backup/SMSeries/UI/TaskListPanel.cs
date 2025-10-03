// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TaskListPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class TaskListPanel : MonoBehaviour
{
  [SerializeField]
  private GameObject taskParent;
  [SerializeField]
  private GameObject taskBall;
  [SerializeField]
  private GameObject tasksComplete;
  [SerializeField]
  private NotificationCountIcon notificationCountIcon;
  private List<TaskListRow> taskRows = new List<TaskListRow>();

  private void Awake()
  {
    TasklistManager.OnTaskCreated += new System.Action(this.OnTaskCreated);
    TasklistManager.OnDeleteTask += new Action<TaskType>(this.OnDeleteTask);
    TasklistManager.OnDeleteAllTasksOfType += new Action<TaskType>(this.OnForceDeleteTask);
  }

  private void OnEnable()
  {
    TasklistManager.Refresh();
    this.Populate();
  }

  private void OnDestroy()
  {
    TasklistManager.OnTaskCreated -= new System.Action(this.OnTaskCreated);
    TasklistManager.OnDeleteTask -= new Action<TaskType>(this.OnDeleteTask);
    TasklistManager.OnDeleteAllTasksOfType -= new Action<TaskType>(this.OnForceDeleteTask);
  }

  private void OnTaskCreated()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    this.Populate();
  }

  private void OnDeleteTask(TaskType taskType)
  {
    TaskListRow curTaskObj = this.GetCurTaskObj(taskType);
    if ((UnityEngine.Object) curTaskObj != (UnityEngine.Object) null)
    {
      TasklistTask taskOfType = TasklistManager.GetTaskOfType(taskType);
      if (taskOfType == null)
        this.DestroyTaskRow(curTaskObj);
      else
        curTaskObj.RefreshOnClick(taskOfType);
    }
    this.PopulateNotificationIcon();
  }

  private void OnForceDeleteTask(TaskType taskType)
  {
    TaskListRow curTaskObj = this.GetCurTaskObj(taskType);
    if (!((UnityEngine.Object) curTaskObj != (UnityEngine.Object) null))
      return;
    this.DestroyTaskRow(curTaskObj);
  }

  private void DestroyTaskRow(TaskListRow row)
  {
    this.taskRows.Remove(row);
    UnityEngine.Object.Destroy((UnityEngine.Object) row.gameObject);
    this.UpdateCompleteVisibility();
  }

  private void UpdateCompleteVisibility()
  {
    this.tasksComplete.SetActive(App.instance.TasklistTasks.Count == 0);
  }

  private void Populate()
  {
    TasklistManager.RemoveOldInboxTasks();
    TasklistManager.ResetTasksAfterMatch();
    this.DrawTasks();
    this.PopulateNotificationIcon();
  }

  private void PopulateNotificationIcon()
  {
    this.notificationCountIcon.Populate(this.transform.GetComponentsInChildren<TaskListRow>().Length);
  }

  private void DrawTasks()
  {
    for (int index = 0; index < App.instance.TasklistTasks.Count; ++index)
    {
      if (!App.instance.TasklistTasks[index].HasDrawn)
      {
        this.DrawTask(App.instance.TasklistTasks[index]);
        if (this.taskRows.Count >= 5)
          break;
      }
    }
    this.UpdateCompleteVisibility();
  }

  private void DrawTask(TasklistTask task)
  {
    if (!this.HasRowForTaskType(task.Type))
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.taskBall, this.taskParent.transform);
      gameObject.SetActive(true);
      gameObject.GetComponent<TaskListRow>().Populate(task);
      task.HasDrawn = true;
      this.taskRows.Add(gameObject.GetComponent<TaskListRow>());
    }
    else
      task.HasDrawn = true;
  }

  private bool HasRowForTaskType(TaskType type)
  {
    for (int index = 0; index < this.taskRows.Count; ++index)
    {
      if (this.taskRows[index].TaskType == type)
        return true;
    }
    return false;
  }

  private TaskListRow GetCurTaskObj(TaskType type)
  {
    for (int index = 0; index < this.taskRows.Count; ++index)
    {
      if (this.taskRows[index].TaskType == type)
        return this.taskRows[index];
    }
    return (TaskListRow) null;
  }
}
