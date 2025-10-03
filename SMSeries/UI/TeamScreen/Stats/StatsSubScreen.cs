// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Stats.StatsSubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Stats;

public class StatsSubScreen : MonoBehaviour
{
  [SerializeField]
  private StatType statType;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;

  public StatType StatType => this.statType;

  public void Populate(Dictionary<int, StatContainer> players) => this.PopulatePlayers(players);

  private void PopulatePlayers(Dictionary<int, StatContainer> players)
  {
    bool flag = players.Count > 0;
    this.parent = this.helperRow.transform.parent;
    this.parent.DisableAllChildren();
    if (flag)
    {
      List<int> list = players.Keys.ToList<int>();
      for (int index = 0; index < players.Count; ++index)
      {
        int num = list[index];
        this.DrawPlayerRow(Game.playerData(num), players[num]).SetSiblingIndex(index);
      }
    }
    this.noDataRow.SetActive(!flag);
    this.helperRow.SetActive(false);
  }

  private Transform DrawPlayerRow(PlayerData playerData, StatContainer stats)
  {
    Transform transform = this.parent.Find(playerData.Id.ToString());
    if ((Object) transform == (Object) null)
      transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
    transform.GetComponent<StatsPlayerRow>().Populate(playerData, stats);
    transform.gameObject.SetActive(true);
    return transform;
  }
}
