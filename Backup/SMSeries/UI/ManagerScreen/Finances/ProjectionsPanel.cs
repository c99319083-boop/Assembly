// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.ProjectionsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class ProjectionsPanel : MonoBehaviour
{
  [Header("Component References")]
  [SerializeField]
  private TMP_Text header;
  [SerializeField]
  private TMP_Text summary;
  [SerializeField]
  private TMP_Text value;
  [Header("Data")]
  [SerializeField]
  private Color positiveColour = Helpers.HexToColour("74c500");
  [SerializeField]
  private Color negativeColour = Helpers.HexToColour("b24026");

  public void Populate(string season, double total)
  {
    this.header.text = $"{Translation.GetText("projection")} - {season}";
    this.value.text = MonetaryHelpers.GetValueText(total);
    if (total >= 0.0)
    {
      this.value.color = this.positiveColour;
      this.summary.text = Translation.GetText("finance-projections-neg");
      this.summary.color = this.positiveColour;
    }
    else
    {
      this.value.color = this.negativeColour;
      this.summary.text = Translation.GetText("finance-projections-pos");
      this.summary.color = this.negativeColour;
    }
  }
}
