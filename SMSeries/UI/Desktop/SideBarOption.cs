// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Desktop.SideBarOption
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Desktop;

public class SideBarOption : MonoBehaviour
{
  [SerializeField]
  private ScreenID screenID;
  private Toggle toggle;
  [Header("Sub Menu")]
  [SerializeField]
  private bool hasSubOptions;
  [SerializeField]
  private Image arrowRight;
  [SerializeField]
  private Image arrowDown;

  private void Awake()
  {
    this.toggle = this.GetComponent<Toggle>();
    if (!this.hasSubOptions)
      this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnValueChanged));
    else
      this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.ToggleArrowSprites));
  }

  private void OnEnable()
  {
    if (this.screenID == (ScreenID) global::UI.GetInstance().g_currentscreen)
      this.toggle.SetIsOnWithoutNotify(true);
    if (!this.hasSubOptions)
      return;
    this.ToggleArrowSprites(this.toggle.isOn);
  }

  private void OnValueChanged(bool enable)
  {
    if (!enable)
      return;
    int screenID = (int) this.screenID;
    ScreenID newScreenID;
    if (!global::UI.IsClubMode && this.HasInternationalVariant(this.screenID, out newScreenID))
      screenID = (int) newScreenID;
    global::UI.GetInstance().ChangeScreen(screenID);
    if (!global::UI.GetInstance().IsFacilityScreen(screenID))
      return;
    global::UI.GetInstance().Facilities3D.InstantlyJumpToPosition(global::UI.GetInstance().GetFacilityScreenType(screenID));
  }

  private bool HasInternationalVariant(ScreenID screenID, out ScreenID newScreenID)
  {
    newScreenID = screenID;
    switch (screenID)
    {
      case ScreenID.Overview:
        newScreenID = ScreenID.InternationalOverview;
        return true;
      case ScreenID.Squad:
        newScreenID = ScreenID.InternationalSquad;
        return true;
      case ScreenID.Tactics:
        newScreenID = ScreenID.InternationalTactics;
        return true;
      case ScreenID.ManagerOverview:
        newScreenID = ScreenID.InternationalManager;
        return true;
      case ScreenID.SquadStats:
        newScreenID = ScreenID.InternationalSquadStats;
        return true;
      case ScreenID.SquadReports:
        newScreenID = ScreenID.InternationalSquadReports;
        return true;
      case ScreenID.SquadOpposition:
        newScreenID = ScreenID.InternationalSquadOpposition;
        return true;
      default:
        return false;
    }
  }

  private void ToggleArrowSprites(bool enable)
  {
    this.arrowRight.enabled = !enable;
    this.arrowDown.enabled = enable;
  }
}
