// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.JobVacancies.VacanciesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.JobVacancies;

public class VacanciesScreen : MonoBehaviour
{
  [SerializeField]
  private JobVacancyRow helperRow;
  [SerializeField]
  private GameObject noData;
  private Transform parent;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable() => this.Populate();

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(56);

  private void Populate()
  {
    bool flag = Game.instance.jobApplicationManager.ApplicationLimitDate < Game.instance.CurrentDate;
    List<ClubHiring> lookingForManager = Game.instance.ManagerController.HiringScheduler.ClubsLookingForManager;
    if (flag)
      this.PopulateClubJobVacancies(lookingForManager);
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(!flag || lookingForManager.Count <= 0);
  }

  private void PopulateClubJobVacancies(List<ClubHiring> clubs)
  {
    this.parent.DisableAllChildren();
    for (int index = 0; index < clubs.Count; ++index)
      this.PopulateClubJobVacancy(clubs[index]);
  }

  private void PopulateClubJobVacancy(ClubHiring clubHiring)
  {
    bool flag = false;
    for (int index = 0; index < this.parent.childCount; ++index)
    {
      JobVacancyRow component;
      if (this.parent.GetChild(index).TryGetComponent<JobVacancyRow>(out component) && (int) component.ClubId == (int) clubHiring.ClubId)
      {
        component.gameObject.SetActive(true);
        flag = true;
        break;
      }
    }
    if (flag)
      return;
    Club club = Game.clubData(clubHiring.ClubId);
    if (!Game.instance.ManagedClubProfile.CanManageClub(club))
      return;
    Object.Instantiate<JobVacancyRow>(this.helperRow, this.parent).Populate(club);
  }
}
