// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadSubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public class SquadSubScreen : MonoBehaviour
{
  [SerializeField]
  private SquadScreenType screenType;
  [SerializeField]
  private PlayerHeaderBar headerBar;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  [SerializeField]
  [Range(0.01f, 0.25f)]
  private float rowDisplayInterval = 0.05f;
  private List<SquadPlayerRow> playerRows = new List<SquadPlayerRow>();
  protected int clubID;
  protected PlayerSquad playerSquad;
  private bool drawn;
  private TeamStatus teamStatus;
  private WaitForSeconds rowWaitForSeconds;

  public SquadScreenType ScreenType => this.screenType;

  public void CacheSquad(int clubID, PlayerSquad playerSquad)
  {
    this.clubID = clubID;
    this.playerSquad = playerSquad;
    this.drawn = false;
  }

  private void Awake()
  {
    this.headerBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);
    this.rowWaitForSeconds = new WaitForSeconds(this.rowDisplayInterval);
  }

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<SquadPlayerRow>(sortType, this.playerRows, sortDescending);
  }

  private void OnEnable()
  {
    ManagedClub.OnPlayerRemoved += new Action<PlayerData>(this.RefreshPlayer);
    ManagedClub.OnPlayerAdded += new Action<PlayerData>(this.RefreshPlayer);
    PlayerProfileBase.OnPlayerUpdated += new Action<PlayerData>(this.RefreshPlayer);
    MoveToFirstTeamModal.OnPlayerUpdated += new Action<PlayerData>(this.RefreshPlayer);
    if (this.drawn)
      return;
    this.Populate(this.playerSquad);
  }

  private void OnDisable()
  {
    ManagedClub.OnPlayerRemoved -= new Action<PlayerData>(this.RefreshPlayer);
    ManagedClub.OnPlayerAdded -= new Action<PlayerData>(this.RefreshPlayer);
    PlayerProfileBase.OnPlayerUpdated -= new Action<PlayerData>(this.RefreshPlayer);
    MoveToFirstTeamModal.OnPlayerUpdated -= new Action<PlayerData>(this.RefreshPlayer);
  }

  private void Populate(PlayerSquad playerSquad)
  {
    this.PopulatePlayers(playerSquad.AllPlayersData);
    PlayerSortInfo.Sort<SquadPlayerRow>(PlayerSortType.Position, this.playerRows, false);
    this.drawn = true;
  }

  private void PopulatePlayers(List<PlayerData> players)
  {
    this.helperRow.transform.parent.DisableAllChildren();
    for (int index = this.playerRows.Count - 1; index >= 0; --index)
      this.RefreshPlayerRow(this.playerRows[index]);
    bool flag = players.Count > 0;
    if (flag)
    {
      for (int index = 0; index < players.Count; ++index)
        this.DrawPlayerRow(players[index]);
    }
    this.noDataRow.SetActive(!flag);
    this.helperRow.SetActive(false);
  }

  private void DrawPlayerRow(PlayerData playerData)
  {
    Transform parent = this.helperRow.transform.parent;
    SquadPlayerRow squadPlayerRow = (SquadPlayerRow) null;
    for (int index = 0; index < parent.childCount; ++index)
    {
      SquadPlayerRow component;
      if (parent.GetChild(index).TryGetComponent<SquadPlayerRow>(out component) && component.PlayerData != null && component.PlayerData.Id == playerData.Id)
        squadPlayerRow = component;
    }
    if ((UnityEngine.Object) squadPlayerRow == (UnityEngine.Object) null)
    {
      squadPlayerRow = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, parent).GetComponent<SquadPlayerRow>();
      this.playerRows.Add(squadPlayerRow);
    }
    squadPlayerRow.Populate(playerData, this.clubID);
    squadPlayerRow.OnToggleTeamSelection(this.teamStatus);
  }

  public void OnToggleTeamSelection(TeamStatus teamStatus)
  {
    this.helperRow.transform.parent.DisableAllChildren();
    this.teamStatus = teamStatus;
    for (int index = 0; index < this.playerRows.Count; ++index)
      this.playerRows[index].OnToggleTeamSelection(teamStatus);
  }

  private void RefreshPlayer(PlayerData playerData)
  {
    for (int index = 0; index < this.playerRows.Count; ++index)
    {
      if (this.playerRows[index].PlayerData.Id == playerData.Id)
        this.RefreshPlayerRow(this.playerRows[index]);
    }
  }

  private void RefreshPlayerRow(SquadPlayerRow playerRow)
  {
    if (!playerRow.IsValidPlayer(this.clubID))
      this.RemovePlayerRow(playerRow);
    if (playerRow.PlayerData.IsRetired)
      this.RemovePlayerRow(playerRow);
    if ((int) playerRow.PlayerData.ClubId != this.clubID)
      return;
    playerRow.ValidateTeamStatus(this.clubID, this.teamStatus);
  }

  private void RemovePlayerRow(SquadPlayerRow playerRow)
  {
    this.playerRows.Remove(playerRow);
    UnityEngine.Object.Destroy((UnityEngine.Object) playerRow.gameObject);
  }
}
