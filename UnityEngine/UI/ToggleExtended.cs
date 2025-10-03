// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ToggleExtended
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class ToggleExtended : Toggle
{
  public TextMeshProUGUI textGraphic;
  public Color selectedTextColour;
  public Color unselectedTextColour;

  protected override void OnEnable()
  {
    base.OnEnable();
    if (!((Object) this.textGraphic != (Object) null))
      return;
    this.onValueChanged.AddListener(new UnityAction<bool>(this.OnValueChanged));
  }

  private void OnValueChanged(bool enable) => this.ChangeTextColour(enable);

  public new void SetIsOnWithoutNotify(bool enable)
  {
    base.SetIsOnWithoutNotify(enable);
    EventSystem.current.SetSelectedGameObject(this.gameObject);
    this.ChangeTextColour(enable);
  }

  private void ChangeTextColour(bool enable)
  {
    this.textGraphic.color = enable ? this.selectedTextColour : this.unselectedTextColour;
  }
}
