// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MoveToFirstTeamModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class MoveToFirstTeamModal : MonoBehaviour
{
  public static Action<PlayerData> OnPlayerUpdated;
  [SerializeField]
  private PlayerHeaderBar headerBar;
  [SerializeField]
  private MoveToFirstTeamRow helperRow;
  private int selectedPlayerID;
  private List<ISortablePlayer> sortableRows = new List<ISortablePlayer>();

  private void Awake() => this.headerBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);

  private void OnEnable()
  {
    MoveToFirstTeamRow.OnSelectMoveToFirstTeamButton += new Action<int>(this.OnClickMoveToFirstTeam);
  }

  private void OnDisable()
  {
    MoveToFirstTeamRow.OnSelectMoveToFirstTeamButton -= new Action<int>(this.OnClickMoveToFirstTeam);
  }

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<ISortablePlayer>(sortType, this.sortableRows, sortDescending);
  }

  public void Populate(int selectedPlayerID)
  {
    this.selectedPlayerID = selectedPlayerID;
    List<PlayerData> firstTeamByRating = Game.clubData(Game.instance.CurrentManagedClubId).squad.FirstTeamByRating;
    for (int index = 0; index < firstTeamByRating.Count; ++index)
    {
      MoveToFirstTeamRow moveToFirstTeamRow = UnityEngine.Object.Instantiate<MoveToFirstTeamRow>(this.helperRow, this.helperRow.transform.parent);
      moveToFirstTeamRow.Populate(firstTeamByRating[index]);
      this.sortableRows.Add((ISortablePlayer) moveToFirstTeamRow);
    }
    this.helperRow.gameObject.SetActive(false);
  }

  private void OnClickMoveToFirstTeam(int playerID)
  {
    if (!Player.MoveToReserveTeamNewPlayer(playerID, false, this.selectedPlayerID) || !Player.MoveToFirstTeamNewPlayer(this.selectedPlayerID))
      return;
    Action<PlayerData> onPlayerUpdated1 = MoveToFirstTeamModal.OnPlayerUpdated;
    if (onPlayerUpdated1 != null)
      onPlayerUpdated1(Game.playerData(playerID));
    Action<PlayerData> onPlayerUpdated2 = MoveToFirstTeamModal.OnPlayerUpdated;
    if (onPlayerUpdated2 == null)
      return;
    onPlayerUpdated2(Game.playerData(this.selectedPlayerID));
  }
}
