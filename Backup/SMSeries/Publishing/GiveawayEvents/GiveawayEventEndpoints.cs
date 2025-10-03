// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayEventEndpoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public static class GiveawayEventEndpoints
{
  public const string SP_URL_ClaimGiveawayReward = "https://prod-sm25.invinciblesstudio.com/ClaimFreeGiveawayReward";

  public static void ClaimEventReward(
    string eventID,
    int rewardIndex,
    int day,
    AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "rewardGiveawayEvent",
        (object) eventID
      },
      {
        "rewardGiveawayIndex",
        (object) rewardIndex
      },
      {
        "rewardGiveawayDay",
        (object) day
      }
    }, callback, AjaxRequest.DataTitles.ClaimGiveawayReward);
  }
}
