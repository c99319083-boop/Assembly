// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEventsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromoEventsController : MonoBehaviour
{
  public static System.Action OnEventUpdated;
  public static System.Action OnRewardClaimed;

  public static void UpdateCachedEventProgress(string response)
  {
    CustomerDataController.Instance.CustomerDataHolder.Userdata.CurrentEventProgress = JsonConvert.DeserializeObject<PromoEventProgress>(response);
  }

  public static void UpdateEvent(EventTypeID eventTypeID, int value)
  {
    if (!PromoEventConfig.IsEventActive(eventTypeID))
      return;
    PromoEventEndpoints.UpdateEventProgress(PromoEvent.CurrentEvent.ID, value, new AjaxRequestUnityWebRequestCallback(PromoEventsController.UpdateEventCallback));
  }

  private static void UpdateEventCallback(UnityWebRequest response)
  {
    int previouslyCachedProgress = PromoEventProgress.CurrentEventProgress.Value;
    PromoEventsController.UpdateCachedEventProgress(response.downloadHandler.text);
    System.Action onEventUpdated = PromoEventsController.OnEventUpdated;
    if (onEventUpdated != null)
      onEventUpdated();
    PromoEventsController.CheckNewlyEarnedMilestones(previouslyCachedProgress);
  }

  private static void CheckNewlyEarnedMilestones(int previouslyCachedProgress)
  {
    for (int index = 0; index < PromoEventProgress.CurrentEventProgress.Milestones.Count; ++index)
    {
      EventMilestoneProgress milestone = PromoEventProgress.CurrentEventProgress.Milestones[index];
      if (milestone.Earned && !milestone.Claimed && previouslyCachedProgress < milestone.Milestone & PromoEventProgress.CurrentEventProgress.Value >= milestone.Milestone)
        PromoEventsController.LogRewardEarnedEvent(milestone);
    }
  }

  private static void LogRewardEarnedEvent(EventMilestoneProgress milestone)
  {
    AnalyticsController.LogEvent("eventRewardEarned", new Dictionary<string, string>()
    {
      {
        "eventName",
        PromoEventProgress.CurrentEventProgress.EventID
      },
      {
        "mileStone",
        milestone.Milestone.ToString()
      },
      {
        "goldReward",
        milestone.Rewards.Gold.ToString()
      },
      {
        "boostReward",
        milestone.Rewards.Boosts.ToString()
      }
    });
  }

  public static async Task<AsyncResult<PromoEventProgress>> GetEventProgress(string eventID)
  {
    AsyncResult<PromoEventProgress> result = new AsyncResult<PromoEventProgress>();
    if (PromoEventProgress.CurrentEventProgress == null)
    {
      JObject data = JObject.Parse(await PromoEventEndpoints.GetEventProgress(eventID, (AjaxRequestUnityWebRequestCallback) null));
      bool success = CustomerDataController.JsonDataGetSuccess(data);
      result.IsSuccess = success;
      if (success)
        CustomerDataController.Instance.CustomerDataHolder.Userdata.CurrentEventProgress = JsonConvert.DeserializeObject<PromoEventProgress>(data.ToString());
    }
    result.IsSuccess = PromoEventProgress.CurrentEventProgress != null && PromoEventProgress.CurrentEventProgress.UserHasProgress;
    result.Result = PromoEventProgress.CurrentEventProgress;
    AsyncResult<PromoEventProgress> eventProgress = result;
    result = (AsyncResult<PromoEventProgress>) null;
    return eventProgress;
  }

  private void Awake() => Matchday.OnProcessPostMatch += new Action<Fixture>(this.UpdatePostMatch);

  private void OnDestroy()
  {
    Matchday.OnProcessPostMatch -= new Action<Fixture>(this.UpdatePostMatch);
  }

  private async void UpdatePostMatch(Fixture fixture)
  {
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    if (!eventData.IsSuccess || !eventData.Result.IsActive)
      return;
    short userTeamId = Game.instance.GetUserTeamId(fixture);
    if (eventData.Result.EventType == EventTypeID.GoalsScoredRewards)
    {
      int goalsForClub = fixture.GetGoalsForClub(userTeamId);
      if (goalsForClub > 0)
        PromoEventsController.UpdateEvent(EventTypeID.GoalsScoredRewards, goalsForClub);
    }
    if (eventData.Result.EventType != EventTypeID.MatchWinRewards || fixture.GetFixtureResultForTeam(userTeamId) != Fixture.FixtureResult.Win)
      return;
    PromoEventsController.UpdateEvent(EventTypeID.MatchWinRewards, 1);
  }
}
