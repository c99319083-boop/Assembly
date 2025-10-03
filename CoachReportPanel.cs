// Decompiled with JetBrains decompiler
// Type: CoachReportPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class CoachReportPanel : MonoBehaviour
{
  [SerializeField]
  private Transform positiveHelperRow;
  [SerializeField]
  private Transform negativeHelperRow;

  public void Populate(List<CoachReportDataEntry> reportData)
  {
    for (int index = 0; index < reportData.Count; ++index)
      (!reportData[index].IsPositive ? (Component) Object.Instantiate<Transform>(this.negativeHelperRow, this.negativeHelperRow.parent) : (Component) Object.Instantiate<Transform>(this.positiveHelperRow, this.positiveHelperRow.parent)).GetComponentInChildren<TMP_Text>().SetText(reportData[index].Text);
    this.positiveHelperRow.gameObject.SetActive(false);
    this.negativeHelperRow.gameObject.SetActive(false);
  }
}
