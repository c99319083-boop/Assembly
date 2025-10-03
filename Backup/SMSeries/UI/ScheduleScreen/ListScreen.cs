// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.ListScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class ListScreen : MonoBehaviour
{
  [SerializeField]
  private FixtureRow helperRow;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private GameObject matchReportModal;
  private Transform parent;
  private List<FixtureScheduleInfo> scheduleInfo;
  private short teamID;

  public void Populate(short teamID, List<FixtureScheduleInfo> scheduleInfo)
  {
    this.teamID = teamID;
    this.scheduleInfo = scheduleInfo;
    this.DrawMonth(Game.instance.CurrentDate);
  }

  public void UpdateScheduleInfo(List<FixtureScheduleInfo> scheduleInfo)
  {
    this.scheduleInfo = scheduleInfo;
  }

  public void DrawMonth(DateTime monthToDraw)
  {
    this.DrawFixtures(TimeDateHelpers.GetStartOfMonth(monthToDraw), TimeDateHelpers.GetEndOfMonth(monthToDraw));
  }

  private void DrawFixtures(DateTime scheduleStartDateForView, DateTime scheduleEndDateForView)
  {
    this.parent = this.helperRow.transform.parent;
    this.parent.DisableAllChildren();
    int num = 0;
    for (int index = 0; index < this.scheduleInfo.Count; ++index)
    {
      FixtureScheduleInfo scheduleInfo = this.scheduleInfo[index];
      if (!scheduleInfo.isPlaceholder)
      {
        if ((!(scheduleInfo.Date >= scheduleStartDateForView) ? 0 : (scheduleInfo.Date <= scheduleEndDateForView ? 1 : 0)) != 0)
        {
          ++num;
          this.DrawFixture(scheduleInfo, index);
        }
        else if (scheduleInfo.Date > scheduleEndDateForView)
          break;
      }
    }
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(num <= 0);
  }

  private void DrawFixture(FixtureScheduleInfo scheduleInfo, int index)
  {
    Transform transform = this.parent.Find(scheduleInfo.Date.ToString("dd-MM-yyyy"));
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      transform = UnityEngine.Object.Instantiate<FixtureRow>(this.helperRow, this.parent).transform;
    transform.SetSiblingIndex(index);
    transform.GetComponent<FixtureRow>().Populate(scheduleInfo.Fixture, this.teamID, this.matchReportModal);
  }
}
