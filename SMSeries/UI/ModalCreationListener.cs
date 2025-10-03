// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ModalCreationListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI;

public class ModalCreationListener : MonoBehaviour
{
  [Header("Options")]
  [Tooltip("Run the OnModalPanelClosed UnityEvent when this GameObject is enabled")]
  [SerializeField]
  private bool executeClosedEventOnEnable;
  [SerializeField]
  private bool ignoreNonFullscreenModals;
  [Header("Event Listeners")]
  [SerializeField]
  private UnityEvent OnModalPanelCreated;
  [SerializeField]
  private UnityEvent OnModalPanelClosed;

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnModalPanelCreatedEvent>(new Action<OnModalPanelCreatedEvent>(this.ModalPanelCreated));
    EventManager.Instance.Subscribe<OnModalPanelDestroyedEvent>(new Action<OnModalPanelDestroyedEvent>(this.ModalPanelClosed));
    if (!this.executeClosedEventOnEnable)
      return;
    this.OnModalPanelClosed?.Invoke();
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnModalPanelCreatedEvent>(new Action<OnModalPanelCreatedEvent>(this.ModalPanelCreated));
    EventManager.Instance.Unsubscribe<OnModalPanelDestroyedEvent>(new Action<OnModalPanelDestroyedEvent>(this.ModalPanelClosed));
  }

  private void ModalPanelCreated(OnModalPanelCreatedEvent eventArgs)
  {
    if (this.ignoreNonFullscreenModals && (UnityEngine.Object) eventArgs.Modal != (UnityEngine.Object) null && !eventArgs.Modal.IsFullScreen)
      return;
    this.OnModalPanelCreated?.Invoke();
  }

  private void ModalPanelClosed(OnModalPanelDestroyedEvent eventArgs)
  {
    if (this.ignoreNonFullscreenModals && (UnityEngine.Object) eventArgs.Modal != (UnityEngine.Object) null && !eventArgs.Modal.IsFullScreen)
      return;
    this.OnModalPanelClosed?.Invoke();
  }
}
