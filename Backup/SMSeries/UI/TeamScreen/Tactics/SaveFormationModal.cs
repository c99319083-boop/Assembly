// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.SaveFormationModal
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
namespace SMSeries.UI.TeamScreen.Tactics;

public class SaveFormationModal : MonoBehaviour
{
  private const float EmptySaveSlotAlpha = 0.3f;
  [Header("Toggles")]
  [SerializeField]
  private Toggle customTacticsSlot1;
  [SerializeField]
  private Toggle customTacticsSlot2;
  [SerializeField]
  private Toggle customTacticsSlot3;
  [Header("Formation Grid")]
  [SerializeField]
  private FormationGrid formationGrid;
  [SerializeField]
  private CanvasGroup formationCanvasGroup;
  [SerializeField]
  private TMP_Text customFormationName;
  [Header("Formation Descriptions")]
  [SerializeField]
  private TMP_Text width;
  [SerializeField]
  private TMP_Text mentality;
  [SerializeField]
  private TMP_Text tempo;
  [SerializeField]
  private TMP_Text creativity;
  [SerializeField]
  private TMP_Text passingStyle;
  [SerializeField]
  private TMP_Text attackingStyle;
  [SerializeField]
  private TMP_Text forwards;
  [SerializeField]
  private TMP_Text wingers;
  [SerializeField]
  private TMP_Text pressing;
  [SerializeField]
  private TMP_Text tacklingStyle;
  [SerializeField]
  private TMP_Text backLine;
  [Header("Buttons")]
  [SerializeField]
  private Button loadButton;
  [SerializeField]
  private Button saveButton;
  private int customFormationIDSelected;

  private void Awake()
  {
    this.customTacticsSlot1.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.OnSelectCustomFormation(29);
    }));
    this.customTacticsSlot2.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.OnSelectCustomFormation(30);
    }));
    this.customTacticsSlot3.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.OnSelectCustomFormation(31 /*0x1F*/);
    }));
    this.OnSelectCustomFormation(29);
    this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSaveButton));
    this.loadButton.onClick.AddListener(new UnityAction(this.OnClickLoadButton));
  }

  private void OnClickSaveButton()
  {
    Game.instance.ManagedClubProfile.SaveCustomFormation(this.customFormationIDSelected);
    this.OnSelectCustomFormation(this.customFormationIDSelected);
    TacticsScreen.Instance.OnCustomFormationSave(this.customFormationIDSelected);
  }

  private void OnClickLoadButton() => this.LoadCustomFormation(this.customFormationIDSelected);

  private void LoadCustomFormation(int formationID)
  {
    TacticsController.GetInstance().GetTacticsReference().inst.copy(Game.instance.ManagedClubProfile.CustomFormations[formationID].Instructions);
    TacticsController.GetInstance().SetFormationID(formationID);
  }

  private void OnSelectCustomFormation(int formationID)
  {
    this.customFormationIDSelected = formationID;
    this.customFormationName.text = FormationData.Formations[this.customFormationIDSelected].Name;
    bool flag = !global::UI.GetInstance().instantMatchMode && Game.instance.ManagedClubProfile.CustomFormations.ContainsKey(formationID);
    if (flag)
    {
      this.formationGrid.Populate(FormationData.Formations[formationID]);
      this.DrawSavedInstructions(Game.instance.ManagedClubProfile.CustomFormations[formationID].Instructions);
    }
    else
    {
      this.formationGrid.Populate(FormationData.Formations[(int) TacticsController.GetInstance().GetTacticsReference().inst.formationid]);
      this.DrawSavedInstructions(TacticsController.GetInstance().GetTacticsReference().inst);
    }
    this.loadButton.gameObject.SetActive(flag);
    this.formationCanvasGroup.alpha = flag ? 1f : 0.3f;
  }

  private void DrawSavedInstructions(cTactics.Instructions instructions)
  {
    this.SetInstruction(this.width, global::Tactics.widthStyle, instructions.width.value);
    this.SetInstruction(this.mentality, global::Tactics.mentalityStyle, instructions.mentality.value);
    this.SetInstruction(this.tempo, global::Tactics.tempoStyle, instructions.tempoid.value);
    this.SetInstruction(this.creativity, global::Tactics.creativeStyle, instructions.creativity.value);
    this.SetInstruction(this.passingStyle, global::Tactics.passingStyles, instructions.passingstyleid.value);
    this.SetInstruction(this.attackingStyle, global::Tactics.attackingStyle, instructions.attackingstyle.value);
    this.SetInstruction(this.forwards, global::Tactics.forwardsInstruction, instructions.attforwards.value);
    this.SetInstruction(this.wingers, global::Tactics.wingersInstruction, instructions.attwingers.value);
    this.SetInstruction(this.pressing, global::Tactics.pressingStyle, instructions.pressingid.value);
    this.SetInstruction(this.tacklingStyle, global::Tactics.tacklingStyles, instructions.tacklingstyle.value);
    this.SetInstruction(this.backLine, global::Tactics.backLineStyle, instructions.backline.value);
  }

  private void SetInstruction(TMP_Text label, Dictionary<byte, string> data, byte key)
  {
    string key1;
    if (data.TryGetValue(key, out key1))
      label.SetText(Translation.GetText(key1));
    else
      label.SetText("-");
  }
}
