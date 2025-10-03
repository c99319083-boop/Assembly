// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Publishing.FreeGiftEventModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing;
using SMSeries.Publishing.FreeGiftEvents;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Publishing;

public class FreeGiftEventModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private FreeGiftEventProductPanel helperRow;
  [SerializeField]
  private Button confirmButton;
  private string eventId;

  private void Awake()
  {
    this.confirmButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }

  public void Populate()
  {
    FreeGiftEvent currentEvent = FreeGiftEvent.CurrentEvent;
    this.eventId = FreeGiftEvent.ActiveEventId;
    FreeGiftEventEndpoints.ClaimGifts(this.eventId, new AjaxRequestUnityWebRequestCallback(this.ClaimGiftsCallback));
    this.title.SetText(currentEvent.Title);
    int childCount = this.helperRow.transform.parent.childCount;
    for (int index = 0; index < currentEvent.Rewards.Count; ++index)
    {
      FreeGiftEventProductPanel component;
      if (index < childCount && this.helperRow.transform.parent.GetChild(index).TryGetComponent<FreeGiftEventProductPanel>(out component))
        component.Populate(currentEvent.Rewards[index]);
      else
        Object.Instantiate<FreeGiftEventProductPanel>(this.helperRow, this.helperRow.transform.parent).Populate(currentEvent.Rewards[index]);
    }
  }

  private void ClaimGiftsCallback(UnityWebRequest response)
  {
    if (response.result == UnityWebRequest.Result.Success)
    {
      CustomerDataController.Instance.FetchLatestCustomerData();
      this.LogTrackingEvent();
    }
    else
    {
      CrashReportLogging.Log("Free Gifts - Unable to claim Rewards for eventId: " + this.eventId);
      Helpers.ShowToast("error-server");
    }
  }

  private void LogTrackingEvent()
  {
    AnalyticsController.LogEvent("claimFreeReward", "eventId", FreeGiftEvent.ActiveEventId);
  }

  public static bool TryLaunchModal()
  {
    bool flag = false;
    if (FreeGiftEvent.CurrentEvent != null && FreeGiftEvent.CurrentEvent.IsEventActive)
      flag = !CustomerDataController.Instance.FreeGiftIdsClaimed.Contains(FreeGiftEvent.ActiveEventId);
    if (!flag)
      return false;
    ModalController.Instance().ShowFreeGiftEventModal();
    return true;
  }

  public static string GetModalName(FreeGiftEvent freeGiftEvent)
  {
    string modalName;
    switch (freeGiftEvent.EventTheme)
    {
      case EventTheme.Easter:
        modalName = "FreeGiftEvent_Easter_Modal";
        break;
      case EventTheme.Halloween:
        modalName = "FreeGiftEvent_Halloween_Modal";
        break;
      case EventTheme.Xmas:
        modalName = "FreeGiftEvent_Xmas_Modal";
        break;
      default:
        modalName = "FreeGiftEvent_Modal";
        break;
    }
    return modalName;
  }
}
