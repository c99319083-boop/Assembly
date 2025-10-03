// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Youth.YouthActionModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TeamScreen.Reports;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Youth;

public class YouthActionModal : MonoBehaviour
{
  [Header("Intake")]
  [SerializeField]
  private ReportsRow helperRow;
  [SerializeField]
  private GameObject noData;
  [Header("Summary Panel")]
  [SerializeField]
  private TMP_Text intakeSize;
  [SerializeField]
  private TMP_Text intakeFrequency;
  [SerializeField]
  private TMP_Text signingsPerIntake;
  [SerializeField]
  private TMP_Text capacity;
  [Header("Reports")]
  [SerializeField]
  private YouthPlayerRow reportsHelperRow;
  [SerializeField]
  private GameObject reportsNoData;
  private int teamID;
  private List<int> drawnReportPlayers = new List<int>();

  private void Awake()
  {
    this.teamID = (int) Game.GetCurrentUserClubID();
    this.DrawIntake(Game.instance.g_youthManager.CurrentIntakePlayers);
    this.DrawReports(Game.instance.g_youthManager.SignedYouthPlayers);
    this.DrawUpgrades();
    AnalyticsController.LogEvent("visitYouthAction");
    AnalyticsController.LogEvent("visitYouthReport");
    EventManager.Instance.Subscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  private void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  private void OnSignYouthPlayer(OnSignYouthPlayerEvent eventArgs)
  {
    this.DrawReports(Game.instance.g_youthManager.SignedYouthPlayers);
    this.DrawUpgrades();
  }

  public void DrawIntake(List<YouthPlayer> intakePlayers)
  {
    for (int index = 0; index < intakePlayers.Count; ++index)
      UnityEngine.Object.Instantiate<ReportsRow>(this.helperRow, this.helperRow.transform.parent).Populate(intakePlayers[index]);
    this.noData.SetActive(intakePlayers.Count <= 0);
    this.helperRow.gameObject.SetActive(false);
  }

  public void DrawUpgrades()
  {
    int facilityLevel = Facilities.GetFacilityLevel(Facility.YouthAcademy);
    this.intakeSize.SetText("{0}", (float) Facilities.GetValueForNonStarUpgrade((byte) 10, facilityLevel));
    int forNonStarUpgrade = Facilities.GetValueForNonStarUpgrade((byte) 11, facilityLevel);
    this.intakeFrequency.SetText("{0} " + Translation.GetText("weeks").ToLower(), (float) forNonStarUpgrade);
    this.signingsPerIntake.SetText("{0}", (float) Facilities.GetValueForNonStarUpgrade((byte) 14, facilityLevel));
    this.capacity.SetText("{0}/{1}", (float) Game.instance.g_youthManager.SignedYouthPlayers.Count, (float) Facilities.GetValueForNonStarUpgrade((byte) 15, facilityLevel));
  }

  private void DrawReports(List<int> youthPlayers)
  {
    for (int index = 0; index < youthPlayers.Count; ++index)
    {
      if (!this.drawnReportPlayers.Contains(youthPlayers[index]))
      {
        PlayerData playerData = Game.playerData(youthPlayers[index]);
        if ((int) playerData.ClubId == this.teamID && playerData.Age <= 22)
        {
          UnityEngine.Object.Instantiate<YouthPlayerRow>(this.reportsHelperRow, this.reportsHelperRow.transform.parent).Populate(playerData);
          this.drawnReportPlayers.Add(playerData.Id);
        }
      }
    }
    this.reportsNoData.SetActive(Game.instance.g_youthManager.SignedYouthPlayers.Count <= 0);
    this.reportsHelperRow.gameObject.SetActive(false);
  }
}
