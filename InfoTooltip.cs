// Decompiled with JetBrains decompiler
// Type: InfoTooltip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Button))]
public class InfoTooltip : MonoBehaviour
{
  public InstructionType myType;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
  }

  public virtual void OnClick()
  {
    byte valueToDisplay = this.GetValueToDisplay();
    InfoTooltipDisplay.Instance.OpenTooltip(this.transform.parent.Find("ContentTextGray").GetComponent<TextMeshProUGUI>().text, InstructionDescriptionStrings.GetDescriptionKey(this.myType, valueToDisplay));
  }

  public byte GetValueToDisplay()
  {
    switch (this.myType)
    {
      case InstructionType.Tackle:
        return TacticsController.GetInstance().GetTacticsReference().inst.tacklingstyle.value;
      case InstructionType.Passing:
        return TacticsController.GetInstance().GetTacticsReference().inst.passingstyleid.value;
      case InstructionType.Tempo:
        return TacticsController.GetInstance().GetTacticsReference().inst.tempoid.value;
      case InstructionType.Workrate:
        return TacticsController.GetInstance().GetTacticsReference().inst.workrateid.value;
      case InstructionType.FormationFluidity:
        return TacticsController.GetInstance().GetTacticsReference().inst.formationFluidityid.value;
      case InstructionType.BuildUpPlay:
        return TacticsController.GetInstance().GetTacticsReference().inst.attbuildupplay.value;
      case InstructionType.CounterAttack:
        return TacticsController.GetInstance().GetTacticsReference().inst.counterattack ? (byte) 0 : (byte) 1;
      case InstructionType.TimeWasting:
        return TacticsController.GetInstance().GetTacticsReference().inst.timewasting.value;
      case InstructionType.SweeperKeeper:
        return TacticsController.GetInstance().GetTacticsReference().inst.sweeperKeeper ? (byte) 0 : (byte) 1;
      case InstructionType.Width:
        return TacticsController.GetInstance().GetTacticsReference().inst.width.value;
      case InstructionType.Mentality:
        return TacticsController.GetInstance().GetTacticsReference().inst.mentality.value;
      case InstructionType.AttackingStyle:
        return TacticsController.GetInstance().GetTacticsReference().inst.attackingstyle.value;
      case InstructionType.PressingStyle:
        return TacticsController.GetInstance().GetTacticsReference().inst.pressingid.value;
      case InstructionType.CreativeStyle:
        return TacticsController.GetInstance().GetTacticsReference().inst.creativity.value;
      case InstructionType.Forwards:
        return TacticsController.GetInstance().GetTacticsReference().inst.attforwards.value;
      case InstructionType.Midfielders:
        return TacticsController.GetInstance().GetTacticsReference().inst.attmidfielders.value;
      case InstructionType.Wingers:
        return TacticsController.GetInstance().GetTacticsReference().inst.attwingers.value;
      case InstructionType.Backline:
        return TacticsController.GetInstance().GetTacticsReference().inst.backline.value;
      default:
        return 0;
    }
  }
}
