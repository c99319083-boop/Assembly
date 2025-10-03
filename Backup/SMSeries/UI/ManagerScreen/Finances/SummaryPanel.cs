// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.SummaryPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class SummaryPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text summary;
  [SerializeField]
  private TMP_Text value;

  public void Populate(double seasonAmount)
  {
    this.value.text = MonetaryHelpers.GetValueText(seasonAmount);
    if (seasonAmount >= 0.0)
    {
      this.value.color = Helpers.HexToColour("74c500");
      this.summary.text = Translation.GetText("finance-summary-pos-season");
      this.summary.color = Helpers.HexToColour("74c500");
    }
    else
    {
      this.value.color = Helpers.HexToColour("b24026");
      this.summary.text = Translation.GetText("finance-summary-neg-season");
      this.summary.color = Helpers.HexToColour("b24026");
    }
  }
}
