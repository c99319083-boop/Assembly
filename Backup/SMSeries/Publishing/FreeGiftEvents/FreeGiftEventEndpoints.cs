// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.FreeGiftEvents.FreeGiftEventEndpoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.FreeGiftEvents;

public static class FreeGiftEventEndpoints
{
  public const string SP_URL_ClaimFreeGifts = "https://prod-sm25.invinciblesstudio.com/ClaimFreeGift";

  public static void ClaimGifts(string eventId, AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "giftId",
        (object) eventId
      }
    }, callback, AjaxRequest.DataTitles.ClaimFreeGiftReward);
  }
}
