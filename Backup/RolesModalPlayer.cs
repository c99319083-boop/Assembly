// Decompiled with JetBrains decompiler
// Type: RolesModalPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class RolesModalPlayer : MonoBehaviour
{
  public TextMeshProUGUI PlayerName;
  public TextMeshProUGUI PreferdRole;
  public TextMeshProUGUI RoleDescription;
  public TextMeshProUGUI PositionAcronym;
  public TextMeshProUGUI RatingsDisplay;
  public Image PositionColourIcon;
  public Image RatingsInner;
  public Image RatingsOuter;
  public Dropdown RoleDropdown;
  private TacticsPlayer myPlayer;
  public bool PendingTactics;
  private List<Tactics.PlayerRoles> RolesForPlayer;

  public int PlayerID => (Object) this.myPlayer != (Object) null ? this.myPlayer.PlayerID : -1;

  public void InitPlayer(TacticsPlayer linkedPlayer)
  {
    if (linkedPlayer.LineupIndex >= TacticsController.Instance.GetTacticsReference().inst.playerRoles.Length)
      return;
    this.myPlayer = linkedPlayer;
    PlayerData playerData = Game.playerData(this.myPlayer.PlayerID);
    if (playerData == null)
      return;
    this.PlayerName.text = playerData.Name;
    this.PositionAcronym.text = Helpers.GetPlayerPositionString(playerData.Position, true);
    this.PositionColourIcon.color = playerData.PositionColour;
    this.RatingsDisplay.text = playerData.DisplayRating.ToString();
    this.PositionAcronym.color = playerData.PositionColour;
    this.PreferdRole.text = Helpers.GetPlayerDescriptionString((int) playerData.GetDescription());
    this.RatingsInner.color = Helpers.GetColourForPlayerRating((float) playerData.DisplayRating);
    this.RatingsOuter.color = Helpers.GetColourForPlayerRating((float) playerData.DisplayRating);
    this.RatingsDisplay.color = Helpers.GetColourForTextPlayerRating((float) playerData.DisplayRating);
    this.PopulateDropdown();
    if (this.myPlayer.LineupIndex >= this.GetTactics().inst.playerRoles.Length || this.myPlayer.LineupIndex < 0)
      return;
    int index = this.GetTactics().inst.playerRoles[this.myPlayer.LineupIndex].value;
    if (index >= this.RolesForPlayer.Count)
    {
      index = this.RolesForPlayer.Count - 1;
      this.GetTactics().inst.playerRoles[this.myPlayer.LineupIndex].value = index;
      this.GetTactics().inst.playerRoles[this.myPlayer.LineupIndex].value = index;
      this.PopulateDropdown();
    }
    this.RoleDescription.text = RolesTranslationStore.GetPlayerRoleDescription(this.RolesForPlayer[index]);
  }

  private cTactics GetTactics()
  {
    return TacticsController.IsMatchTactics ? TacticsController.Instance.ModifiedMatchTactics : TacticsController.Instance.GetTacticsReference();
  }

  private void PopulateDropdown()
  {
    this.RolesForPlayer = this.myPlayer.playerRoles;
    List<string> options = new List<string>();
    for (int index = 0; index < this.RolesForPlayer.Count; ++index)
      options.Add(Tactics.GetRoleName(this.RolesForPlayer[index]));
    this.RoleDropdown.ClearOptions();
    this.RoleDropdown.AddOptions(options);
    this.RoleDropdown.value = this.GetTactics().inst.playerRoles[this.myPlayer.LineupIndex].value;
    this.RoleDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnRoleChange));
  }

  private void OnRoleChange(int i)
  {
    TacticsController.GetInstance().SetPlayerRole(this.myPlayer.LineupIndex, this.RoleDropdown.value);
    this.RoleDescription.text = RolesTranslationStore.GetPlayerRoleDescription(this.RolesForPlayer[this.GetTactics().inst.playerRoles[this.myPlayer.LineupIndex].value]);
    for (int index = 0; index < TacticsController.Instance.TacticsPlayers.Count; ++index)
      TacticsController.Instance.TacticsPlayers[index].UpdatePlayer();
  }
}
