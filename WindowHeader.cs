// Decompiled with JetBrains decompiler
// Type: WindowHeader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class WindowHeader : 
  UIBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  [SerializeField]
  private Window _mainWindow;
  private Vector3 _mousepos;

  protected override void Awake()
  {
    if (!((Object) this._mainWindow == (Object) null))
      return;
    if ((Object) this.transform.parent.GetComponent<Window>() != (Object) null)
      this._mainWindow = this.transform.parent.GetComponent<Window>();
    else
      Debug.LogError((object) "The variable 'Main Window' is null, please assign it in editor...");
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    this._mousepos = (Vector3) eventData.position;
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this._mainWindow.dragable)
      return;
    this._mainWindow.MoveWindow(this._mainWindow.transform.localPosition + new Vector3(eventData.position.x - this._mousepos.x, eventData.position.y - this._mousepos.y, 0.0f));
    this._mousepos = (Vector3) eventData.position;
  }
}
