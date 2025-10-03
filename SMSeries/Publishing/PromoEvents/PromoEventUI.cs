// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEventUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromoEventUI : MonoBehaviour
{
  [SerializeField]
  private EventTypeID validEvents;
  [SerializeField]
  private bool includeRedemptionPeriod;
  [SerializeField]
  private UnityEvent onEventActive;
  [SerializeField]
  private UnityEvent onEventInactive;
  [SerializeField]
  private UnityEvent onEventUpdated;
  [SerializeField]
  private UnityEvent<bool> onToggleUnclaimedRewards;
  private PromoEvent promoEvent;

  private void Start() => this.Populate();

  private async void Populate()
  {
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    if (eventData.IsSuccess)
    {
      if ((this.includeRedemptionPeriod ? (PromoEventConfig.IsEvent(this.validEvents) ? 1 : 0) : (PromoEventConfig.IsEventActive(this.validEvents) ? 1 : 0)) != 0)
      {
        this.promoEvent = eventData.Result;
        bool flag = PromoEventProgress.CurrentEventProgress != null && PromoEventProgress.CurrentEventProgress.HasUnclaimedRewards;
        this.onEventActive?.Invoke();
        this.onToggleUnclaimedRewards?.Invoke(flag);
      }
      else
        this.onEventInactive?.Invoke();
    }
    else
      this.onEventInactive?.Invoke();
  }

  private void OnEnable()
  {
    PromoEventsController.OnEventUpdated += new System.Action(this.EventUpdated);
    PromoEventsController.OnRewardClaimed += new System.Action(this.CheckForUnclaimedRewards);
    this.CheckForUnclaimedRewards();
  }

  private void OnDisable()
  {
    PromoEventsController.OnEventUpdated -= new System.Action(this.EventUpdated);
    PromoEventsController.OnRewardClaimed -= new System.Action(this.CheckForUnclaimedRewards);
  }

  private void EventUpdated()
  {
    this.onEventUpdated?.Invoke();
    if (!this.promoEvent.HasProgression)
      return;
    this.CheckForUnclaimedRewards();
  }

  private void CheckForUnclaimedRewards()
  {
    if (this.onToggleUnclaimedRewards == null || PromoEventProgress.CurrentEventProgress == null)
      return;
    this.onToggleUnclaimedRewards?.Invoke(PromoEventProgress.CurrentEventProgress.HasUnclaimedRewards);
  }
}
