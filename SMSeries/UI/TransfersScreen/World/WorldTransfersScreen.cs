// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.World.WorldTransfersScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TransfersScreen.World;

public class WorldTransfersScreen : MonoBehaviour
{
  [SerializeField]
  [Range(0.01f, 0.5f)]
  private float rowDisplayInterval;
  [SerializeField]
  private Pagination pagination;
  [SerializeField]
  private CountryDropdown countryDropdown;
  [SerializeField]
  private LeagueDropdown leagueDropdown;
  [SerializeField]
  private PlayerHeaderBar headerBar;
  [SerializeField]
  private WorldTransferRow helperRow;
  [SerializeField]
  private GameObject noDataRow;
  [SerializeField]
  private int playersPerPage;
  private TransferSearch transferSearch = new TransferSearch();
  private List<Transfer> transfers = new List<Transfer>();
  private List<WorldTransferRow> playerRows = new List<WorldTransferRow>();
  private Transform parent;
  private int startIndex;
  private int maxIndexForPage;

  private void Awake()
  {
    this.parent = this.helperRow.transform.parent;
    this.headerBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);
    this.PopulateDropdowns();
  }

  private void OnEnable()
  {
    this.countryDropdown.ResetDropdown();
    this.transfers = this.transferSearch.PaidTransfers();
    this.ResetPaginationValues();
    this.pagination.Populate(this.transfers.Count, this.playersPerPage);
    this.pagination.OnPageChanged += new Action<int, int>(this.OnPageChanged);
    this.PopulatePlayers(this.transfers);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(71);

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<WorldTransferRow>(sortType, this.playerRows, sortDescending);
  }

  private void PopulateDropdowns()
  {
    this.countryDropdown.Populate(Game.instance.ChosenCountries);
    this.countryDropdown.OnValueChanged += new Action<CountryAssociationID>(this.OnCountryChanged);
    this.leagueDropdown.OnValueChanged += new Action<ChosenLeague>(this.OnLeagueChanged);
  }

  private void OnCountryChanged(CountryAssociationID countryAssociationID)
  {
    this.UpdateLeagueOptions(countryAssociationID);
    this.transfers = countryAssociationID != CountryAssociationID.NoAssociation ? this.transferSearch.SearchByCountry(countryAssociationID) : this.transferSearch.PaidTransfers();
    this.ResetPaginationValues();
    this.pagination.Populate(this.transfers.Count, this.playersPerPage);
    this.PopulatePlayers(this.transfers);
  }

  private void UpdateLeagueOptions(CountryAssociationID countryAssociationID)
  {
    List<ChosenLeague> leagues1 = new List<ChosenLeague>();
    if (countryAssociationID != CountryAssociationID.NoAssociation)
    {
      List<ChosenLeague> leagues2 = Game.instance.g_season.Leagues;
      for (int index = 0; index < leagues2.Count; ++index)
      {
        ChosenLeague chosenLeague = leagues2[index];
        if (chosenLeague.AssocID == countryAssociationID)
          leagues1.Add(chosenLeague);
      }
    }
    this.leagueDropdown.Populate(leagues1);
  }

  private void OnLeagueChanged(ChosenLeague league)
  {
    CountryAssociationID selectedCountryId = this.countryDropdown.SelectedCountryID;
    this.transfers = league != null ? this.transferSearch.SearchByLeague(league.LeagueDataID) : this.transferSearch.SearchByCountry(selectedCountryId);
    this.ResetPaginationValues();
    this.pagination.Populate(this.transfers.Count, this.playersPerPage);
    this.PopulatePlayers(this.transfers);
  }

  private void ResetPaginationValues()
  {
    this.startIndex = 0;
    this.maxIndexForPage = this.playersPerPage;
  }

  private void OnPageChanged(int startIndex, int maxIndexForPage)
  {
    this.startIndex = startIndex;
    this.maxIndexForPage = maxIndexForPage;
    this.PopulatePlayers(this.transfers);
  }

  private void PopulatePlayers(List<Transfer> transfers)
  {
    this.parent.DisableAllChildren();
    transfers.Sort((Comparison<Transfer>) ((a, b) => this.SortByTransferDateAndPlayerName(a, b)));
    this.StartCoroutine(this.PopulatePlayersRoutine(transfers));
    this.helperRow.gameObject.SetActive(false);
    this.noDataRow.SetActive(transfers.Count == 0);
  }

  private int SortByTransferDateAndPlayerName(Transfer a, Transfer b)
  {
    int num = b.Amount.CompareTo(a.Amount);
    if (num == 0)
      num = b.Date.Ticks.CompareTo(a.Date.Ticks);
    return num;
  }

  private IEnumerator PopulatePlayersRoutine(List<Transfer> transfers)
  {
    for (int i = this.startIndex; i < this.maxIndexForPage; ++i)
    {
      if (i < transfers.Count)
      {
        this.PopulatePlayerRow(transfers[i]);
        yield return (object) new WaitForSeconds(this.rowDisplayInterval);
      }
    }
  }

  private void PopulatePlayerRow(Transfer transfer)
  {
    string str = $"{transfer.PlayerId}-{transfer.ClubBidFromId}-{transfer.ClubBidToId} - {transfer.Date.Ticks}";
    Transform transform = this.parent.Find(str);
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      transform = this.DrawTransferRow(str, transfer);
    transform.gameObject.SetActive(true);
  }

  private Transform DrawTransferRow(string rowName, Transfer transfer)
  {
    WorldTransferRow worldTransferRow = UnityEngine.Object.Instantiate<WorldTransferRow>(this.helperRow, this.parent);
    worldTransferRow.Populate(transfer);
    worldTransferRow.name = rowName;
    this.playerRows.Add(worldTransferRow);
    return worldTransferRow.transform;
  }
}
