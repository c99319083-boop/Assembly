// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.TacticsPitchDefence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class TacticsPitchDefence : TacticsPitch
{
  [SerializeField]
  private Transform pressing;
  [SerializeField]
  private Transform backLine;

  protected override void OnEnable()
  {
    base.OnEnable();
    DefenceRow.OnOptionChanged += new Action(((TacticsPitch) this).UpdatePitch);
  }

  private void OnDisable()
  {
    DefenceRow.OnOptionChanged -= new Action(((TacticsPitch) this).UpdatePitch);
  }

  protected override void UpdatePitch()
  {
    this.UpdatePressing();
    this.UpdateBackLine();
  }

  private void UpdatePressing()
  {
    byte num = this.inst.pressingid.value;
    this.pressing.Find("OwnArea").gameObject.SetActive(num == (byte) 1);
    this.pressing.Find("OwnHalf").gameObject.SetActive(num == (byte) 2);
    this.pressing.Find("AllOver").gameObject.SetActive(num == (byte) 3);
  }

  private void UpdateBackLine()
  {
    byte num = this.inst.backline.value;
    this.backLine.Find("Deep").gameObject.SetActive(num == (byte) 1);
    this.backLine.Find("Normal").gameObject.SetActive(num == (byte) 2);
    this.backLine.Find("High").gameObject.SetActive(num == (byte) 3);
  }
}
