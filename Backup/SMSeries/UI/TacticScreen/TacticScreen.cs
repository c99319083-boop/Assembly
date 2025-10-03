// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TacticScreen.TacticScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TacticScreen;

public class TacticScreen : ScreenBase
{
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private Toggle tacticsToggle;
  [SerializeField]
  private Toggle formationToggle;
  [SerializeField]
  private Toggle instructionsToggle;
  [SerializeField]
  private Toggle playerRolesToggle;
  [SerializeField]
  private Toggle saveTacticsToggle;

  private void Awake()
  {
    this.toggleGroup = this.tacticsToggle.group;
    this.formationToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleFormationSelect));
    this.instructionsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleInstructions));
    this.playerRolesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleTeamRoles));
    this.saveTacticsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSaveFormation));
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 14 && screenID != 60)
      return;
    this.SelectToggle(this.tacticsToggle);
  }

  private void OnToggleFormationSelect(bool enable)
  {
    if (!enable)
      return;
    ModalController.Instance().ShowFormationSelectModal();
  }

  private void OnToggleInstructions(bool enable)
  {
    if (!enable)
      return;
    ModalController.Instance().ShowTeamInstructionsModal();
  }

  private void OnToggleTeamRoles(bool enable)
  {
    if (!enable)
      return;
    ModalController.Instance().ShowTeamRolesSelectModal();
  }

  private void OnToggleSaveFormation(bool enable)
  {
    if (!enable)
      return;
    ModalController.Instance().ShowSaveFormationModal();
  }
}
