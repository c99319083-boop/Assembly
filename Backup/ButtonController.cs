// Decompiled with JetBrains decompiler
// Type: ButtonController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class ButtonController : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  [SerializeField]
  private Animation btnAnim;

  private void OnEnable()
  {
    Animation component;
    if (!((Object) this.btnAnim == (Object) null) || !this.TryGetComponent<Animation>(out component))
      return;
    this.btnAnim = component;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (!((Object) this.btnAnim != (Object) null))
      return;
    this.btnAnim.Play("Normal");
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    try
    {
      AudioController.Instance.PlayButtonOnclick();
      if (!((Object) this.btnAnim != (Object) null))
        return;
      this.btnAnim.Play("Pressed");
    }
    catch
    {
    }
  }
}
