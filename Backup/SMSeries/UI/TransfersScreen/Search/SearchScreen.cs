// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Search.SearchScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Search;

public class SearchScreen : MonoBehaviour
{
  [SerializeField]
  private Toggle playerToggle;
  [SerializeField]
  private Toggle clubToggle;
  [SerializeField]
  private Toggle internationalToggle;
  private SearchScreen.ResultType currentSelectedType;
  [Header("Header Bars")]
  [SerializeField]
  private PlayerHeaderBar playerHeaderBar;
  [SerializeField]
  private GameObject clubHeaderBar;
  [SerializeField]
  private GameObject internationalHeaderBar;
  [Header("Result Count")]
  [SerializeField]
  private NotificationCountIcon playerResultCount;
  [SerializeField]
  private NotificationCountIcon clubResultCount;
  [SerializeField]
  private NotificationCountIcon internationalResultCount;
  [Header("Player Search")]
  [SerializeField]
  [Range(1f, 50f)]
  private int maxPlayerResults = 30;
  [SerializeField]
  private SearchPlayerRow helperRowPlayer;
  private List<SearchPlayerRow> playerRows = new List<SearchPlayerRow>();
  private List<ISearchScreenRow> rows = new List<ISearchScreenRow>();
  [Header("Club Search")]
  [SerializeField]
  [Range(1f, 50f)]
  private int maxClubResults = 30;
  [SerializeField]
  private SearchClubRow helperRowClub;
  [Header("Club Search")]
  [SerializeField]
  [Range(1f, 50f)]
  private int maxInternationalResults = 30;
  [SerializeField]
  private SearchInternationalRow helperRowInternational;
  [Header("Generic")]
  [SerializeField]
  private Button backButton;
  [SerializeField]
  private GameObject noData;

