// Decompiled with JetBrains decompiler
// Type: DebugTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DebugTools : MonoBehaviour
{
  private static DebugTools.CheckpointType SaveCheckpointType;
  private static DateTime DateLastSaved;
  private static int LastSaveMonth;
  private static bool SavedThisSeason;
  private static bool runTraining;
  private DateTime theDate;
  private static StreamWriter sw;
  private static DateTime simStartDateTime;
  private static string textFileName;

  public void Update()
  {
    if (!(this.theDate != Game.instance.CurrentDate))
      return;
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject;
    gameObject.transform.Find("Panel/MainPanel/InputDay").GetComponent<InputField>().SetTextWithoutNotify(Game.instance.CurrentDate.Day.ToString());
    gameObject.transform.Find("Panel/MainPanel/InputMonth").GetComponent<InputField>().SetTextWithoutNotify(Game.instance.CurrentDate.Month.ToString());
    gameObject.transform.Find("Panel/MainPanel/InputYear").GetComponent<InputField>().SetTextWithoutNotify(Game.instance.CurrentDate.Year.ToString());
    this.theDate = Game.instance.CurrentDate;
  }

  public static void EnableSaveShapshots(DebugTools.CheckpointType checkpointType)
  {
    Save.EnableSaveSnapshots = true;
    DebugTools.SaveCheckpointType = checkpointType;
  }

  public static void DrawDebugTools()
  {
    Transform tools = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools));
    Transform panel = tools.transform.Find("Panel/MainPanel");
    tools.gameObject.SetActive(false);
    panel.Find("Continue").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("Continue").GetComponent<Button>().onClick.AddListener((UnityAction) (async () =>
    {
      tools.Find("Overlay").gameObject.SetActive(true);
      int result1;
      int result2;
      int result3;
      if (int.TryParse(panel.Find("InputDay").GetComponent<InputField>().text, out result1) & int.TryParse(panel.Find("InputMonth").GetComponent<InputField>().text, out result2) & int.TryParse(panel.Find("InputYear").GetComponent<InputField>().text, out result3))
        await DebugTools.DoContinue(new DateTime(result3, result2, result1));
      else
        Helpers.ShowToast("Invalid date pal");
      tools.Find("Overlay").gameObject.SetActive(false);
    }));
    panel.Find("AdvanceOneMonth").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceOneMonth").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(1, DebugTools.AdvanceUnit.Months)));
    panel.Find("AdvanceThreeMonths").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceThreeMonths").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(3, DebugTools.AdvanceUnit.Months)));
    panel.Find("AdvanceSixMonths").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceSixMonths").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(6, DebugTools.AdvanceUnit.Months)));
    panel.Find("AdvanceTwelveMonths").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceTwelveMonths").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(12, DebugTools.AdvanceUnit.Months)));
    panel.Find("AdvanceOneDay").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceOneDay").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(1, DebugTools.AdvanceUnit.Days)));
    panel.Find("AdvanceThreeDays").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceThreeDays").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(3, DebugTools.AdvanceUnit.Days)));
    panel.Find("AdvanceSevenDays").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceSevenDays").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(7, DebugTools.AdvanceUnit.Days)));
    panel.Find("AdvanceFourteenDays").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("AdvanceFourteenDays").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.AdvanceSkipToDate(14, DebugTools.AdvanceUnit.Days)));
    Transform transform1 = panel.Find("AdvanceEndSeason");
    DateTime lastFixtureDate = Game.CurrentUserClubData.GetLastLeagueFixtureDate();
    if (lastFixtureDate > DateTime.MinValue)
    {
      transform1.Find("Text").GetComponent<UnityEngine.UI.Text>().text = "Last Fixture: " + lastFixtureDate.ToString("dd-MM-yyyy");
      Button component = transform1.GetComponent<Button>();
      component.onClick.RemoveAllListeners();
      component.onClick.AddListener((UnityAction) (() => DebugTools.SetSkipToDate(lastFixtureDate)));
    }
    else
      transform1.gameObject.SetActive(false);
    tools.Find("Panel/CloseButton").GetComponent<Button>().onClick.RemoveAllListeners();
    tools.Find("Panel/CloseButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => tools.gameObject.SetActive(false)));
    Transform transform2 = tools.Find("Panel/Tabs/Viewport/Content");
    transform2.Find("ScheduleTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("ScheduleTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.Schedule)));
    transform2.Find("FacilitiesTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("FacilitiesTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.Facilities)));
    transform2.Find("DataTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("DataTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.Data)));
    transform2.Find("PlayerTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("PlayerTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.Player)));
    transform2.Find("TrainingTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("TrainingTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.Training)));
    transform2.Find("InternationalTab").GetComponent<Button>().onClick.RemoveAllListeners();
    transform2.Find("InternationalTab").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ChangeTab(DebugTools.TabType.International)));
    DebugTools.ChangeTab(DebugTools.TabType.Schedule);
    panel.Find("SaveCheckpointsContainer/EnabledButton").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("SaveCheckpointsContainer/Options/WeekOption").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("SaveCheckpointsContainer/Options/MonthOption").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("SaveCheckpointsContainer/Options/SeasonOption").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.Find("SaveCheckpointsContainer/EnabledButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.ToggleSaveCheckpoints()));
    panel.Find("SaveCheckpointsContainer/Options/WeekOption").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.SelectCheckpointType(DebugTools.CheckpointType.Weekly)));
    panel.Find("SaveCheckpointsContainer/Options/MonthOption").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.SelectCheckpointType(DebugTools.CheckpointType.Monthly)));
    panel.Find("SaveCheckpointsContainer/Options/SeasonOption").GetComponent<Button>().onClick.AddListener((UnityAction) (() => DebugTools.SelectCheckpointType(DebugTools.CheckpointType.Seasonally)));
    DebugTools.SelectCheckpointType(DebugTools.CheckpointType.Monthly);
    Button component1 = panel.Find("SaveNowButton").GetComponent<Button>();
    component1.onClick.RemoveAllListeners();
    component1.onClick.AddListener((UnityAction) (() => Save.SaveData()));
    Button component2 = panel.Find("MattTestButton").GetComponent<Button>();
    component2.onClick.RemoveAllListeners();
    component2.onClick.AddListener((UnityAction) (() => DebugTools.MattTestButtonClick()));
    Button tutorialButton = panel.Find("TutorialModeButton").GetComponent<Button>();
    tutorialButton.onClick.RemoveAllListeners();
    tutorialButton.onClick.AddListener((UnityAction) (() => DebugTools.ToggleTutorialModeEnabled(tutorialButton.transform)));
    panel.Find("TutorialClearHistoryButton").GetComponent<Button>().interactable = false;
    Button component3 = panel.Find("TestErrorModal").GetComponent<Button>();
    component3.onClick.RemoveAllListeners();
    component3.onClick.AddListener((UnityAction) (() => Debug.LogException(new Exception("Dan's test error"))));
    panel.Find("ManagerSelectModal/OpenButton").GetComponent<Button>().onClick.RemoveAllListeners();
    DebugTools.DrawMainDebug();
    if (global::UI.GetInstance().g_currentscreen != 0)
      tools.Find("Panel/Tabs/Viewport/Content/PlayerTab").gameObject.SetActive(true);
    else
      tools.Find("Panel/Tabs/Viewport/Content/PlayerTab").gameObject.SetActive(false);
  }

  private static void DebugLogFixture(Fixture fixture)
  {
    UnityEngine.Debug.Log((object) $"DebugLogFixture: {fixture.GetHomeTeamName()}({fixture.HomeTeamID}) v {fixture.GetAwayTeamName()}({fixture.AwayTeamID}), Date:{fixture.Time.ToShortDateString()}, competitionType:{fixture.competitiontype}, competitionID:{(int) fixture.CompetitionID}. Score:{fixture.homeActualScore}-{fixture.awayActualScore}");
  }

  private static void MattTestButtonClick()
  {
    ModalController.Instance().ShowLevelUpModal(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel);
  }

  private static void ToggleTutorialModeEnabled(Transform button)
  {
    TutorialController.DevelopmentTesting = !TutorialController.DevelopmentTesting;
    button.Find("Text").GetComponent<UnityEngine.UI.Text>().text = TutorialController.DevelopmentTesting ? "Tutorial Mode: Enabled" : "Tutorial Mode: Disabled";
    button.GetComponent<Image>().color = TutorialController.DevelopmentTesting ? Color.green : Color.red;
  }

  public static void ChangeTab(DebugTools.TabType tabType)
  {
    GameObject overlayCanvas = global::UI.GetInstance().OverlayCanvas;
    GameObject gameObject1 = overlayCanvas.transform.Find("DebugTools/Panel/MainPanel").gameObject;
    GameObject gameObject2 = overlayCanvas.transform.Find("DebugTools/Panel/FacilitiesPanel").gameObject;
    GameObject gameObject3 = overlayCanvas.transform.Find("DebugTools/Panel/DataPanel").gameObject;
    GameObject gameObject4 = overlayCanvas.transform.Find("DebugTools/Panel/PlayerPanel").gameObject;
    GameObject gameObject5 = overlayCanvas.transform.Find("DebugTools/Panel/TrainingPanel").gameObject;
    GameObject gameObject6 = overlayCanvas.transform.Find("DebugTools/Panel/InternationalPanel").gameObject;
    gameObject1.SetActive(false);
    gameObject2.SetActive(false);
    gameObject3.SetActive(false);
    gameObject4.SetActive(false);
    gameObject5.SetActive(false);
    gameObject6.SetActive(false);
    switch (tabType)
    {
      case DebugTools.TabType.Facilities:
        DebugTools.DrawFacilitiesDebug();
        break;
      case DebugTools.TabType.Player:
        DebugTools.DrawPlayerDebug();
        break;
      case DebugTools.TabType.Data:
        DebugTools.DrawDataTool();
        break;
      case DebugTools.TabType.Training:
        DebugTools.DrawTrainingTab();
        break;
      case DebugTools.TabType.International:
        DebugTools.DrawInternationalTab();
        break;
      default:
        gameObject1.SetActive(true);
        break;
    }
  }

  private static void ToggleSaveCheckpoints()
  {
    Save.EnableSaveSnapshots = !Save.EnableSaveSnapshots;
    DebugTools.UpdateSaveCheckpointUI();
  }

  private static void SelectCheckpointType(DebugTools.CheckpointType selected)
  {
    Save.EnableSaveSnapshots = true;
    DebugTools.UpdateSaveCheckpointUI();
    DebugTools.SaveCheckpointType = selected;
    DebugTools.UpdateCheckpointOptionsUI();
  }

  private static void UpdateSaveCheckpointUI()
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject;
    gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/EnabledButton").GetComponent<Image>().color = Save.EnableSaveSnapshots ? Color.green : Color.red;
    gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options").gameObject.SetActive(Save.EnableSaveSnapshots);
  }

  private static void UpdateCheckpointOptionsUI()
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject;
    gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/WeekOption").GetComponent<Image>().color = Color.red;
    gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/MonthOption").GetComponent<Image>().color = Color.red;
    gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/SeasonOption").GetComponent<Image>().color = Color.red;
    switch (DebugTools.SaveCheckpointType)
    {
      case DebugTools.CheckpointType.Weekly:
        gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/WeekOption").GetComponent<Image>().color = Color.green;
        break;
      case DebugTools.CheckpointType.Monthly:
        gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/MonthOption").GetComponent<Image>().color = Color.green;
        break;
      case DebugTools.CheckpointType.Seasonally:
        gameObject.transform.Find("Panel/MainPanel/SaveCheckpointsContainer/Options/SeasonOption").GetComponent<Image>().color = Color.green;
        break;
    }
  }

  public static void DrawMainDebug()
  {
    GameObject panel = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/MainPanel").gameObject;
    panel.transform.Find("ForceResultsButton/Text").GetComponent<UnityEngine.UI.Text>().text = Game.debugForceResults.GetTranslation();
    panel.transform.Find("ForceResultsButton").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("ForceResultsButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      Settings.ToggleForceResults();
      panel.transform.Find("ForceResultsButton/Text").GetComponent<UnityEngine.UI.Text>().text = Game.debugForceResults.GetTranslation();
    }));
    panel.transform.Find("AutoPickButton/Text").GetComponent<UnityEngine.UI.Text>().text = App.debugAutoPickTeam ? "ON" : "OFF";
    panel.transform.Find("AutoPickButton").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("AutoPickButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      App.debugAutoPickTeam = !App.debugAutoPickTeam;
      panel.transform.Find("AutoPickButton/Text").GetComponent<UnityEngine.UI.Text>().text = App.debugAutoPickTeam ? "ON" : "OFF";
    }));
    Button runTrainingButton = panel.transform.Find("RunTrainingButton").GetComponent<Button>();
    runTrainingButton.GetComponentInChildren<UnityEngine.UI.Text>().text = DebugTools.runTraining ? "ON" : "OFF";
    runTrainingButton.onClick.RemoveAllListeners();
    runTrainingButton.onClick.AddListener((UnityAction) (() =>
    {
      DebugTools.runTraining = !DebugTools.runTraining;
      runTrainingButton.GetComponentInChildren<UnityEngine.UI.Text>().text = DebugTools.runTraining ? "ON" : "OFF";
    }));
    if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick)
      panel.transform.Find("MatchEngineBtn/Text").GetComponent<UnityEngine.UI.Text>().text = "Quick Engine";
    else
      panel.transform.Find("MatchEngineBtn/Text").GetComponent<UnityEngine.UI.Text>().text = "3D Pitch";
    panel.transform.Find("MatchEngineBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("MatchEngineBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      Settings.ToggleMatchdayType();
      panel.transform.Find("MatchEngineBtn/Text").GetComponent<UnityEngine.UI.Text>().text = Game.instance.CurrentManagedClub.MatchdayType.GetTranslation();
    }));
    panel.transform.Find("AddCreditsBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("AddCreditsBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      AjaxRequest ajaxRequest = new AjaxRequest();
      Dictionary<string, object> dictionary = new Dictionary<string, object>()
      {
        {
          "action",
          (object) "DebugAddCreditsForUser"
        },
        {
          "amount",
          (object) panel.transform.Find("AddCreditsField").GetComponent<InputField>().text
        },
        {
          "custid",
          (object) CustomerDataController.Instance.GetCurUserID()
        }
      };
    }));
    panel.transform.Find("AddCashBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("AddCashBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      Game.instance.CurrentManagedClub.Balance += (double) float.Parse(panel.transform.Find("AddCashField").GetComponent<InputField>().text);
      Helpers.ShowToast("Cash added");
    }));
    panel.transform.Find("SetLevelBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    panel.transform.Find("SetLevelBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel = panel.transform.Find("SetLevelDropdown").GetComponent<Dropdown>().value + 1;
      Helpers.ShowToast("Manager level set");
    }));
  }

  public static void DrawPlayerDebug()
  {
    GameObject playerpanel = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/PlayerPanel").gameObject;
    playerpanel.SetActive(true);
    Dropdown dropdown = playerpanel.transform.Find("SelectDropdown").GetComponent<Dropdown>();
    DebugTools.PopulatePlayerDropdown(dropdown);
    Button component1 = playerpanel.transform.Find("InjureBtn").GetComponent<Button>();
    Button component2 = playerpanel.transform.Find("SuspensionBtn").GetComponent<Button>();
    playerpanel.transform.Find("BestPlayersBtn").GetComponent<Button>();
    Toggle continentalToggle = playerpanel.transform.Find("ContinentalCompInjuries/ContinentalToggle").GetComponent<Toggle>();
    continentalToggle.onValueChanged.AddListener((UnityAction<bool>) (_param1 => DebugTools.ToggleContiCompSelection(continentalToggle)));
    component1.onClick.RemoveAllListeners();
    component1.onClick.AddListener((UnityAction) (() => DebugTools.InjurePlayer(DebugTools.GetPlayerIDFromIndex(Game.GetCurrentUserClubID(), dropdown.value), int.Parse(playerpanel.transform.Find("InjureField").GetComponent<InputField>().text))));
    component2.onClick.RemoveAllListeners();
    component2.onClick.AddListener((UnityAction) (() => DebugTools.SuspendPlayerFromLeagueDebug(DebugTools.GetPlayerIDFromIndex(Game.GetCurrentUserClubID(), dropdown.value), int.Parse(playerpanel.transform.Find("SuspensionField").GetComponent<InputField>().text))));
  }

  private static void SetSuspensionsForContiComp(int playerID, int matches, GameObject playerpanel)
  {
    Dropdown component = playerpanel.transform.Find("ContinentalCompInjuries/SelectContiCompEnabled").gameObject.transform.Find("SelectContiDropdown").GetComponent<Dropdown>();
    foreach (KeyValuePair<CompetitionID, Competition> gCompetition in Game.instance.g_competitions)
    {
      if (gCompetition.Value.Name == component.options[component.value].text)
      {
        gCompetition.Value.MatchBan.Add(playerID, matches);
        Helpers.ShowToast("(DEBUG) Player Suspended for " + gCompetition.Value.Name);
        return;
      }
    }
    Helpers.ShowToast("(DEBUG) Couldnt Find continental comp");
  }

  private static void ToggleContiCompSelection(Toggle toggleEnabled)
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/PlayerPanel").gameObject.transform.Find("ContinentalCompInjuries/SelectContiCompEnabled").gameObject;
    gameObject.SetActive(toggleEnabled.isOn);
    if (!toggleEnabled.isOn)
      return;
    Dropdown component = gameObject.transform.Find("SelectContiDropdown").GetComponent<Dropdown>();
    component.ClearOptions();
    List<string> options = new List<string>();
    foreach (KeyValuePair<CompetitionID, Competition> gCompetition in Game.instance.g_competitions)
      options.Add(gCompetition.Value.Name);
    component.AddOptions(options);
  }

  private static void PopulatePlayerDropdown(Dropdown dropdown)
  {
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    dropdown.ClearOptions();
    if (currentUserClubId == -1)
      return;
    List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      options.Add(new Dropdown.OptionData($"{player?.ToString()}: {player.ShortName}"));
    dropdown.AddOptions(options);
  }

  private static int GetPlayerIDFromIndex(short clubid, int index)
  {
    return Game.clubData(clubid).squad.Players[index].Id;
  }

  public static void DrawDataTool()
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/DataPanel").gameObject;
    gameObject.SetActive(true);
    if (gameObject.GetComponent<DebugDataTool>().hasInit)
      return;
    gameObject.GetComponent<DebugDataTool>().Init();
  }

  public static void DrawFacilitiesDebug()
  {
    GameObject facilitiesPanel = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/FacilitiesPanel").gameObject;
    facilitiesPanel.SetActive(true);
    facilitiesPanel.transform.Find("TrainingInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.Training).ToString());
    facilitiesPanel.transform.Find("YouthInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.YouthAcademy).ToString());
    facilitiesPanel.transform.Find("ScoutingInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.Scouting).ToString());
    facilitiesPanel.transform.Find("ClubInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.ClubZone).ToString());
    facilitiesPanel.transform.Find("TrainingButton").GetComponent<Button>().onClick.RemoveAllListeners();
    facilitiesPanel.transform.Find("TrainingButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      Game.instance.CurrentFacilities.FacilityLevels[Facility.Training] = int.Parse(facilitiesPanel.transform.Find("TrainingInput").GetComponent<InputField>().text);
      Game.instance.g_trainingManager.SetDrillsAvailable();
    }));
    facilitiesPanel.transform.Find("YouthButton").GetComponent<Button>().onClick.RemoveAllListeners();
    facilitiesPanel.transform.Find("YouthButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Game.instance.CurrentFacilities.FacilityLevels[Facility.YouthAcademy] = int.Parse(facilitiesPanel.transform.Find("YouthInput").GetComponent<InputField>().text)));
    facilitiesPanel.transform.Find("ScoutingButton").GetComponent<Button>().onClick.RemoveAllListeners();
    facilitiesPanel.transform.Find("ScoutingButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Game.instance.CurrentFacilities.FacilityLevels[Facility.Scouting] = int.Parse(facilitiesPanel.transform.Find("ScoutingInput").GetComponent<InputField>().text)));
    facilitiesPanel.transform.Find("ClubButton").GetComponent<Button>().onClick.RemoveAllListeners();
    facilitiesPanel.transform.Find("ClubButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Game.instance.CurrentFacilities.FacilityLevels[Facility.ClubZone] = int.Parse(facilitiesPanel.transform.Find("ClubInput").GetComponent<InputField>().text)));
    Button component = facilitiesPanel.transform.Find("UnlockAllBtn").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      Game.instance.CurrentFacilities.FacilityLevels[Facility.Training] = 10;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.YouthAcademy] = 10;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.Scouting] = 10;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.ClubZone] = 10;
      facilitiesPanel.transform.Find("TrainingInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.Training).ToString());
      facilitiesPanel.transform.Find("YouthInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.YouthAcademy).ToString());
      facilitiesPanel.transform.Find("ScoutingInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.Scouting).ToString());
      facilitiesPanel.transform.Find("ClubInput").GetComponent<InputField>().SetTextWithoutNotify(Facilities.GetFacilityLevel(Facility.ClubZone).ToString());
      Game.instance.g_trainingManager.SetDrillsAvailable();
    }));
  }

  public static void DrawTrainingTab()
  {
    GameObject panel = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject.transform.Find("Panel/TrainingPanel").gameObject;
    panel.SetActive(true);
    Dropdown youthDropdown = panel.transform.Find("SelectDropdown").GetComponent<Dropdown>();
    youthDropdown.options.Clear();
    youthDropdown.options = new List<Dropdown.OptionData>()
    {
      new Dropdown.OptionData("None"),
      new Dropdown.OptionData("Low gametime"),
      new Dropdown.OptionData("High gametime")
    };
    youthDropdown.onValueChanged.RemoveAllListeners();
    youthDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 =>
    {
      Game.instance.g_trainingManager.DebugYouthTraining = youthDropdown.value;
      MonoBehaviour.print((object) ("youth training debug changed to: " + youthDropdown.value.ToString()));
    }));
    Button component1 = panel.transform.Find("WeeksBtn").GetComponent<Button>();
    component1.onClick.RemoveAllListeners();
    component1.onClick.AddListener((UnityAction) (() =>
    {
      int result;
      if (int.TryParse(panel.transform.Find("WeeksField/Text").GetComponent<UnityEngine.UI.Text>().text, out result))
        DebugTools.RunDebugTraining(result);
      else
        Helpers.ShowToast("Invalid weeks entered");
    }));
    Button component2 = panel.transform.Find("SeasonsBtn").GetComponent<Button>();
    component2.onClick.RemoveAllListeners();
    component2.onClick.AddListener((UnityAction) (() =>
    {
      int result;
      if (int.TryParse(panel.transform.Find("SeasonsField/Text").GetComponent<UnityEngine.UI.Text>().text, out result))
        DebugTools.RunDebugCSVTraining(result);
      else
        Helpers.ShowToast("Invalid seasons entered");
    }));
  }

  private static void DrawInternationalTab()
  {
    global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject.transform.Find("Panel/InternationalPanel").gameObject.SetActive(true);
  }

  public static void RunDebugCSVTraining(int seasons)
  {
    int num = seasons * 52;
    Dictionary<int, List<double>> playerRatings = DebugTools.InitPlayerTrainingRatings();
    for (int week = 0; week <= num; ++week)
    {
      DebugTools.AddSeasonTrainingValues(week, ref playerRatings);
      Game.instance.g_trainingManager.LastSessionDate = Game.instance.CurrentDate;
      Training.Process();
      Game.instance.CurrentDate = Game.instance.CurrentDate.AddDays(7.0);
    }
    DebugTools.WriteCSVTrainingValues(seasons, playerRatings);
  }

  private static Dictionary<int, List<double>> InitPlayerTrainingRatings()
  {
    Dictionary<int, List<double>> dictionary = new Dictionary<int, List<double>>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      dictionary.Add(player.Id, new List<double>());
    return dictionary;
  }

  private static void AddSeasonTrainingValues(
    int week,
    ref Dictionary<int, List<double>> playerRatings)
  {
    if (week % 52 != 0)
      return;
    for (int index = 0; index < playerRatings.Count; ++index)
    {
      int num = playerRatings.Keys.ElementAt<int>(index);
      playerRatings[num].Add((double) Game.instance.g_PlayerData[num].DisplayRating);
    }
  }

  private static void WriteCSVTrainingValues(
    int seasons,
    Dictionary<int, List<double>> playerRatings)
  {
    string path = $"TrainingDebug {Club.GetName(Game.instance.CurrentManagedClubId)} {seasons} Seasons {DateTime.Now.Hour}_{DateTime.Now.Minute}.csv";
    string str1 = $"Training Level: {Facilities.GetFacilityLevel(Facility.Training)}," + $" Using manager slot: {(ValueType) (bool) (Game.instance.g_trainingManager.ManagerTraitSession == Training.TrainingSession.AVAILABLE ? 0 : (Game.instance.g_trainingManager.ManagerTraitSession != Training.TrainingSession.LOCKED ? 1 : 0))}," + $" Training days: {TrainingConfig.IncreaseDaysAmount}";
    string str2 = "Player Name,Position,Start Age,Potential Age,Potential,Start Rating";
    for (int index = 0; index < seasons; ++index)
      str2 = $"{str2},Season {(index + 1).ToString()}";
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine(str1);
    stringBuilder.AppendLine(str2);
    for (int index = 0; index < playerRatings.Count; ++index)
    {
      KeyValuePair<int, List<double>> keyValuePair = playerRatings.ElementAt<KeyValuePair<int, List<double>>>(index);
      string fromPlayerRatings = DebugTools.GetStringFromPlayerRatings(keyValuePair.Key, keyValuePair.Value);
      stringBuilder.AppendLine(fromPlayerRatings);
    }
    File.WriteAllText(path, stringBuilder.ToString());
    Helpers.ShowToast("Created training debug sheet");
  }

  private static string GetStringFromPlayerRatings(int playerID, List<double> Ratings)
  {
    PlayerData playerData = Game.instance.g_PlayerData[playerID];
    string fromPlayerRatings = $"{playerData.Name},{Helpers.GetPlayerPositionString(playerData.PreferredPosition)},{playerData.AgeAtDate(Game.instance.StartDate)},{playerData.PotentialAge},{playerData.MapRatingToDisplayRating((double) playerData.GeneratedPotential).ToString() + ","}";
    for (int index = 0; index < Ratings.Count; ++index)
    {
      if (index != 0)
      {
        int num = (int) (Ratings[index] - Ratings[index - 1]);
        string str = num < 0 ? num.ToString() : $"+{num}";
        fromPlayerRatings += $"{Ratings[index]} ({str}),";
      }
      else
        fromPlayerRatings += $"{Ratings[index]},";
    }
    return fromPlayerRatings;
  }

  public static void RunDebugTraining(int weeks)
  {
    for (int index = 0; index < weeks; ++index)
    {
      Game.instance.g_trainingManager.LastSessionDate = Game.instance.CurrentDate;
      Training.Process();
      Game.instance.CurrentDate = Game.instance.CurrentDate.AddDays(7.0);
    }
  }

  public static void SetDate(DateTime date)
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).gameObject.transform.Find("Panel/MainPanel").gameObject;
    gameObject.transform.Find("InputDay").GetComponent<InputField>().text = date.Day.ToString();
    gameObject.transform.Find("InputMonth").GetComponent<InputField>().text = date.Month.ToString();
    gameObject.transform.Find("InputYear").GetComponent<InputField>().text = date.Year.ToString();
  }

  public static IEnumerator ContinueAfterMatchEngine()
  {
    global::UI.GetInstance().ChangeScreen(4);
    yield return (object) new WaitForEndOfFrame();
    DebugTools.DoContinue(App.instance.DEBUG_TOOLS_PROCESSING_DATE);
  }

  private static void SetSkipToDate(DateTime date)
  {
    Transform transform = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).Find("Panel/MainPanel");
    InputField component1 = transform.Find("InputDay").GetComponent<InputField>();
    InputField component2 = transform.Find("InputMonth").GetComponent<InputField>();
    InputField component3 = transform.Find("InputYear").GetComponent<InputField>();
    component1.text = date.Day.ToString();
    component2.text = date.Month.ToString();
    string str = date.Year.ToString();
    component3.text = str;
  }

  private static void AdvanceSkipToDate(int amount, DebugTools.AdvanceUnit unit)
  {
    Transform transform = global::UI.GetInstance().OverlayCanvas.transform.Find(nameof (DebugTools)).Find("Panel/MainPanel");
    InputField component1 = transform.Find("InputDay").GetComponent<InputField>();
    InputField component2 = transform.Find("InputMonth").GetComponent<InputField>();
    InputField component3 = transform.Find("InputYear").GetComponent<InputField>();
    int result1;
    int num1 = int.TryParse(component1.text, out result1) ? 1 : 0;
    int result2;
    bool flag1 = int.TryParse(component2.text, out result2);
    int result3;
    bool flag2 = int.TryParse(component3.text, out result3);
    int num2 = flag1 ? 1 : 0;
    if ((num1 & num2 & (flag2 ? 1 : 0)) == 0)
      return;
    DateTime dateTime = new DateTime(result3, result2, result1);
    dateTime = unit == DebugTools.AdvanceUnit.Days ? dateTime.AddDays((double) amount) : dateTime.AddMonths(amount);
    component1.text = dateTime.Day.ToString();
    InputField inputField1 = component2;
    int num3 = dateTime.Month;
    string str1 = num3.ToString();
    inputField1.text = str1;
    InputField inputField2 = component3;
    num3 = dateTime.Year;
    string str2 = num3.ToString();
    inputField2.text = str2;
    transform.Find("Mentalist").gameObject.SetActive(dateTime.Month == 12 && dateTime.Day >= 23 && dateTime.Day <= 27);
  }

  public static async Task DoContinue(DateTime desiredTime)
  {
    bool success = false;
    MatchdayType matchdayTypeBefore = Game.CurrentUserClub.MatchdayType;
    Game.CurrentUserClub.MatchdayType = MatchdayType.EngineQuick;
    try
    {
      if (!(desiredTime > Game.instance.CurrentDate))
        return;
      DebugTools.CreateSimStatsFile(desiredTime);
      success = true;
      DebugTools.LastSaveMonth = Game.instance.CurrentDate.Month;
      DebugTools.DateLastSaved = Game.instance.CurrentDate;
      global::UI.GetInstance().loadingScreen.SetSimStartDate(DebugTools.DateLastSaved);
      App.instance.DEBUG_TOOLS_PROCESSING = true;
      App.instance.DEBUG_TOOLS_PROCESSING_MATCH_ENGINE = true;
      App.instance.DEBUG_TOOLS_PROCESSING_DATE = desiredTime;
      App.instance.SkipMatch = true;
      PlayerPrefs.SetInt("MatchSpeed", 5);
      PlayerPrefs.SetInt("HighlightMode_1.0.5", 5);
      DebugTools.ValidateTrainingDrills();
      while (Game.instance.CurrentDate < desiredTime && !App.instance.ReturningFromMatchday && App.instance.DEBUG_TOOLS_PROCESSING)
      {
        await Game.instance.Continue();
        DebugTools.DoSaveCheckpoints();
        DebugTools.DoTraining();
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"DebugTools::DoContinue() - exception: {ex.Message} {ex.StackTrace}");
    }
    finally
    {
      Game.CurrentUserClub.MatchdayType = matchdayTypeBefore;
      if (success)
      {
        DebugTools.AppendSimStatsFile();
        App.instance.DEBUG_TOOLS_PROCESSING = false;
        App.instance.DEBUG_TOOLS_PROCESSING_MATCH_ENGINE = false;
        global::UI.GetInstance().HideGenericLoading();
        global::UI.GetInstance().ChangeScreen(global::UI.GetInstance().g_currentscreen);
        Save.SaveData();
      }
    }
  }

  private static void CreateSimStatsFile(DateTime simToDate)
  {
    DebugTools.simStartDateTime = DateTime.Now;
    if (!Directory.Exists(Save.SnapshotFolderPath))
      Directory.CreateDirectory(Save.SnapshotFolderPath);
    DebugTools.textFileName = $"{Game.instance.CurrentDate:yyMMdd_HHmm}_SimData.txt";
    DebugTools.sw = File.CreateText($"{Save.SnapshotFolderPath}/{DebugTools.textFileName}");
    DebugTools.sw.WriteLine("Game:");
    DebugTools.sw.WriteLine($"Start Game Date: {Game.instance.CurrentDate}");
    DebugTools.sw.WriteLine($"Finish Game Date: {simToDate}");
    DebugTools.sw.WriteLine($"Duration: {(simToDate - Game.instance.CurrentDate).Days} days");
    DebugTools.sw.WriteLine("---");
    DebugTools.sw.Close();
  }

  private static void AppendSimStatsFile()
  {
    TimeSpan timeSpan = DateTime.Now - DebugTools.simStartDateTime;
    string path = $"{Save.SnapshotFolderPath}/{DebugTools.textFileName}";
    File.AppendAllText(path, "Sim:\n");
    File.AppendAllText(path, string.Format("Start Time: {0:HH:mm:ss}\n", (object) DebugTools.simStartDateTime));
    File.AppendAllText(path, string.Format("Finish Time: {0:HH:mm:ss}\n", (object) DateTime.Now));
    File.AppendAllText(path, $"Sim Duration: {timeSpan.Hours}h {timeSpan.Minutes}m {timeSpan.Seconds}s");
  }

  private static void ValidateTrainingDrills()
  {
    if (DebugTools.runTraining && (Training.GetInstance() == null || Game.instance.g_trainingManager.SessionCount == 0))
    {
      Helpers.ShowToast("You need to set your training sessions");
      throw new Exception("Training drills invalid");
    }
  }

  private static void DoTraining()
  {
    if (!DebugTools.runTraining || !Training.CanTrainingBeRun())
      return;
    Training.GetInstance().RunTrainingDrills();
    Game.instance.g_trainingManager.LastSessionDate = Game.instance.CurrentDate;
  }

  private static void DoSaveCheckpoints()
  {
    if (!Save.EnableSaveSnapshots)
      return;
    switch (DebugTools.SaveCheckpointType)
    {
      case DebugTools.CheckpointType.Weekly:
        if ((Game.instance.CurrentDate - DebugTools.DateLastSaved).TotalDays < 7.0)
          break;
        Save.SaveData(Save.CurrentSlot, false);
        DebugTools.DateLastSaved = Game.instance.CurrentDate;
        break;
      case DebugTools.CheckpointType.Monthly:
        DateTime currentDate1;
        if (DebugTools.LastSaveMonth >= Game.instance.CurrentDate.Month)
        {
          if (DebugTools.LastSaveMonth != 12)
            break;
          currentDate1 = Game.instance.CurrentDate;
          if (currentDate1.Month != 1)
            break;
        }
        Save.SaveData(Save.CurrentSlot, false);
        currentDate1 = Game.instance.CurrentDate;
        DebugTools.LastSaveMonth = currentDate1.Month;
        break;
      case DebugTools.CheckpointType.Seasonally:
        byte num = Game.CurrentUserClubAssociation.GetTopDivision().SeasonOneStart;
        DateTime currentDate2;
        if (Game.instance.CurrentDate.Month == (int) num - 1)
        {
          currentDate2 = Game.instance.CurrentDate;
          if (currentDate2.Day > 21 && !DebugTools.SavedThisSeason)
          {
            Save.SaveData(Save.CurrentSlot, false);
            DebugTools.SavedThisSeason = true;
          }
        }
        if (num == (byte) 13)
          num = (byte) 1;
        currentDate2 = Game.instance.CurrentDate;
        if (currentDate2.Month != (int) num || !DebugTools.SavedThisSeason)
          break;
        DebugTools.SavedThisSeason = false;
        break;
    }
  }

  public static void InjurePlayer(int playerID, int days)
  {
    Game.instance.g_injuredPlayers.AddPlayerInjury(playerID, Game.instance.CurrentDate, Game.instance.CurrentDate.AddDays((double) days), 100);
    Helpers.ShowToast("(DEBUG) Player injured");
  }

  public static void SuspendPlayerFromLeagueDebug(int playerID, int matches)
  {
    GameObject gameObject = global::UI.GetInstance().OverlayCanvas.transform.Find("DebugTools/Panel/PlayerPanel").gameObject;
    if (gameObject.transform.Find("ContinentalCompInjuries/ContinentalToggle").GetComponent<Toggle>().isOn)
    {
      DebugTools.SetSuspensionsForContiComp(playerID, matches, gameObject);
    }
    else
    {
      CountryAssociationID associationId = Game.playerData(playerID).AssociationID;
      Game.instance.g_association[associationId].MatchBan.Add(playerID, matches);
      Helpers.ShowToast("(DEBUG) Player suspended from league");
    }
  }

  public enum TabType
  {
    Schedule,
    Facilities,
    Player,
    Data,
    Training,
    International,
  }

  public enum CheckpointType
  {
    Weekly,
    Monthly,
    Seasonally,
  }

  private enum AdvanceUnit
  {
    Days,
    Months,
  }
}
