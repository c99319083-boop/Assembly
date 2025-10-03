// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SideBarMobile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SideBarMobile : MonoBehaviour
{
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private ToggleExtended overviewToggle;
  [SerializeField]
  private ToggleExtended scheduleToggle;
  [SerializeField]
  private ToggleExtended tacticsToggle;
  [SerializeField]
  private ToggleExtended teamToggle;
  [SerializeField]
  private ToggleExtended managerToggle;
  [SerializeField]
  private ToggleExtended transferToggle;
  [SerializeField]
  private ToggleExtended leagueToggle;
  [SerializeField]
  private ToggleExtended internationalCompetitionToggle;
  [SerializeField]
  private ToggleExtended facilitiesToggle;
  [SerializeField]
  private Button settingsButton;
  [SerializeField]
  private Button saveButton;
  [SerializeField]
  private Button screenOverlay;
  [Header("Components")]
  [SerializeField]
  private LayoutElement layoutElement;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [Header("Animations")]
  [SerializeField]
  private Animation animations;
  [SerializeField]
  private AnimationClip fadeInAnim;
  [SerializeField]
  private AnimationClip fadeOutAnim;
  private bool isActive = true;

  private void Awake()
  {
    global::UI.GetInstance().topBar.OnToggleSideBar += new Action<bool>(this.ToggleSideBar);
    global::UI.OnScreenChanged += new Action<int, object>(this.OnScreenChanged);
    global::UI.OnGameModeSwitched += new Action<GameMode>(this.OnGameModeSwitched);
    this.settingsButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowSettingsModal));
    this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSaveButton));
    this.screenOverlay.onClick.AddListener(new UnityAction(this.OnClickOverlay));
    this.internationalCompetitionToggle.gameObject.SetActive(false);
    this.ToggleSideBar(false);
  }

  private void OnDestroy()
  {
    global::UI.GetInstance().topBar.OnToggleSideBar -= new Action<bool>(this.ToggleSideBar);
    global::UI.OnScreenChanged -= new Action<int, object>(this.OnScreenChanged);
    global::UI.OnGameModeSwitched -= new Action<GameMode>(this.OnGameModeSwitched);
  }

  private void OnClickSaveButton() => Save.SaveData(Save.CurrentSlot);

  private void OnClickOverlay() => this.ToggleSideBar(false);

  private void OnScreenChanged(int screenId, object optionalScreenData = null)
  {
    this.toggleGroup.SetAllToggles(false, false);
    switch (screenId)
    {
      case 4:
      case 106:
        this.overviewToggle.SetIsOnWithoutNotify(true);
        break;
      case 6:
      case 40:
      case 46:
      case 71:
      case 92:
      case 214:
        this.transferToggle.SetIsOnWithoutNotify(true);
        break;
      case 9:
      case 51:
      case 52:
      case 61:
      case 109:
      case 211:
      case 212:
      case 213:
        this.teamToggle.SetIsOnWithoutNotify(true);
        break;
      case 13:
      case 20:
      case 41:
      case 43:
      case 45:
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 66:
      case 67:
      case 69:
      case 72:
      case 74:
      case 75:
      case 102:
        this.facilitiesToggle.SetIsOnWithoutNotify(true);
        break;
      case 14:
      case 60:
      case 209:
      case 210:
        this.tacticsToggle.SetIsOnWithoutNotify(true);
        break;
      case 15:
      case 23:
      case 53:
      case 54:
      case 96 /*0x60*/:
      case 208 /*0xD0*/:
        this.managerToggle.SetIsOnWithoutNotify(true);
        break;
      case 76:
      case 77:
      case 78:
      case 79:
      case 81:
      case 82:
      case 83:
      case 84:
      case 85:
      case 86:
      case 87:
      case 203:
      case 204:
      case 205:
      case 206:
      case 215:
        if (global::UI.IsClubMode)
        {
          this.leagueToggle.SetIsOnWithoutNotify(true);
          break;
        }
        this.internationalCompetitionToggle.SetIsOnWithoutNotify(true);
        break;
      case 95:
        this.scheduleToggle.SetIsOnWithoutNotify(true);
        break;
      default:
        this.overviewToggle.SetIsOnWithoutNotify(true);
        break;
    }
    this.ToggleSideBar(false);
  }

  public void ToggleSideBar(bool enable)
  {
    if (this.isActive == enable)
      return;
    this.animations.Play(enable ? this.fadeInAnim.name : this.fadeOutAnim.name);
    this.layoutElement.ignoreLayout = !enable;
    this.canvasGroup.blocksRaycasts = enable;
    this.isActive = enable;
    if (enable)
      return;
    global::UI.GetInstance().topBar.OnSideBarClosed();
  }

  private void OnGameModeSwitched(GameMode gameMode)
  {
    this.facilitiesToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.leagueToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.internationalCompetitionToggle.gameObject.SetActive(gameMode == GameMode.International);
  }
}
