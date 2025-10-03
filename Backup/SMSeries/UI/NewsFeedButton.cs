// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.NewsFeedButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.NewsFeed;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class NewsFeedButton : MonoBehaviour
{
  [SerializeField]
  private NotificationCountIcon notificationIcon;

  private List<NewsFeedDataEntry> newsFeedEntries
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Userdata.NewsfeedEntries;
  }

  private void Start()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickButton));
    this.UpdateNotificationBlob();
  }

  private void OnEnable()
  {
    CustomerDataController.OnCustomerDataChanged += new System.Action(this.UpdateNotificationBlob);
  }

  private void OnDisable()
  {
    CustomerDataController.OnCustomerDataChanged -= new System.Action(this.UpdateNotificationBlob);
  }

  private void UpdateNotificationBlob()
  {
    if (this.newsFeedEntries == null || !((UnityEngine.Object) this.notificationIcon != (UnityEngine.Object) null))
      return;
    this.notificationIcon.Populate(this.GetUnreadNewsCount());
  }

  private int GetUnreadNewsCount()
  {
    int unreadNewsCount = 0;
    for (int index = 0; index < this.newsFeedEntries.Count; ++index)
    {
      if ((double) this.newsFeedEntries[index].Date > CustomerDataController.Instance.LastLoginDate)
        ++unreadNewsCount;
    }
    return unreadNewsCount;
  }

  private void OnClickButton() => ModalController.Instance().ShowNewsFeedModal();
}
