// Decompiled with JetBrains decompiler
// Type: ToggleButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class ToggleButton : 
  ToggleSelectable,
  IPointerClickHandler,
  IEventSystemHandler,
  ISubmitHandler
{
  [SerializeField]
  private ToggleButton.ButtonClickedEvent m_OnClick = new ToggleButton.ButtonClickedEvent();

  public ToggleButton.ButtonClickedEvent onClick
  {
    get => this.m_OnClick;
    set => this.m_OnClick = value;
  }

  private void Press()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.m_OnClick.Invoke(this.isToggled);
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.Press();
  }

  public virtual void OnSubmit(BaseEventData eventData)
  {
    this.Press();
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.DoStateTransition(Selectable.SelectionState.Pressed, false);
    this.StartCoroutine(this.OnFinishSubmit());
  }

  private IEnumerator OnFinishSubmit()
  {
    ToggleButton toggleButton = this;
    float fadeTime = toggleButton.colors.fadeDuration;
    float elapsedTime = 0.0f;
    while ((double) elapsedTime < (double) fadeTime)
    {
      elapsedTime += Time.unscaledDeltaTime;
      yield return (object) null;
    }
    toggleButton.DoStateTransition(toggleButton.currentSelectionState, false);
  }

  [Serializable]
  public class ButtonClickedEvent : UnityEvent<bool>
  {
  }
}
