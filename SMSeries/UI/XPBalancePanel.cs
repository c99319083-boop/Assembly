// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.XPBalancePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class XPBalancePanel : BalancePanel
{
  [SerializeField]
  private bool showRequiredValue;

  protected override void OnEnable()
  {
    base.OnEnable();
    CustomerDataController.OnXPBalanceChanged += new System.Action(((BalancePanel) this).OnBalanceChanged);
    this.OnBalanceChanged();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    CustomerDataController.OnXPBalanceChanged -= new System.Action(((BalancePanel) this).OnBalanceChanged);
  }

  protected override void OnClickPanel()
  {
  }

  protected override void OnBalanceChanged()
  {
    this.SetValues((float) CustomerDataController.Instance.XPBalance);
  }

  protected override void SetTextFormatted(int value)
  {
    if (this.showRequiredValue)
      this.SetText("{0:#,###0}/{1:#,###0}", value, CustomerDataController.Instance.XPRequiredForNextLevel);
    else
      this.SetText("{0:#,###0}", value);
  }
}
