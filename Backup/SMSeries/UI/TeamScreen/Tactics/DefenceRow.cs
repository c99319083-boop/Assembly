// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.DefenceRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class DefenceRow : InstructionsRow
{
  public static System.Action OnOptionChanged;
  [SerializeField]
  private DefenceRow.DefenceOption option;

  public override void Populate(Dictionary<byte, string> options, int startingIndex)
  {
    base.Populate(options, startingIndex);
  }

  protected override void OptionChanged()
  {
    System.Action onOptionChanged = DefenceRow.OnOptionChanged;
    if (onOptionChanged == null)
      return;
    onOptionChanged();
  }

  protected override void UpdateTacticsValue(byte value)
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    switch (this.option)
    {
      case DefenceRow.DefenceOption.Pressing:
        inst.pressingid.value = value;
        break;
      case DefenceRow.DefenceOption.TacklingStyle:
        inst.tacklingstyle.value = value;
        break;
      case DefenceRow.DefenceOption.BackLine:
        inst.backline.value = value;
        break;
      case DefenceRow.DefenceOption.SweeperKeeper:
        inst.sweeperKeeper = value == (byte) 0;
        break;
      case DefenceRow.DefenceOption.TimeWasting:
        inst.timewasting.value = value;
        break;
    }
  }

  protected override int GetTacticsValue(int value)
  {
    int tacticsValue;
    switch (this.option)
    {
      case DefenceRow.DefenceOption.Pressing:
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
      case DefenceRow.DefenceOption.TacklingStyle:
        int num2;
        switch (value)
        {
          case 1:
            num2 = 4;
            break;
          case 2:
            num2 = 5;
            break;
          default:
            num2 = 3;
            break;
        }
        tacticsValue = num2;
        break;
      case DefenceRow.DefenceOption.BackLine:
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
      case DefenceRow.DefenceOption.TimeWasting:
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
      default:
        tacticsValue = this.dropdown.value;
        break;
    }
    return tacticsValue;
  }

  internal enum DefenceOption
  {
    Pressing,
    TacklingStyle,
    BackLine,
    SweeperKeeper,
    TimeWasting,
  }
}
