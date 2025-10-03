// Decompiled with JetBrains decompiler
// Type: HallOfFameScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class HallOfFameScreen : MonoBehaviour
{
  private bool userRowDrawn;

  private void OnEnable()
  {
    ChangeUsernameModal.OnUsernameChanged += new System.Action(this.GetCurrentUsername);
  }

  private void OnDisable()
  {
    ChangeUsernameModal.OnUsernameChanged -= new System.Action(this.GetCurrentUsername);
  }

  private void Awake()
  {
    this.DrawHallOfFame();
    this.GetCurrentUsername();
  }

  private void DrawHallOfFame()
  {
    this.transform.Find("HistoryTable/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("hall-of-fame").ToUpper();
    Transform listParent = this.transform.Find("HistoryTable/ScrollView/HistoryPanel/OptionsPanel");
    GameObject gameObject = listParent.Find("Helper").gameObject;
    HallOfFameData.ClubManagerData userManagerData;
    List<HallOfFameData.ClubManagerData> dataForTopManagers = HallOfFameData.GetClubDataForTopManagers(out userManagerData);
    for (int index = 0; index < 50; ++index)
    {
      if (index < dataForTopManagers.Count)
        this.DrawHallOfFameRow(listParent, gameObject, dataForTopManagers[index], index + 1);
    }
    if (!this.userRowDrawn)
      this.DrawUserRow(userManagerData.HallOfFameRanking);
    gameObject.gameObject.SetActive(false);
  }

  private void DrawHallOfFameRow(
    Transform listParent,
    GameObject helperRow,
    HallOfFameData.ClubManagerData clubManagerData,
    int position)
  {
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(clubManagerData.ManagerData.Id);
    GameObject hallOfFameRow = UnityEngine.Object.Instantiate<GameObject>(helperRow, listParent);
    hallOfFameRow.transform.Find("Pos").GetComponent<TextMeshProUGUI>().text = $"{position}.";
    if ((int) clubManagerData.ClubData.ID == (int) Game.instance.CurrentManagedClubId && clubManagerData.ManagerHasClub)
      this.DrawUserRow(position);
    this.GetManagerName(clubManagerData, hallOfFameRow);
    hallOfFameRow.transform.Find("ManagerLevel").GetComponent<TextMeshProUGUI>().SetText(managerBadge.GetTranslation());
    hallOfFameRow.transform.Find("BadgeRowPanel/Image").GetComponent<Image>().sprite = managerBadge.GetSprite();
    this.DrawRowClubElements(clubManagerData, hallOfFameRow);
  }

  private void GetManagerName(
    HallOfFameData.ClubManagerData clubManagerData,
    GameObject hallOfFameRow)
  {
    if ((int) clubManagerData.ClubData.ID == (int) Game.instance.CurrentManagedClubId && clubManagerData.ManagerHasClub)
      hallOfFameRow.transform.Find("ManagerName").GetComponent<TextMeshProUGUI>().text = CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName;
    else
      hallOfFameRow.transform.Find("ManagerName").GetComponent<TextMeshProUGUI>().text = clubManagerData.ManagerData.FullName;
  }

  private void DrawRowClubElements(
    HallOfFameData.ClubManagerData clubManagerData,
    GameObject hallOfFameRow)
  {
    if (!clubManagerData.ManagerHasClub)
    {
      hallOfFameRow.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = Translation.GetText("None");
      hallOfFameRow.transform.Find("ClubImage/Image").gameObject.SetActive(false);
    }
    else
    {
      hallOfFameRow.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = clubManagerData.ClubData.Name;
      ImageController.GetInstance().LoadImage((int) clubManagerData.ManagerData.ClubId, hallOfFameRow.transform.Find("ClubImage/Image").GetComponent<Image>(), ImageType.Club);
    }
  }

  private void DrawUserRow(int position)
  {
    UserManagerProfileContainer userManagerProfile = CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile;
    Club club = Game.clubData(Game.instance.CurrentManagedClubId);
    Transform transform = this.transform.Find("HistoryTable/YourRating");
    transform.transform.Find("Pos").GetComponent<TextMeshProUGUI>().text = $"{position}.";
    transform.transform.Find("ManagerName").GetComponent<TextMeshProUGUI>().text = userManagerProfile.ManagerUserName;
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
    transform.transform.Find("ManagerLevel").GetComponent<TextMeshProUGUI>().SetText(managerBadge.GetTranslation());
    transform.transform.Find("BadgeRowPanel/Image").GetComponent<Image>().sprite = managerBadge.GetSprite();
    transform.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = club.Name;
    ImageController.GetInstance().LoadImage((int) club.ID, transform.transform.Find("ClubImage/Image").GetComponent<Image>(), ImageType.Club);
    this.userRowDrawn = true;
  }

  private void GetCurrentUsername()
  {
    this.transform.Find("HistoryTable/YourRating").transform.Find("ManagerName").GetComponent<TextMeshProUGUI>().text = ManagerList.GetName(0);
  }
}
