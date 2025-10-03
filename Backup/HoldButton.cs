// Decompiled with JetBrains decompiler
// Type: HoldButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class HoldButton : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
  [SerializeField]
  private float _upperLimit = 0.25f;
  [SerializeField]
  private float _lowerLimit = 0.05f;
  private float _limitTimercounter;
  private float _limitTimer;
  [SerializeField]
  private UnityEvent _onButtonHeld;
  private bool _isButtonHeld;

  private bool isButtonHeld
  {
    get => this._isButtonHeld;
    set
    {
      this._limitTimercounter = this._upperLimit;
      this._limitTimer = this._upperLimit;
      this._isButtonHeld = value;
    }
  }

  public UnityEvent OnButtonHeld
  {
    get => this._onButtonHeld;
    set => this._onButtonHeld = value;
  }

  public float upperLimit
  {
    get => this._upperLimit;
    set => this._upperLimit = value;
  }

  public float lowerLimit
  {
    get => this._lowerLimit;
    set => this._lowerLimit = value;
  }

  protected override void Start()
  {
    base.Start();
    this._limitTimercounter = this._upperLimit;
    this._limitTimer = this._upperLimit;
  }

  private void Update()
  {
    if (!this._isButtonHeld)
      return;
    this._limitTimercounter += Time.deltaTime;
    if ((double) this._limitTimer <= (double) this._limitTimercounter)
    {
      this._limitTimercounter = 0.0f;
      this._onButtonHeld.Invoke();
    }
    this._limitTimer = Mathf.Lerp(this._limitTimer, this._lowerLimit, Time.deltaTime);
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    this.isButtonHeld = true;
    base.OnPointerDown(eventData);
  }

  public override void OnPointerUp(PointerEventData eventData)
  {
    this.isButtonHeld = false;
    base.OnPointerUp(eventData);
  }
}
