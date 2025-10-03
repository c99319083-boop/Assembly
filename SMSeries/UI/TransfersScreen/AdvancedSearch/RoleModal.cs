// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.RoleModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class RoleModal : MonoBehaviour
{
  public Action<int> OnRoleSelected;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private int selectedRole;

  public void Populate(int previouslySelectedRoleID = -1, bool goalkeeperRolesOnly = false)
  {
    this.selectedRole = previouslySelectedRoleID;
    this.DrawOptions(goalkeeperRolesOnly ? Constants.GetGoalkeeperPlayerDescriptions() : Constants.GetOutfieldPlayerDescriptions());
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void DrawOptions(byte[] roles)
  {
    this.DrawAnyOption();
    for (int index = 0; index < roles.Length; ++index)
      this.DrawOption((int) roles[index]);
    this.helperRow.gameObject.SetActive(false);
  }

  private void DrawAnyOption()
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.GetComponentInChildren<TMP_Text>().SetText(Translation.GetText("any"));
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.selectedRole = 0;
    }));
  }

  private void DrawOption(int roleID)
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.GetComponentInChildren<TMP_Text>().SetText(Helpers.GetPlayerDescriptionString(roleID));
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.selectedRole = roleID;
    }));
    if (roleID != this.selectedRole)
      return;
    toggle.isOn = true;
    toggle.onValueChanged?.Invoke(true);
  }

  private void OnClickConfirm()
  {
    Action<int> onRoleSelected = this.OnRoleSelected;
    if (onRoleSelected != null)
      onRoleSelected(this.selectedRole);
    ModalController.Instance().CloseModal();
  }
}
