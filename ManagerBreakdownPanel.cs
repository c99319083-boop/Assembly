// Decompiled with JetBrains decompiler
// Type: ManagerBreakdownPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManagerBreakdownPanel : MonoBehaviour
{
  private void Awake()
  {
    if (Save.SaveSlotLoaded)
      this.PopulatePanel();
    else
      this.gameObject.SetActive(false);
  }

  private void OnEnable()
  {
    UserManagerProfileController.OnManagerProfileUpdated += new System.Action(this.RefreshUserManagerRatingElements);
    this.UpdateManagerBreakdown();
  }

  private void OnDisable()
  {
    UserManagerProfileController.OnManagerProfileUpdated -= new System.Action(this.RefreshUserManagerRatingElements);
  }

  public void RefreshUserManagerRatingElements()
  {
    this.transform.Find("List/ManagerRating/Title").GetComponent<TMP_Text>().SetText(ManagerList.GetManagerBadge(0).GetTranslation());
  }

  private void PopulatePanel()
  {
    SeasonHistory currentSeasonHistory = Game.instance.ManagedClubProfile.GetCurrentSeasonHistory();
    short currentClubId = Game.instance.ManagedClubProfile.CurrentClubID;
    string currentSeasonId = Game.instance.ManagedClubProfile.CurrentSeasonID;
    bool flag = currentSeasonHistory.GamesPlayed > (byte) 0;
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
    this.transform.Find("Header/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("manager-breakdown").ToUpper();
    this.transform.Find("WinPercentage/WinPercentageTitle/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Translation.GetText("win-percentage").ToUpper();
    this.transform.Find("WinPercentage/Win").GetComponent<Image>().fillAmount = flag ? currentSeasonHistory.WinPercentage / 100f : 1f;
    this.transform.Find("WinPercentage/Draw").GetComponent<Image>().fillAmount = flag ? (float) ((double) currentSeasonHistory.WinPercentage / 100.0 + (double) currentSeasonHistory.DrawPercentage / 100.0) : 0.0f;
    this.transform.Find("WinPercentage/Amount").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.WinPercentage.ToString("0") + "%";
    this.transform.Find("List/ManagerRating/Title").GetComponent<TMP_Text>().SetText(managerBadge.GetTranslation());
    this.transform.Find("List/ManagerRating/Value/Image").GetComponent<Image>().sprite = managerBadge.GetSprite();
    this.transform.Find("List/GamesManaged/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("glossary-P").ToUpper();
    this.transform.Find("List/GamesManaged/Value").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.GamesPlayed.ToString();
    this.transform.Find("List/Wins/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("glossary-W").ToUpper();
    this.transform.Find("List/Wins/Value").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Wins.ToString();
    this.transform.Find("List/Draws/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("glossary-D").ToUpper();
    this.transform.Find("List/Draws/Value").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Draws.ToString();
    this.transform.Find("List/Losses/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("glossary-L").ToUpper();
    this.transform.Find("List/Losses/Value").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Loses.ToString();
    this.transform.Find("List/TrophiesWon/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("trophies").ToUpper();
    this.transform.Find("List/TrophiesWon/Value").GetComponent<TextMeshProUGUI>().text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(currentClubId, currentSeasonId).ToString();
    Helpers.SetPlayerRatingAndColour(this.transform.Find("List/ManagerRating/Value/RatingHexagon").gameObject, (float) Game.instance.ManagedClubProfile.ManagerRating);
  }

  private void UpdateManagerBreakdown()
  {
    short currentClubId = Game.instance.ManagedClubProfile.CurrentClubID;
    string currentSeasonId = Game.instance.ManagedClubProfile.CurrentSeasonID;
    SeasonHistory currentSeasonHistory = Game.instance.ManagedClubProfile.GetCurrentSeasonHistory();
    bool flag = currentSeasonHistory.GamesPlayed > (byte) 0;
    this.transform.Find("WinPercentage/Win").GetComponent<Image>().fillAmount = flag ? currentSeasonHistory.WinPercentage / 100f : 1f;
    this.transform.Find("WinPercentage/Draw").GetComponent<Image>().fillAmount = flag ? (float) ((double) currentSeasonHistory.WinPercentage / 100.0 + (double) currentSeasonHistory.DrawPercentage / 100.0) : 0.0f;
    this.transform.Find("WinPercentage/Amount").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.WinPercentage.ToString("0") + "%";
    TextMeshProUGUI component1 = this.transform.Find("List/GamesManaged/Value").GetComponent<TextMeshProUGUI>();
    byte num = currentSeasonHistory.GamesPlayed;
    string str1 = num.ToString();
    component1.text = str1;
    TextMeshProUGUI component2 = this.transform.Find("List/Wins/Value").GetComponent<TextMeshProUGUI>();
    num = currentSeasonHistory.Wins;
    string str2 = num.ToString();
    component2.text = str2;
    TextMeshProUGUI component3 = this.transform.Find("List/Draws/Value").GetComponent<TextMeshProUGUI>();
    num = currentSeasonHistory.Draws;
    string str3 = num.ToString();
    component3.text = str3;
    TextMeshProUGUI component4 = this.transform.Find("List/Losses/Value").GetComponent<TextMeshProUGUI>();
    num = currentSeasonHistory.Loses;
    string str4 = num.ToString();
    component4.text = str4;
    this.transform.Find("List/TrophiesWon/Value").GetComponent<TextMeshProUGUI>().text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(currentClubId, currentSeasonId).ToString();
    Helpers.SetPlayerRatingAndColour(this.transform.Find("List/ManagerRating/Value/RatingHexagon").gameObject, (float) Game.instance.ManagedClubProfile.ManagerRating);
  }
}
