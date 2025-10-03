// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.NextMilestonePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class NextMilestonePanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text titleText;
  [SerializeField]
  private Image eventImage;
  [Header("Progress Bar")]
  [SerializeField]
  private TMP_Text nextMilestoneText;
  [SerializeField]
  private ProgressionBar progressBar;
  [SerializeField]
  private EventTypeID validEvents;
  private PromoEvent promoEvent;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(ModalController.Instance().ShowPromoEventModal));
    this.Populate();
  }

  private async void Populate()
  {
    NextMilestonePanel nextMilestonePanel = this;
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    nextMilestonePanel.gameObject.SetActive(eventData.IsSuccess);
    if (!eventData.IsSuccess)
      return;
    bool flag = eventData.Result.IsValidID(nextMilestonePanel.validEvents);
    if (flag)
    {
      nextMilestonePanel.promoEvent = eventData.Result;
      nextMilestonePanel.PopulateText();
      nextMilestonePanel.promoEvent.PopulateImage(nextMilestonePanel.eventImage);
    }
    nextMilestonePanel.gameObject.SetActive(flag && eventData.Result.IsActive);
  }

  private void OnEnable()
  {
    PromoEventsController.OnEventUpdated += new System.Action(this.OnEventUpdated);
    if (this.promoEvent == null)
      return;
    this.PopulateProgressBar();
  }

  private void OnDisable()
  {
    PromoEventsController.OnEventUpdated -= new System.Action(this.OnEventUpdated);
  }

  private async void OnEventUpdated()
  {
    AsyncResult<PromoEventProgress> eventProgress = await PromoEventsController.GetEventProgress(this.promoEvent.ID);
    int num = eventProgress.IsSuccess ? eventProgress.Result.Value : 0;
    this.progressBar.SetNewValue((float) num);
    this.SetNextMilestoneText(this.promoEvent.GetNextMilestone(num), num);
  }

  private void PopulateText() => this.titleText.text = Translation.GetText(this.promoEvent.Title);

  private async void PopulateProgressBar()
  {
    NextMilestonePanel nextMilestonePanel = this;
    if (nextMilestonePanel.promoEvent.HasProgression)
    {
      AsyncResult<PromoEventProgress> eventProgress = await PromoEventsController.GetEventProgress(nextMilestonePanel.promoEvent.ID);
      int num = eventProgress.IsSuccess ? eventProgress.Result.Value : 0;
      EventMilestone nextMilestone = nextMilestonePanel.promoEvent.GetNextMilestone(num);
      nextMilestonePanel.SetNextMilestoneText(nextMilestone, num);
      nextMilestonePanel.GetComponent<Animation>().Play();
      nextMilestonePanel.progressBar.Populate(0.0f, (float) num, (float) nextMilestone.Milestone);
    }
    nextMilestonePanel.progressBar.transform.parent.gameObject.SetActive(nextMilestonePanel.promoEvent.HasProgression);
  }

  private void SetNextMilestoneText(EventMilestone nextMilestone, int currentEventProgress)
  {
    int num = Mathf.Max(nextMilestone.Milestone - currentEventProgress, 0);
    this.nextMilestoneText.SetText(Translation.TemplateReplace(Translation.GetText("event-postmatch-nextunlock"), new Dictionary<string, string>()
    {
      {
        "number",
        num.ToString()
      },
      {
        "metric",
        Translation.GetText(this.promoEvent.Metric)
      }
    }));
  }
}
