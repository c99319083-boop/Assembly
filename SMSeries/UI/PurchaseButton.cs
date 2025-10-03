// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PurchaseButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PurchaseButton : Button
{
  [SerializeField]
  private TMP_Text costText;

  public void Populate(int cost) => this.costText.SetText("{0}", (float) cost);

  public void Populate(string text) => this.costText.SetText(text);
}
