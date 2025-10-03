// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.PlayerRolesRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class PlayerRolesRow : MonoBehaviour
{
  [SerializeField]
  private SMSeries.UI.PlayerPosition playerPosition;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text preferredRole;
  [SerializeField]
  private TMP_Text roleDescription;
  [SerializeField]
  private TMP_Dropdown dropdown;
  private TacticsPlayer tacticsPlayer;
  private List<global::Tactics.PlayerRoles> availableRoles;
  private cTactics cTactics;
  private int lineupIndex;
  private int playerRoleIndex;

  public void Populate(TacticsPlayer linkedPlayer, int lineupIndex)
  {
    this.cTactics = this.GetTactics();
    this.lineupIndex = lineupIndex;
    this.tacticsPlayer = linkedPlayer;
    this.availableRoles = this.tacticsPlayer.playerRoles;
    this.PopulatePlayerInfo();
    this.playerRoleIndex = this.cTactics.inst.playerRoles[lineupIndex].value;
    if (this.playerRoleIndex > this.availableRoles.Count - 1)
    {
      this.playerRoleIndex = 0;
      this.availableRoles = TacticsController.GetInstance().GetPlayerRoles(this.lineupIndex);
    }
    this.PopulateDropdown();
    this.roleDescription.text = RolesTranslationStore.GetPlayerRoleDescription(this.availableRoles[this.playerRoleIndex]);
  }

  private cTactics GetTactics()
  {
    int num = TacticsController.IsMatchTactics ? 1 : 0;
    return TacticsController.Instance.GetTacticsReference();
  }

  private void PopulatePlayerInfo()
  {
    PlayerData playerData = Game.playerData(this.tacticsPlayer.PlayerID);
    this.playerName.text = playerData.Name;
    this.playerPosition.Populate(playerData.FavouredPosition());
    this.preferredRole.text = Helpers.GetPlayerDescriptionString((int) playerData.GetDescription());
  }

  private void PopulateDropdown()
  {
    this.dropdown.ClearOptions();
    for (int index = 0; index < this.availableRoles.Count; ++index)
      this.dropdown.options.Add(new TMP_Dropdown.OptionData(global::Tactics.GetRoleName(this.availableRoles[index])));
    this.dropdown.value = this.playerRoleIndex;
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnRoleChange));
  }

  private void OnRoleChange(int value)
  {
    this.playerRoleIndex = value;
    TacticsController.GetInstance().SetPlayerRole(this.lineupIndex, value);
    this.roleDescription.text = RolesTranslationStore.GetPlayerRoleDescription(this.availableRoles[this.playerRoleIndex]);
    for (int index = 0; index < TacticsController.Instance.TacticsPlayers.Count; ++index)
      TacticsController.Instance.TacticsPlayers[index].UpdatePlayer();
  }
}
