// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.DefenceScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class DefenceScreen : InstructionsScreen
{
  [Header("Rows")]
  [SerializeField]
  private DefenceRow pressing;
  [SerializeField]
  private DefenceRow tacklingStyle;
  [SerializeField]
  private DefenceRow backLine;
  [SerializeField]
  private DefenceRow sweeperKeeper;
  [SerializeField]
  private DefenceRow timeWasting;

  private void OnEnable()
  {
    this.pressing.Cleanup();
    this.tacklingStyle.Cleanup();
    this.backLine.Cleanup();
    this.sweeperKeeper.Cleanup();
    this.timeWasting.Cleanup();
    this.PopulateDropdowns();
    this.PopulatePitch();
  }

  private void PopulateDropdowns()
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    this.PopulateDropdown(this.pressing, global::Tactics.pressingStyle, (int) inst.pressingid.value - 1);
    this.PopulateDropdown(this.tacklingStyle, global::Tactics.tacklingStyles, (int) inst.tacklingstyle.value - 3);
    this.PopulateDropdown(this.backLine, global::Tactics.backLineStyle, (int) inst.backline.value - 1);
    this.PopulateDropdown(this.sweeperKeeper, global::Tactics.SweeperKeeper, inst.sweeperKeeper ? 0 : 1);
    this.PopulateDropdown(this.timeWasting, global::Tactics.TimeWasting, (int) inst.timewasting.value - 1);
  }

  private void PopulateDropdown(
    DefenceRow row,
    Dictionary<byte, string> options,
    int startingIndex)
  {
    row.Populate(options, startingIndex);
  }
}
