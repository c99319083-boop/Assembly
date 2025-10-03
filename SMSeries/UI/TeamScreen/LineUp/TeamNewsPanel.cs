// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.LineUp.TeamNewsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.LineUp;

public class TeamNewsPanel : MonoBehaviour
{
  [SerializeField]
  private GameObject injuryHelperRow;
  [SerializeField]
  private GameObject suspensionHelperRow;
  [SerializeField]
  private GameObject noDataRow;

  public void Populate(List<PlayerData> injuredPlayers, List<PlayerData> suspendedPlayers)
  {
    this.injuryHelperRow.transform.parent.DisableAllChildren();
    bool flag = injuredPlayers.Count > 0 || suspendedPlayers.Count > 0;
    if (flag)
    {
      this.DrawInjuredPlayers(injuredPlayers);
      this.DrawSuspendedPlayers(suspendedPlayers);
    }
    this.noDataRow.SetActive(!flag);
    this.injuryHelperRow.SetActive(false);
    this.suspensionHelperRow.SetActive(false);
  }

  public void Populate(List<PlayerData> injuredPlayers, List<PlayerSuspension> suspendedPlayers)
  {
    this.injuryHelperRow.transform.parent.DisableAllChildren();
    bool flag = injuredPlayers.Count > 0 || suspendedPlayers.Count > 0;
    if (flag)
    {
      this.DrawInjuredPlayers(injuredPlayers);
      for (int index = 0; index < suspendedPlayers.Count; ++index)
        this.DrawPlayerRow(this.suspensionHelperRow, suspendedPlayers[index].Player);
    }
    this.noDataRow.SetActive(!flag);
    this.injuryHelperRow.SetActive(false);
    this.suspensionHelperRow.SetActive(false);
  }

  private void DrawInjuredPlayers(List<PlayerData> injuredPlayers)
  {
    for (int index = 0; index < injuredPlayers.Count; ++index)
      this.DrawPlayerRow(this.injuryHelperRow, injuredPlayers[index]);
  }

  private void DrawSuspendedPlayers(List<PlayerData> suspendedPlayers)
  {
    for (int index = 0; index < suspendedPlayers.Count; ++index)
      this.DrawPlayerRow(this.suspensionHelperRow, suspendedPlayers[index]);
  }

  private void DrawPlayerRow(GameObject helperRow, PlayerData playerData)
  {
    Transform parent = this.injuryHelperRow.transform.parent;
    Transform transform = Object.Instantiate<GameObject>(helperRow, parent).transform;
    transform.Find("Name/Text").GetComponent<TMP_Text>().text = playerData.FullName;
    transform.gameObject.SetActive(true);
  }
}
