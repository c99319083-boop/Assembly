// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromotionEventModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromotionEventModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private TMP_Text eventStatus;
  [SerializeField]
  private TMP_Text daysRemaining;
  [SerializeField]
  private Image eventImage;
  [Header("Progress Bar")]
  [SerializeField]
  private TMP_Text progressBarTitle;
  [SerializeField]
  private ProgressionBar progressBar;
  [Header("Progression Table")]
  [SerializeField]
  private ProgressionTable progressionTable;
  private PromoEvent promoEvent;
  private PromoEventProgress eventProgress;
  private int currentEventProgress;

  public void Populate(PromoEvent promoEvent, PromoEventProgress eventProgress = null)
  {
    this.promoEvent = promoEvent;
    this.eventProgress = eventProgress;
    this.currentEventProgress = eventProgress != null ? eventProgress.Value : 0;
    this.PopulateText();
    promoEvent.PopulateImage(this.eventImage);
    this.PopulateProgressionTable();
    this.PopulateProgressBar();
    this.LogTrackingEvent();
  }

  private void PopulateText()
  {
    this.title.text = Translation.GetText(this.promoEvent.Title);
    this.description.text = Translation.GetText(this.promoEvent.Description);
    TimeSpan timeSpan = this.promoEvent.EndDate - CustomerDataController.Instance.ServerTime;
    this.eventStatus.SetText(Translation.SingularReplace(this.promoEvent.EndDate < CustomerDataController.Instance.ServerTime ? "event-ended" : "event-active-now", Translation.GetText(this.promoEvent.Title)));
    if (timeSpan.Days > 0)
      this.daysRemaining.SetText(Translation.SingularReplace("event-days-remaining", timeSpan.Days.ToString()));
    this.daysRemaining.gameObject.SetActive(timeSpan.Days > 0);
  }

  private void PopulateProgressionTable()
  {
    if (this.promoEvent.HasProgression)
    {
      if (this.eventProgress.UserHasProgress)
        this.progressionTable.Populate(this.eventProgress.Milestones);
      else
        this.progressionTable.Populate(this.promoEvent.Milestones);
    }
    this.progressionTable.gameObject.SetActive(this.promoEvent.HasProgression);
  }

  private void PopulateProgressBar()
  {
    if (!this.promoEvent.HasProgression)
      return;
    this.progressBarTitle.text = Translation.GetText(this.promoEvent.Title);
    List<EventMilestone> milestones = this.promoEvent.Milestones;
    this.progressBar.Populate(0.0f, (float) this.currentEventProgress, (float) milestones[milestones.Count - 1].Milestone);
  }

  private void LogTrackingEvent()
  {
    AnalyticsController.LogEvent("eventModalView", new Dictionary<string, string>()
    {
      {
        "eventName",
        this.promoEvent.ID
      },
      {
        "previousScreen",
        FirebaseEventLogger.GetScreenName(global::UI.GetInstance().g_currentscreen)
      }
    });
  }
}
