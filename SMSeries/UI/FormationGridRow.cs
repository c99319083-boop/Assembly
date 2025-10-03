// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FormationGridRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class FormationGridRow : MonoBehaviour
{
  [SerializeField]
  private List<Transform> cells = new List<Transform>();

  public int CellCount => this.cells.Count;

  public void AssignToCell(int cellIndex, Transform child)
  {
    child.SetParent(this.cells[cellIndex]);
    child.transform.localPosition = Vector3.zero;
  }
}
