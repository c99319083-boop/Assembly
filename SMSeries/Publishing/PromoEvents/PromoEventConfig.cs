// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEventConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

[Serializable]
public class PromoEventConfig
{
  public bool EventActive;
  public string EventID;

  public static bool IsEvent(EventTypeID events)
  {
    return RemoteConfig.GetJSON<PromoEventConfig>(RemoteKeys.PromoEventConfig, "{\"EventActive\":false,\"EventID\":\"\"}").EventActive && (PromoEvent.CurrentEvent.IsActive || PromoEvent.CurrentEvent.IsRedeemGracePeriod) && (PromoEvent.CurrentEvent.EventType & events) > EventTypeID.None;
  }

  public static bool IsEventActive(EventTypeID events)
  {
    return RemoteConfig.GetJSON<PromoEventConfig>(RemoteKeys.PromoEventConfig, "{\"EventActive\":false,\"EventID\":\"\"}").EventActive && PromoEvent.CurrentEvent.IsActive && (PromoEvent.CurrentEvent.EventType & events) > EventTypeID.None;
  }

  public static async Task<AsyncResult<PromoEvent>> GetEventData()
  {
    AsyncResult<PromoEvent> returnData = new AsyncResult<PromoEvent>();
    PromoEventConfig promoEventConfig = RemoteConfig.GetJSON<PromoEventConfig>(RemoteKeys.PromoEventConfig, "{\"EventActive\":false,\"EventID\":\"\"}");
    if (PromoEvent.CurrentEvent == null)
    {
      JObject jobject = JObject.Parse(await PromoEventEndpoints.GetEvent(promoEventConfig.EventID, (AjaxRequestUnityWebRequestCallback) null));
      CustomerDataController.Instance.CustomerDataHolder.Userdata.CurrentEvent = JsonConvert.DeserializeObject<PromoEvent>(jobject.ToString());
    }
    returnData.Result = PromoEvent.CurrentEvent;
    returnData.IsSuccess = promoEventConfig.EventActive && returnData.Result != null && (returnData.Result.IsActive || returnData.Result.IsRedeemGracePeriod);
    AsyncResult<PromoEvent> eventData = returnData;
    returnData = (AsyncResult<PromoEvent>) null;
    promoEventConfig = (PromoEventConfig) null;
    return eventData;
  }
}
