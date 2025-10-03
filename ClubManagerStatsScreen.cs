// Decompiled with JetBrains decompiler
// Type: ClubManagerStatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ClubManagerStatsScreen : ManagerStatsScreen
{
  private void OnEnable()
  {
    if (!this.initialised)
      return;
    this.UpdateStatsTab();
    this.UpdateSeasonHistory();
  }

  protected override void PopulateTabs()
  {
    Transform transform = this.transform.Find("ScreenContainer/StatsPanel/NavBar");
    this.statsTab = transform.Find("Stats").GetComponent<Toggle>();
    this.statsTab.transform.Find("text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("stats").ToUpper();
    this.statsTab.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.ChangeTab(ManagerStatsScreen.TabView.Stats)));
    this.trophiesTab = transform.Find("Trophies").GetComponent<Toggle>();
    this.trophiesTab.transform.Find("text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("trophies").ToUpper();
    this.trophiesTab.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.ChangeTab(ManagerStatsScreen.TabView.Trophies)));
    this.recordsTab = transform.Find("Records").GetComponent<Toggle>();
    this.recordsTab.transform.Find("text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("records").ToUpper();
    this.recordsTab.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.ChangeTab(ManagerStatsScreen.TabView.Records)));
    this.hallOfFameTab = transform.Find("HallOfFame").GetComponent<Toggle>();
    this.hallOfFameTab.transform.Find("text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("hall-of-fame").ToUpper();
    this.hallOfFameTab.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.ChangeTab(ManagerStatsScreen.TabView.HallOfFame)));
  }

  protected override void PopulateStatsTab()
  {
    this.TranslateStatsScreen();
    Club currentUserClubData = Game.CurrentUserClubData;
    this.currentTeamInfo.transform.Find("TeamDetails/TeamName").GetComponent<TextMeshProUGUI>().text = currentUserClubData.Name.ToUpper();
    Helpers.calculateStarRating(this.currentTeamInfo.transform.Find("TeamDetails/Rating10").gameObject, currentUserClubData);
    ImageController.GetInstance().LoadImage((int) Game.GetCurrentUserClubID(), this.currentTeamInfo.transform.Find("TeamDetails/ClubBadgePanel/ClubBadgeImage").GetComponent<Image>(), ImageType.Club);
    this.currentTeamInfo.transform.Find("Info/Country/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(currentUserClubData.Country.Code);
    this.currentTeamInfo.transform.Find("Info/Country/Text").GetComponent<TextMeshProUGUI>().text = currentUserClubData.Association.Name.ToUpper();
    this.currentTeamInfo.transform.Find("Info/League/Text").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(currentUserClubData.LeagueID).ToUpper();
    this.currentTeamInfo.transform.Find("Info/League/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(currentUserClubData.Country.Code);
    Helpers.calculateFiananceStarRating(this.currentTeamInfo.transform.Find("Info/Finances/Rating10").gameObject, Game.GetCurrentUserClubID());
    this.InitManagerHistory();
    this.initialised = true;
  }

  protected override void DrawSeasonHistory(
    GameObject historyRow,
    SeasonHistory seasonHistory,
    short clubID,
    string seasonID)
  {
    Club club = Game.clubData(clubID);
    historyRow.transform.Find("Season").GetComponent<TextMeshProUGUI>().text = seasonID;
    historyRow.transform.Find("Club").GetComponent<TextMeshProUGUI>().text = club.Name;
    historyRow.transform.Find("Location/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(club.Country.Code);
    historyRow.transform.Find("Win").GetComponent<TextMeshProUGUI>().text = seasonHistory.Wins.ToString();
    historyRow.transform.Find("Draws").GetComponent<TextMeshProUGUI>().text = seasonHistory.Draws.ToString();
    historyRow.transform.Find("Loss").GetComponent<TextMeshProUGUI>().text = seasonHistory.Loses.ToString();
    historyRow.transform.Find("Verdict").GetComponent<TextMeshProUGUI>().text = seasonHistory.WinPercentage.ToString("0") + "%";
    historyRow.transform.Find("Trophies").GetComponent<TextMeshProUGUI>().text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(clubID, seasonID).ToString();
    historyRow.name = clubID.ToString() + seasonID.Replace("/", "");
    historyRow.SetActive(true);
  }

  protected override void TranslateStatsScreen()
  {
    this.currentTeamInfo.transform.Find("Info/Finances/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("finances").ToUpper();
    Transform transform = this.allSeasonsStatsPanel.Find("DateRow/ContentHeader");
    transform.Find("SeasonHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("gn-Season").ToUpper();
    transform.Find("ClubHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Club").ToUpper();
    transform.Find("WinHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("w").ToUpper();
    transform.Find("DrawsHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("d").ToUpper();
    transform.Find("LossHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("l").ToUpper();
    transform.Find("VerdictHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("win-percent-header").ToUpper();
    transform.Find("TrophiesHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("trophies").ToUpper();
  }

  private void UpdateStatsTab()
  {
    if (global::UI.Mode != GameMode.Club)
      return;
    Club currentUserClubData = Game.CurrentUserClubData;
    this.currentTeamInfo.Find("TeamDetails/TeamName").GetComponent<TextMeshProUGUI>().text = currentUserClubData.Name;
    Helpers.calculateStarRating(this.currentTeamInfo.Find("TeamDetails/Rating10").gameObject, currentUserClubData);
    ImageController.GetInstance().LoadImage((int) Game.GetCurrentUserClubID(), this.currentTeamInfo.transform.Find("TeamDetails/ClubBadgePanel/ClubBadgeImage").GetComponent<Image>(), ImageType.Club);
    this.currentTeamInfo.Find("Info/Country/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(currentUserClubData.Country.Code);
    this.currentTeamInfo.Find("Info/Country/Text").GetComponent<TextMeshProUGUI>().text = currentUserClubData.Association.Name;
    this.currentTeamInfo.Find("Info/League/Text").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(currentUserClubData.LeagueID);
    this.currentTeamInfo.Find("Info/League/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(currentUserClubData.Country.Code);
    Helpers.calculateFiananceStarRating(this.currentTeamInfo.transform.Find("Info/Finances/Rating10").gameObject, Game.GetCurrentUserClubID());
  }
}
