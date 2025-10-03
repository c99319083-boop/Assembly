// Decompiled with JetBrains decompiler
// Type: RectUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class RectUtil
{
  public static bool MouseClickHit(RectTransform hitTarget, Camera cam)
  {
    Vector2 size = Vector2.Scale(hitTarget.rect.size, (Vector2) hitTarget.lossyScale);
    return new Rect((Vector2) hitTarget.position - size * 0.5f, size).Contains((Vector2) Vector3.Scale(Input.mousePosition, hitTarget.root.localScale));
  }

  public static Rect GetScreenCoordinatesOfCorners(RectTransform uiElement)
  {
    Vector3[] fourCornersArray = new Vector3[4];
    uiElement.GetWorldCorners(fourCornersArray);
    return new Rect(fourCornersArray[0].x, fourCornersArray[0].y, fourCornersArray[2].x - fourCornersArray[0].x, fourCornersArray[2].y - fourCornersArray[0].y);
  }
}
