// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.HallOfFameScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class HallOfFameScreen : MonoBehaviour
{
  [SerializeField]
  [Range(1f, 50f)]
  private float managerRowsAmount = 50f;
  [SerializeField]
  private HallOfFameRow userRow;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noData;
  private List<HallOfFameData.ClubManagerData> clubAndManagers;

  private void OnEnable()
  {
    ChangeUsernameModal.OnUsernameChanged += new System.Action(this.OnUsernameChanged);
    this.Populate();
  }

  private void OnDisable()
  {
    ChangeUsernameModal.OnUsernameChanged -= new System.Action(this.OnUsernameChanged);
  }

  private void OnUsernameChanged()
  {
    this.userRow.DrawManagerName(CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName);
  }

  private void Populate()
  {
    HallOfFameData.ClubManagerData userManagerData;
    this.clubAndManagers = HallOfFameData.GetClubDataForTopManagers(out userManagerData);
    for (int index = 0; (double) index < (double) this.managerRowsAmount; ++index)
    {
      if (index < this.clubAndManagers.Count)
        this.DrawRow(this.clubAndManagers[index]);
    }
    this.userRow.Populate(userManagerData);
    this.helperRow.SetActive(false);
    this.noData.SetActive(this.clubAndManagers.Count <= 0);
  }

  private void DrawRow(HallOfFameData.ClubManagerData clubManagerData)
  {
    string str = clubManagerData.ManagerHasClub ? clubManagerData.ClubData.Name : Translation.GetText("None");
    string n = $"{clubManagerData.ManagerData.FullName} - {str}";
    Transform transform = this.helperRow.transform.parent.Find(n);
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
    {
      transform = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent).transform;
      transform.name = n;
    }
    transform.GetComponent<HallOfFameRow>().Populate(clubManagerData);
  }
}
