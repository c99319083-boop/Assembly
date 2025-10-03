// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.Squad.InternationalSquadScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.International.Squad;

public class InternationalSquadScreen : MonoBehaviour
{
  [Tooltip("If enabled in prefab, screen will draw automatically using the Managed International Team. Otherwise a team needs to be provided via Populate.")]
  [SerializeField]
  private bool displayUserClub;
  [SerializeField]
  private TMP_Text currentSquadSize;
  [SerializeField]
  private Button addPlayersButton;
  [SerializeField]
  private GameObject searchModal;
  [SerializeField]
  private PlayerHeaderBar headerBar;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private SquadInternationalPlayerRow helperRow;
  private InternationalTeam team;
  private List<SquadInternationalPlayerRow> playerRows = new List<SquadInternationalPlayerRow>();

  private void Awake()
  {
    this.headerBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);
    this.addPlayersButton.onClick.AddListener(new UnityAction(this.OnClickAddPlayers));
    if (!this.displayUserClub)
      return;
    this.Populate(Game.instance.CurrentManagedInternationalTeam);
  }

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<SquadInternationalPlayerRow>(sortType, this.playerRows, sortDescending);
  }

  public void Populate(InternationalTeam internationalTeam)
  {
    this.team = internationalTeam;
    this.UpdateSquadSizeText();
    this.PopulateSquadList(internationalTeam.Squad);
  }

  private void PopulateSquadList(PlayerSquad squad)
  {
    for (int key = 0; key < squad.Count; ++key)
      this.PopulatePlayerRow(squad[key]);
    this.noData.gameObject.SetActive(squad.Count == 0);
    this.helperRow.gameObject.SetActive(false);
  }

  private void PopulatePlayerRow(PlayerData playerData)
  {
    Transform parent = this.helperRow.transform.parent;
    SquadInternationalPlayerRow internationalPlayerRow = (SquadInternationalPlayerRow) null;
    for (int index = 0; index < parent.childCount; ++index)
    {
      SquadInternationalPlayerRow component;
      if (parent.GetChild(index).TryGetComponent<SquadInternationalPlayerRow>(out component) && component.PlayerData != null && component.PlayerData.Id == playerData.Id)
        internationalPlayerRow = component;
    }
    if ((UnityEngine.Object) internationalPlayerRow == (UnityEngine.Object) null)
    {
      internationalPlayerRow = UnityEngine.Object.Instantiate<SquadInternationalPlayerRow>(this.helperRow, parent).GetComponent<SquadInternationalPlayerRow>();
      internationalPlayerRow.OnRemovePlayer += new Action<PlayerData>(this.OnPlayerRemoved);
      this.playerRows.Add(internationalPlayerRow);
    }
    internationalPlayerRow.Populate(playerData);
  }

  private void UpdateSquadSizeText()
  {
    this.currentSquadSize.SetText("({0}/{1})", (float) this.team.Squad.Count, 25f);
  }

  private void OnClickAddPlayers()
  {
    InternationalPlayerSearchScreen component = ModalController.Instance().DisplayModal(this.searchModal).GetComponent<InternationalPlayerSearchScreen>();
    component.OnPlayerAdded += new Action<PlayerData>(this.OnPlayerAdded);
    component.OnPlayerRemoved += new Action<PlayerData>(this.OnPlayerRemoved);
  }

  private void OnPlayerAdded(PlayerData playerData)
  {
    this.PopulatePlayerRow(playerData);
    PlayerSortInfo.Sort<SquadInternationalPlayerRow>(PlayerSortType.Position, this.playerRows, false);
    this.UpdateSquadSizeText();
  }

  private void OnPlayerRemoved(PlayerData playerData)
  {
    for (int index = this.playerRows.Count - 1; index >= 0; --index)
    {
      if (this.playerRows[index].PlayerData.Id == playerData.Id)
      {
        GameObject gameObject = this.playerRows[index].gameObject;
        this.playerRows.RemoveAt(index);
        UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
      }
    }
    this.UpdateSquadSizeText();
  }
}
