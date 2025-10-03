// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Desktop.SideBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Desktop;

public class SideBar : MonoBehaviour
{
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private ToggleExtended overviewToggle;
  [SerializeField]
  private ToggleExtended inboxToggle;
  [SerializeField]
  private ToggleExtended tacticsToggle;
  [SerializeField]
  private ToggleExtended scheduleToggle;
  [Header("Team")]
  [SerializeField]
  private ToggleExtended teamToggle;
  [SerializeField]
  private ToggleGroup teamToggleGroup;
  [SerializeField]
  private ToggleExtended teamSquadToggle;
  [SerializeField]
  private ToggleExtended teamReportsToggle;
  [SerializeField]
  private ToggleExtended teamStatsToggle;
  [SerializeField]
  private ToggleExtended teamOppositionToggle;
  [Header("Manager")]
  [SerializeField]
  private ToggleExtended managerToggle;
  [SerializeField]
  private ToggleGroup managerToggleGroup;
  [SerializeField]
  private ToggleExtended managerOverviewToggle;
  [SerializeField]
  private ToggleExtended managerBoardToggle;
  [SerializeField]
  private ToggleExtended managerFinancesToggle;
  [SerializeField]
  private ToggleExtended managerRecordsToggle;
  [SerializeField]
  private ToggleExtended managerJobOffersToggle;
  [Header("Transfers")]
  [SerializeField]
  private ToggleExtended transferToggle;
  [SerializeField]
  private ToggleGroup transferToggleGroup;
  [SerializeField]
  private ToggleExtended worldTransfersToggle;
  [SerializeField]
  private ToggleExtended clubTransfersToggle;
  [SerializeField]
  private ToggleExtended shortlistToggle;
  [SerializeField]
  private ToggleExtended searchToggle;
  [SerializeField]
  private ToggleExtended advancedSearchToggle;
  [Header("League")]
  [SerializeField]
  private ToggleExtended leagueToggle;
  [SerializeField]
  private ToggleGroup leagueToggleGroup;
  [SerializeField]
  private ToggleExtended leagueTableToggle;
  [SerializeField]
  private ToggleExtended leagueScheduleToggle;
  [SerializeField]
  private ToggleExtended leagueStatsToggle;
  [SerializeField]
  private ToggleExtended leagueHistoryToggle;
  [SerializeField]
  private ToggleExtended leagueAwardsToggle;
  [Header("Domestic")]
  [SerializeField]
  private ToggleExtended domesticToggle;
  [SerializeField]
  private ToggleGroup domesticToggleGroup;
  [SerializeField]
  private ToggleExtended domesticScheduleToggle;
  [SerializeField]
  private ToggleExtended domesticStatsToggle;
  [SerializeField]
  private ToggleExtended domesticHistoryToggle;
  [Header("Continental")]
  [SerializeField]
  private ToggleExtended continentalToggle;
  [SerializeField]
  private ToggleGroup continentalToggleGroup;
  [SerializeField]
  private ToggleExtended continentalStagesToggle;
  [SerializeField]
  private ToggleExtended continentalScheduleToggle;
  [SerializeField]
  private ToggleExtended continentalStatsToggle;
  [SerializeField]
  private ToggleExtended continentalHistoryToggle;
  [Header("International")]
  [SerializeField]
  private ToggleExtended internationalToggle;
  [SerializeField]
  private ToggleGroup internationalToggleGroup;
  [SerializeField]
  private ToggleExtended internationalStagesToggle;
  [SerializeField]
  private ToggleExtended internationalScheduleToggle;
  [SerializeField]
  private ToggleExtended internationalStatsToggle;
  [SerializeField]
  private ToggleExtended internationalHistoryToggle;
  [Header("Facilities")]
  [SerializeField]
  private ToggleExtended stadiumToggle;
  [SerializeField]
  private ToggleExtended scoutingToggle;
  [SerializeField]
  private ToggleExtended trainingToggle;
  [SerializeField]
  private ToggleExtended clubZoneToggle;
  [SerializeField]
  private ToggleExtended youthToggle;
  [Header("Buttons")]
  [SerializeField]
  private Button settingsButton;
  [SerializeField]
  private Button saveButton;
  [SerializeField]
  private Button exitButton;
  [Header("Components")]
  [SerializeField]
  private LayoutElement layoutElement;
  [SerializeField]
  private CanvasGroup canvasGroup;

