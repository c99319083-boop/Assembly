// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.ProgressionTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class ProgressionTable : MonoBehaviour
{
  [SerializeField]
  private GameObject rowHelper;

  public void Populate(List<EventMilestoneProgress> milestonesProgress)
  {
    for (int index = 0; index < milestonesProgress.Count; ++index)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(this.rowHelper, this.transform);
      EventMilestoneProgress milestoneProgress = milestonesProgress[index];
      EventReward rewards = milestoneProgress.Rewards;
      gameObject.GetComponent<ProgressionTableRow>().Populate(index, rewards, milestoneProgress.MilestoneState);
    }
    this.rowHelper.SetActive(false);
  }

  public void Populate(List<EventMilestone> milestones)
  {
    for (int index = 0; index < milestones.Count; ++index)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(this.rowHelper, this.transform);
      EventReward rewards = milestones[index].Rewards;
      gameObject.GetComponent<ProgressionTableRow>().Populate(index, rewards, MilestoneState.Unavailable);
    }
    this.rowHelper.SetActive(false);
  }
}
