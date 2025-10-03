// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEventEndpoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public static class PromoEventEndpoints
{
  public const string SP_URL_GetEvent = "https://prod-sm25.invinciblesstudio.com/GetEvent";
  public const string SP_URL_GetEventProgress = "https://prod-sm25.invinciblesstudio.com/GetEventProgress";
  public const string SP_URL_UpdateEventProgress = "https://prod-sm25.invinciblesstudio.com/UpdateEventProgress";
  public const string SP_URL_ResetEventProgress = "https://prod-sm25.invinciblesstudio.com/ResetEventProgress";
  public const string SP_URL_ClaimEventReward = "https://prod-sm25.invinciblesstudio.com/ClaimEventReward";

  public static async Task<string> GetEvent(
    string eventID,
    AjaxRequestUnityWebRequestCallback callback)
  {
    return await new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "id",
        (object) eventID
      }
    }, callback, AjaxRequest.DataTitles.GetEvent);
  }

  public static async Task<string> GetEventProgress(
    string eventID,
    AjaxRequestUnityWebRequestCallback callback)
  {
    return await new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "id",
        (object) eventID.Replace("Event#", "")
      }
    }, callback, AjaxRequest.DataTitles.GetEventProgress);
  }

  public static void UpdateEventProgress(
    string eventID,
    int value,
    AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "id",
        (object) eventID.Replace("Event#", "")
      },
      {
        nameof (value),
        (object) value
      }
    }, callback, AjaxRequest.DataTitles.UpdateEventProgress);
  }

  public static void ResetEventProgress(string eventID, AjaxRequestUnityWebRequestCallback callback)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "id",
        (object) eventID.Replace("Event#", "")
      }
    }, callback, AjaxRequest.DataTitles.ResetEventProgress);
  }

  public static void ClaimEventReward(
    string eventID,
    int milestoneIndex,
    AjaxRequestUnityWebRequestCallback callback)
  {
    if (eventID == "Event#PreReg")
    {
      CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.IsPreRegUser = true;
      CustomerDataController.Instance.RequestSaveUserManagerProfile();
    }
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "id",
        (object) eventID.Replace("Event#", "")
      },
      {
        nameof (milestoneIndex),
        (object) milestoneIndex
      }
    }, callback, AjaxRequest.DataTitles.ClaimEventReward);
  }
}
