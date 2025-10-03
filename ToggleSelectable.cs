// Decompiled with JetBrains decompiler
// Type: ToggleSelectable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class ToggleSelectable : Selectable
{
  [SerializeField]
  private bool _isToggled;
  [SerializeField]
  private ColorBlock _toggledColors = ColorBlock.defaultColorBlock;
  [SerializeField]
  private SpriteState _toggledSpriteState;
  [SerializeField]
  private AnimationTriggers _toggledAnimationTriggers = new AnimationTriggers();

  public bool isToggled
  {
    get => this._isToggled;
    set
    {
      this._isToggled = value;
      this.DoStateTransition(this.currentSelectionState, false);
    }
  }

  public ColorBlock toggledColors
  {
    get => this._toggledColors;
    set => this._toggledColors = value;
  }

  public SpriteState toggledSpriteState
  {
    get => this._toggledSpriteState;
    set => this._toggledSpriteState = value;
  }

  public AnimationTriggers toggledAnimationTriggers
  {
    get => this._toggledAnimationTriggers;
    set => this._toggledAnimationTriggers = value;
  }

  protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
  {
    if (this.isToggled)
    {
      Color color;
      Sprite newSprite;
      string triggername;
      switch (state)
      {
        case Selectable.SelectionState.Normal:
          color = this._toggledColors.normalColor;
          newSprite = (Sprite) null;
          triggername = this._toggledAnimationTriggers.normalTrigger;
          break;
        case Selectable.SelectionState.Highlighted:
          color = this._toggledColors.highlightedColor;
          newSprite = this._toggledSpriteState.highlightedSprite;
          triggername = this._toggledAnimationTriggers.highlightedTrigger;
          break;
        case Selectable.SelectionState.Pressed:
          color = this._toggledColors.pressedColor;
          newSprite = this._toggledSpriteState.pressedSprite;
          triggername = this._toggledAnimationTriggers.pressedTrigger;
          break;
        case Selectable.SelectionState.Disabled:
          color = this._toggledColors.disabledColor;
          newSprite = this.toggledSpriteState.disabledSprite;
          triggername = this._toggledAnimationTriggers.disabledTrigger;
          break;
        default:
          color = Color.black;
          newSprite = (Sprite) null;
          triggername = string.Empty;
          break;
      }
      if (!this.gameObject.activeInHierarchy)
        return;
      switch (this.transition)
      {
        case Selectable.Transition.ColorTint:
          this.StartColorTween(color * this._toggledColors.colorMultiplier, instant);
          break;
        case Selectable.Transition.SpriteSwap:
          this.DoSpriteSwap(newSprite);
          break;
        case Selectable.Transition.Animation:
          this.TriggerAnimation(triggername);
          break;
      }
    }
    else
      base.DoStateTransition(state, instant);
  }

  private void StartColorTween(Color targetColor, bool instant)
  {
    if ((Object) this.targetGraphic == (Object) null)
      return;
    this.targetGraphic.CrossFadeColor(targetColor, instant ? 0.0f : this._toggledColors.fadeDuration, true, true);
  }

  private void DoSpriteSwap(Sprite newSprite)
  {
    if ((Object) this.image == (Object) null)
      return;
    this.image.overrideSprite = newSprite;
  }

  private void TriggerAnimation(string triggername)
  {
    if ((Object) this.animator == (Object) null || !this.animator.isActiveAndEnabled || (Object) this.animator.runtimeAnimatorController == (Object) null || string.IsNullOrEmpty(triggername))
      return;
    this.animator.ResetTrigger(this.toggledAnimationTriggers.normalTrigger);
    this.animator.ResetTrigger(this.toggledAnimationTriggers.pressedTrigger);
    this.animator.ResetTrigger(this.toggledAnimationTriggers.highlightedTrigger);
    this.animator.ResetTrigger(this.toggledAnimationTriggers.disabledTrigger);
    this.animator.SetTrigger(triggername);
  }

  public override void OnPointerDown(PointerEventData eventData) => base.OnPointerDown(eventData);

  public override void OnPointerUp(PointerEventData eventData)
  {
    this.isToggled = !this.isToggled;
    base.OnPointerUp(eventData);
  }

  public override void OnPointerEnter(PointerEventData eventData) => base.OnPointerEnter(eventData);

  public override void OnPointerExit(PointerEventData eventData) => base.OnPointerExit(eventData);

  public override void OnSelect(BaseEventData eventData) => base.OnSelect(eventData);

  public override void OnDeselect(BaseEventData eventData) => base.OnDeselect(eventData);
}
