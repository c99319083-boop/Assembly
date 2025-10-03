// Decompiled with JetBrains decompiler
// Type: GBug.PanelResizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace GBug;

public class PanelResizer : 
  MonoBehaviour,
  IDragHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IEndDragHandler
{
  public Action OnBeginResize;
  public Action OnFinishResize;
  [SerializeField]
  [Range(10f, 2000f)]
  private float minWidth;
  [SerializeField]
  [Range(10f, 2000f)]
  private float minHeight;
  [SerializeField]
  [Range(10f, 2000f)]
  private float maxWidth = 1000f;
  [SerializeField]
  [Range(10f, 2000f)]
  private float maxHeight = 1000f;
  [SerializeField]
  private RectTransform uiElementToResize;
  [SerializeField]
  private float resizeSensitivity = 0.5f;
  private Vector2 startDragPosition;
  private Vector2 currentDragPosition;
  private Vector2 dragDifference;
  private Vector2 newSize;

  public void OnBeginDrag(PointerEventData eventData)
  {
    this.startDragPosition = eventData.position;
    Action onBeginResize = this.OnBeginResize;
    if (onBeginResize == null)
      return;
    onBeginResize();
  }

  public void OnDrag(PointerEventData eventData)
  {
    this.currentDragPosition = eventData.position;
    this.dragDifference = this.currentDragPosition - this.startDragPosition;
    this.dragDifference *= this.resizeSensitivity;
    this.newSize = this.uiElementToResize.sizeDelta;
    this.newSize.x += this.dragDifference.x;
    this.newSize.y -= this.dragDifference.y;
    this.newSize.x = Mathf.Clamp(this.newSize.x, this.minWidth, this.maxWidth);
    this.newSize.y = Mathf.Clamp(this.newSize.y, this.minHeight, this.maxHeight);
    this.uiElementToResize.sizeDelta = this.newSize;
    this.startDragPosition = this.currentDragPosition;
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    Action onFinishResize = this.OnFinishResize;
    if (onFinishResize == null)
      return;
    onFinishResize();
  }
}
