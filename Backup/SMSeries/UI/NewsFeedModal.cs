// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.NewsFeedModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.NewsFeed;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class NewsFeedModal : MonoBehaviour
{
  [SerializeField]
  private NewsFeedRow helperRow;
  [SerializeField]
  private GameObject noData;
  private bool isDestroyed;

  private List<NewsFeedDataEntry> newsFeedEntries
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Userdata.NewsfeedEntries;
  }

  private void Awake()
  {
    CustomerDataController.Instance.SetLastLoginDate(DateTime.Now);
    this.Populate();
  }

  private void OnDestroy() => this.isDestroyed = true;

  private async void Populate()
  {
    NewsFeedModal newsFeedModal = this;
    global::UI.GetInstance().ShowGenericLoading();
    try
    {
      if (newsFeedModal.newsFeedEntries != null)
      {
        newsFeedModal.newsFeedEntries.Sort((Comparison<NewsFeedDataEntry>) ((a, b) => b.Date.CompareTo(a.Date)));
        for (int i = 0; i < newsFeedModal.newsFeedEntries.Count; ++i)
        {
          if ((UnityEngine.Object) newsFeedModal == (UnityEngine.Object) null || (UnityEngine.Object) newsFeedModal.gameObject == (UnityEngine.Object) null || newsFeedModal.isDestroyed)
          {
            global::UI.GetInstance().HideGenericLoading();
            return;
          }
          await UnityEngine.Object.Instantiate<NewsFeedRow>(newsFeedModal.helperRow, newsFeedModal.helperRow.transform.parent).Populate(newsFeedModal.newsFeedEntries[i]);
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
    try
    {
      if ((UnityEngine.Object) newsFeedModal != (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) newsFeedModal.gameObject != (UnityEngine.Object) null)
        {
          if (!newsFeedModal.isDestroyed)
          {
            newsFeedModal.helperRow.gameObject.SetActive(false);
            newsFeedModal.noData.SetActive(newsFeedModal.newsFeedEntries == null || newsFeedModal.newsFeedEntries.Count <= 0);
          }
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
    AnalyticsController.LogEvent("socialNewsFeed");
    global::UI.GetInstance().HideGenericLoading();
  }
}
