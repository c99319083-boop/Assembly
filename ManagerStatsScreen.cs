// Decompiled with JetBrains decompiler
// Type: ManagerStatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public abstract class ManagerStatsScreen : MonoBehaviour
{
  protected Toggle statsTab;
  protected Toggle trophiesTab;
  protected Toggle recordsTab;
  protected Toggle hallOfFameTab;
  protected Transform allSeasonsStatsPanel;
  protected GameObject managerHistoryHelperRow;
  protected Transform managerStatsContainer;
  protected Transform currentTeamInfo;
  protected Transform trophyContainer;
  protected GameObject recordsContainer;
  protected Transform hallOfFameContainer;
  protected bool initialised;

  private void Start()
  {
    Transform transform = this.transform.Find("ScreenContainer/StatsPanel/ContentContainer");
    this.managerStatsContainer = transform.Find("ManagerStats");
    this.trophyContainer = transform.Find("TropheyCabinet");
    this.recordsContainer = transform.Find("Records").gameObject;
    this.hallOfFameContainer = global::UI.Mode == GameMode.Club ? transform.Find("HallOfFame") : transform.Find("JobOffers");
    this.currentTeamInfo = this.managerStatsContainer.Find("TeamInfo");
    this.allSeasonsStatsPanel = this.managerStatsContainer.Find("ManagerHistory/Viewport/ManagerHistoryPanel");
    this.managerHistoryHelperRow = this.allSeasonsStatsPanel.Find("TableRow").gameObject;
    this.PopulateTabs();
    this.PopulateStatsTab();
  }

  protected void ChangeTab(ManagerStatsScreen.TabView view)
  {
    this.managerStatsContainer.gameObject.SetActive(view == ManagerStatsScreen.TabView.Stats);
    this.trophyContainer.gameObject.SetActive(view == ManagerStatsScreen.TabView.Trophies);
    this.recordsContainer.SetActive(view == ManagerStatsScreen.TabView.Records);
    this.hallOfFameContainer.gameObject.SetActive(view == ManagerStatsScreen.TabView.HallOfFame);
  }

  protected void InitManagerHistory()
  {
    foreach (KeyValuePair<short, CareerEntry> keyValuePair1 in global::UI.GetInstance().CurrentTeamProfile.CareerHistory)
    {
      foreach (KeyValuePair<string, SeasonHistory> keyValuePair2 in keyValuePair1.Value.seasonHistory)
      {
        short key1 = keyValuePair1.Key;
        string key2 = keyValuePair2.Key;
        this.DrawSeasonHistory(Object.Instantiate<GameObject>(this.managerHistoryHelperRow, this.managerHistoryHelperRow.transform.parent), keyValuePair2.Value, key1, key2);
      }
    }
  }

  protected void UpdateSeasonHistory()
  {
    short currentClubId = Game.instance.ManagedClubProfile.CurrentClubID;
    List<SeasonHistory> clubSeasonHistory = Game.instance.ManagedClubProfile.GetAllCurrentClubSeasonHistory();
    for (int index = 0; index < clubSeasonHistory.Count; ++index)
    {
      SeasonHistory seasonHistory = clubSeasonHistory[index];
      if ((Object) this.allSeasonsStatsPanel.Find(currentClubId.ToString() + seasonHistory.SeasonId.Replace("/", "")) != (Object) null)
      {
        GameObject gameObject = this.allSeasonsStatsPanel.transform.Find(currentClubId.ToString() + seasonHistory.SeasonId.Replace("/", "")).gameObject;
        gameObject.transform.Find("Win").GetComponent<TextMeshProUGUI>().text = seasonHistory.Wins.ToString();
        gameObject.transform.Find("Draws").GetComponent<TextMeshProUGUI>().text = seasonHistory.Draws.ToString();
        gameObject.transform.Find("Loss").GetComponent<TextMeshProUGUI>().text = seasonHistory.Loses.ToString();
        gameObject.transform.Find("Verdict").GetComponent<TextMeshProUGUI>().text = seasonHistory.WinPercentage.ToString("0") + "%";
        gameObject.transform.Find("Trophies").GetComponent<TextMeshProUGUI>().text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(currentClubId, seasonHistory.SeasonId).ToString();
      }
      else
        this.AddNewSeasonHistoryRow();
    }
  }

  private void AddNewSeasonHistoryRow()
  {
    SeasonHistory currentSeasonHistory = Game.instance.ManagedClubProfile.GetCurrentSeasonHistory();
    short currentClubId = Game.instance.ManagedClubProfile.CurrentClubID;
    Club currentUserClubData = Game.CurrentUserClubData;
    string currentSeasonId = Game.instance.ManagedClubProfile.CurrentSeasonID;
    GameObject gameObject = Object.Instantiate<GameObject>(this.managerHistoryHelperRow, this.managerHistoryHelperRow.transform.parent);
    gameObject.transform.Find("Season").GetComponent<TextMeshProUGUI>().text = currentSeasonId;
    gameObject.transform.Find("Club").GetComponent<TextMeshProUGUI>().text = currentUserClubData.Name;
    gameObject.transform.Find("Location/Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(currentUserClubData.Country.Code);
    gameObject.transform.Find("Win").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Wins.ToString();
    gameObject.transform.Find("Draws").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Draws.ToString();
    gameObject.transform.Find("Loss").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.Loses.ToString();
    gameObject.transform.Find("Verdict").GetComponent<TextMeshProUGUI>().text = currentSeasonHistory.WinPercentage.ToString("0") + "%";
    gameObject.transform.Find("Trophies").GetComponent<TextMeshProUGUI>().text = Game.instance.ManagedClubProfile.GetSeasonTrophyCount(currentClubId, currentSeasonId).ToString();
    gameObject.name = currentClubId.ToString() + currentSeasonId.Replace("/", "");
    gameObject.SetActive(true);
  }

  protected abstract void PopulateTabs();

  protected abstract void PopulateStatsTab();

  protected abstract void DrawSeasonHistory(
    GameObject historyRow,
    SeasonHistory seasonHistory,
    short teamID,
    string seasonID);

  protected abstract void TranslateStatsScreen();

  protected enum TabView
  {
    Stats,
    Trophies,
    Records,
    HallOfFame,
  }
}
