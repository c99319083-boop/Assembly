// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ObjectivesModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ObjectivesModal : MonoBehaviour
{
  [SerializeField]
  private ObjectivesModalPanel ClubPanel;
  [SerializeField]
  private ObjectivesModalPanel SeasonPanel;
  [SerializeField]
  private ObjectivesModalDailyPanel DailyPanel;
  [SerializeField]
  private ToggleExtended SeasonTab;
  [SerializeField]
  private ToggleExtended DailyTab;
  [SerializeField]
  private GameObject ThresholdExceededPanel;

  private void Awake()
  {
    Game.instance.ManagedClubProfile.UpdateCurrentObjectiveProgress();
    TasklistManager.RemoveAllTaskOfType(TaskType.ObjectiveComplete);
    TasklistManager.RemoveAllTaskOfType(TaskType.ObjectiveReminder);
    this.DailyPanel.Populate(ObjectiveSection.Daily);
    this.ClubPanel.Populate(ObjectiveSection.Club);
    this.SeasonPanel.Populate(ObjectiveSection.Season);
    this.ThresholdExceededPanel.SetActive(!ObjectivesController.Instance.BeneathClaimThreshold);
  }

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<SMSeries.UI.OnDailyClaimedThresholdReached>(new Action<SMSeries.UI.OnDailyClaimedThresholdReached>(this.OnDailyClaimedThresholdReached));
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<SMSeries.UI.OnDailyClaimedThresholdReached>(new Action<SMSeries.UI.OnDailyClaimedThresholdReached>(this.OnDailyClaimedThresholdReached));
  }

  private void OnDailyClaimedThresholdReached(SMSeries.UI.OnDailyClaimedThresholdReached eventArgs)
  {
    this.ThresholdExceededPanel.SetActive(true);
  }

  public void ShowSeasonObjectives()
  {
    this.DailyTab.isOn = false;
    this.SeasonTab.isOn = true;
  }
}