  private void Awake()
  {
    this.playerHeaderBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);
    this.backButton.onClick.AddListener(new UnityAction(this.OnClickBackButton));
    this.playerToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSelectionPlayers));
    this.clubToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSelectionClub));
    this.internationalToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSelectionInternational));
    this.helperRowPlayer.gameObject.SetActive(false);
    this.helperRowClub.gameObject.SetActive(false);
    this.helperRowInternational.gameObject.SetActive(false);
  }

  private void OnEnable()
  {
    this.ResetResults();
    PlayerSearch.OnSearchComplete += new Action<PlayerSearch>(this.Populate);
  }

  private void OnDisable()
  {
    PlayerSearch.OnSearchComplete -= new Action<PlayerSearch>(this.Populate);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(92);

  private void OnToggleSelectionPlayers(bool enable)
  {
    if (!enable)
      return;
    this.ToggleRows(SearchScreen.ResultType.Player);
  }

  private void OnToggleSelectionClub(bool enable)
  {
    if (!enable)
      return;
    this.ToggleRows(SearchScreen.ResultType.Club);
  }

  private void OnToggleSelectionInternational(bool enable)
  {
    if (!enable)
      return;
    this.ToggleRows(SearchScreen.ResultType.International);
  }

  private void ToggleRows(SearchScreen.ResultType resultType)
  {
    this.currentSelectedType = resultType;
    bool flag = true;
    for (int index = 0; index < this.rows.Count; ++index)
    {
      this.rows[index].Toggle(this.rows[index].ResultType == resultType);
      if (this.rows[index].IsActive)
        flag = false;
    }
    this.ToggleHeaderBars(resultType);
    this.noData.SetActive(flag);
  }

  private void ToggleHeaderBars(SearchScreen.ResultType resultType)
  {
    this.playerHeaderBar.gameObject.SetActive(resultType == SearchScreen.ResultType.Player);
    this.clubHeaderBar.SetActive(resultType == SearchScreen.ResultType.Club);
    this.internationalHeaderBar.SetActive(resultType == SearchScreen.ResultType.International);
  }

  private void ResetResults()
  {
    this.playerResultCount.Disable();
    this.clubResultCount.Disable();
    this.internationalResultCount.Disable();
    this.playerRows.Clear();
    this.rows.Clear();
    this.DeleteExistingRows();
  }

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<SearchPlayerRow>(sortType, this.playerRows, sortDescending);
  }

  private void Populate(PlayerSearch search)
  {
    this.DeleteExistingRows();
    this.AutoSelectTab(search);
    this.PopulatePlayers(search.resultsPlayers);
    this.PopulateClubs(search.resultsClubs);
    this.PopulateInternationalTeams(search.resultInternationalTeams);
    this.noData.SetActive(search.resultsPlayers.Count <= 0 && search.resultsClubs.Count <= 0 && search.resultInternationalTeams.Count <= 0);
    this.backButton.gameObject.SetActive(search.resultsPlayers.Count > 0 && search.resultsClubs.Count <= 0 && search.resultInternationalTeams.Count <= 0);
  }

  private void AutoSelectTab(PlayerSearch search)
  {
    if (search.resultsPlayers.Count > 0)
    {
      this.playerToggle.SetIsOnWithoutNotify(true);
      this.currentSelectedType = SearchScreen.ResultType.Player;
    }
    else if (search.resultsClubs.Count > 0)
    {
      this.clubToggle.SetIsOnWithoutNotify(true);
      this.currentSelectedType = SearchScreen.ResultType.Club;
    }
    else if (search.resultInternationalTeams.Count > 0)
    {
      this.internationalToggle.SetIsOnWithoutNotify(true);
      this.currentSelectedType = SearchScreen.ResultType.International;
    }
    this.ToggleHeaderBars(this.currentSelectedType);
  }

  private void OnClickBackButton() => global::UI.GetInstance().ChangeScreen(214);

  private void PopulatePlayers(List<PlayerData> players)
  {
    this.playerRows.Clear();
    Transform parent = this.helperRowPlayer.transform.parent;
    for (int index = 0; index < this.maxPlayerResults; ++index)
    {
      if (index < players.Count)
      {
        SearchPlayerRow searchPlayerRow = UnityEngine.Object.Instantiate<SearchPlayerRow>(this.helperRowPlayer, parent);
        searchPlayerRow.Populate(players[index]);
        this.playerRows.Add(searchPlayerRow);
        this.rows.Add((ISearchScreenRow) searchPlayerRow);
        searchPlayerRow.Toggle(searchPlayerRow.ResultType == this.currentSelectedType);
      }
    }
    this.playerHeaderBar.Sort(PlayerSortType.Rating);
    this.PopulateResultCounter(this.playerResultCount, players.Count);
  }

  private void PopulateClubs(List<Club> clubs)
  {
    Transform parent = this.helperRowClub.transform.parent;
    clubs.Sort((Comparison<Club>) ((a, b) =>
    {
      int num = b.AverageRating.CompareTo(a.AverageRating);
      if (num == 0)
      {
        num = a.LeagueID.CompareTo((object) b.LeagueID);
        if (num == 0)
          return a.Name.CompareTo(b.Name);
      }
      return num;
    }));
    for (int index = 0; index < this.maxClubResults; ++index)
    {
      if (index < clubs.Count)
      {
        SearchClubRow searchClubRow = UnityEngine.Object.Instantiate<SearchClubRow>(this.helperRowClub, parent);
        searchClubRow.Populate(clubs[index]);
        this.rows.Add((ISearchScreenRow) searchClubRow);
        searchClubRow.Toggle(searchClubRow.ResultType == this.currentSelectedType);
      }
    }
    this.PopulateResultCounter(this.clubResultCount, clubs.Count);
  }

  private void PopulateInternationalTeams(List<InternationalTeam> internationalTeams)
  {
    Transform parent = this.helperRowInternational.transform.parent;
    for (int index = 0; index < this.maxInternationalResults; ++index)
    {
      if (index < internationalTeams.Count)
      {
        SearchInternationalRow internationalRow = UnityEngine.Object.Instantiate<SearchInternationalRow>(this.helperRowInternational, parent);
        internationalRow.Populate(internationalTeams[index]);
        this.rows.Add((ISearchScreenRow) internationalRow);
        internationalRow.Toggle(internationalRow.ResultType == this.currentSelectedType);
      }
    }
    this.PopulateResultCounter(this.internationalResultCount, internationalTeams.Count);
  }

  private void PopulateResultCounter(NotificationCountIcon countIcon, int resultCount)
  {
    if (resultCount < 99)
      countIcon.Populate(resultCount);
    else
      countIcon.Populate("99+");
  }

  private void DeleteExistingRows()
  {
    foreach (Transform transform in this.helperRowPlayer.transform.parent)
    {
      if ((UnityEngine.Object) transform.gameObject != (UnityEngine.Object) this.helperRowPlayer.gameObject && (UnityEngine.Object) transform.gameObject != (UnityEngine.Object) this.helperRowClub.gameObject && (UnityEngine.Object) transform.gameObject != (UnityEngine.Object) this.helperRowInternational.gameObject && (UnityEngine.Object) transform.gameObject != (UnityEngine.Object) this.noData.gameObject)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
  }

  public enum ResultType
  {
    Player,
    Club,
    International,
  }
}
