// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.FlexibleGridLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI;

public class FlexibleGridLayout : LayoutGroup
{
  public FlexibleGridLayout.FitType fitType;
  public int rows;
  public int columns;
  public Vector2 cellSize;
  public Vector2 spacing;
  public bool fitX;
  public bool fitY;

  public override void CalculateLayoutInputHorizontal()
  {
    base.CalculateLayoutInputHorizontal();
    int activeChildCount = this.GetActiveChildCount(this.transform);
    if (this.fitType == FlexibleGridLayout.FitType.Width || this.fitType == FlexibleGridLayout.FitType.Height || this.fitType == FlexibleGridLayout.FitType.Uniform)
    {
      this.fitX = true;
      this.fitY = true;
      float f = Mathf.Sqrt((float) activeChildCount);
      this.rows = Mathf.CeilToInt(f);
      this.columns = Mathf.CeilToInt(f);
    }
    if (this.fitType == FlexibleGridLayout.FitType.Width || this.fitType == FlexibleGridLayout.FitType.FixedColumns)
      this.rows = Mathf.CeilToInt((float) activeChildCount / (float) this.columns);
    if (this.fitType == FlexibleGridLayout.FitType.Height || this.fitType == FlexibleGridLayout.FitType.FixedRows)
      this.columns = Mathf.CeilToInt((float) activeChildCount / (float) this.rows);
    double width = (double) this.rectTransform.rect.width;
    float height = this.rectTransform.rect.height;
    double columns = (double) this.columns;
    float num1 = (float) (width / columns - (double) this.spacing.x / (double) this.columns * (double) (this.columns - 1) - (double) this.padding.left / (double) this.columns - (double) this.padding.right / (double) this.columns);
    float num2 = (float) ((double) height / (double) this.rows - (double) this.spacing.y / (double) this.rows * (double) (this.rows - 1) - (double) this.padding.top / (double) this.rows - (double) this.padding.bottom / (double) this.rows);
    this.cellSize.x = this.fitX ? num1 : this.cellSize.x;
    this.cellSize.y = this.fitY ? num2 : this.cellSize.y;
    for (int index = 0; index < this.rectChildren.Count; ++index)
    {
      int num3 = index / this.columns;
      int num4 = index % this.columns;
      RectTransform rectChild = this.rectChildren[index];
      float pos1 = (float) ((double) this.cellSize.x * (double) num4 + (double) this.spacing.x * (double) num4) + (float) this.padding.left;
      float pos2 = (float) ((double) this.cellSize.y * (double) num3 + (double) this.spacing.y * (double) num3) + (float) this.padding.top;
      this.SetChildAlongAxis(rectChild, 0, pos1, this.cellSize.x);
      this.SetChildAlongAxis(rectChild, 1, pos2, this.cellSize.y);
    }
    this.SetLayoutInputForAxis(100f, (this.cellSize.x + this.spacing.x) * (float) this.columns + (float) this.padding.left, (this.cellSize.x + this.spacing.x) * (float) this.columns + (float) this.padding.left, 0);
    this.SetDirty();
  }

  private int GetActiveChildCount(Transform parent)
  {
    int activeChildCount = 0;
    foreach (Component component in parent)
    {
      if (component.gameObject.activeInHierarchy)
        ++activeChildCount;
    }
    return activeChildCount;
  }

  public override void CalculateLayoutInputVertical()
  {
    this.SetLayoutInputForAxis(100f, (this.cellSize.y + this.spacing.y) * (float) this.rows + (float) this.padding.top, (this.cellSize.y + this.spacing.y) * (float) this.rows + (float) this.padding.top, 1);
  }

  public override void SetLayoutHorizontal()
  {
  }

  public override void SetLayoutVertical()
  {
  }

  public enum FitType
  {
    Uniform,
    Width,
    Height,
    FixedRows,
    FixedColumns,
  }
}
