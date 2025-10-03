// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.HallOfFameRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class HallOfFameRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text position;
  [SerializeField]
  private TMP_Text managerName;
  [SerializeField]
  private Image levelImage;
  [SerializeField]
  private TMP_Text levelName;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamName;

  public void Populate(HallOfFameData.ClubManagerData clubManagerData)
  {
    if (clubManagerData.IsUserClub)
      this.PopulateUserManager(clubManagerData);
    else
      this.PopulateAIManager(clubManagerData);
  }

  private void PopulateUserManager(HallOfFameData.ClubManagerData clubManagerData)
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    this.DrawRanking(clubManagerData.HallOfFameRanking);
    this.DrawManagerName(CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName);
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
    this.DrawManagerLevel(managerBadge.GetTranslation(), managerBadge.GetSprite());
    this.DrawManagerClub(currentUserClubData.Name, currentUserClubData.ID);
  }

  private void PopulateAIManager(HallOfFameData.ClubManagerData clubManagerData)
  {
    this.DrawRanking(clubManagerData.HallOfFameRanking);
    this.DrawManagerName(clubManagerData.ManagerData.FullName);
    this.DrawManagerLevel(clubManagerData.LevelName, clubManagerData.LevelBadge);
    if (clubManagerData.ManagerHasClub)
      this.DrawManagerClub(clubManagerData.ClubData.Name, clubManagerData.ManagerData.ClubId);
    else
      this.DrawManagerClub(Translation.GetText("None"), (short) -1);
  }

  private void DrawRanking(int ranking) => this.position.text = ranking.ToString();

  public void DrawManagerName(string name) => this.managerName.text = name;

  private void DrawManagerLevel(string level, Sprite sprite)
  {
    this.levelName.text = level;
    this.levelImage.sprite = sprite;
  }

  private void DrawManagerClub(string name, short teamID)
  {
    this.teamName.text = name;
    ImageController.GetInstance().LoadImage((int) teamID, this.teamImage, ImageType.Club);
  }
}
