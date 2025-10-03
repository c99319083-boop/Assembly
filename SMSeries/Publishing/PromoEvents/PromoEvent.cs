// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromoEvent
{
  public const string PreRegEventId = "Event#PreReg";

  [JsonProperty("EventID")]
  public string ID { get; set; }

  [JsonProperty("EventTypeID")]
  public string TypeID { get; set; }

  [JsonProperty("Title")]
  public string Title { get; set; }

  [JsonProperty("Description")]
  public string Description { get; set; }

  [JsonProperty("NewsItemDescription")]
  public string NewsItemDescription { get; set; }

  [JsonProperty("ProgressionDescription")]
  public string ProgressionDescription { get; set; }

  [JsonProperty("Metric")]
  public string Metric { get; set; }

  [JsonProperty("EventImage")]
  public string EventImage { get; set; }

  private Sprite EventSprite { get; set; }

  [JsonProperty("StartDate")]
  public long StartDate { get; set; }

  [JsonProperty("EndDate")]
  public DateTime EndDate { get; set; }

  [JsonProperty("RedemptionEndDate")]
  public DateTime RedemptionEndDate { get; set; }

  [JsonProperty("Milestones")]
  public List<EventMilestone> Milestones { get; set; }

  public static PromoEvent CurrentEvent
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Userdata.CurrentEvent;
  }

  public EventTypeID EventType
  {
    get
    {
      EventTypeID result;
      return Enum.TryParse<EventTypeID>(this.TypeID.Replace("Event#", ""), true, out result) ? result : EventTypeID.None;
    }
  }

  public bool HasProgression => this.Milestones != null && this.Milestones.Count > 0;

  public bool IsActive
  {
    get
    {
      DateTime serverTime = CustomerDataController.Instance.ServerTime;
      DateTime dateTime = Constants.UnixEpochTime.AddMilliseconds((double) this.StartDate);
      return serverTime >= dateTime && serverTime < this.EndDate;
    }
  }

  public bool IsRedeemGracePeriod
  {
    get
    {
      DateTime serverTime = CustomerDataController.Instance.ServerTime;
      Constants.UnixEpochTime.AddMilliseconds((double) this.StartDate);
      return serverTime >= this.EndDate && serverTime < this.RedemptionEndDate;
    }
  }

  public bool IsValidID(EventTypeID events) => (this.EventType & events) > EventTypeID.None;

  public EventMilestone GetNextMilestone(int currentProgress)
  {
    for (int index = 0; index < this.Milestones.Count; ++index)
    {
      EventMilestone milestone = this.Milestones[index];
      if (currentProgress < milestone.Milestone)
        return milestone;
    }
    List<EventMilestone> milestones = this.Milestones;
    return milestones[milestones.Count - 1];
  }

  public void ClaimRewardCallback(int gold, int boosts)
  {
    CustomerDataController.Instance.AddCredits(gold, nameof (PromoEvent));
    CustomerDataController.Instance.AddBoosts(boosts, nameof (PromoEvent));
    System.Action onRewardClaimed = PromoEventsController.OnRewardClaimed;
    if (onRewardClaimed == null)
      return;
    onRewardClaimed();
  }

  private async Task<AsyncResult<Sprite>> GetEventSprite()
  {
    AsyncResult<Sprite> asyncResult = new AsyncResult<Sprite>();
    if ((UnityEngine.Object) this.EventSprite == (UnityEngine.Object) null)
      this.EventSprite = await RemoteTexture.CreateSpriteFromFilePath(this.EventImage, "promoEvent_eventImage");
    asyncResult.IsSuccess = (UnityEngine.Object) this.EventSprite != (UnityEngine.Object) null;
    asyncResult.Result = this.EventSprite;
    AsyncResult<Sprite> eventSprite = asyncResult;
    asyncResult = (AsyncResult<Sprite>) null;
    return eventSprite;
  }

  public async void PopulateImage(Image image)
  {
    image.gameObject.SetActive(false);
    AsyncResult<Sprite> eventSprite = await this.GetEventSprite();
    if (!((UnityEngine.Object) image != (UnityEngine.Object) null))
      return;
    if (eventSprite.IsSuccess)
      image.sprite = eventSprite.Result;
    image.gameObject.SetActive(eventSprite.IsSuccess);
  }
}
