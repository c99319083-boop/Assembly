// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.GeneralScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class GeneralScreen : InstructionsScreen
{
  [Header("Rows")]
  [SerializeField]
  private GeneralRow widthDropdown;
  [SerializeField]
  private GeneralRow mentalityDropdown;
  [SerializeField]
  private GeneralRow tempoDropdown;
  [SerializeField]
  private GeneralRow fidelityDropdown;
  [SerializeField]
  private GeneralRow workRateDropdown;
  [SerializeField]
  private GeneralRow creativityDropdown;

  private void OnEnable()
  {
    this.widthDropdown.Cleanup();
    this.mentalityDropdown.Cleanup();
    this.fidelityDropdown.Cleanup();
    this.workRateDropdown.Cleanup();
    this.creativityDropdown.Cleanup();
    this.tempoDropdown.Cleanup();
    this.PopulateDropdowns();
    this.PopulatePitch();
  }

  private void PopulateDropdowns()
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    this.PopulateDropdown(this.widthDropdown, global::Tactics.widthStyle, (int) inst.width.value - 1);
    this.PopulateDropdown(this.mentalityDropdown, global::Tactics.mentalityStyle, (int) inst.mentality.value - 1);
    this.PopulateDropdown(this.tempoDropdown, global::Tactics.tempoStyle, (int) inst.tempoid.value - 1);
    this.PopulateDropdown(this.fidelityDropdown, global::Tactics.formationFluidityStyle, (int) inst.formationFluidityid.value - 1);
    this.PopulateDropdown(this.workRateDropdown, global::Tactics.workrateStyle, (int) inst.workrateid.value - 1);
    this.PopulateDropdown(this.creativityDropdown, global::Tactics.creativeStyle, (int) inst.creativity.value - 1);
  }

  private void PopulateDropdown(
    GeneralRow row,
    Dictionary<byte, string> options,
    int startingIndex)
  {
    row.Populate(options, startingIndex);
  }
}
