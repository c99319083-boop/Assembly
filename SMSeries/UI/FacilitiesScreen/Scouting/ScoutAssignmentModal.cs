// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Scouting.ScoutAssignmentModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TransfersScreen.AdvancedSearch;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Scouting;

public class ScoutAssignmentModal : MonoBehaviour
{
  [SerializeField]
  private GameObject AttributesRow;
  public System.Action OnScoutReportCreated;
  private Scout scout;

  private void OnEnable()
  {
    AdvancedSearchScreen.OnScoutOptionsConfirmed += new Action<ScoutingOptions>(this.OnScoutOptionsConfirmed);
  }

  private void OnDisable()
  {
    AdvancedSearchScreen.OnScoutOptionsConfirmed -= new Action<ScoutingOptions>(this.OnScoutOptionsConfirmed);
  }

  private void OnScoutOptionsConfirmed(ScoutingOptions options)
  {
    global::Scouting.CreateScoutCountryReport(this.scout.id, options);
    EventManager.Instance.Trigger<OnCreateScoutAssignmentEvent>(new OnCreateScoutAssignmentEvent());
    System.Action scoutReportCreated = this.OnScoutReportCreated;
    if (scoutReportCreated != null)
      scoutReportCreated();
    ModalController.Instance().CloseModal();
    TasklistManager.TryRemoveTask(TaskType.ScoutAvailable);
    TasklistManager.TryRemoveTask(TaskType.ScoutReturned);
    ObjectivesController.Instance.UpdateObjectivesPostScoutAssignment(options.country);
    this.SendScoutAnalyticsEvent(options);
  }

  public void Populate(Scout scout)
  {
    this.scout = scout;
    this.AttributesRow.gameObject.SetActive(false);
  }

  private void SendScoutAnalyticsEvent(ScoutingOptions options)
  {
    string str = "None";
    if (options.positions.Count > 0)
    {
      str = "";
      for (int index = 0; index < options.positions.Count; ++index)
        str += Helpers.GetBasicPositionAnalyticString(options.positions[index]);
    }
    eTransferSearchStatus transferStatus = (eTransferSearchStatus) options.transferStatus;
    AnalyticsController.LogEvent("scoutFindPlayers", new Dictionary<string, string>()
    {
      {
        "ageRange",
        $"{options.MinAge},{options.MaxAge}"
      },
      {
        "position",
        str
      },
      {
        "transferStatus",
        transferStatus.GetAnalyticValue()
      }
    });
  }
}
