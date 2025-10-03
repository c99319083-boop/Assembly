// Decompiled with JetBrains decompiler
// Type: SelectionPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class SelectionPanel : 
  Selectable,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  IPointerEnterHandler
{
  [SerializeField]
  private Text optionText;
  [SerializeField]
  private Text selectionText;
  [SerializeField]
  private HoldButton leftButton;
  [SerializeField]
  private HoldButton rightButton;
  [SerializeField]
  private string[] _selectionOptions;
  [SerializeField]
  private bool _useNumbersOnly;
  [SerializeField]
  private int _minValue = 1;
  [SerializeField]
  private int _maxValue = 10;
  [SerializeField]
  private bool _allowOverflow = true;
  [SerializeField]
  private StringChangeEvent _onTextChanged;
  [SerializeField]
  private float _changeTimerMin = 0.05f;
  [SerializeField]
  private float _changeTimerMax = 0.25f;
  private float _currentChangeTime;
  private float _changeTimer;
  private bool _isSelected;
  [SerializeField]
  private int _index;

  public bool useNumbersOnly
  {
    get => this._useNumbersOnly;
    set
    {
      this._useNumbersOnly = value;
      this.Index = this._index;
    }
  }

  public int minValue
  {
    get => this._minValue;
    set
    {
      this._minValue = this.minValue < value ? value : this._maxValue - 1;
      this.Index = this._index;
    }
  }

  public int maxValue
  {
    get => this._maxValue;
    set
    {
      this._maxValue = this.minValue < value ? value : this._minValue + 1;
      this.Index = this._index;
    }
  }

  public bool allowOverflow
  {
    get => this._allowOverflow;
    set => this._allowOverflow = value;
  }

  private bool isSelected
  {
    get => this._isSelected;
    set
    {
      this._changeTimer = this._changeTimerMax;
      this._currentChangeTime = this._changeTimerMax;
      this._isSelected = value;
    }
  }

  public float changeTimerMin
  {
    get => this._changeTimerMin;
    set => this._changeTimerMin = value;
  }

  public float changeTimerMax
  {
    get => this._changeTimerMax;
    set => this._changeTimerMax = value;
  }

  public StringChangeEvent onTextChanged
  {
    get => this._onTextChanged;
    set => this._onTextChanged = value;
  }

  public string[] selectionOptions
  {
    get => this._selectionOptions;
    set
    {
      this._selectionOptions = value;
      this.Index = this._index;
    }
  }

  public int Index
  {
    get => this._selectionOptions.Length == 0 && !this._useNumbersOnly ? -1 : this._index;
    set
    {
      if (this._selectionOptions.Length == 0 && !this._useNumbersOnly)
      {
        if (!this.allowOverflow)
        {
          this.rightButton.interactable = false;
          this.leftButton.interactable = false;
        }
        else
        {
          this.rightButton.interactable = true;
          this.leftButton.interactable = true;
        }
      }
      else
      {
        if (this._useNumbersOnly)
        {
          if (value + this._minValue > this._maxValue)
          {
            if (this._allowOverflow)
            {
              this._index = 0;
            }
            else
            {
              this.leftButton.interactable = true;
              this.rightButton.interactable = false;
              this._index = this._maxValue - this._minValue - this._minValue;
            }
          }
          else if (value + this._minValue < this._minValue)
          {
            if (this._allowOverflow)
            {
              this._index = this._maxValue - this._minValue;
            }
            else
            {
              this.rightButton.interactable = true;
              this.leftButton.interactable = false;
              this._index = 0;
            }
          }
          else
          {
            this._index = value;
            this.leftButton.interactable = true;
            this.rightButton.interactable = true;
          }
          this.selectionText.text = (this._index + this._minValue).ToString();
        }
        else
        {
          if (value >= this._selectionOptions.Length)
          {
            if (this._allowOverflow)
            {
              this._index = 0;
            }
            else
            {
              this.leftButton.interactable = true;
              this.rightButton.interactable = false;
              this._index = this._selectionOptions.Length - 1;
            }
          }
          else if (value < 0)
          {
            if (this._allowOverflow)
            {
              this._index = this._selectionOptions.Length - 1;
            }
            else
            {
              this.rightButton.interactable = true;
              this.leftButton.interactable = false;
              this._index = 0;
            }
          }
          else
          {
            this._index = value;
            this.leftButton.interactable = true;
            this.rightButton.interactable = true;
          }
          this.selectionText.text = this._selectionOptions[this._index];
        }
        this._onTextChanged.Invoke(this.selectionText.text, this._index);
      }
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this._currentChangeTime = this._changeTimerMax;
    if ((UnityEngine.Object) this.selectionText == (UnityEngine.Object) null)
      Debug.LogError((object) "the value \"selectionText\" have not been assigned...");
    else if ((UnityEngine.Object) this.leftButton == (UnityEngine.Object) null)
      Debug.LogError((object) "the value \"leftImage\" have not been assigned...");
    else if ((UnityEngine.Object) this.rightButton == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "the value \"rightImage\" have not been assigned...");
    }
    else
    {
      if (this.minValue >= this.maxValue)
        this._maxValue = this._minValue + 1;
      this.leftButton.OnButtonHeld.AddListener(new UnityAction(this.DecrementIndex));
      this.leftButton.OnButtonHeld.AddListener(new UnityAction(this.GetComponent<Selectable>().Select));
      this.rightButton.OnButtonHeld.AddListener(new UnityAction(this.IncrementIndex));
      this.rightButton.OnButtonHeld.AddListener(new UnityAction(this.GetComponent<Selectable>().Select));
      this.leftButton.upperLimit = this.changeTimerMax;
      this.leftButton.lowerLimit = this.changeTimerMin;
      this.rightButton.upperLimit = this.changeTimerMax;
      this.rightButton.lowerLimit = this.changeTimerMin;
      this.Index = this._index;
    }
  }

  protected virtual void Update()
  {
    if (!this.isSelected)
      return;
    this._changeTimer += Time.deltaTime;
    if ((double) Input.GetAxis("Horizontal") <= -0.10000000149011612 || (double) Input.GetAxis("Mouse ScrollWheel") <= -0.1)
    {
      if ((double) this._changeTimer >= (double) this._currentChangeTime)
      {
        this._changeTimer = 0.0f;
        --this.Index;
      }
      this._currentChangeTime = Mathf.Lerp(this._currentChangeTime, this._changeTimerMin, Time.deltaTime);
    }
    else if ((double) Input.GetAxis("Horizontal") >= 0.10000000149011612 || (double) Input.GetAxis("Mouse ScrollWheel") >= 0.1)
    {
      if ((double) this._changeTimer >= (double) this._currentChangeTime)
      {
        this._changeTimer = 0.0f;
        ++this.Index;
      }
      this._currentChangeTime = Mathf.Lerp(this._currentChangeTime, this._changeTimerMin, Time.deltaTime);
    }
    else
    {
      this._changeTimer = (float) this._maxValue;
      this._currentChangeTime = this._changeTimerMax;
    }
  }

  public string GetIndexedValueAsString() => this.selectionOptions[this.Index];

  public int GetIndexedValueAsInteger()
  {
    return this._useNumbersOnly ? Convert.ToInt32(this.Index + this._minValue) : this.Index;
  }

  public bool GetIndexedValueAsBoolean() => Convert.ToBoolean(this.Index);

  private void IncrementIndex() => ++this.Index;

  private void DecrementIndex() => --this.Index;

  public override void OnSelect(BaseEventData eventData)
  {
    base.OnSelect(eventData);
    this.isSelected = true;
  }

  public override void OnDeselect(BaseEventData eventData)
  {
    base.OnDeselect(eventData);
    this.isSelected = false;
  }

  public override void OnPointerEnter(PointerEventData eventData)
  {
    base.OnPointerEnter(eventData);
    this.Select();
  }
}
