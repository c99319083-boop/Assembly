// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.ProjectionsRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class ProjectionsRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text income;
  [SerializeField]
  private TMP_Text expenditure;
  [SerializeField]
  private TMP_Text total;

  public virtual void Populate(double income, double expenditure, double total)
  {
    this.income.text = MonetaryHelpers.GetValueText(income);
    this.expenditure.text = MonetaryHelpers.GetValueText(expenditure);
    this.total.text = MonetaryHelpers.GetValueText(total);
  }
}
