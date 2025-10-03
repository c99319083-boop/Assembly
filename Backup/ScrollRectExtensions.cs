// Decompiled with JetBrains decompiler
// Type: ScrollRectExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public static class ScrollRectExtensions
{
  public static Vector2 GetSnapToPositionToBringChildIntoView(
    this ScrollRect instance,
    RectTransform child)
  {
    Canvas.ForceUpdateCanvases();
    Vector2 localPosition1 = (Vector2) instance.viewport.localPosition;
    Vector2 localPosition2 = (Vector2) child.localPosition;
    return new Vector2(0.0f - localPosition1.x, (float) (0.0 - ((double) localPosition1.y + (double) localPosition2.y)));
  }
}
