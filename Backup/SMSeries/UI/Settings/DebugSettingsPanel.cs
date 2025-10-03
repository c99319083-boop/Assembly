// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Settings.DebugSettingsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using GBug;
using SMBotPlayer;
using SMSeries.UI.Desktop;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Settings;

public class DebugSettingsPanel : MonoBehaviour
{
  [SerializeField]
  private Transform debugSettings;
  [SerializeField]
  private GameObject dataPackDebug;
  [SerializeField]
  private GameObject sideBarRow;
  [SerializeField]
  private Toggle sideBarToggle;
  [SerializeField]
  private TMP_Text currentSideBarSetting;

  public void Populate()
  {
    this.PopulateSideBarOption();
    this.ChangeCultureSetting();
    this.DeletePlayerPrefsSetting();
    this.FetchLatestCustomerDataSetting();
    this.LoadInterstitialSetting();
    this.ShowInterstitialAdSetting();
    this.ShowRewardAdSetting();
    this.ShadowSetting();
    this.GarbageCollectionSetting();
    this.MemoryDebugSetting();
    this.SMBotSetting();
    this.ProfilerSetting();
    this.ToggleZuluModeSetting();
    this.ToggleDebugToolSetting();
    this.ToggleDataPackPanel();
    this.ToggleVIPSetting();
    this.ToggleAutomaticTutorialsSetting();
    this.ToggleReporterSetting();
    if (Game.GetCurrentUserClubID() != (short) -1)
    {
      this.MatchDayTypeSetting();
      this.FastPitchSetting();
      this.ForceResultsSetting();
      this.DebugToolsSetting();
    }
    else
      this.DisableInGameDebugSettings();
  }

