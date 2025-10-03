// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ColourSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

[RequireComponent(typeof (Image))]
[RequireComponent(typeof (EventTrigger))]
public class ColourSelector : MonoBehaviour
{
  public Action<Color> onColourSelected;
  [SerializeField]
  private Image chartImage;
  [SerializeField]
  private Texture2D colourChart;
  private RectTransform rectTransform;
  private RectTransform cursor;
  private Image cursorColour;

  private void Awake()
  {
    this.rectTransform = this.GetComponent<RectTransform>();
    this.cursor = this.transform.Find("Cursor").GetComponent<RectTransform>();
    this.cursorColour = this.cursor.transform.Find("CursorColour").GetComponent<Image>();
  }

  public void SetChartImage(Sprite sprite)
  {
    this.chartImage.sprite = sprite;
    this.colourChart = sprite.texture;
  }

  public void OnColourSelected(BaseEventData data)
  {
    PointerEventData pointerEventData = data as PointerEventData;
    this.cursor.position = new Vector3(pointerEventData.position.x, pointerEventData.position.y, 1f);
    Color pixel = this.colourChart.GetPixel((int) ((float) this.colourChart.width / this.rectTransform.rect.width * this.cursor.anchoredPosition.x), (int) ((float) this.colourChart.height / this.rectTransform.rect.height * this.cursor.anchoredPosition.y));
    this.cursorColour.color = pixel;
    Action<Color> onColourSelected = this.onColourSelected;
    if (onColourSelected == null)
      return;
    onColourSelected(pixel);
  }
}
