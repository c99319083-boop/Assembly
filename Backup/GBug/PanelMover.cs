// Decompiled with JetBrains decompiler
// Type: GBug.PanelMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace GBug;

public class PanelMover : MonoBehaviour, IDragHandler, IEventSystemHandler
{
  private Canvas canvas;
  [SerializeField]
  private RectTransform rectTransform;

  private Canvas Canvas
  {
    get
    {
      if ((Object) this.canvas == (Object) null)
        this.canvas = Object.FindObjectOfType<DebugToolController>().DebugCanvasParent;
      return this.canvas;
    }
  }

  public void OnDrag(PointerEventData eventData)
  {
    Vector2 vector2_1 = this.rectTransform.anchoredPosition + eventData.delta / this.Canvas.scaleFactor;
    Vector2 vector2_2 = this.Canvas.GetComponent<RectTransform>().sizeDelta * 0.95f;
    Vector2 sizeDelta = this.rectTransform.sizeDelta;
    float min1 = (float) ((double) sizeDelta.x / 2.0 - (double) vector2_2.x / 2.0);
    float max1 = (float) ((double) vector2_2.x / 2.0 - (double) sizeDelta.x / 2.0);
    float min2 = (float) ((double) sizeDelta.y / 2.0 - (double) vector2_2.y / 2.0);
    float max2 = (float) ((double) vector2_2.y / 2.0 - (double) sizeDelta.y / 2.0);
    vector2_1.x = Mathf.Clamp(vector2_1.x, min1, max1);
    vector2_1.y = Mathf.Clamp(vector2_1.y, min2, max2);
    this.rectTransform.anchoredPosition = vector2_1;
  }
}
