// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.ShortList.ShortListScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TransfersScreen.ShortList;

public class ShortListScreen : MonoBehaviour
{
  [SerializeField]
  [Range(0.01f, 0.5f)]
  private float rowDisplayInterval;
  [SerializeField]
  private ShortListRow helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;
  private List<ShortListRow> drawnRows = new List<ShortListRow>();

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable()
  {
    this.Populate();
    ManagedClub.OnPlayerRemovedFromShortList += new Action<int>(this.DeleteShortlistRow);
  }

  private void OnDisable()
  {
    ManagedClub.OnPlayerRemovedFromShortList -= new Action<int>(this.DeleteShortlistRow);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(46);

  private void Populate()
  {
    Dictionary<int, PlayerShortlist> playerShortlist = Game.instance.CurrentManagedClub.PlayerShortlist;
    this.parent.DisableAllChildren();
    this.StartCoroutine(this.PopulatePlayersRoutine(playerShortlist));
    this.helperRow.gameObject.SetActive(false);
    this.noDataRow.SetActive(playerShortlist.Count == 0);
  }

  private IEnumerator PopulatePlayersRoutine(Dictionary<int, PlayerShortlist> players)
  {
    foreach (int playerID in players.Keys.ToList<int>())
    {
      this.PopulatePlayerRow(playerID);
      yield return (object) new WaitForSeconds(this.rowDisplayInterval);
    }
  }

  private void PopulatePlayerRow(int playerID)
  {
    for (int index = 0; index < this.drawnRows.Count; ++index)
    {
      if (this.drawnRows[index].PlayerId == playerID)
      {
        this.drawnRows[index].gameObject.SetActive(true);
        return;
      }
    }
    PlayerData playerData = Game.playerData(playerID);
    ShortListRow shortListRow = UnityEngine.Object.Instantiate<ShortListRow>(this.helperRow, this.parent);
    shortListRow.Populate(playerData);
    this.drawnRows.Add(shortListRow);
  }

  private void DeleteShortlistRow(int playerId)
  {
    for (int index = this.drawnRows.Count - 1; index >= 0; --index)
    {
      if (this.drawnRows[index].PlayerId == playerId)
      {
        GameObject gameObject = this.drawnRows[index].gameObject;
        this.drawnRows.Remove(this.drawnRows[index]);
        UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
      }
    }
  }
}
