// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.ProgressionTableRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class ProgressionTableRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text milestoneText;
  [SerializeField]
  private TMP_Text goldRewardText;
  [SerializeField]
  private TMP_Text boostRewardText;
  [SerializeField]
  private Button claimButton;
  [Header("Pre Reg")]
  [SerializeField]
  private GameObject preRegKit;
  [SerializeField]
  private GameObject preRegBadge;
  private PromoEvent promoEvent;
  private EventReward rewards;
  private MilestoneState milestoneState;
  private int milestone;
  private int milestoneIndex;

  public void Populate(int milestoneIndex, EventReward rewards, MilestoneState milestoneState)
  {
    this.promoEvent = PromoEvent.CurrentEvent;
    this.milestone = this.promoEvent.Milestones[milestoneIndex].Milestone;
    this.rewards = rewards;
    this.milestoneIndex = milestoneIndex;
    this.milestoneState = milestoneState;
    this.PopulateText();
    this.PopulateClaimButton();
  }

  private void PopulateText()
  {
    this.milestoneText.SetText("{0}", (float) this.milestone);
    this.goldRewardText.text = this.rewards.Gold.ToString("00");
    this.goldRewardText.transform.parent.gameObject.SetActive(this.rewards.Gold > 0L);
    this.boostRewardText.text = this.rewards.Boosts.ToString("00");
    this.boostRewardText.transform.parent.gameObject.SetActive(this.rewards.Boosts > 0L);
    this.preRegKit.SetActive(this.promoEvent.EventType == EventTypeID.PreReg);
    this.preRegBadge.SetActive(this.promoEvent.EventType == EventTypeID.PreReg);
  }

  private void PopulateClaimButton()
  {
    TMP_Text componentInChildren = this.claimButton.GetComponentInChildren<TMP_Text>();
    switch (this.milestoneState)
    {
      case MilestoneState.Unavailable:
        componentInChildren.SetText(Translation.GetText("unavailable"));
        this.claimButton.interactable = false;
        break;
      case MilestoneState.Available:
        componentInChildren.SetText(Translation.GetText("status-available"));
        this.claimButton.onClick.AddListener((UnityAction) (() => this.ClaimReward()));
        break;
      case MilestoneState.Claimed:
        componentInChildren.SetText(Translation.GetText("daily-login-reward-claimed"));
        this.claimButton.interactable = false;
        break;
    }
  }

  private void ClaimReward()
  {
    global::UI.GetInstance().ShowGenericLoading();
    PromoEventEndpoints.ClaimEventReward(this.promoEvent.ID, this.milestoneIndex, new AjaxRequestUnityWebRequestCallback(this.ClaimRewardCallback));
  }

  private void ClaimRewardCallback(UnityWebRequest response)
  {
    if (response.result == UnityWebRequest.Result.Success)
    {
      PromoEventsController.UpdateCachedEventProgress(response.downloadHandler.text);
      this.promoEvent.ClaimRewardCallback((int) this.rewards.Gold, (int) this.rewards.Boosts);
      this.milestoneState = MilestoneState.Claimed;
      this.PopulateClaimButton();
      this.LogTrackingEvent();
    }
    global::UI.GetInstance().HideGenericLoading();
  }

  private void LogTrackingEvent()
  {
    AnalyticsController.LogEvent("eventRewardClaimed", new Dictionary<string, string>()
    {
      {
        "eventName",
        this.promoEvent.ID
      },
      {
        "mileStone",
        this.milestone.ToString()
      },
      {
        "goldReward",
        this.rewards.Gold.ToString()
      },
      {
        "boostReward",
        this.rewards.Boosts.ToString()
      }
    });
  }
}
