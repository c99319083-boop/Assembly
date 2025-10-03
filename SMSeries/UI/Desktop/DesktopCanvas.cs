// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Desktop.DesktopCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Desktop;

public class DesktopCanvas : MonoBehaviour
{
  private const int MobileViewPadding = 40;
  public static Action<bool> OnToggleSideBar;
  [SerializeField]
  private SideBar SideBar;
  [SerializeField]
  private HorizontalLayoutGroup layoutGroup;
  [SerializeField]
  private Transform screenParent;

  public static bool SideBarEnabled => PlayerPrefs.GetInt("SideBar") == 0;

  public Transform ScreenParent => this.screenParent;

  private void OnEnable() => this.ToggleSideBar(DesktopCanvas.SideBarEnabled);

  public void ToggleSideBar(bool enable, bool ignorePadding = false)
  {
    this.SideBar.ToggleSideBar(enable);
    Action<bool> onToggleSideBar = DesktopCanvas.OnToggleSideBar;
    if (onToggleSideBar != null)
      onToggleSideBar(enable);
    this.layoutGroup.padding.left = enable ? 0 : (ignorePadding ? 0 : 40);
  }
}
