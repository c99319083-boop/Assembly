// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.AttackScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class AttackScreen : InstructionsScreen
{
  [Header("Rows")]
  [SerializeField]
  private AttackRow passing;
  [SerializeField]
  private AttackRow attacking;
  [SerializeField]
  private AttackRow forwards;
  [SerializeField]
  private AttackRow widePlay;
  [SerializeField]
  private AttackRow buildUpPlay;
  [SerializeField]
  private AttackRow counterAttack;

  private void OnEnable()
  {
    this.passing.Cleanup();
    this.attacking.Cleanup();
    this.forwards.Cleanup();
    this.widePlay.Cleanup();
    this.buildUpPlay.Cleanup();
    this.counterAttack.Cleanup();
    this.PopulateDropdowns();
    this.PopulatePitch();
  }

  private void PopulateDropdowns()
  {
    cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
    this.PopulateDropdown(this.passing, global::Tactics.passingStyles, inst.passingstyleid.value > (byte) 0 ? (int) inst.passingstyleid.value - 1 : (int) inst.passingstyleid.value);
    this.PopulateDropdown(this.attacking, global::Tactics.attackingStyle, inst.attackingstyle.value > (byte) 0 ? (int) inst.attackingstyle.value - 1 : (int) inst.attackingstyle.value);
    this.PopulateDropdown(this.forwards, global::Tactics.forwardsInstruction, inst.attforwards.value > (byte) 0 ? (int) inst.attforwards.value - 1 : (int) inst.attforwards.value);
    this.PopulateDropdown(this.widePlay, global::Tactics.wingersInstruction, inst.attwingers.value > (byte) 0 ? (int) inst.attwingers.value - 1 : (int) inst.attwingers.value);
    this.PopulateDropdown(this.buildUpPlay, global::Tactics.BuildUpPlayStyle, inst.attbuildupplay.value > (byte) 0 ? (int) inst.attbuildupplay.value - 1 : (int) inst.attbuildupplay.value);
    this.PopulateDropdown(this.counterAttack, global::Tactics.CounterAttackStyle, inst.counterattack ? 0 : 1);
  }

  private void PopulateDropdown(AttackRow row, Dictionary<byte, string> options, int startingIndex)
  {
    row.Populate(options, startingIndex);
  }
}
