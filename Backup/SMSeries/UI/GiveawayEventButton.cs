// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.GiveawayEventButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.GiveawayEvents;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class GiveawayEventButton : MonoBehaviour
{
  [SerializeField]
  private GameObject notificationBlob;

  private void Awake()
  {
    this.gameObject.SetActive(GiveawayEvent.CurrentEvent != null);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickButton));
    CustomerDataController.OnGiveawayRewardClaimed += new System.Action(this.PopulateNotificationBlob);
  }

  private void OnDestroy()
  {
    CustomerDataController.OnGiveawayRewardClaimed -= new System.Action(this.PopulateNotificationBlob);
  }

  private void OnEnable() => this.PopulateNotificationBlob();

  private void PopulateNotificationBlob()
  {
    this.notificationBlob.SetActive(!CustomerDataController.Instance.GiveawayClaimedToday);
  }

  private void OnClickButton() => ModalController.Instance().ShowGiveawayEventModal();
}
