// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ObjectivesModalPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class ObjectivesModalPanel : MonoBehaviour
{
  [SerializeField]
  public ObjectivesModalRow row;
  [SerializeField]
  public NotificationCountIcon notificationIcon;
  [SerializeField]
  public TMP_Text objectivesCompletedCountText;
  [SerializeField]
  public ProgressionBar progressionBar;
  private int totalObjectivesCount;
  private int unclaimedObjectivesCount;
  private int completedCount;

  public virtual void Populate(ObjectiveSection section) => this.PopulateObjectivesPanel(section);

  public void PopulateObjectivesPanel(ObjectiveSection section)
  {
    this.DrawObjectives(ObjectivesController.Instance.GetObjectivesForSection(section));
    this.UpdateCompletedState();
  }

  public void DrawObjectives(List<ClubObjectivesData> objectives)
  {
    this.SortObjectivesList(objectives);
    foreach (ClubObjectivesData objective in objectives)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.row.gameObject, this.row.transform.parent);
      gameObject.GetComponent<ObjectivesModalRow>().Populate(objective);
      gameObject.SetActive(true);
      this.unclaimedObjectivesCount = objective.Claimable ? this.unclaimedObjectivesCount + 1 : this.unclaimedObjectivesCount;
      this.completedCount = objective.Completed ? this.completedCount + 1 : this.completedCount;
      ++this.totalObjectivesCount;
    }
    this.UpdateNotificationBlob();
    this.row.gameObject.SetActive(false);
  }

  public void OnChildTaskClaimed()
  {
    --this.unclaimedObjectivesCount;
    this.UpdateNotificationBlob();
  }

  public void UpdateNotificationBlob()
  {
    this.notificationIcon.Populate(this.unclaimedObjectivesCount);
  }

  private void UpdateCompletedState()
  {
    this.objectivesCompletedCountText.SetText(Translation.GetText("completed-count-target").Replace("{CurrentNumber}", this.completedCount.ToString()).Replace("{TargetNumber}", this.totalObjectivesCount.ToString()));
    this.progressionBar.Populate(0.0f, (float) this.completedCount, (float) this.totalObjectivesCount);
  }

  private void SortObjectivesList(List<ClubObjectivesData> objectives)
  {
    objectives.Sort((Comparison<ClubObjectivesData>) ((x, y) =>
    {
      int num1 = y.Claimable.CompareTo(x.Claimable);
      if (num1 != 0)
        return num1;
      int num2 = x.CompletedOrFailed.CompareTo(y.CompletedOrFailed);
      if (num2 != 0)
        return num2;
      double num3 = x.GetRequiredAmount() > 0.0 ? x.GetCurrentAmount() / x.GetRequiredAmount() : 0.0;
      int num4 = (y.GetRequiredAmount() > 0.0 ? y.GetCurrentAmount() / y.GetRequiredAmount() : 0.0).CompareTo(num3);
      if (num4 != 0)
        return num4;
      int num5 = x.GetRequiredAmount().CompareTo(y.GetRequiredAmount());
      if (num5 != 0)
        return num5;
      int num6 = y.Completed.CompareTo(x.Completed);
      if (num6 != 0)
        return num6;
      int num7 = x.Failed.CompareTo(y.Failed);
      return num7 != 0 ? num7 : x.ID.CompareTo(y.ID);
    }));
  }
}
