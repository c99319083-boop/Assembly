// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Settings.SettingsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using GoogleMobileAds.Ump.Api;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Settings;

public class SettingsModal : MonoBehaviour
{
  [Header("Bottom Settings")]
  [SerializeField]
  private Button saveButton;
  [SerializeField]
  private Button exitButton;
  [SerializeField]
  private Button helpButton;
  [SerializeField]
  private Button copyUserIDButton;
  [Header("General Settings")]
  [Header("Music")]
  [SerializeField]
  private Toggle musicToggle;
  [SerializeField]
  private TMP_Text currentMusicSetting;
  [Header("SFX")]
  [SerializeField]
  private Toggle sfxToggle;
  [SerializeField]
  private TMP_Text currentSFXSetting;
  [Header("Graphics")]
  [SerializeField]
  private TMP_Dropdown graphicsDropdown;
  [SerializeField]
  private TMP_Text currentGraphicsSetting;
  [Header("Resolution")]
  [SerializeField]
  private GameObject resolutionRow;
  [SerializeField]
  private TMP_Dropdown resolutionDropdown;
  [SerializeField]
  private TMP_Text currentResolutionSetting;
  [Header("Screen Mode")]
  [SerializeField]
  private GameObject fullScreenModeRow;
  [SerializeField]
  private TMP_Dropdown fullScreenModeDropdown;
  [SerializeField]
  private TMP_Text currentFullScreenModeSetting;
  [Header("Language")]
  [SerializeField]
  private GameObject languageRow;
  [SerializeField]
  private LanguageDropdown languageDropdown;
  [SerializeField]
  private TMP_Text currentLanguageSetting;
  [Header("Currency")]
  [SerializeField]
  private TMP_Dropdown currencyDropdown;
  [SerializeField]
  private TMP_Text currentCurrencySetting;
  [SerializeField]
  private GameObject displayImagesRow;
  [SerializeField]
  private Toggle displayImagesToggle;
  [SerializeField]
  private TMP_Text currentDisplayImagesSetting;
  [Header("Manager Name")]
  [SerializeField]
  private Button changeNameButton;
  [SerializeField]
  private TMP_Text currentName;
  [Header("Rate App")]
  [SerializeField]
  private GameObject rateAppRow;
  [SerializeField]
  private Button rateAppButton;
  [SerializeField]
  private Button leaveFeedbackButton;
  [Header("Data Settings")]
  [SerializeField]
  private GameObject restorePurchasesRow;
  [SerializeField]
  private Button restorePurchasesButton;
  [SerializeField]
  private Button termsAndConditionsButton;
  [SerializeField]
  private Button privacyPolicyButton;
  [SerializeField]
  private GameObject targetedAdsRow;
  [SerializeField]
  private Button targetedAdsButton;
  [SerializeField]
  private Button dataDeleteButton;
  [SerializeField]
  private Button dataRequestButton;
  [SerializeField]
  private GameObject dataPackRow;
  [SerializeField]
  private Button dataPackButton;
  [Header("Debug")]
  [SerializeField]
  private GameObject debugTab;
  [SerializeField]
  private DebugSettingsPanel debugPanel;
  private List<Resolution> resolutions = new List<Resolution>();
  private FullScreenMode[] screenModes = new FullScreenMode[3]
  {
    FullScreenMode.ExclusiveFullScreen,
    FullScreenMode.FullScreenWindow,
    FullScreenMode.Windowed
  };

  private void Awake()
  {
    this.PopulateBottomPanelOptions();
    this.PopulateGeneralSettings();
    this.PopulateDataSettings();
    this.PopulateDebugSettings();
  }

  private void OnEnable()
  {
    ChangeUsernameModal.OnUsernameChanged += new System.Action(this.OnUsernameChanged);
  }

  private void OnDisable()
  {
    ChangeUsernameModal.OnUsernameChanged -= new System.Action(this.OnUsernameChanged);
  }

  private void PopulateBottomPanelOptions()
  {
    this.PopulateSaveOption();
    this.PopulateExitOption();
    this.helpButton.onClick.AddListener(new UnityAction(this.OnClickHelp));
    this.PopulateCopyUserIDOption();
  }

