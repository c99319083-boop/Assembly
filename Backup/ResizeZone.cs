// Decompiled with JetBrains decompiler
// Type: ResizeZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class ResizeZone : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  [SerializeField]
  private Window _mainWindow;
  [SerializeField]
  private Direction _borderDirection;
  private Vector2 _mousepos;
  private Direction _direction;
  private Vector2 _targetsize;

  protected virtual void Awake()
  {
    if (!((Object) this._mainWindow == (Object) null))
      return;
    Debug.LogError((object) "The variable 'Main Window' is null, please assign it in editor...");
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    if (!this._mainWindow.resizable)
      return;
    RectTransform component = this.GetComponent<RectTransform>();
    Vector2 localPoint;
    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(component, eventData.position, eventData.pressEventCamera, out localPoint))
      return;
    float x1 = localPoint.x;
    float y1 = localPoint.y;
    float x2 = (double) x1 >= 0.0 ? x1 + component.rect.width * component.pivot.x : x1 + component.rect.width * (1f - component.pivot.x);
    float y2 = (double) y1 >= 0.0 ? y1 + component.rect.height * component.pivot.y : y1 + component.rect.height * component.pivot.y;
    this._mousepos = eventData.position;
    this._targetsize = this._mainWindow.GetComponent<RectTransform>().rect.size;
    Vector2 vector2 = new Vector2(x2, y2);
    switch (this._borderDirection)
    {
      case Direction.Up:
        if ((double) vector2.x < (double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea)
        {
          this._direction = Direction.Up | Direction.Left;
          break;
        }
        if ((double) vector2.x > (double) Mathf.Abs(this.GetComponent<RectTransform>().rect.size.x) - ((double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea))
        {
          this._direction = Direction.Up | Direction.Right;
          break;
        }
        this._direction = Direction.Up;
        break;
      case Direction.Down:
        if ((double) vector2.x < (double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea)
        {
          this._direction = Direction.Down | Direction.Left;
          break;
        }
        if ((double) vector2.x > (double) Mathf.Abs(this.GetComponent<RectTransform>().rect.size.x) - ((double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea))
        {
          this._direction = Direction.Down | Direction.Right;
          break;
        }
        this._direction = Direction.Down;
        break;
      case Direction.Left:
        if ((double) vector2.y < (double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea)
        {
          this._direction = Direction.Down | Direction.Left;
          break;
        }
        if ((double) vector2.y > (double) Mathf.Abs(this.GetComponent<RectTransform>().rect.size.y) - ((double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea))
        {
          this._direction = Direction.Up | Direction.Left;
          break;
        }
        this._direction = Direction.Left;
        break;
      case Direction.Right:
        if ((double) vector2.y < (double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea)
        {
          this._direction = Direction.Down | Direction.Right;
          break;
        }
        if ((double) vector2.y > (double) Mathf.Abs(this.GetComponent<RectTransform>().rect.size.y) - ((double) this._mainWindow.borderSize + (double) this._mainWindow.cornerRisizeArea))
        {
          this._direction = Direction.Up | Direction.Right;
          break;
        }
        this._direction = Direction.Right;
        break;
      default:
        this._direction = Direction.None;
        break;
    }
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this._mainWindow.resizable)
      return;
    Vector2 position = eventData.position;
    Vector2 vector2 = position - this._mousepos;
    if ((this._direction & Direction.Left) == Direction.Left)
      vector2 = new Vector2(vector2.x * -1f, vector2.y);
    if ((this._direction & Direction.Down) == Direction.Down)
      vector2 = new Vector2(vector2.x, vector2.y * -1f);
    this._mainWindow.ResizeWindow(this._targetsize + vector2, this._direction);
    this._targetsize += vector2;
    this._mousepos = position;
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
  }
}
