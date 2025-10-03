// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScreenBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Desktop;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public abstract class ScreenBase : MonoBehaviour
{
  [SerializeField]
  private GameObject tabsParent;

  protected virtual void OnEnable()
  {
    global::UI.OnScreenChanged += new Action<int, object>(this.OnScreenChange);
    DesktopCanvas.OnToggleSideBar += new Action<bool>(this.OnToggleSideBar);
    this.ToggleTabs(!DesktopCanvas.SideBarEnabled);
  }

  protected virtual void OnDisable()
  {
    global::UI.OnScreenChanged -= new Action<int, object>(this.OnScreenChange);
    DesktopCanvas.OnToggleSideBar -= new Action<bool>(this.OnToggleSideBar);
  }

  protected abstract void OnScreenChange(int screenID, object optionalScreenData = null);

  protected void SelectToggle(Toggle toggle)
  {
    toggle.onValueChanged.Invoke(true);
    toggle.isOn = true;
  }

  public virtual TutorialData GetSpecificTutorialData(int screenId) => (TutorialData) null;

  protected virtual void OnToggleSideBar(bool enable) => this.ToggleTabs(!enable);

  private void ToggleTabs(bool enable)
  {
    if (!((UnityEngine.Object) this.tabsParent != (UnityEngine.Object) null))
      return;
    CanvasGroup component1;
    if (this.tabsParent.TryGetComponent<CanvasGroup>(out component1))
      component1.alpha = enable ? 1f : 0.0f;
    LayoutElement component2;
    if (!this.tabsParent.TryGetComponent<LayoutElement>(out component2))
      return;
    component2.ignoreLayout = !enable;
  }
}
