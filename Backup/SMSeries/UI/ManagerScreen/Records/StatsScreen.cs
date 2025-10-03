// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.StatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class StatsScreen : MonoBehaviour
{
  [SerializeField]
  private TeamInfoPanel teamInfoPanel;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private bool isInternational;
  private Transform parent;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable()
  {
    if (!this.isInternational)
      this.teamInfoPanel.Populate(Game.CurrentUserClubData);
    else
      this.teamInfoPanel.Populate(Game.instance.CurrentManagedInternationalTeam);
    this.Populate();
  }

  private void Populate()
  {
    Dictionary<short, CareerEntry> careerHistory = (!this.isInternational ? (ManagedTeamProfile) Game.instance.ManagedClubProfile : (ManagedTeamProfile) Game.instance.ManagedInternationalTeamProfile).CareerHistory;
    foreach (KeyValuePair<short, CareerEntry> careerEntry in careerHistory)
      this.DrawCareerEntry(careerEntry);
    this.noData.SetActive(careerHistory.Count <= 0);
    this.helperRow.SetActive(false);
  }

  private void DrawCareerEntry(KeyValuePair<short, CareerEntry> careerEntry)
  {
    foreach (KeyValuePair<string, SeasonHistory> seasonEntry in careerEntry.Value.seasonHistory)
      this.DrawSeasonEntry(careerEntry.Key, seasonEntry);
  }

  private void DrawSeasonEntry(short teamID, KeyValuePair<string, SeasonHistory> seasonEntry)
  {
    string key = seasonEntry.Key;
    string n = $"{key.Replace('/', '-')} - {teamID}";
    Transform transform = this.parent.Find(n);
    if ((Object) transform == (Object) null)
    {
      transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
      transform.name = n;
    }
    if (!this.isInternational)
      transform.GetComponent<StatsRecordRow>().PopulateClub(teamID, key, seasonEntry.Value);
    else
      transform.GetComponent<StatsRecordRow>().PopulateInternational(teamID, key, seasonEntry.Value);
  }
}