  private void PopulateGeneralSettings()
  {
    this.PopulateMusicOption();
    this.PopulateSFXSetting();
    this.PopulateGraphicsOption();
    this.PopulateFullScreenModeOption();
    this.PopulateResolutionOption();
    this.PopulateLanguageOption();
    this.PopulateCurrencyOption();
    this.PopulateImagesOption();
    this.PopulateChangeNameOption();
    this.PopulateRateAppOption();
    this.leaveFeedbackButton.onClick.AddListener(new UnityAction(this.OnClickLeaveFeedback));
  }

  private void PopulateDataSettings()
  {
    this.PopulateRestorePurchasesOption();
    this.termsAndConditionsButton.onClick.AddListener(new UnityAction(this.OnClickTermsAndConditions));
    this.privacyPolicyButton.onClick.AddListener(new UnityAction(this.OnClickPrivacyPolicy));
    this.PopulateTargetedAdsSetting();
    this.dataDeleteButton.onClick.AddListener(new UnityAction(this.OnClickDataDelete));
    this.dataRequestButton.onClick.AddListener(new UnityAction(this.OnClickDataRequest));
    this.PopulateDataPackOption();
  }

  private void PopulateDebugSettings() => this.debugTab.SetActive(false);

  private void PopulateMusicOption()
  {
    bool flag = PlayerPrefs.GetInt("Music") == 1;
    this.currentMusicSetting.SetText(Translation.GetText(flag ? "on" : "off"));
    this.musicToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleMusicSetting));
    this.musicToggle.isOn = flag;
  }

  private void OnToggleMusicSetting(bool enable)
  {
    if (enable)
    {
      PlayerPrefs.SetInt("Music", 1);
      this.currentMusicSetting.SetText(Translation.GetText("on"));
    }
    else
    {
      PlayerPrefs.SetInt("Music", 0);
      this.currentMusicSetting.SetText(Translation.GetText("off"));
    }
    GameObject.Find("AudioController").GetComponent<AudioController>().LoadBackgroundMusic(AudioController.SoundToPlay.MENU_BACKGROUND);
  }

  private void PopulateSFXSetting()
  {
    bool flag = PlayerPrefs.GetInt("SFX") == 0;
    this.currentSFXSetting.SetText(Translation.GetText(flag ? "on" : "off"));
    this.sfxToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSFXSetting));
    this.sfxToggle.isOn = flag;
  }

  private void OnToggleSFXSetting(bool enable)
  {
    if (enable)
    {
      PlayerPrefs.SetInt("SFX", 0);
      this.currentSFXSetting.SetText(Translation.GetText("on"));
    }
    else
    {
      PlayerPrefs.SetInt("SFX", 1);
      this.currentSFXSetting.SetText(Translation.GetText("off"));
    }
  }

  private void PopulateGraphicsOption()
  {
    SceneController.QualityLevel quality = (SceneController.QualityLevel) PlayerPrefs.GetInt("MatchGraphicsQualityLevel");
    this.currentGraphicsSetting.SetText(quality.GetTranslation());
    foreach (SceneController.QualityLevel availableQualityOption in DontDestroySingleton<SceneController>.Instance.AvailableQualityOptions)
      this.graphicsDropdown.options.Add(new TMP_Dropdown.OptionData(availableQualityOption.GetTranslation()));
    this.graphicsDropdown.SetValueWithoutNotify(DontDestroySingleton<SceneController>.Instance.AvailableQualityOptions.IndexOf(quality));
    this.graphicsDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnGraphicsValueChanged));
  }

  private void OnGraphicsValueChanged(int index)
  {
    DontDestroySingleton<SceneController>.Instance.SetQualityLevel(index);
    this.currentGraphicsSetting.SetText(DontDestroySingleton<SceneController>.Instance.AvailableQualityOptions[index].GetTranslation());
  }

  private void PopulateResolutionOption()
  {
    this.resolutionRow.SetActive(false);
    if (!Save.SaveSlotLoaded)
    {
      this.PopulateResolutions();
      Resolution currentResolution = Screen.currentResolution;
      this.currentResolutionSetting.SetText("{0}x{1}", (float) currentResolution.width, (float) currentResolution.height);
      for (int index = 0; index < this.resolutions.Count; ++index)
      {
        Resolution resolution = this.resolutions[index];
        this.resolutionDropdown.options.Add(new TMP_Dropdown.OptionData($"{resolution.width}x{resolution.height}"));
      }
      for (int index = 0; index < this.resolutions.Count; ++index)
      {
        Resolution resolution = this.resolutions[index];
        int height1 = resolution.height;
        resolution = Screen.currentResolution;
        int height2 = resolution.height;
        if (height1 == height2)
          this.resolutionDropdown.SetValueWithoutNotify(index);
      }
      this.resolutionDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnResolutionsValueChanged));
    }
    this.resolutionRow.SetActive(!Save.SaveSlotLoaded);
  }

  private void PopulateFullScreenModeOption()
  {
    this.fullScreenModeRow.SetActive(false);
    if (!Save.SaveSlotLoaded)
    {
      FullScreenMode fullScreenMode = Screen.fullScreenMode;
      foreach (FullScreenMode screenMode in this.screenModes)
        this.fullScreenModeDropdown.options.Add(new TMP_Dropdown.OptionData(screenMode.GetTranslation()));
      this.fullScreenModeDropdown.SetValueWithoutNotify((int) fullScreenMode);
      this.currentFullScreenModeSetting.SetText(fullScreenMode.GetTranslation());
      this.fullScreenModeDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnFullScreenModeValueChanged));
    }
    this.fullScreenModeRow.SetActive(!Save.SaveSlotLoaded);
  }

  private void PopulateResolutions()
  {
    RefreshRate refreshRate = new RefreshRate()
    {
      numerator = 60,
      denominator = 1
    };
    this.resolutions = new List<Resolution>()
    {
      new Resolution()
      {
        width = 1280 /*0x0500*/,
        height = 720,
        refreshRateRatio = refreshRate
      },
      new Resolution()
      {
        width = 1366,
        height = 768 /*0x0300*/,
        refreshRateRatio = refreshRate
      },
      new Resolution()
      {
        width = 1440,
        height = 900,
        refreshRateRatio = refreshRate
      },
      new Resolution()
      {
        width = 1920,
        height = 1080,
        refreshRateRatio = refreshRate
      },
      new Resolution()
      {
        width = 2560 /*0x0A00*/,
        height = 1440,
        refreshRateRatio = refreshRate
      },
      new Resolution()
      {
        width = 3840 /*0x0F00*/,
        height = 2160,
        refreshRateRatio = refreshRate
      }
    };
  }

  private void OnResolutionsValueChanged(int index)
  {
    Resolution resolution = this.resolutions[index];
    Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.FullScreenWindow);
    this.currentResolutionSetting.SetText("{0}x{1}", (float) resolution.width, (float) resolution.height);
    this.StartCoroutine(App.ReloadSceneToMainMenu());
  }

  private void OnFullScreenModeValueChanged(int index)
  {
    FullScreenMode screenMode = this.screenModes[index];
    Screen.fullScreenMode = screenMode;
    this.currentFullScreenModeSetting.SetText(screenMode.GetTranslation());
    this.StartCoroutine(App.ReloadSceneToMainMenu());
  }

  private void PopulateLanguageOption()
  {
    this.languageDropdown.Populate(App.instance.CustomerLang);
    this.currentLanguageSetting.SetText(Translation.GetLanguageName(App.instance.CustomerLang));
  }

  private void PopulateCurrencyOption()
  {
    foreach (KeyValuePair<short, string> availableCurrency in Constants.AvailableCurrencies)
    {
      this.currencyDropdown.options.Add(new TMP_Dropdown.OptionData(availableCurrency.Value));
      if (availableCurrency.Value == App.CurrencySymbol)
      {
        this.currentCurrencySetting.SetText(availableCurrency.Value);
        this.currencyDropdown.SetValueWithoutNotify(this.currencyDropdown.options.Count - 1);
      }
    }
    this.currencyDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnCurrencyOptionChanged));
  }

  private void OnCurrencyOptionChanged(int index)
  {
    short num = (short) (index + 1);
    this.currentCurrencySetting.SetText(Constants.AvailableCurrencies[num]);
    MonetaryHelpers.SetCurrency(num);
    if (!Save.SaveSlotLoaded)
      return;
    int screenID = global::UI.Mode == GameMode.Club ? 4 : 106;
    global::UI.GetInstance().ChangeScreen(screenID);
    ManagedClub.CashBalanceChanged();
  }

  private void PopulateImagesOption() => this.displayImagesRow.SetActive(false);

  private void OnToggleDisplayImagesOption(bool enable)
  {
    if (enable)
    {
      PlayerPrefs.SetInt("IMAGES", 0);
      this.currentDisplayImagesSetting.SetText(Translation.GetText("on"));
    }
    else
    {
      PlayerPrefs.SetInt("IMAGES", 1);
      this.currentDisplayImagesSetting.SetText(Translation.GetText("data-saving"));
    }
  }

  private void PopulateChangeNameOption()
  {
    this.currentName.SetText(ManagerList.GetName(0));
    this.changeNameButton.onClick.AddListener(new UnityAction(this.OnClickChangeName));
  }

  private void OnClickChangeName() => ModalController.Instance().ShowSettingsNameChangeModal();

  private void OnUsernameChanged() => this.currentName.SetText(ManagerList.GetName(0));

  private void PopulateRateAppOption()
  {
    bool flag = Application.isMobilePlatform && !ReviewController.Instance.GetHasReviewd();
    this.rateAppRow.SetActive(flag);
    if (!flag)
      return;
    this.rateAppButton.onClick.AddListener(new UnityAction(this.OnClickRateApp));
  }

  private void OnClickRateApp()
  {
    try
    {
      if (Application.platform == RuntimePlatform.Android)
      {
        Application.OpenURL("market://details?id=" + Application.identifier);
        ReviewController.Instance.SetHasReviewed(true);
      }
      else
      {
        int platform = (int) Application.platform;
      }
    }
    catch (Exception ex)
    {
    }
  }

  private void OnClickLeaveFeedback() => ModalController.Instance().ShowFeedbackModal();

  private void PopulateRestorePurchasesOption()
  {
    this.restorePurchasesRow.gameObject.SetActive(false);
  }

  private void OnClickRestorePurchases()
  {
  }

  private void OnClickTermsAndConditions()
  {
    Application.OpenURL("https://www.soccermanager.com/terms/");
  }

  private void OnClickPrivacyPolicy()
  {
    Application.OpenURL("https://www.soccermanager.com/privacy/");
  }

  private void OnClickDataDelete() => ModalController.Instance().ShowDataDeletionModal();

  private void OnClickDataRequest() => ModalController.Instance().ShowDataRequestModal();

  private void PopulateDataPackOption()
  {
    if (!Save.SaveSlotLoaded)
    {
      this.dataPackButton.GetComponentInChildren<TMP_Text>().SetText(DataPackController.GetInstance().GetSelectedDataPackName());
      this.dataPackButton.onClick.AddListener(new UnityAction(this.OnClickDataPack));
    }
    this.dataPackRow.SetActive(!Save.SaveSlotLoaded);
  }

  private void OnClickDataPack() => ModalController.Instance().ShowDataPackModal();

  private void PopulateTargetedAdsSetting() => this.targetedAdsRow.SetActive(false);

  private void ChangeTermsAcceptedFromSettings()
  {
    ConsentForm.ShowPrivacyOptionsForm((Action<FormError>) (showError =>
    {
      if (showError != null)
        Debug.LogError((object) ("Error showing privacy options form with error: " + showError.Message));
      this.targetedAdsButton.interactable = ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
    }));
  }

  private void PopulateSaveOption()
  {
    if (Save.SaveSlotLoaded)
      this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSave));
    this.saveButton.gameObject.SetActive(Save.SaveSlotLoaded);
  }

  private void OnClickSave()
  {
    this.saveButton.interactable = false;
    Save.SaveData(Save.CurrentSlot);
  }

  private void PopulateExitOption()
  {
    if (Save.SaveSlotLoaded)
      this.exitButton.onClick.AddListener(new UnityAction(App.instance.ExitGame));
    this.exitButton.gameObject.SetActive(Save.SaveSlotLoaded);
  }

  private void OnClickHelp() => ModalController.Instance().ShowHelpModal();

  private void PopulateCopyUserIDOption()
  {
    this.copyUserIDButton.GetComponentInChildren<TMP_Text>().SetText(CustomerDataController.Instance.GetCurUserID());
    this.copyUserIDButton.onClick.AddListener(new UnityAction(this.OnClickCopyUserID));
  }

  private void OnClickCopyUserID()
  {
    Helpers.CopyToClipboard(CustomerDataController.Instance.GetCurUserID());
  }
}
