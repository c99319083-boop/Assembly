// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.RolesRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class RolesRow : MonoBehaviour
{
  [SerializeField]
  private bool includeGoalkeepers;
  [SerializeField]
  private TacticsController.TacticsInstructionRole role;
  [SerializeField]
  private SM_Dropdown dropdown;
  [SerializeField]
  private TMP_Text roleLabel;
  [SerializeField]
  private RatingIcon ratingIcon;
  private List<PlayerData> validPlayers;

  public void Clear()
  {
    this.dropdown.ClearOptions();
    this.dropdown.onValueChanged.RemoveAllListeners();
    this.dropdown.onItemCreated.RemoveAllListeners();
  }

  public void Populate(List<PlayerData> players, int startingIndex)
  {
    this.validPlayers = players;
    for (int index = 0; index < this.validPlayers.Count; ++index)
    {
      if (this.includeGoalkeepers || !this.validPlayers[index].IsGoalKeeper)
        this.dropdown.options.Add(new TMP_Dropdown.OptionData(this.validPlayers[index].Name));
    }
    this.dropdown.value = !this.includeGoalkeepers ? startingIndex - 1 : startingIndex;
    this.dropdown.RefreshShownValue();
    startingIndex = Mathf.Clamp(startingIndex, this.includeGoalkeepers ? 0 : 1, this.validPlayers.Count - 1);
    PlayerData playerData = Game.playerData(this.validPlayers[startingIndex].Id);
    this.PopulateRatingIcon(this.ratingIcon, playerData);
    if ((Object) this.roleLabel != (Object) null)
      this.DrawRoleLabel(playerData);
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnValueChanged));
    this.dropdown.onItemCreated.AddListener(new UnityAction<Transform>(this.OnDropdownItemCreated));
  }

  public void OnDropdownItemCreated(Transform item)
  {
    int num = item.GetSiblingIndex() - 1;
    RatingIcon component = item.Find("Item Image/PlayerRating").GetComponent<RatingIcon>();
    int index = Mathf.Clamp(this.includeGoalkeepers ? num : num + 1, this.includeGoalkeepers ? 0 : 1, this.validPlayers.Count - 1);
    if (index >= this.validPlayers.Count)
      return;
    this.PopulateRatingIcon(component, this.validPlayers[index]);
  }

  private void OnValueChanged(int index)
  {
    index = !this.includeGoalkeepers ? index + 1 : index;
    int id = this.validPlayers[index].Id;
    PlayerData playerData = Game.playerData(id);
    TacticsController.GetInstance().AssignInstructionRole(id, index, this.role);
    this.PopulateRatingIcon(this.ratingIcon, playerData);
    if (!((Object) this.roleLabel != (Object) null))
      return;
    this.DrawRoleLabel(playerData);
  }

  private void PopulateRatingIcon(RatingIcon ratingIcon, PlayerData playerData)
  {
    int rating = (int) Attribs.GetAttributesForDisplay(playerData).attrsDisplay[(int) TacticsController.GetAttributeForRole(this.role)];
    ratingIcon.Populate((float) rating);
  }

  private void DrawRoleLabel(PlayerData playerData) => this.roleLabel.text = playerData.Surname;
}
