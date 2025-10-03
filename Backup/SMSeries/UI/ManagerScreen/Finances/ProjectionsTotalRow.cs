// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.ProjectionsTotalRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class ProjectionsTotalRow : ProjectionsRow
{
  [Header("Data")]
  [SerializeField]
  private Image rowImage;
  [SerializeField]
  private Color positiveColour = Helpers.HexToColour("74c500");
  [SerializeField]
  private Color negativeColour = Helpers.HexToColour("b24026");

  public override void Populate(double income, double expenditure, double total)
  {
    base.Populate(income, expenditure, total);
    this.rowImage.color = total > 0.0 ? this.positiveColour : this.negativeColour;
  }
}
