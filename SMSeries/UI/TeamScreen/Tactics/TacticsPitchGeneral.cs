// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.TacticsPitchGeneral
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class TacticsPitchGeneral : TacticsPitch
{
  [SerializeField]
  private Transform width;
  [SerializeField]
  private Transform mentality;

  protected override void OnEnable()
  {
    base.OnEnable();
    GeneralRow.OnOptionChanged += new Action(((TacticsPitch) this).UpdatePitch);
  }

  private void OnDisable()
  {
    GeneralRow.OnOptionChanged -= new Action(((TacticsPitch) this).UpdatePitch);
  }

  protected override void UpdatePitch()
  {
    this.UpdateWidth();
    this.UpdateMentality();
  }

  private void UpdateWidth()
  {
    byte num = this.inst.width.value;
    this.width.Find("Narrow").gameObject.SetActive(num == (byte) 1);
    this.width.Find("Wide").gameObject.SetActive(num == (byte) 3);
  }

  private void UpdateMentality()
  {
    byte num = this.inst.mentality.value;
    this.mentality.Find("VeryDefensive").gameObject.SetActive(num == (byte) 1);
    this.mentality.Find("Defensive").gameObject.SetActive(num == (byte) 2);
    this.mentality.Find("Normal").gameObject.SetActive(num == (byte) 3);
    this.mentality.Find("Attacking").gameObject.SetActive(num == (byte) 4);
    this.mentality.Find("VeryAttacking").gameObject.SetActive(num == (byte) 5);
  }
}
