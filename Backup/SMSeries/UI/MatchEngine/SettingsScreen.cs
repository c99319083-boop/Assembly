// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchEngine.SettingsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchEngine;

public class SettingsScreen : MonoBehaviour
{
  [Header("Toggles")]
  [SerializeField]
  private Toggle matchView;
  [SerializeField]
  private TMP_Text currentMatchView;
  [SerializeField]
  private Toggle highlightView;
  [SerializeField]
  private TMP_Text currentHighlightView;
  [SerializeField]
  private Toggle replay;
  [SerializeField]
  private TMP_Text currentReplay;
  [SerializeField]
  private Toggle playerFitness;
  [SerializeField]
  private TMP_Text currentPlayerFitness;
  [Header("Dropdowns")]
  [SerializeField]
  private TMP_Dropdown highlightMode;
  [SerializeField]
  private TMP_Dropdown cameraMode;
  [SerializeField]
  private TMP_Dropdown graphics;
  [SerializeField]
  private TMP_Dropdown matchSpeed;
  [SerializeField]
  private TMP_Dropdown playerNames;
  [Header("Debug")]
  [SerializeField]
  private Button debug1;
  [SerializeField]
  private Button debug2;

  public static void Populate() => UnityEngine.Object.FindObjectOfType<SettingsScreen>(true).PopulateObjects();

  public void PopulateObjects()
  {
    this.PopulateMatchViewOption();
    this.PopulateHighlightViewOption();
    this.PopulateHighlightOption();
    this.PopulateMatchSpeedOption();
    this.PopulateReplayOption();
    this.PopulateCameraModeOption();
    this.PopulateGraphicsOption();
    this.PopulatePlayerNamesOption();
    this.PopulatePlayerFitnessOption();
  }

  private void PopulateMatchViewOption()
  {
    this.currentMatchView.SetText(Translation.GetText(SeController.instance.currentMatchView == SeController.MatchViewType.View_3D ? "3d" : "2d"));
    this.matchView.onValueChanged.AddListener(new UnityAction<bool>(this.OnMatchViewValueChanged));
    this.matchView.isOn = SeController.instance.currentMatchView == SeController.MatchViewType.View_3D;
  }

  private void OnMatchViewValueChanged(bool enable)
  {
    if (enable)
    {
      AnalyticsController.LogEvent("matchView", "viewType", "view_3D");
      SeController.instance.currentMatchView = SeController.MatchViewType.View_3D;
      PlayerPrefs.SetInt("MatchViewSetting", 1);
    }
    else
    {
      AnalyticsController.LogEvent("matchView", "viewType", "view_2D");
      SeController.instance.currentMatchView = SeController.MatchViewType.View_2D;
      PlayerPrefs.SetInt("MatchViewSetting", 2);
    }
    this.currentMatchView.SetText(Translation.GetText(enable ? "3d" : "2d"));
  }

  private void PopulateHighlightViewOption()
  {
    this.currentHighlightView.SetText(Translation.GetText(PlayerPrefs.GetInt("HighlightViewSetting") == 1 ? "3d" : "2d"));
    this.highlightView.onValueChanged.AddListener(new UnityAction<bool>(this.OnHighlightViewValueChanged));
    this.highlightView.isOn = SeController.instance.currentHighlightView == SeController.MatchViewType.View_3D;
  }

  private void OnHighlightViewValueChanged(bool enable)
  {
    if (enable)
    {
      AnalyticsController.LogEvent("matchHighlightView", "viewType", "view_3D");
      SeController.instance.currentHighlightView = SeController.MatchViewType.View_3D;
      PlayerPrefs.SetInt("HighlightViewSetting", 1);
    }
    else
    {
      AnalyticsController.LogEvent("matchHighlightView", "viewType", "view_2D");
      SeController.instance.currentHighlightView = SeController.MatchViewType.View_2D;
      PlayerPrefs.SetInt("HighlightViewSetting", 2);
    }
    this.currentHighlightView.SetText(Translation.GetText(enable ? "3d" : "2d"));
  }

