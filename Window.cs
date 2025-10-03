// Decompiled with JetBrains decompiler
// Type: Window
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class Window : UIBehaviour, IPointerDownHandler, IEventSystemHandler
{
  [SerializeField]
  private bool _dragable;
  [SerializeField]
  private bool _resizable;
  [SerializeField]
  private float _borderSize;
  [SerializeField]
  private float _cornerRisizeArea = 5f;
  [SerializeField]
  private Vector2 _minSize = new Vector2(50f, 50f);
  [SerializeField]
  private Vector2 _maxSize = new Vector2(1000f, 1000f);
  [SerializeField]
  private Button _closeButton;
  [SerializeField]
  private WindowHeader _header;
  [SerializeField]
  private UnityEvent _onWindowOpened;
  [SerializeField]
  private UnityEvent _onWindowClosed;
  [SerializeField]
  private UnityEvent _onWindowFocused;
  [SerializeField]
  private UnityEvent _onWindowUnfocused;
  [SerializeField]
  private UnityEvent _onWindowDragged;
  [SerializeField]
  private UnityEvent _onWindowResized;
  protected static Window _currentFocusedWindow;

  public static Window currentFocusedWindow
  {
    get => Window._currentFocusedWindow;
    protected set
    {
      if ((Object) Window._currentFocusedWindow != (Object) null)
        Window._currentFocusedWindow.UnFocus();
      Window._currentFocusedWindow = value;
    }
  }

  public bool isWindowFocused => (Object) Window._currentFocusedWindow == (Object) this;

  public Vector2 minSize
  {
    get => this._minSize;
    set => this._minSize = value;
  }

  public Vector2 maxSize
  {
    get => this._maxSize;
    set => this._maxSize = value;
  }

  public UnityEvent onWindowClosed
  {
    get => this._onWindowClosed;
    set => this._onWindowClosed = value;
  }

  public UnityEvent onWindowOpened
  {
    get => this._onWindowOpened;
    set => this._onWindowOpened = value;
  }

  public bool dragable
  {
    get => this._dragable;
    set => this._dragable = value;
  }

  public bool resizable
  {
    get => this._resizable;
    set => this._resizable = value;
  }

  public UnityEvent onWindowFocused
  {
    get => this._onWindowFocused;
    set => this._onWindowFocused = value;
  }

  public UnityEvent onWindowUnfocused
  {
    get => this._onWindowUnfocused;
    set => this._onWindowUnfocused = value;
  }

  public UnityEvent onWindowDragged
  {
    get => this._onWindowDragged;
    set => this._onWindowDragged = value;
  }

  public UnityEvent onWindowResized
  {
    get => this._onWindowResized;
    set => this._onWindowResized = value;
  }

  public float borderSize
  {
    get => this._borderSize;
    set => this._borderSize = value;
  }

  public float cornerRisizeArea
  {
    get => this._cornerRisizeArea;
    set => this._cornerRisizeArea = value;
  }

  protected override void Awake()
  {
    this._closeButton.onClick.AddListener((UnityAction) (() => this.CloseWindow()));
  }

  protected virtual void Update()
  {
    if (!this.isWindowFocused || !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButtonDown(3) && !Input.GetMouseButtonDown(4) && !Input.GetMouseButtonDown(5) && !Input.GetMouseButtonDown(6))
      return;
    if (this.GetComponentInParent<Canvas>().renderMode == RenderMode.ScreenSpaceOverlay)
    {
      if (RectTransformUtility.RectangleContainsScreenPoint(this.GetComponent<RectTransform>(), (Vector2) Input.mousePosition))
        return;
      this.UnFocus();
    }
    else
    {
      if (RectTransformUtility.RectangleContainsScreenPoint(this.GetComponent<RectTransform>(), (Vector2) Input.mousePosition, this.GetComponentInParent<Canvas>().worldCamera))
        return;
      this.UnFocus();
    }
  }

  protected override void OnEnable() => this._onWindowOpened.Invoke();

  protected override void OnDisable() => this._onWindowClosed.Invoke();

  public virtual void OpenWindow() => this.OpenWindow(true);

  public virtual void OpenWindow(bool focusOnOpen)
  {
    if (this.gameObject.activeSelf)
      return;
    this.gameObject.SetActive(true);
    if (!focusOnOpen)
      return;
    Window.currentFocusedWindow = this;
    this.GetComponent<RectTransform>().SetAsLastSibling();
  }

  public virtual void CloseWindow()
  {
    if (!this.gameObject.activeSelf)
      return;
    if ((Object) Window._currentFocusedWindow == (Object) this)
      Window._currentFocusedWindow = (Window) null;
    this.gameObject.SetActive(false);
  }

  public virtual void MoveWindow(Vector2 pos) => this.MoveWindow(new Vector3(pos.x, pos.y, 0.0f));

  public virtual void MoveWindow(Vector3 pos)
  {
    if (!this.gameObject.activeSelf)
      return;
    this.transform.localPosition = pos;
    this._onWindowDragged.Invoke();
  }

  public virtual void ResizeWindow(Vector2 size, Direction sizedirection)
  {
    if (!this.gameObject.activeSelf)
      return;
    Vector2 vector2 = new Vector2(Mathf.Clamp(size.x, this._minSize.x, this._maxSize.x), Mathf.Clamp(size.y, this._minSize.y, this._maxSize.y)) - this.GetComponent<RectTransform>().rect.size;
    if (sizedirection == Direction.None)
    {
      this.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta + vector2;
    }
    else
    {
      if ((sizedirection & Direction.Left) == Direction.Left)
      {
        this.transform.localPosition = this.transform.localPosition + new Vector3((float) (-(double) vector2.x * (1.0 - (double) this.GetComponent<RectTransform>().pivot.x)), 0.0f);
        this.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta + new Vector2(vector2.x, 0.0f);
      }
      if ((sizedirection & Direction.Right) == Direction.Right)
      {
        this.transform.localPosition = this.transform.localPosition + new Vector3(vector2.x * this.GetComponent<RectTransform>().pivot.x, 0.0f);
        this.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta + new Vector2(vector2.x, 0.0f);
      }
      if ((sizedirection & Direction.Up) == Direction.Up)
      {
        this.transform.localPosition = this.transform.localPosition + new Vector3(0.0f, vector2.y * this.GetComponent<RectTransform>().pivot.y, 0.0f);
        this.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta + new Vector2(0.0f, vector2.y);
      }
      if ((sizedirection & Direction.Down) == Direction.Down)
      {
        this.transform.localPosition = this.transform.localPosition + new Vector3(0.0f, (float) (-(double) vector2.y * (1.0 - (double) this.GetComponent<RectTransform>().pivot.y)), 0.0f);
        this.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta + new Vector2(0.0f, vector2.y);
      }
      this._onWindowResized.Invoke();
    }
  }

  public virtual void SetFocus()
  {
    if (!this.gameObject.activeSelf)
      return;
    if ((Object) Window._currentFocusedWindow != (Object) this)
    {
      Window.currentFocusedWindow = this;
      this._onWindowFocused.Invoke();
    }
    this.GetComponent<RectTransform>().SetAsLastSibling();
  }

  public virtual void UnFocus()
  {
    if (!this.gameObject.activeSelf || !((Object) Window._currentFocusedWindow == (Object) this))
      return;
    Window._currentFocusedWindow = (Window) null;
    this._onWindowUnfocused.Invoke();
  }

  public virtual void OnPointerDown(PointerEventData eventData)
  {
    if (!((Object) Window._currentFocusedWindow != (Object) this))
      return;
    this.SetFocus();
  }
}
