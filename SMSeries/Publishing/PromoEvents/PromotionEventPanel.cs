// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromotionEventPanel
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

public class PromotionEventPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text titleText;
  [SerializeField]
  private Button moreInfoButton;
  [SerializeField]
  private Image eventImage;
  [Header("Progress Bar")]
  [SerializeField]
  private TMP_Text progressBarTitle;
  [SerializeField]
  private ProgressionBar progressBar;
  [Tooltip("Determine whether a full/max Progress Bar should reflect the next Milestone or the final Milestone amount")]
  [SerializeField]
  private bool maxProgressNextMilestone;
  private PromoEvent promoEvent;

  private void Awake() => this.Populate();

  private async void Populate()
  {
    PromotionEventPanel promotionEventPanel = this;
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    if (eventData.IsSuccess)
    {
      promotionEventPanel.promoEvent = eventData.Result;
      promotionEventPanel.PopulateText();
      promotionEventPanel.promoEvent.PopulateImage(promotionEventPanel.eventImage);
      promotionEventPanel.PopulateProgressBar();
      promotionEventPanel.PopulateMoreInfoButton();
    }
    promotionEventPanel.gameObject.SetActive(eventData.IsSuccess);
  }

  private void OnEnable()
  {
    if (this.promoEvent == null)
      return;
    this.PopulateProgressBar();
  }

  private void PopulateText()
  {
    this.titleText.text = Translation.GetText(this.promoEvent.Title);
    if (!((Object) this.progressBarTitle != (Object) null))
      return;
    this.progressBarTitle.text = Translation.GetText(this.promoEvent.ProgressionDescription);
  }

  private async void PopulateProgressBar()
  {
    if (this.promoEvent.HasProgression)
    {
      List<EventMilestone> milestones = this.promoEvent.Milestones;
      int maxProgress = milestones[milestones.Count - 1].Milestone;
      AsyncResult<PromoEventProgress> eventProgress = await PromoEventsController.GetEventProgress(this.promoEvent.ID);
      int num = eventProgress.IsSuccess ? eventProgress.Result.Value : 0;
      if (this.maxProgressNextMilestone)
        maxProgress = this.promoEvent.GetNextMilestone(num).Milestone;
      this.progressBar.Populate(0.0f, (float) num, (float) maxProgress);
    }
    this.progressBar.transform.parent.gameObject.SetActive(this.promoEvent.HasProgression);
  }

  private void PopulateMoreInfoButton()
  {
    if (!((Object) this.moreInfoButton != (Object) null))
      return;
    this.moreInfoButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPromoEventModal()));
  }
}
