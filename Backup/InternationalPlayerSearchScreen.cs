// Decompiled with JetBrains decompiler
// Type: InternationalPlayerSearchScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalPlayerSearchScreen : MonoBehaviour
{
  public Action<PlayerData> OnPlayerAdded;
  public Action<PlayerData> OnPlayerRemoved;
  [SerializeField]
  [Range(1f, 50f)]
  private int maxPlayerResults = 30;
  [SerializeField]
  private Toggle includeSelectedToggle;
  [SerializeField]
  private TMP_InputField quickSearchInputField;
  [SerializeField]
  private Button quickSearchButton;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private GameObject helperRow;
  private PlayerSquad squad;
  private PlayerSearch playerSearch = new PlayerSearch();
  private CountryAssociationID userTeamAssociationID;
  private List<InternationalPlayerSearchScreen.PlayerSearchResult> currentSearchResults = new List<InternationalPlayerSearchScreen.PlayerSearchResult>();
  private bool showInUserSquad;
  private List<PlayerData> results = new List<PlayerData>();

  private void Awake()
  {
    this.showInUserSquad = this.includeSelectedToggle.isOn;
    this.includeSelectedToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnIncludeSelectedPlayersValueChanged));
    this.quickSearchInputField.onValueChanged.AddListener(new UnityAction<string>(this.OnQuickSearchInputChanged));
    this.quickSearchButton.onClick.AddListener(new UnityAction(this.OnClickQuickSearch));
    this.PopulateSearchResults(new List<PlayerData>());
  }

  private void OnEnable()
  {
    InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    this.squad = internationalTeam.Squad;
    this.userTeamAssociationID = internationalTeam.AssociationID;
    this.playerSearch.Reset();
    this.playerSearch.natID = this.userTeamAssociationID;
    PlayerSearch.OnSearchComplete += new Action<PlayerSearch>(this.Populate);
  }

  private void OnDisable()
  {
    PlayerSearch.OnSearchComplete -= new Action<PlayerSearch>(this.Populate);
  }

  private void OnQuickSearchInputChanged(string value)
  {
    this.quickSearchButton.interactable = value.Length > 0;
  }

  private void OnClickQuickSearch() => this.OnClickQuickSearch(this.quickSearchInputField);

  private void OnIncludeSelectedPlayersValueChanged(bool enable)
  {
    if (enable)
      this.FilterResults();
    else
      this.FilterResults(new Predicate<PlayerData>(this.NotInUserSquad));
    this.showInUserSquad = enable;
  }

  private async void OnClickQuickSearch(TMP_InputField inputField)
  {
    if (inputField.text.Length >= 2 && !this.playerSearch.searching)
    {
      this.playerSearch.SearchTask = this.playerSearch.QuickSearch(inputField.text);
      global::UI.GetInstance().ShowGenericLoading();
      await this.playerSearch.SearchTask;
      if (this.playerSearch.SearchTask.IsCompleted)
      {
        this.results.Clear();
        for (int index = 0; index < this.playerSearch.resultsPlayers.Count; ++index)
        {
          if (this.playerSearch.resultsPlayers[index].CountryDataId == this.userTeamAssociationID)
            this.results.Add(this.playerSearch.resultsPlayers[index]);
        }
        this.PopulateSearchResults(this.results);
      }
      this.playerSearch.DisposeSearchTask();
      global::UI.GetInstance().HideGenericLoading();
    }
    else
    {
      if (this.playerSearch.searching)
        return;
      Helpers.ShowToast(Translation.GetText("enter-valid-name").Replace("{3}", "2"));
    }
  }

  private void Populate(PlayerSearch playerSearch)
  {
    this.PopulateSearchResults(playerSearch.resultsPlayers);
  }

  private void PopulateSearchResults(List<PlayerData> results)
  {
    this.DestroyCurrentResultRows();
    for (int index = 0; index < this.maxPlayerResults && index < results.Count; ++index)
      this.PopulatePlayerSearchResultRow(results[index]);
    if (!this.showInUserSquad)
      this.FilterResults(new Predicate<PlayerData>(this.NotInUserSquad));
    this.noData.SetActive(results.Count == 0);
    this.helperRow.SetActive(false);
  }

  private void PopulatePlayerSearchResultRow(PlayerData playerData)
  {
    bool playerPlaysForUserTeam = this.squad.Players.Contains(playerData);
    Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent).transform;
    transform.name = $"PlayerRow - {playerData.Id}";
    transform.gameObject.SetActive(true);
    transform.Find("PlayerCard_Small").GetComponent<PlayerCard>().Populate(playerData);
    Animation rowAnimation = transform.GetComponent<Animation>();
    if (playerPlaysForUserTeam)
      rowAnimation.Play("AddInterPlayer");
    else
      rowAnimation.Play("HideInterPlayer");
    Button addButton = transform.Find("Buttons/AddBtn").GetComponent<Button>();
    Button removeButton = transform.Find("Buttons/RemoveBtn").GetComponent<Button>();
    addButton.onClick.AddListener((UnityAction) (() => this.OnClickAddPlayer(playerData, addButton, removeButton, rowAnimation)));
    removeButton.onClick.AddListener((UnityAction) (() => this.OnClickRemovePlayer(playerData, addButton, removeButton, rowAnimation)));
    this.TogglePlayerActionButtons(playerPlaysForUserTeam, addButton, removeButton);
    this.currentSearchResults.Add(new InternationalPlayerSearchScreen.PlayerSearchResult(transform.gameObject, playerData));
  }

  private void OnClickAddPlayer(
    PlayerData playerData,
    Button addButton,
    Button removeButton,
    Animation rowAnim)
  {
    SquadErrorCode team = InternationalController.Instance.TryAddPlayerToTeam(playerData);
    if (team == SquadErrorCode.OK)
    {
      rowAnim.Play("AddInterPlayer");
      this.TogglePlayerActionButtons(true, addButton, removeButton);
      Action<PlayerData> onPlayerAdded = this.OnPlayerAdded;
      if (onPlayerAdded == null)
        return;
      onPlayerAdded(playerData);
    }
    else
      Helpers.ShowToast(TranslationHelpers.GetSquadErrorCodeString(team, playerData));
  }

  private void OnClickRemovePlayer(
    PlayerData playerData,
    Button addButton,
    Button removeButton,
    Animation rowAnim)
  {
    SquadErrorCode errorCode = InternationalController.Instance.TryRemovePlayerFromTeam(playerData);
    if (errorCode == SquadErrorCode.OK)
    {
      rowAnim.Play("HideInterPlayer");
      this.TogglePlayerActionButtons(false, addButton, removeButton);
      Action<PlayerData> onPlayerRemoved = this.OnPlayerRemoved;
      if (onPlayerRemoved == null)
        return;
      onPlayerRemoved(playerData);
    }
    else
      Helpers.ShowToast(TranslationHelpers.GetSquadErrorCodeString(errorCode, playerData));
  }

  private void TogglePlayerActionButtons(
    bool playerPlaysForUserTeam,
    Button addButton,
    Button removeButton)
  {
    addButton.gameObject.SetActive(!playerPlaysForUserTeam);
    removeButton.gameObject.SetActive(playerPlaysForUserTeam);
    if (this.showInUserSquad)
      return;
    this.FilterResults(new Predicate<PlayerData>(this.NotInUserSquad));
  }

  private void DestroyCurrentResultRows()
  {
    Transform parent = this.helperRow.transform.parent;
    this.currentSearchResults.Clear();
    for (int index = parent.childCount - 1; index > 0; --index)
    {
      Transform child = parent.GetChild(index);
      if ((UnityEngine.Object) child != (UnityEngine.Object) this.noData.transform && (UnityEngine.Object) child != (UnityEngine.Object) this.helperRow.transform)
        UnityEngine.Object.Destroy((UnityEngine.Object) child.gameObject);
    }
  }

  private void FilterResults(Predicate<PlayerData> filterCondition = null)
  {
    for (int index = 0; index < this.currentSearchResults.Count; ++index)
    {
      InternationalPlayerSearchScreen.PlayerSearchResult currentSearchResult = this.currentSearchResults[index];
      bool flag = filterCondition == null || filterCondition(currentSearchResult.Player);
      currentSearchResult.Panel.SetActive(flag);
    }
  }

  private bool NotInUserSquad(PlayerData playerData) => !this.squad.Players.Contains(playerData);

  public class PlayerSearchResult
  {
    public GameObject Panel { get; }

    public PlayerData Player { get; }

    public PlayerSearchResult(GameObject panel, PlayerData playerData)
    {
      this.Panel = panel;
      this.Player = playerData;
    }
  }
}
