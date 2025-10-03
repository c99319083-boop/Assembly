// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.TacticsPitchAttack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class TacticsPitchAttack : TacticsPitch
{
  [SerializeField]
  private Transform passingStyle;
  [SerializeField]
  private Transform attackingStyle;
  [SerializeField]
  private Transform forwards;
  [SerializeField]
  private Transform wingers;

  protected override void OnEnable()
  {
    base.OnEnable();
    AttackRow.OnOptionChanged += new Action(((TacticsPitch) this).UpdatePitch);
  }

  private void OnDisable()
  {
    AttackRow.OnOptionChanged -= new Action(((TacticsPitch) this).UpdatePitch);
  }

  protected override void UpdatePitch()
  {
    this.UpdatePassingStyle();
    this.UpdateAttackingStyle();
    this.UpdateForwards();
    this.UpdateWingers();
  }

  private void UpdatePassingStyle()
  {
    byte num = this.inst.passingstyleid.value;
    bool flag = num == (byte) 2;
    this.passingStyle.Find("Short").gameObject.SetActive(flag || num == (byte) 1);
    this.passingStyle.Find("Mixed").gameObject.SetActive(false);
    this.passingStyle.Find("Direct").gameObject.SetActive(flag || num == (byte) 3);
    this.passingStyle.Find("LongBall").gameObject.SetActive(flag || num == (byte) 4);
  }

  private void UpdateAttackingStyle()
  {
    byte num = this.inst.attackingstyle.value;
    bool flag = num == (byte) 2;
    this.attackingStyle.Find("Left").gameObject.SetActive(flag || num == (byte) 3);
    this.attackingStyle.Find("Right").gameObject.SetActive(flag || num == (byte) 4);
    this.attackingStyle.Find("Middle").gameObject.SetActive(num == (byte) 5 || num == (byte) 1);
    this.attackingStyle.Find("Both").gameObject.SetActive(num == (byte) 1);
    this.attackingStyle.Find("Mixed").gameObject.SetActive(num == (byte) 1);
  }

  private void UpdateForwards()
  {
    byte num = this.inst.attforwards.value;
    this.forwards.Find("WorkBallsIntoBox").gameObject.SetActive(num == (byte) 2);
    this.forwards.Find("ShootOnSight").gameObject.SetActive(num == (byte) 3);
  }

  private void UpdateWingers()
  {
    byte num = this.inst.attwingers.value;
    this.wingers.Find("EarlyCrosses").gameObject.SetActive(num == (byte) 3);
    this.wingers.Find("Overlappinigruns").gameObject.SetActive(num == (byte) 2);
    this.wingers.Find("WorkBallsIntoBox").gameObject.SetActive(num == (byte) 4);
  }
}
