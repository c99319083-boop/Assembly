// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.JobVacancies.InternationalVacanciesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.JobVacancies;

public class InternationalVacanciesScreen : MonoBehaviour
{
  [SerializeField]
  private InternationalJobVacancyRow helperRow;
  [SerializeField]
  private GameObject noData;
  private Transform parent;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    List<InternationalTeam> unmanagedTeams = InternationalController.Instance.GetUnmanagedTeams();
    for (int index = 0; index < unmanagedTeams.Count; ++index)
      this.PopulateClubJobVacancy(unmanagedTeams[index]);
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(unmanagedTeams.Count <= 0);
  }

  private void PopulateClubJobVacancy(InternationalTeam teamHiring)
  {
    string n = teamHiring.Name ?? "";
    if (!((Object) this.parent.Find(n) == (Object) null))
      return;
    InternationalJobVacancyRow internationalJobVacancyRow = Object.Instantiate<InternationalJobVacancyRow>(this.helperRow, this.parent);
    internationalJobVacancyRow.Populate(teamHiring);
    internationalJobVacancyRow.name = n;
  }
}
