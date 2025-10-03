// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.GeneralRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class GeneralRow : InstructionsRow
{
  public static System.Action OnOptionChanged;
  [SerializeField]
  private GeneralRow.GeneralOption option;

  protected override void OptionChanged()
  {
    System.Action onOptionChanged = GeneralRow.OnOptionChanged;
    if (onOptionChanged == null)
      return;
    onOptionChanged();
  }

  protected override void UpdateTacticsValue(byte value)
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    switch (this.option)
    {
      case GeneralRow.GeneralOption.Width:
        inst.width.value = value;
        break;
      case GeneralRow.GeneralOption.Mentality:
        inst.mentality.value = value;
        break;
      case GeneralRow.GeneralOption.Tempo:
        inst.tempoid.value = value;
        break;
      case GeneralRow.GeneralOption.FormationFluidity:
        inst.formationFluidityid.value = value;
        break;
      case GeneralRow.GeneralOption.WorkRate:
        inst.workrateid.value = value;
        break;
      case GeneralRow.GeneralOption.Creativity:
        inst.creativity.value = value;
        break;
    }
  }

  protected override int GetTacticsValue(int value)
  {
    int tacticsValue;
    switch (this.option)
    {
      case GeneralRow.GeneralOption.Width:
        int num1;
        switch (value)
        {
          case 1:
            num1 = 2;
            break;
          case 2:
            num1 = 3;
            break;
          default:
            num1 = 1;
            break;
        }
        tacticsValue = num1;
        break;
      case GeneralRow.GeneralOption.Mentality:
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
      case GeneralRow.GeneralOption.Tempo:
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
      case GeneralRow.GeneralOption.FormationFluidity:
        int num4;
        switch (value)
        {
          case 1:
            num4 = 2;
            break;
          case 2:
            num4 = 3;
            break;
          default:
            num4 = 1;
            break;
        }
        tacticsValue = num4;
        break;
      case GeneralRow.GeneralOption.WorkRate:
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
      case GeneralRow.GeneralOption.Creativity:
        int num6;
        switch (value)
        {
          case 1:
            num6 = 2;
            break;
          case 2:
            num6 = 3;
            break;
          default:
            num6 = 1;
            break;
        }
        tacticsValue = num6;
        break;
      default:
        tacticsValue = this.dropdown.value;
        break;
    }
    return tacticsValue;
  }

  internal enum GeneralOption
  {
    Width,
    Mentality,
    Tempo,
    FormationFluidity,
    WorkRate,
    Creativity,
  }
}
