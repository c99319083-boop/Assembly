// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.AttackRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class AttackRow : InstructionsRow
{
  public static System.Action OnOptionChanged;
  [SerializeField]
  private AttackRow.AttackOption option;

  protected override void OptionChanged()
  {
    System.Action onOptionChanged = AttackRow.OnOptionChanged;
    if (onOptionChanged == null)
      return;
    onOptionChanged();
  }

  protected override void UpdateTacticsValue(byte value)
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    switch (this.option)
    {
      case AttackRow.AttackOption.PassingStyle:
        inst.passingstyleid.value = value;
        break;
      case AttackRow.AttackOption.AttackingStyle:
        inst.attackingstyle.value = value;
        break;
      case AttackRow.AttackOption.Forwards:
        inst.attforwards.value = value;
        break;
      case AttackRow.AttackOption.WidePlay:
        inst.attwingers.value = value;
        break;
      case AttackRow.AttackOption.BuildUpPlay:
        inst.attbuildupplay.value = value;
        break;
      case AttackRow.AttackOption.CounterAttack:
        inst.counterattack = value == (byte) 1;
        break;
    }
  }

  protected override int GetTacticsValue(int value)
  {
    int tacticsValue;
    switch (this.option)
    {
      case AttackRow.AttackOption.PassingStyle:
        int num1;
        switch (value)
        {
          case 1:
            num1 = 2;
            break;
          case 2:
            num1 = 3;
            break;
          case 3:
            num1 = 4;
            break;
          default:
            num1 = 1;
            break;
        }
        tacticsValue = num1;
        break;
      case AttackRow.AttackOption.AttackingStyle:
        int num2;
        switch (value)
        {
          case 1:
            num2 = 2;
            break;
          case 2:
            num2 = 3;
            break;
          case 3:
            num2 = 4;
            break;
          case 4:
            num2 = 5;
            break;
          default:
            num2 = 1;
            break;
        }
        tacticsValue = num2;
        break;
      case AttackRow.AttackOption.Forwards:
        int num3;
        switch (value)
        {
          case 1:
            num3 = 2;
            break;
          case 2:
            num3 = 3;
            break;
          default:
            num3 = 1;
            break;
        }
        tacticsValue = num3;
        break;
      case AttackRow.AttackOption.WidePlay:
        int num4;
        switch (value)
        {
          case 1:
            num4 = 2;
            break;
          case 2:
            num4 = 3;
            break;
          case 3:
            num4 = 4;
            break;
          default:
            num4 = 1;
            break;
        }
        tacticsValue = num4;
        break;
      case AttackRow.AttackOption.BuildUpPlay:
        int num5;
        switch (value)
        {
          case 1:
            num5 = 2;
            break;
          case 2:
            num5 = 3;
            break;
          default:
            num5 = 1;
            break;
        }
        tacticsValue = num5;
        break;
      case AttackRow.AttackOption.CounterAttack:
        tacticsValue = value != 1 ? 1 : 2;
        break;
      default:
        tacticsValue = this.dropdown.value;
        break;
    }
    return tacticsValue;
  }

  internal enum AttackOption
  {
    PassingStyle,
    AttackingStyle,
    Forwards,
    WidePlay,
    BuildUpPlay,
    CounterAttack,
  }
}
