// Decompiled with JetBrains decompiler
// Type: RendererExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class RendererExtensions
{
  public static void StretchToParent(this RectTransform rectTransform)
  {
    rectTransform.anchorMin = Vector2.zero;
    rectTransform.anchorMax = Vector2.one;
    rectTransform.offsetMin = Vector2.zero;
    rectTransform.offsetMax = Vector2.zero;
  }

  private static int CountCornersVisibleFrom(this RectTransform rectTransform, Camera camera = null)
  {
    Rect rect = new Rect(0.0f, 0.0f, (float) Screen.width, (float) Screen.height);
    Vector3[] fourCornersArray = new Vector3[4];
    rectTransform.GetWorldCorners(fourCornersArray);
    int num = 0;
    for (int index = 0; index < fourCornersArray.Length; ++index)
    {
      Vector3 point = !((Object) camera != (Object) null) ? fourCornersArray[index] : camera.WorldToScreenPoint(fourCornersArray[index]);
      if (rect.Contains(point))
        ++num;
    }
    return num;
  }

  public static bool IsFullyVisibleFrom(
    this RectTransform rectTransform,
    int cornerAmount = 4,
    Camera camera = null)
  {
    return rectTransform.CountCornersVisibleFrom(camera) >= cornerAmount;
  }

  public static bool IsVisibleFrom(this RectTransform rectTransform, Camera camera = null)
  {
    return rectTransform.CountCornersVisibleFrom(camera) > 0;
  }
}
