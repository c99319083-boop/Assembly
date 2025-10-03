// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FormationGrid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class FormationGrid : MonoBehaviour
{
  [SerializeField]
  private List<FormationGridRow> rows;
  [SerializeField]
  private List<Transform> players;
  [SerializeField]
  private bool verticalDisplay;
  [SerializeField]
  private FormationGrid.Orientation orientation;
  private int columnCount;
  private int middleRowIndex;
  private int middleColumnIndex;

  public List<Transform> Players => this.players;

  public void Populate(Formation formation)
  {
    if (this.verticalDisplay)
      this.GetVerticalDisplayModifiers();
    for (int index = 0; index < 11; ++index)
    {
      int[] pos = this.ChangeOrientation(formation.PosData[index], this.orientation).pos;
      this.AssignPosition(this.players[index], pos);
    }
  }

  private void GetVerticalDisplayModifiers()
  {
    this.columnCount = this.rows[0].CellCount;
    this.middleRowIndex = (this.rows.Count - 1) / 2;
    this.middleColumnIndex = (this.columnCount - 1) / 2;
  }

  private void AssignPosition(Transform child, int[] positionCoordinates)
  {
    if (this.verticalDisplay)
      this.rows[positionCoordinates[1]].AssignToCell(Mathf.Clamp(this.middleColumnIndex - (positionCoordinates[0] - this.middleRowIndex) - 1, 0, this.columnCount - 1), child);
    else
      this.rows[positionCoordinates[0]].AssignToCell(positionCoordinates[1], child);
  }

  private ME.Data.FormationPosData ChangeOrientation(
    ME.Data.FormationPosData formationData,
    FormationGrid.Orientation orientation)
  {
    ME.Data.FormationPosData formationPosData;
    switch (orientation)
    {
      case FormationGrid.Orientation.LeftToRight:
      case FormationGrid.Orientation.BottomToTop:
        formationPosData = formationData;
        break;
      case FormationGrid.Orientation.RightToLeft:
      case FormationGrid.Orientation.TopToBottom:
        formationPosData = formationData.ConvertRightToLeft();
        break;
      default:
        formationPosData = formationData;
        break;
    }
    return formationPosData;
  }

  public enum Orientation
  {
    LeftToRight,
    RightToLeft,
    BottomToTop,
    TopToBottom,
  }
}