  private void Awake()
  {
    global::UI.OnScreenChanged += new Action<int, object>(this.OnScreenChanged);
    global::UI.OnGameModeSwitched += new Action<GameMode>(this.OnGameModeSwitched);
    this.settingsButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowSettingsModal));
    this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSave));
    this.exitButton.onClick.AddListener(new UnityAction(App.instance.ExitGame));
    this.managerBoardToggle.gameObject.SetActive(App.instance.IsCreateClubSave);
    this.managerJobOffersToggle.gameObject.SetActive(!App.instance.IsCreateClubSave);
  }

  private void OnDestroy()
  {
    global::UI.OnScreenChanged -= new Action<int, object>(this.OnScreenChanged);
    global::UI.OnGameModeSwitched -= new Action<GameMode>(this.OnGameModeSwitched);
  }

  private void OnClickSave() => Save.SaveData(Save.CurrentSlot);

  private void OnScreenChanged(int screenId, object optionalScreenData = null)
  {
    this.teamToggleGroup.SetAllTogglesOff(false);
    this.teamToggleGroup.gameObject.SetActive(false);
    this.managerToggleGroup.SetAllTogglesOff(false);
    this.managerToggleGroup.gameObject.SetActive(false);
    this.transferToggleGroup.SetAllTogglesOff(false);
    this.transferToggleGroup.gameObject.SetActive(false);
    this.leagueToggleGroup.SetAllTogglesOff(false);
    this.leagueToggleGroup.gameObject.SetActive(false);
    this.domesticToggleGroup.SetAllTogglesOff(false);
    this.domesticToggleGroup.gameObject.SetActive(false);
    this.continentalToggleGroup.SetAllTogglesOff(false);
    this.continentalToggleGroup.gameObject.SetActive(false);
    this.internationalToggleGroup.SetAllTogglesOff(false);
    this.internationalToggleGroup.gameObject.SetActive(false);
    this.toggleGroup.SetAllToggles(false, false);
    switch (screenId)
    {
      case 4:
      case 106:
        this.overviewToggle.SetIsOnWithoutNotify(true);
        break;
      case 6:
        this.transferToggle.SetIsOnWithoutNotify(true);
        this.transferToggleGroup.gameObject.SetActive(true);
        this.searchToggle.SetIsOnWithoutNotify(true);
        break;
      case 9:
      case 109:
        this.teamToggle.SetIsOnWithoutNotify(true);
        this.teamToggleGroup.gameObject.SetActive(true);
        this.teamSquadToggle.SetIsOnWithoutNotify(true);
        break;
      case 13:
      case 67:
      case 69:
        this.trainingToggle.SetIsOnWithoutNotify(true);
        break;
      case 14:
      case 209:
        this.tacticsToggle.SetIsOnWithoutNotify(true);
        break;
      case 15:
      case 54:
        this.managerToggle.SetIsOnWithoutNotify(true);
        this.managerToggleGroup.gameObject.SetActive(true);
        this.managerRecordsToggle.SetIsOnWithoutNotify(true);
        break;
      case 20:
      case 64 /*0x40*/:
      case 66:
        this.scoutingToggle.SetIsOnWithoutNotify(true);
        break;
      case 23:
      case 208 /*0xD0*/:
        this.managerToggle.SetIsOnWithoutNotify(true);
        this.managerToggleGroup.gameObject.SetActive(true);
        this.managerOverviewToggle.SetIsOnWithoutNotify(true);
        break;
      case 26:
        this.inboxToggle.SetIsOnWithoutNotify(true);
        break;
      case 40:
        this.transferToggle.SetIsOnWithoutNotify(true);
        this.transferToggleGroup.gameObject.SetActive(true);
        this.clubTransfersToggle.SetIsOnWithoutNotify(true);
        break;
      case 41:
      case 63 /*0x3F*/:
      case 72:
        this.youthToggle.SetIsOnWithoutNotify(true);
        break;
      case 43:
        this.stadiumToggle.SetIsOnWithoutNotify(true);
        break;
      case 46:
        this.transferToggle.SetIsOnWithoutNotify(true);
        this.transferToggleGroup.gameObject.SetActive(true);
        this.shortlistToggle.SetIsOnWithoutNotify(true);
        break;
      case 51:
      case 212:
        this.teamToggle.SetIsOnWithoutNotify(true);
        this.teamToggleGroup.gameObject.SetActive(true);
        this.teamStatsToggle.SetIsOnWithoutNotify(true);
        break;
      case 52:
      case 211:
        this.teamToggle.SetIsOnWithoutNotify(true);
        this.teamToggleGroup.gameObject.SetActive(true);
        this.teamReportsToggle.SetIsOnWithoutNotify(true);
        break;
      case 53:
        this.managerToggle.SetIsOnWithoutNotify(true);
        this.managerToggleGroup.gameObject.SetActive(true);
        this.managerBoardToggle.SetIsOnWithoutNotify(true);
        break;
      case 61:
      case 213:
        this.teamToggle.SetIsOnWithoutNotify(true);
        this.teamToggleGroup.gameObject.SetActive(true);
        this.teamOppositionToggle.SetIsOnWithoutNotify(true);
        break;
      case 71:
        this.transferToggle.SetIsOnWithoutNotify(true);
        this.transferToggleGroup.gameObject.SetActive(true);
        this.worldTransfersToggle.SetIsOnWithoutNotify(true);
        break;
      case 74:
      case 75:
      case 102:
        this.clubZoneToggle.SetIsOnWithoutNotify(true);
        break;
      case 76:
        this.leagueToggle.SetIsOnWithoutNotify(true);
        this.leagueToggleGroup.gameObject.SetActive(true);
        this.leagueScheduleToggle.SetIsOnWithoutNotify(true);
        break;
      case 77:
        this.leagueToggle.SetIsOnWithoutNotify(true);
        this.leagueToggleGroup.gameObject.SetActive(true);
        this.leagueTableToggle.SetIsOnWithoutNotify(true);
        break;
      case 78:
        this.leagueToggle.SetIsOnWithoutNotify(true);
        this.leagueToggleGroup.gameObject.SetActive(true);
        this.leagueStatsToggle.SetIsOnWithoutNotify(true);
        break;
      case 79:
        this.domesticToggle.SetIsOnWithoutNotify(true);
        this.domesticToggleGroup.gameObject.SetActive(true);
        this.domesticScheduleToggle.SetIsOnWithoutNotify(true);
        break;
      case 81:
        this.domesticToggle.SetIsOnWithoutNotify(true);
        this.domesticToggleGroup.gameObject.SetActive(true);
        this.domesticStatsToggle.SetIsOnWithoutNotify(true);
        break;
      case 82:
        this.continentalToggle.SetIsOnWithoutNotify(true);
        this.continentalToggleGroup.gameObject.SetActive(true);
        this.continentalScheduleToggle.SetIsOnWithoutNotify(true);
        break;
      case 83:
        this.continentalToggle.SetIsOnWithoutNotify(true);
        this.continentalToggleGroup.gameObject.SetActive(true);
        this.continentalStagesToggle.SetIsOnWithoutNotify(true);
        break;
      case 84:
        this.continentalToggle.SetIsOnWithoutNotify(true);
        this.continentalToggleGroup.gameObject.SetActive(true);
        this.continentalStatsToggle.SetIsOnWithoutNotify(true);
        break;
      case 85:
        this.continentalToggle.SetIsOnWithoutNotify(true);
        this.continentalToggleGroup.gameObject.SetActive(true);
        this.continentalHistoryToggle.SetIsOnWithoutNotify(true);
        break;
      case 86:
        this.domesticToggle.SetIsOnWithoutNotify(true);
        this.domesticToggleGroup.gameObject.SetActive(true);
        this.domesticHistoryToggle.SetIsOnWithoutNotify(true);
        break;
      case 87:
        this.leagueToggle.SetIsOnWithoutNotify(true);
        this.leagueToggleGroup.gameObject.SetActive(true);
        this.leagueHistoryToggle.SetIsOnWithoutNotify(true);
        break;
      case 95:
        this.scheduleToggle.SetIsOnWithoutNotify(true);
        break;
      case 96 /*0x60*/:
        this.managerToggle.SetIsOnWithoutNotify(true);
        this.managerToggleGroup.gameObject.SetActive(true);
        this.managerFinancesToggle.SetIsOnWithoutNotify(true);
        break;
      case 203:
        this.internationalToggle.SetIsOnWithoutNotify(true);
        this.internationalToggleGroup.gameObject.SetActive(true);
        this.internationalScheduleToggle.SetIsOnWithoutNotify(true);
        break;
      case 204:
        this.internationalToggle.SetIsOnWithoutNotify(true);
        this.internationalToggleGroup.gameObject.SetActive(true);
        this.internationalStagesToggle.SetIsOnWithoutNotify(true);
        break;
      case 205:
        this.internationalToggle.SetIsOnWithoutNotify(true);
        this.internationalToggleGroup.gameObject.SetActive(true);
        this.internationalStatsToggle.SetIsOnWithoutNotify(true);
        break;
      case 206:
        this.internationalToggle.SetIsOnWithoutNotify(true);
        this.internationalToggleGroup.gameObject.SetActive(true);
        this.internationalHistoryToggle.SetIsOnWithoutNotify(true);
        break;
      case 214:
        this.transferToggle.SetIsOnWithoutNotify(true);
        this.transferToggleGroup.gameObject.SetActive(true);
        this.advancedSearchToggle.SetIsOnWithoutNotify(true);
        break;
      case 215:
        this.leagueToggle.SetIsOnWithoutNotify(true);
        this.leagueToggleGroup.gameObject.SetActive(true);
        this.leagueAwardsToggle.SetIsOnWithoutNotify(true);
        break;
      default:
        this.overviewToggle.SetIsOnWithoutNotify(true);
        break;
    }
  }

  public void ToggleSideBar(bool enable)
  {
    this.canvasGroup.alpha = enable ? 1f : 0.0f;
    this.layoutElement.ignoreLayout = !enable;
    this.canvasGroup.blocksRaycasts = enable;
  }

  private void OnGameModeSwitched(GameMode gameMode)
  {
    this.managerFinancesToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.managerRecordsToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.stadiumToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.scoutingToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.trainingToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.clubZoneToggle.gameObject.SetActive(gameMode != GameMode.International);
    this.youthToggle.gameObject.SetActive(gameMode != GameMode.International);
    if (!App.instance.IsCreateClubSave)
      this.managerJobOffersToggle.gameObject.SetActive(gameMode != GameMode.International);
    else
      this.managerBoardToggle.gameObject.SetActive(gameMode != GameMode.International);
  }
}
