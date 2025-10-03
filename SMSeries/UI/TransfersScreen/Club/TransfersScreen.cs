// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Club.TransfersScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Club;

public abstract class TransfersScreen : MonoBehaviour
{
  protected TransferSearch transferSearch = new TransferSearch();
  [Header("UI Components")]
  [SerializeField]
  private PlayerHeaderBar headerBar;
  [SerializeField]
  private TransferRow helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;
  protected List<TransferRow> playerRows = new List<TransferRow>();
  protected short teamID;

  protected abstract IEnumerable<Transfer> Transfers { get; }

  private void Awake() => this.headerBar.OnSort += new Action<PlayerSortType, bool>(this.OnSort);

  private void OnEnable() => this.Populate();

  private void OnSort(PlayerSortType sortType, bool sortDescending)
  {
    PlayerSortInfo.Sort<TransferRow>(sortType, this.playerRows, sortDescending);
  }

  public void SetTeamID(short teamID) => this.teamID = teamID;

  private void Populate()
  {
    this.parent = this.helperRow.transform.parent;
    int num = 0;
    foreach (Transfer transfer in this.Transfers)
    {
      string str = $"{transfer.PlayerId}-{transfer.ClubBidFromId}-{transfer.ClubBidToId} - {transfer.Date.Ticks}";
      if ((UnityEngine.Object) this.parent.Find(str) == (UnityEngine.Object) null)
        this.DrawTransferRow(str, transfer);
      ++num;
    }
    this.helperRow.gameObject.SetActive(false);
    this.noDataRow.SetActive(num == 0);
  }

  private void DrawTransferRow(string rowName, Transfer transfer)
  {
    TransferRow transferRow = UnityEngine.Object.Instantiate<TransferRow>(this.helperRow, this.parent);
    transferRow.Populate(transfer);
    transferRow.name = rowName;
    this.playerRows.Add(transferRow);
  }
}