  private void PopulateHighlightOption()
  {
    this.highlightMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("all")));
    this.highlightMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("key-highlight")));
    this.highlightMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("extended")));
    this.highlightMode.value = PlayerPrefs.GetInt("HighlightMode_1.0.5");
    this.highlightMode.onValueChanged.AddListener(new UnityAction<int>(this.OnHighlightValueChanged));
  }

  private void OnHighlightValueChanged(int index)
  {
    switch (index)
    {
      case 0:
        AnalyticsController.LogEvent("matchHighlightType", "highlightType", "highlight_All");
        SeController.highlightMode = 0;
        PlayerPrefs.SetInt("HighlightMode_1.0.5", SeController.highlightMode);
        break;
      case 1:
        AnalyticsController.LogEvent("matchHighlightType", "highlightType", "highlight_Key");
        SeController.highlightMode = 1;
        PlayerPrefs.SetInt("HighlightMode_1.0.5", SeController.highlightMode);
        break;
      case 2:
        AnalyticsController.LogEvent("matchHighlightType", "highlightType", "highlight_Extended");
        SeController.highlightMode = 2;
        PlayerPrefs.SetInt("HighlightMode_1.0.5", SeController.highlightMode);
        break;
    }
  }

  private void PopulateMatchSpeedOption()
  {
    this.matchSpeed.options.Add(new TMP_Dropdown.OptionData("x1"));
    this.matchSpeed.options.Add(new TMP_Dropdown.OptionData("x4"));
    this.matchSpeed.options.Add(new TMP_Dropdown.OptionData("x10"));
    this.matchSpeed.options.Add(new TMP_Dropdown.OptionData("x30"));
    this.matchSpeed.options.Add(new TMP_Dropdown.OptionData("x90"));
    this.matchSpeed.value = SeController.instance.SpeedLevel;
    this.matchSpeed.onValueChanged.AddListener(new UnityAction<int>(this.OnMatchSpeedValueChanged));
  }

  private void OnMatchSpeedValueChanged(int index)
  {
    int num = index;
    SeController.instance.SpeedLevel = num;
    PlayerPrefs.SetInt("MatchSpeed", SeController.instance.SpeedLevel);
    AnalyticsController.LogEvent("matchSpeedChange", "speedLevel", $"speed_{SeController.instance.MatchSpeeds[SeController.instance.SpeedLevel].ToString()}x");
  }

  private void PopulateReplayOption()
  {
    this.currentReplay.SetText(Translation.GetText(SeController.instance.replaysEnabled == SeController.eReplayType.Enabled ? "on" : "off"));
    this.replay.isOn = SeController.instance.replaysEnabled == SeController.eReplayType.Enabled;
    this.replay.onValueChanged.AddListener(new UnityAction<bool>(this.OnReplayValueChanged));
  }

  private void OnReplayValueChanged(bool enable)
  {
    if (enable)
    {
      SeController.instance.replaysEnabled = SeController.eReplayType.Enabled;
      PlayerPrefs.SetInt("ReplayEnabledSetting", 1);
    }
    else
    {
      SeController.instance.replaysEnabled = SeController.eReplayType.Disabled;
      PlayerPrefs.SetInt("ReplayEnabledSetting", 2);
    }
    this.currentReplay.SetText(Translation.GetText(enable ? "on" : "off"));
  }

  private void PopulateCameraModeOption()
  {
    this.cameraMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("tv")));
    this.cameraMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("panoramic")));
    this.cameraMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("overview")));
    this.cameraMode.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("stand")));
    this.cameraMode.value = (int) SeController.instance.currentCameraMode;
    this.cameraMode.onValueChanged.AddListener(new UnityAction<int>(this.OnCameraModeValueChanged));
  }

  private void OnCameraModeValueChanged(int index)
  {
    CameraMode cameraMode = (CameraMode) index;
    SeController.instance.currentCameraMode = cameraMode;
    PlayerPrefs.SetInt("MatchCameraModeSetting", (int) cameraMode);
  }

  private void PopulateGraphicsOption()
  {
    foreach (SceneController.QualityLevel availableQualityOption in DontDestroySingleton<SceneController>.Instance.AvailableQualityOptions)
      this.graphics.options.Add(new TMP_Dropdown.OptionData(availableQualityOption.GetTranslation()));
    this.graphics.value = DontDestroySingleton<SceneController>.Instance.AvailableQualityOptions.IndexOf((SceneController.QualityLevel) PlayerPrefs.GetInt("MatchGraphicsQualityLevel"));
    this.graphics.onValueChanged.AddListener(new UnityAction<int>(this.OnGraphicsValueChanged));
  }

  private void OnGraphicsValueChanged(int index)
  {
    DontDestroySingleton<SceneController>.Instance.SetQualityLevel(index);
  }

  private void PopulatePlayerNamesOption()
  {
    this.playerNames.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("off")));
    this.playerNames.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("menu-players-on-ball")));
    this.playerNames.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("menu-show-player-names")));
    this.playerNames.value = PlayerPrefs.GetInt("ShowPlayerNames");
    this.playerNames.onValueChanged.AddListener(new UnityAction<int>(this.OnPlayerNamesValueChanged));
  }

  private void OnPlayerNamesValueChanged(int index)
  {
    this.StartCoroutine(this.SwitchNameMode(index));
    switch (index)
    {
      case 0:
        SeController.instance.ShouldHidePlayerNames = true;
        PlayerPrefs.SetInt("ShowPlayerNames", 0);
        break;
      case 1:
        SeController.instance.ShouldShowPlayerNames = true;
        PlayerPrefs.SetInt("ShowPlayerNames", 1);
        break;
      case 2:
        SeController.instance.ShouldShowAllPlayerNames = true;
        PlayerPrefs.SetInt("ShowPlayerNames", 2);
        break;
    }
    Action<bool, bool, bool> onShowNameChange = MatchdayData.instance.OnShowNameChange;
    if (onShowNameChange == null)
      return;
    onShowNameChange(SeController.instance.ShouldHidePlayerNames, SeController.instance.ShouldShowPlayerNames, SeController.instance.ShouldShowAllPlayerNames);
  }

  private void PopulatePlayerFitnessOption()
  {
    this.playerFitness.onValueChanged.AddListener(new UnityAction<bool>(this.OnPlayerFitnessValueChanged));
    this.playerFitness.isOn = SeController.instance.ShouldShowPlayerFitness;
    this.currentPlayerFitness.SetText(Translation.GetText(SeController.instance.ShouldShowPlayerFitness ? "on" : "off"));
  }

  private void OnPlayerFitnessValueChanged(bool enable)
  {
    SeController.instance.ShouldShowPlayerFitness = enable;
    PlayerPrefs.SetInt("ShowPlayerFitness", enable ? 1 : 0);
    this.currentPlayerFitness.SetText(Translation.GetText(enable ? "on" : "off"));
  }

  private IEnumerator SwitchNameMode(int val)
  {
    SeController.instance.ShouldShowPlayerNames = true;
    yield return (object) new WaitForSeconds(0.2f);
    switch (val)
    {
      case 0:
        SeController.instance.ShouldHidePlayerNames = true;
        SeController.instance.ShouldShowPlayerNames = false;
        break;
      case 1:
        SeController.instance.ShouldHidePlayerNames = false;
        SeController.instance.ShouldShowPlayerNames = true;
        break;
      case 2:
        SeController.instance.ShouldHidePlayerNames = false;
        SeController.instance.ShouldShowPlayerNames = false;
        SeController.instance.ShouldShowAllPlayerNames = true;
        break;
    }
    Action<bool, bool, bool> onShowNameChange = MatchdayData.instance.OnShowNameChange;
    if (onShowNameChange != null)
      onShowNameChange(SeController.instance.ShouldHidePlayerNames, SeController.instance.ShouldShowPlayerNames, SeController.instance.ShouldShowAllPlayerNames);
  }
}
