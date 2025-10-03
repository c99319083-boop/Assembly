// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MainMenu.GameLandingScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.PromoEvents;
using SMSeries.UI.Publishing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MainMenu;

public class GameLandingScreen : MonoBehaviour
{
  [Header("Buttons")]
  [SerializeField]
  private Button newCareerCaCButton;
  [SerializeField]
  private Button newCareerClubButton;
  [SerializeField]
  private Button loadGameButton;
  [SerializeField]
  private Button continueButton;
  [SerializeField]
  private Button settingsButton;
  [SerializeField]
  private Button exitButton;
  [Header("Latest Save")]
  [SerializeField]
  private Image vipContinueIcon;
  [SerializeField]
  private Image latestTeamIcon;
  private int mostRecentSaveID;
  [Header("Language-Specific UI")]
  [SerializeField]
  private GameObject artetaPanel;
  [SerializeField]
  private GameObject bundesligaPanel;
  [Header("Other")]
  [SerializeField]
  private TMP_Text buildVersion;
  [SerializeField]
  private GameObject debugText;
  [Header("Language")]
  [SerializeField]
  private LanguageDropdown languageDropdown;

  private void Start()
  {
    this.AddScreenToUIController();
    this.LogAnalyticsEvents();
    this.newCareerCaCButton.onClick.AddListener(new UnityAction(this.OnClickNewCaCCareer));
    this.newCareerClubButton.onClick.AddListener(new UnityAction(this.OnClickNewClubCareer));
    this.settingsButton.onClick.AddListener(new UnityAction(this.OnClickSettings));
    this.exitButton.onClick.AddListener(new UnityAction(this.OnClickExit));
    this.PopulateSaveSpecificUI();
    this.PopulateLanguageSpecificUI();
    this.PopulateBuildUI();
    this.EnableMusicForNewUser();
    this.UpdatePreReg();
    this.StartCoroutine(this.TryLaunchModals());
    DataPackController.GetInstance().OnNamePackChange += new System.Action(this.OnDataPackChanged);
    this.PopulateLanguageSelection();
    NotificationController.Instance.ScheduleNewUserNoSavesNotification();
  }

  private void PopulateLanguageSelection()
  {
    this.languageDropdown.Populate(PlayerPrefs.HasKey("PrefLang") ? PlayerPrefs.GetString("PrefLang") : "ENG");
  }

  private void OnDestroy()
  {
    DataPackController.GetInstance().OnNamePackChange -= new System.Action(this.OnDataPackChanged);
  }

  private void OnDataPackChanged() => FreeGiftEventModal.TryLaunchModal();

  private IEnumerator TryLaunchModals()
  {
    yield return (object) new WaitForEndOfFrame();
    if (CustomerDataController.Instance.HasUnclaimedDailyReward && !CustomerDataController.Instance.FirstTimeUserProfile)
    {
      ModalController.Instance().ShowDailyLoginModal();
      yield return (object) new WaitForEndOfFrame();
    }
    if (!CustomerDataController.Instance.FirstTimeUserProfile && FreeGiftEventModal.TryLaunchModal())
      yield return (object) new WaitForEndOfFrame();
  }

  private async void UpdatePreReg()
  {
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.IsPreRegUser)
      return;
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    if (!eventData.IsSuccess || !eventData.Result.IsActive || eventData.Result.EventType != EventTypeID.PreReg)
      return;
    PromoEventsController.UpdateEvent(EventTypeID.PreReg, 1);
  }

  private void AddScreenToUIController()
  {
    if (global::UI.screens.TryAdd(0, this.gameObject))
      return;
    global::UI.screens[0] = this.gameObject;
  }

  private void LogAnalyticsEvents()
  {
    AnalyticsController.LogEvent("visitLandingPage");
    if (!((UnityEngine.Object) App.instance != (UnityEngine.Object) null) || !(App.instance.CustomerLang != ""))
      return;
    AnalyticsController.LogEvent("language" + Helpers.GetLanguageNameFromLocale(App.instance.CustomerLang));
  }

  private void PopulateSaveSpecificUI()
  {
    Save.CheckForNewlyDroppedSaveFiles();
    bool flag = Save.GetSaveGameSlotMetadata().Count > 0;
    if (flag)
    {
      KeyValuePair<int, SaveMetadata> saveFromAllModes = Save.GetMostRecentSaveFromAllModes();
      this.mostRecentSaveID = saveFromAllModes.Key;
      this.vipContinueIcon.enabled = this.mostRecentSaveID >= 2;
      ImageController.GetInstance().LoadSaveSlotClubImage(this.latestTeamIcon, saveFromAllModes.Value);
      this.loadGameButton.onClick.AddListener(new UnityAction(this.OnClickLoad));
      this.continueButton.onClick.AddListener(new UnityAction(this.OnClickContinue));
    }
    this.continueButton.gameObject.SetActive(flag);
    this.loadGameButton.gameObject.SetActive(flag);
  }

  private void PopulateLanguageSpecificUI()
  {
    bool flag = PlayerPrefs.GetString("PrefLang") == "de_DE";
    this.artetaPanel.SetActive(!flag);
    this.bundesligaPanel.SetActive(flag);
  }

  private void PopulateBuildUI()
  {
    this.buildVersion.text = Application.version;
    this.debugText.SetActive(false);
  }

  private void OnClickNewCaCCareer()
  {
    NewGameController.Instance.StartNewGame(SaveType.CreateClub);
  }

  private void OnClickNewClubCareer() => NewGameController.Instance.StartNewGame(SaveType.Career);

  private void OnClickContinue()
  {
    if (Save.AreSavesVIPLocked & this.mostRecentSaveID > CustomerDataController.Instance.MaxValidSaveSlotIndex)
      this.OnClickLoad();
    else
      global::UI.GetInstance().LoadSaveGameButtonClickHandler(this.mostRecentSaveID);
  }

  private void OnClickLoad() => ModalController.Instance().ShowSaveLoadModal(true, SaveType.Both);

  private void OnClickSettings() => ModalController.Instance().ShowSettingsModal();

  private void OnClickExit() => Application.Quit();

  private void EnableMusicForNewUser()
  {
    if (Application.isEditor || PlayerPrefs.GetInt("FirstTimeRunning") != 0)
      return;
    PlayerPrefs.SetInt("FirstTimeRunning", 1);
    PlayerPrefs.SetInt("Music", 1);
    AudioController.Instance.ChangeVolume(true);
  }
}