  private void PopulateSideBarOption()
  {
    this.sideBarRow.SetActive(false);
    if (Save.SaveSlotLoaded)
    {
      bool sideBarEnabled = DesktopCanvas.SideBarEnabled;
      this.currentSideBarSetting.SetText(Translation.GetText(sideBarEnabled ? "on" : "off"));
      this.sideBarToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleSideBarSetting));
      this.sideBarToggle.isOn = sideBarEnabled;
    }
    this.sideBarRow.SetActive(Save.SaveSlotLoaded);
  }

  private void OnToggleSideBarSetting(bool enable)
  {
    if (enable)
    {
      PlayerPrefs.SetInt("SideBar", 0);
      this.currentSideBarSetting.SetText(Translation.GetText("on"));
    }
    else
    {
      PlayerPrefs.SetInt("SideBar", 1);
      this.currentSideBarSetting.SetText(Translation.GetText("off"));
    }
    UnityEngine.Object.FindObjectOfType<DesktopCanvas>().ToggleSideBar(enable);
  }

  private void ChangeCultureSetting()
  {
    this.debugSettings.Find("ChangeCulture/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Change Culture";
    this.debugSettings.Find("ChangeCulture/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      GameObject modalPrefab = UnityEngine.Resources.Load<GameObject>("DebugCultureInfo");
      ModalController.Instance().DisplayModal(modalPrefab);
    }));
  }

  private void DeletePlayerPrefsSetting()
  {
    this.debugSettings.Find("DeletePlayerPrefs/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Delete Player Prefs";
    this.debugSettings.Find("DeletePlayerPrefs/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      PlayerPrefs.DeleteAll();
      ModalController.Instance().CloseAllModals();
    }));
  }

  private void FetchLatestCustomerDataSetting()
  {
    Transform original = this.debugSettings.Find("DeletePlayerPrefs");
    Transform transform = UnityEngine.Object.Instantiate<Transform>(original, original.parent);
    transform.SetAsFirstSibling();
    transform.Find("Cell0/Text").GetComponent<TMP_Text>().SetText("Fetch Latest Customer Data");
    Button component = transform.Find("Cell2/Image/Button_Secondary").GetComponent<Button>();
    component.onClick.AddListener(new UnityAction(CustomerDataController.Instance.FetchLatestCustomerData));
    component.transform.Find("Container/Text").GetComponent<TMP_Text>().SetText("Fetch");
  }

  private void LoadInterstitialSetting()
  {
    this.debugSettings.Find("LoadInterstitalVideo/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Load Interstitial Ad";
    this.debugSettings.Find("LoadInterstitalVideo/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => AdsController.Instance.ShowInterstitial()));
  }

  private void ShowInterstitialAdSetting()
  {
    this.debugSettings.Find("ShowInterstitalVideo/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Show Interstitial Ad";
    this.debugSettings.Find("ShowInterstitalVideo/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => AdsController.Instance.ShowInterstitial()));
  }

  private void ShowRewardAdSetting()
  {
    this.debugSettings.Find("ShowRewardVideo/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Show Reward Video";
    this.debugSettings.Find("ShowRewardVideo/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => AdMobController.Instance.ShowAd(RewardVideoType.FreePackRewardVideoCreditsOne)));
  }

  private void FastPitchSetting()
  {
    Transform transform = this.debugSettings.Find("FastPitch");
    transform.gameObject.SetActive(Save.SaveSlotLoaded);
    transform.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().text = "DEBUG: Fast 2D Pitch";
    Button component = transform.transform.Find("Cell2/Image/Button_Secondary").GetComponent<Button>();
    TextMeshProUGUI buttonText = component.transform.Find("Container/Text").GetComponent<TextMeshProUGUI>();
    buttonText.text = App.debugFast2DPitchEngine ? "ON" : "OFF";
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => global::Settings.ToggleFast2DPitchEngine(buttonText)));
  }

  private void MatchDayTypeSetting()
  {
    this.debugSettings.Find("MatchdayType").gameObject.SetActive(true);
    this.debugSettings.Find("MatchdayType/Cell0/Text").GetComponent<TMP_Text>().text = "Matchday Type";
    Button component = this.debugSettings.Find("MatchdayType/Cell2/Image/Button_Secondary").GetComponent<Button>();
    TMP_Text buttonText = component.transform.Find("Container/Text").GetComponent<TMP_Text>();
    buttonText.text = Game.instance.CurrentManagedClub.MatchdayType != MatchdayType.EngineQuick ? "2D Pitch" : "Quick Engine";
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      global::Settings.ToggleMatchdayType();
      buttonText.text = Game.instance.CurrentManagedClub.MatchdayType.GetTranslation();
    }));
  }

  private void ForceResultsSetting()
  {
    this.debugSettings.Find("ForceResults").gameObject.SetActive(true);
    this.debugSettings.Find("ForceResults/Cell0/Text").GetComponent<TMP_Text>().text = "Force Results";
    Button component = this.debugSettings.Find("ForceResults/Cell2/Image/Button_Secondary").GetComponent<Button>();
    TMP_Text buttonText = component.transform.Find("Container/Text").GetComponent<TMP_Text>();
    buttonText.text = Game.debugForceResults.GetTranslation();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      global::Settings.ToggleForceResults();
      buttonText.text = Game.debugForceResults.GetTranslation();
    }));
  }

  private void ToggleVIPSetting()
  {
  }

  private void ToggleAutomaticTutorialsSetting()
  {
  }

  private void ToggleReporterSetting()
  {
    Transform original = this.debugSettings.Find("ChangeCulture");
    Button button = UnityEngine.Object.Instantiate<Transform>(original, original.parent).Find("Cell2/Image/Button_Secondary").GetComponent<Button>();
    button.GetComponentInChildren<TMP_Text>().text = Reporter.ReporterEnabled ? "Enabled" : "Disabled";
    button.onClick.AddListener((UnityAction) (() =>
    {
      Reporter.ReporterEnabled = !Reporter.ReporterEnabled;
      button.GetComponentInChildren<TMP_Text>().text = Reporter.ReporterEnabled ? "Enabled" : "Disabled";
    }));
  }

  private void DisableInGameDebugSettings()
  {
    this.debugSettings.Find("MatchdayType").gameObject.SetActive(false);
    this.debugSettings.Find("ChangeClub").gameObject.SetActive(false);
    this.debugSettings.Find("ForceResults").gameObject.SetActive(false);
    this.debugSettings.Find("DebugTools").gameObject.SetActive(false);
  }

  private void DebugToolsSetting()
  {
    this.debugSettings.Find("DebugTools").gameObject.SetActive(true);
    this.debugSettings.Find("DebugTools/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Debug Tools";
    this.debugSettings.Find("DebugTools/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.RemoveAllListeners();
    this.debugSettings.Find("DebugTools/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      DebugTools.DrawDebugTools();
      global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools").gameObject.SetActive(true);
      ModalController.Instance().CloseAllModals();
    }));
  }

  private void ShadowSetting()
  {
    this.debugSettings.Find("Shadows/Cell0/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("shadows");
    Transform shadowButton = this.debugSettings.Find("Shadows/Cell2/Image/Button_Secondary");
    if (PlayerPrefs.GetInt("ShadowsEnabled") == 0)
    {
      shadowButton.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("off");
      shadowButton.GetComponent<Image>().color = Helpers.HexToColour("8B0000FF");
    }
    else
    {
      shadowButton.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("on");
      shadowButton.GetComponent<Image>().color = Helpers.HexToColour("009D05FF");
    }
    shadowButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::Settings.ToggleShadows(shadowButton)));
  }

  private void GarbageCollectionSetting()
  {
    this.debugSettings.Find("RunGarbageCollection/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Run Garbage Collection";
    this.debugSettings.Find("RunGarbageCollection/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.RemoveAllListeners();
    this.debugSettings.Find("RunGarbageCollection/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ForceGarbageCollection()));
  }

  public void ForceGarbageCollection()
  {
    UnityEngine.Resources.UnloadUnusedAssets();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  private void MemoryDebugSetting()
  {
    this.debugSettings.Find("Memory Debug Tools/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Memory Debug Tools";
    this.debugSettings.Find("Memory Debug Tools/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => IngameMemoryViewer.OpenIngameMemViewer()));
  }

  private void SMBotSetting()
  {
    this.debugSettings.Find("SMBot/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "SM Bot";
    if (Save.CurrentSlot != -1)
      return;
    TextMeshProUGUI smbotButton = this.debugSettings.Find("SMBot/Cell2/Image/Button_Secondary/Container/Text").GetComponent<TextMeshProUGUI>();
    smbotButton.text = "Enable";
    this.debugSettings.Find("SMBot/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      GameObject gameObject = GameObject.Find("SMBot(Clone)");
      if (!(bool) (UnityEngine.Object) gameObject)
      {
        this.StartCoroutine(SMBot.CreateSMBot());
        smbotButton.text = "Disable";
      }
      else
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
        smbotButton.text = "Enable";
      }
    }));
  }

  private void ProfilerSetting()
  {
    this.debugSettings.Find("Profiler/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Profiler";
    this.debugSettings.Find("Profiler/Cell2/Image/Button_Secondary/Container/Text").GetComponent<TextMeshProUGUI>().text = "Enable";
    this.debugSettings.Find("Profiler/Cell2/Image/Button_Secondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      GameObject gameObject = GameObject.Find("Profiler(Clone)");
      if (!(bool) (UnityEngine.Object) gameObject)
        UnityEngine.Object.Instantiate<GameObject>((GameObject) UnityEngine.Resources.Load("Profiler"));
      else
        UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
    }));
  }

  private void ToggleZuluModeSetting()
  {
    this.debugSettings.Find("ZuluMode/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Toggle Zulu Mode";
    Transform button = this.debugSettings.Find("ZuluMode/Cell2/Image/Button_Secondary");
    button.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = Constants.ZULU_MODE ? "Enabled" : "Disabled";
    button.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      Constants.ZULU_MODE = !Constants.ZULU_MODE;
      button.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = Constants.ZULU_MODE ? "Enabled" : "Disabled";
      Translation.LoadTranslationFromFile();
      global::UI.GetInstance().ShowGenericLoading();
      this.StartCoroutine(App.ReloadSceneToMainMenu());
    }));
  }

  private void ToggleDebugToolSetting()
  {
    Transform original = this.debugSettings.Find("ChangeCulture");
    Transform transform = UnityEngine.Object.Instantiate<Transform>(original, original.parent);
    transform.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Enable Debug Tool";
    Button component = transform.Find("Cell2/Image/Button_Secondary").GetComponent<Button>();
    component.transform.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = "Enable";
    component.onClick.AddListener((UnityAction) (() =>
    {
      if (DebugToolController.Initialised)
        return;
      DebugToolController.InitialiseTool();
    }));
  }

  private void ToggleDataPackPanel()
  {
    this.debugSettings.Find("DataPack/Cell0/Text").GetComponent<TextMeshProUGUI>().text = "Data Pack Debug";
    Transform transform = this.debugSettings.Find("DataPack/Cell2/Image/Button_Secondary");
    transform.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = "Open";
    transform.GetComponent<Button>().onClick.AddListener((UnityAction) (() => UnityEngine.Object.Instantiate<GameObject>(this.dataPackDebug)));
  }
}
