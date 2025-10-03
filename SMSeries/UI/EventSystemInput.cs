// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.EventSystemInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace SMSeries.UI;

public class EventSystemInput : MonoBehaviour
{
  private EventSystem eventSystem;

  private void Awake() => this.eventSystem = this.GetComponent<EventSystem>();

  private void Update()
  {
    IKeyboardInteractable component;
    if (!Input.GetKeyDown(KeyCode.Return) || !((Object) this.eventSystem.currentSelectedGameObject != (Object) null) || !this.eventSystem.currentSelectedGameObject.TryGetComponent<IKeyboardInteractable>(out component))
      return;
    component.OnPressEnter();
  }
}
