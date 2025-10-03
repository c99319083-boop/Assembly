// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ObjectivesModalDailyPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class ObjectivesModalDailyPanel : ObjectivesModalPanel
{
  private const float TimerUpdateInterval = 1f;
  [SerializeField]
  private TMP_Text countdownTimerText;
  private float timerUpdateCounter = 1f;
  private bool hasTimerFinished;

  private TimeSpan DailyObjectivesTimeRemaining
  {
    get
    {
      DateTime serverTime = CustomerDataController.Instance.ServerTime;
      return serverTime.Date.AddDays(1.0) - serverTime;
    }
  }

  public override void Populate(ObjectiveSection section) => this.PopulateDailyObjectivesPanel();

  public void PopulateDailyObjectivesPanel()
  {
    this.DrawObjectives(new List<ClubObjectivesData>((IEnumerable<ClubObjectivesData>) ObjectivesController.Instance.GetDailyObjectives()));
  }

  private void Update()
  {
    this.timerUpdateCounter += Time.deltaTime;
    if ((double) this.timerUpdateCounter < 1.0)
      return;
    this.UpdateCountdownText();
    this.timerUpdateCounter = 0.0f;
    TimeSpan objectivesTimeRemaining = this.DailyObjectivesTimeRemaining;
    if (this.hasTimerFinished || objectivesTimeRemaining.TotalSeconds > 5.0)
      return;
    this.StartCoroutine(this.RepopulateAfterDelay((float) objectivesTimeRemaining.TotalSeconds));
    this.hasTimerFinished = true;
  }

  public IEnumerator RepopulateAfterDelay(float delaySeconds)
  {
    yield return (object) new WaitForSeconds(delaySeconds);
    this.PopulateAndShowNewDailyObjectives();
  }

  private void UpdateCountdownText()
  {
    TimeSpan timeSpan = this.DailyObjectivesTimeRemaining;
    if (timeSpan.TotalSeconds < 0.0)
      timeSpan = TimeSpan.Zero;
    this.countdownTimerText.SetText("{0:00}:{1:00}:{2:00}", (float) timeSpan.Hours, (float) timeSpan.Minutes, (float) timeSpan.Seconds);
  }

  private void PopulateAndShowNewDailyObjectives()
  {
    ObjectivesController.Instance.PopulateNewDailyObjectives();
    this.HideOldObjectives();
    this.PopulateDailyObjectivesPanel();
  }

  private void HideOldObjectives()
  {
    foreach (Transform transform in this.row.transform.parent)
    {
      if ((UnityEngine.Object) transform.GetComponent<ObjectivesModalDailyRow>() != (UnityEngine.Object) null)
        transform.gameObject.SetActive(false);
    }
  }
}
