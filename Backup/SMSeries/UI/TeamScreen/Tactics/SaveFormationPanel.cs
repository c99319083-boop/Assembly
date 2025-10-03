// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.SaveFormationPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class SaveFormationPanel : MonoBehaviour
{
  [SerializeField]
  private Button loadButton;
  [SerializeField]
  private Button saveButton;
  [SerializeField]
  private Button closeButton;
  [SerializeField]
  private Toggle customTacticsSlot1;
  [SerializeField]
  private Toggle customTacticsSlot2;
  [SerializeField]
  private Toggle customTacticsSlot3;
  [SerializeField]
  private Transform instructionsParent;
  [SerializeField]
  private Transform formationBlobParent;
  [SerializeField]
  private TMP_Text customFormationName;
  private int customFormationIDSelected;

  public void InitSaveFormationPanel()
  {
    this.closeButton.onClick.AddListener((UnityAction) (() => this.gameObject.SetActive(false)));
    this.customTacticsSlot1.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.UpdateSaveFormationBtns(29)));
    this.customTacticsSlot2.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.UpdateSaveFormationBtns(30)));
    this.customTacticsSlot3.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.UpdateSaveFormationBtns(31 /*0x1F*/)));
    this.saveButton.onClick.AddListener((UnityAction) (() =>
    {
      Game.instance.ManagedClubProfile.SaveCustomFormation(this.customFormationIDSelected);
      this.customTacticsSlot1.onValueChanged.Invoke(this.customTacticsSlot1.enabled);
    }));
    this.loadButton.gameObject.SetActive(false);
    this.loadButton.onClick.AddListener((UnityAction) (() => this.LoadCustomFormation(this.customFormationIDSelected)));
  }

  private void LoadCustomFormation(int formationID)
  {
    TacticsController.GetInstance().GetTacticsReference().inst.copy(Game.instance.ManagedClubProfile.CustomFormations[formationID].Instructions);
    TacticsController.GetInstance().SetFormationID(formationID);
  }

  private void UpdateSaveFormationBtns(int formationIDAssigned)
  {
    this.customFormationIDSelected = formationIDAssigned;
    this.customTacticsSlot1.enabled = this.customFormationIDSelected != 29;
    this.customTacticsSlot2.enabled = this.customFormationIDSelected != 30;
    this.customTacticsSlot3.enabled = this.customFormationIDSelected != 31 /*0x1F*/;
    this.customFormationName.text = FormationData.Formations[this.customFormationIDSelected].Name;
    if (!global::UI.GetInstance().instantMatchMode && Game.instance.ManagedClubProfile.CustomFormations.ContainsKey(formationIDAssigned))
    {
      this.loadButton.gameObject.SetActive(true);
      this.DrawSaveFormationPlayers(formationIDAssigned, true);
      this.DrawSavedInstructions(Game.instance.ManagedClubProfile.CustomFormations[formationIDAssigned].Instructions);
    }
    else
    {
      this.loadButton.gameObject.SetActive(false);
      this.DrawSaveFormationPlayers((int) TacticsController.GetInstance().GetTacticsReference().inst.formationid);
      this.DrawSavedInstructions(TacticsController.GetInstance().GetTacticsReference().inst);
    }
  }

  private void DrawSaveFormationPlayers(int formationID, bool savedFormation = false)
  {
    float num1 = this.formationBlobParent.GetComponent<RectTransform>().rect.height / 7f;
    float num2 = this.formationBlobParent.GetComponent<RectTransform>().rect.width / 9f;
    float num3 = num2 / 2f;
    Color color = savedFormation ? Color.white : new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, 0.3f);
    Formation formation = FormationData.Formations[formationID];
    for (int index = 0; index < this.formationBlobParent.childCount; ++index)
    {
      ME.Data.FormationPosData formationPosData = formation.PosData[index];
      int num4 = TacticsController.SwitchPosXFormationData(formationPosData.pos[0]);
      float po = (float) formationPosData.pos[1];
      if (index > 0)
        po -= 0.5f;
      RectTransform component = this.formationBlobParent.GetChild(index).GetComponent<RectTransform>();
      component.anchorMin = new Vector2(0.0f, 0.5f);
      component.anchorMax = new Vector2(0.0f, 0.5f);
      component.anchoredPosition = new Vector2(num2 * po + num3, num1 * (float) num4);
      component.GetComponent<Image>().color = color;
    }
  }

  public void DrawSavedInstructions(cTactics.Instructions instructions)
  {
    this.instructionsParent.Find("Width/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.widthStyle[instructions.width.value]);
    this.instructionsParent.Find("Mentality/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.mentalityStyle[instructions.mentality.value]);
    this.instructionsParent.Find("Tempo/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.tempoStyle[instructions.tempoid.value]);
    this.instructionsParent.Find("Creativity/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.creativeStyle[instructions.creativity.value]);
    this.instructionsParent.Find("PassingStyle/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.passingStyles[instructions.passingstyleid.value]);
    this.instructionsParent.Find("AttStyle/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.attackingStyle[instructions.attackingstyle.value]);
    this.instructionsParent.Find("Forwards/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.forwardsInstruction[instructions.attforwards.value]);
    this.instructionsParent.Find("Wingers/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.wingersInstruction[instructions.attwingers.value]);
    this.instructionsParent.Find("Pressing/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.pressingStyle[instructions.pressingid.value]);
    this.instructionsParent.Find("TacklingStyle/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.tacklingStyles[instructions.tacklingstyle.value]);
    this.instructionsParent.Find("Backline/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.backLineStyle[instructions.backline.value]);
    this.instructionsParent.Find("FormationFluidity/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.formationFluidityStyle[instructions.formationFluidityid.value]);
    this.instructionsParent.Find("WorkRate/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.workrateStyle[instructions.workrateid.value]);
    this.instructionsParent.Find("BuildUpPlay/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.BuildUpPlayStyle[instructions.attbuildupplay.value]);
    this.instructionsParent.Find("CounterAttack/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.CounterAttackStyle[(byte) 2]);
    this.instructionsParent.Find("SweeperKeeper/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.SweeperKeeper[instructions.sweeperKeeper ? (byte) 1 : (byte) 2]);
    this.instructionsParent.Find("TimeWasting/Value").GetComponent<TMP_Text>().text = Translation.GetText(global::Tactics.TimeWasting[instructions.timewasting.value]);
  }
}
