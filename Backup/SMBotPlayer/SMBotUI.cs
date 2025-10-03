// Decompiled with JetBrains decompiler
// Type: SMBotPlayer.SMBotUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMBotPlayer;

public class SMBotUI : MonoBehaviour
{
  private const NewOrLoadGame defaultNewOrLoadOption = NewOrLoadGame.Load_Game;
  private const Continent defaultContinentOption = Continent.Europe;
  private const int defaultMatchEngineTypeOption = 0;
  private const Game.DebugForceResults defaultForceResultsOption = Game.DebugForceResults.OFF;
  private const bool defaultProfilingProcedureValue = false;
  private const bool defaultReloadGameValue = false;
  private const bool defaultDeleteDBValue = false;
  [SerializeField]
  private Toggle disableContinueForErrorToggle;
  private SMBot aiBot;
  private Transform menuScreenTrans;
  private Transform menuScreenOptionsTrans;
  private Transform newOrLoadPanelTrans;
  private List<Transform> newGamePanelsTrans;
  private Dropdown newGameContinentDropdown;
  private Dropdown newGameAssociationDropdown;
  private Dropdown newGameLeagueDropdown;
  private Dropdown newGameClubDropdown;
  private Dropdown newGameInternationalTeamDropdown;
  private Dropdown forceResultsDropdown;
  private Transform profilingProcedurePanel;
  private Transform saveSlotPanelTrans;
  private Button startBtn;
  private Button menuToggleBtn;
  private Button playPauseBtn;
  private bool isMenuScreenDrawn;
  private List<CountryAssociationID> associationList = new List<CountryAssociationID>();
  private List<eLeagueDataId> leagueList = new List<eLeagueDataId>();
  private List<short> clubList;
  private List<CountryAssociationID> internationalTeamList;

  private bool IsAIBotRunning => this.aiBot.enabled;

  private bool IsSaveGameRunning => Save.CurrentSlot >= 0;

  private void Start()
  {
    this.SetupReferences();
    this.HideMenuScreen();
    this.SetupMenuScreenToggle();
    this.SetupPlayPauseButton();
    this.disableContinueForErrorToggle.isOn = this.aiBot.DisableContinueForError;
    this.aiBot.AllowPauseStatusChanged += new EventHandler<bool>(this.AllowPauseStatusChanged);
  }

  private void SetupReferences()
  {
    this.aiBot = this.GetComponent<SMBot>();
    this.menuScreenTrans = this.transform.Find("MenuScreen");
    this.menuScreenOptionsTrans = this.menuScreenTrans.Find("Scroll View/Viewport/Content");
    this.newOrLoadPanelTrans = this.menuScreenOptionsTrans.Find("NewOrLoadPanel");
    this.newGamePanelsTrans = new List<Transform>()
    {
      this.menuScreenOptionsTrans.Find("NewGameContinentPanel"),
      this.menuScreenOptionsTrans.Find("NewGameCountryPanel"),
      this.menuScreenOptionsTrans.Find("NewGameLeaguePanel"),
      this.menuScreenOptionsTrans.Find("NewGameClubPanel"),
      this.menuScreenOptionsTrans.Find("NewGameInternationalTeamPanel")
    };
    this.newGameContinentDropdown = this.menuScreenOptionsTrans.Find("NewGameContinentPanel/NewGameContinentDD").GetComponent<Dropdown>();
    this.newGameAssociationDropdown = this.menuScreenOptionsTrans.Find("NewGameCountryPanel/NewGameCountryDD").GetComponent<Dropdown>();
    this.newGameLeagueDropdown = this.menuScreenOptionsTrans.Find("NewGameLeaguePanel/NewGameLeagueDD").GetComponent<Dropdown>();
    this.newGameClubDropdown = this.menuScreenOptionsTrans.Find("NewGameClubPanel/NewGameClubDD").GetComponent<Dropdown>();
    this.newGameInternationalTeamDropdown = this.menuScreenOptionsTrans.Find("NewGameInternationalTeamPanel/NewGameInternationalTeamDD").GetComponent<Dropdown>();
    this.saveSlotPanelTrans = this.menuScreenOptionsTrans.Find("SaveSlotPanel");
    this.startBtn = this.menuScreenTrans.Find("StartBtn").GetComponent<Button>();
    this.menuToggleBtn = this.transform.Find("MenuBtn").GetComponent<Button>();
    this.playPauseBtn = this.transform.Find("PlayPauseBtn").GetComponent<Button>();
  }

  public void OnDisableContinueForErrorToggled(bool enabled)
  {
    this.aiBot.DisableContinueForError = enabled;
  }

  private void HideMenuScreen() => this.menuScreenTrans.gameObject.SetActive(false);

  public void AllowPauseStatusChanged(object sender, bool allowPause)
  {
    this.playPauseBtn.gameObject.SetActive(allowPause);
  }

  private void SetupMenuScreenToggle()
  {
    this.menuToggleBtn.onClick.RemoveAllListeners();
    this.menuToggleBtn.onClick.AddListener((UnityAction) (() =>
    {
      if (this.IsSaveGameRunning && !this.IsAIBotRunning)
      {
        this.HideMenuScreen();
      }
      else
      {
        GameObject gameObject = this.menuScreenTrans.gameObject;
        gameObject.SetActive(!gameObject.activeSelf);
        if (!this.isMenuScreenDrawn)
        {
          this.SetupMenuScreen();
          this.isMenuScreenDrawn = true;
        }
        this.ToggleStartingOptions(!this.IsAIBotRunning);
      }
    }));
  }

  private void ToggleStartingOptions(bool show)
  {
    this.newOrLoadPanelTrans.gameObject.SetActive(show);
    foreach (Component newGamePanelsTran in this.newGamePanelsTrans)
      newGamePanelsTran.gameObject.SetActive(show && this.aiBot.startNewGame);
    this.saveSlotPanelTrans.gameObject.SetActive(show);
    this.profilingProcedurePanel.gameObject.SetActive(show);
    this.startBtn.gameObject.SetActive(show);
  }

  private void SetupPlayPauseButton()
  {
    this.playPauseBtn.onClick.RemoveAllListeners();
    this.playPauseBtn.onClick.AddListener((UnityAction) (() => this.TogglePlayPause()));
    this.playPauseBtn.gameObject.SetActive(false);
  }

  private void TogglePlayPause()
  {
    if (this.aiBot.isPaused)
    {
      this.aiBot.UnPause();
      this.menuToggleBtn.GetComponent<Image>().color = Color.green;
    }
    else
    {
      this.aiBot.Pause();
      this.menuToggleBtn.GetComponent<Image>().color = Color.red;
    }
    this.playPauseBtn.transform.Find("Play").gameObject.SetActive(this.aiBot.isPaused);
    this.playPauseBtn.transform.Find("Pause").gameObject.SetActive(!this.aiBot.isPaused);
  }

  private void SetupMenuScreen()
  {
    this.SetupNewOrLoadDropdown();
    this.SetupNewGameClubSelectDropdowns();
    this.SetupSaveSlotInput();
    this.SetupMatchEngineDropdown();
    this.SetupForceResultsDropdown();
    this.SetupProfilingProcedureToggle();
    this.SetupReloadGameToggle();
    this.SetupDeleteDBToggle();
    this.SetupStartButton();
  }

  private void SetupNewOrLoadDropdown()
  {
    Dropdown component = this.menuScreenOptionsTrans.Find("NewOrLoadPanel/NewOrLoadDD").GetComponent<Dropdown>();
    component.options.Clear();
    component.AddOptions(this.GetStringOptionsFromEnum(typeof (NewOrLoadGame)));
    component.onValueChanged.RemoveAllListeners();
    component.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewOrLoadDropdownValue((NewOrLoadGame) index)));
    component.value = 1;
  }

  private void SetNewOrLoadDropdownValue(NewOrLoadGame newOrLoadGame)
  {
    bool flag = newOrLoadGame == NewOrLoadGame.New_Game;
    this.aiBot.startNewGame = flag;
    foreach (Component newGamePanelsTran in this.newGamePanelsTrans)
      newGamePanelsTran.gameObject.SetActive(flag);
  }

  private void SetupNewGameClubSelectDropdowns()
  {
    this.newGameContinentDropdown.options.Clear();
    this.newGameAssociationDropdown.options.Clear();
    this.newGameLeagueDropdown.options.Clear();
    this.newGameClubDropdown.options.Clear();
    this.newGameInternationalTeamDropdown.options.Clear();
    this.SetupNewGameContinentDropdown();
    this.SetupNewGameAssociationDropdown();
    this.SetupNewGameLeagueDropdown();
    this.SetupNewGameClubDropdown();
    this.SetupNewGameInternationalTeamDropdown();
    this.newGameContinentDropdown.value = 0;
    this.SetNewGameContinentValue(Continent.Europe);
  }

  private void SetupNewGameContinentDropdown()
  {
    this.newGameContinentDropdown.AddOptions(this.GetStringOptionsFromEnum(typeof (Continent)));
    this.newGameContinentDropdown.onValueChanged.RemoveAllListeners();
    this.newGameContinentDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewGameContinentValue((Continent) index)));
  }

  private void SetNewGameContinentValue(Continent continent)
  {
    this.aiBot.newGameContinent = continent;
    this.newGameAssociationDropdown.options.Clear();
    this.newGameLeagueDropdown.options.Clear();
    this.newGameClubDropdown.options.Clear();
    this.PopulateAssociationDropDown();
  }

  private void PopulateAssociationDropDown()
  {
    List<string> options = new List<string>();
    this.associationList.Clear();
    Continent newGameContinent = this.aiBot.newGameContinent;
    List<CountryAssociationID> countryAssociationIdList;
    switch (newGameContinent)
    {
      case Continent.Europe:
        countryAssociationIdList = ChosenCountriesManager.eu_countries_only;
        break;
      case Continent.Americas:
        countryAssociationIdList = ChosenCountriesManager.american_countries_only;
        break;
      case Continent.Asia:
        countryAssociationIdList = ChosenCountriesManager.asia_countries_only;
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) newGameContinent);
        break;
    }
    foreach (CountryAssociationID id in countryAssociationIdList)
    {
      this.associationList.Add(id);
      options.Add(Game.instance.g_CountryData[(int) id].Name);
    }
    this.newGameAssociationDropdown.AddOptions(options);
    this.newGameAssociationDropdown.value = 0;
    this.SetNewGameAssociationValue(0);
  }

  private void SetupNewGameAssociationDropdown()
  {
    this.newGameAssociationDropdown.onValueChanged.RemoveAllListeners();
    this.newGameAssociationDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewGameAssociationValue(index)));
  }

  private void SetNewGameAssociationValue(int index)
  {
    this.aiBot.newGameAssociationId = this.associationList[index];
    this.newGameLeagueDropdown.options.Clear();
    this.newGameClubDropdown.options.Clear();
    this.PopulateLeagueDropdown();
  }

  private void PopulateLeagueDropdown()
  {
    List<string> options = new List<string>();
    this.leagueList.Clear();
    foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_LeagueData)
    {
      if (keyValuePair.Value.AssociationID == this.aiBot.newGameAssociationId)
      {
        this.leagueList.Add(keyValuePair.Key);
        options.Add(keyValuePair.Value.Name);
      }
    }
    this.newGameLeagueDropdown.AddOptions(options);
    this.newGameLeagueDropdown.value = 0;
    this.SetNewGameLeagueValue(0);
  }

  private void SetupNewGameLeagueDropdown()
  {
    this.newGameLeagueDropdown.onValueChanged.RemoveAllListeners();
    this.newGameLeagueDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewGameLeagueValue(index)));
  }

  private void SetNewGameLeagueValue(int index)
  {
    this.aiBot.newGameLeagueId = this.leagueList[index];
    this.newGameClubDropdown.options.Clear();
    this.PopulateClubDropdown();
  }

  private void PopulateClubDropdown()
  {
    List<string> options = new List<string>();
    this.clubList = new List<short>();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.LeagueID == this.aiBot.newGameLeagueId)
      {
        this.clubList.Add(club.ID);
        options.Add(club.Name);
      }
    }
    this.newGameClubDropdown.AddOptions(options);
    this.newGameClubDropdown.value = 0;
    this.SetNewGameClubValue(0);
  }

  private void SetupNewGameClubDropdown()
  {
    this.newGameClubDropdown.onValueChanged.RemoveAllListeners();
    this.newGameClubDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewGameClubValue(index)));
  }

  private void SetNewGameClubValue(int index) => this.aiBot.newGameClubId = this.clubList[index];

  private void SetupNewGameInternationalTeamDropdown()
  {
    this.newGameInternationalTeamDropdown.onValueChanged.RemoveAllListeners();
    this.newGameInternationalTeamDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetNewGameInternationalTeamValue(index)));
    this.PopulateInternationalTeamDropdown();
  }

  private void SetNewGameInternationalTeamValue(int index)
  {
    if (index <= 0)
      return;
    this.aiBot.newGameInternationalTeamId = this.internationalTeamList[index];
  }

  private void PopulateInternationalTeamDropdown()
  {
    List<string> options = new List<string>();
    this.internationalTeamList = new List<CountryAssociationID>();
    this.internationalTeamList.Add(CountryAssociationID.NoAssociation);
    options.Add("None");
    foreach (KeyValuePair<CountryAssociationID, InternationalTeam> keyValuePair in Game.instance.g_InternationalTeam)
    {
      this.internationalTeamList.Add(keyValuePair.Key);
      options.Add(keyValuePair.Value.Name);
    }
    this.newGameInternationalTeamDropdown.AddOptions(options);
    this.newGameInternationalTeamDropdown.value = 0;
    this.SetNewGameInternationalTeamValue(0);
  }

  private void SetupSaveSlotInput()
  {
    InputField component = this.saveSlotPanelTrans.Find("SaveSlotInput").GetComponent<InputField>();
    component.onValueChanged.RemoveAllListeners();
    component.onValueChanged.AddListener((UnityAction<string>) (slotString => this.SetSaveSlotInputValue(slotString)));
    component.text = this.aiBot.saveSlot.ToString();
    component.placeholder.gameObject.SetActive(false);
  }

  private void SetSaveSlotInputValue(string slotString)
  {
    int result;
    if (int.TryParse(slotString, out result) && result > 0)
    {
      this.aiBot.saveSlot = result;
      this.startBtn.enabled = true;
    }
    else
    {
      this.startBtn.enabled = false;
      Helpers.ShowToast("Save Slot has to be a valid number greater than 0");
    }
  }

  private void SetupProfilingProcedureToggle()
  {
    this.profilingProcedurePanel = this.menuScreenOptionsTrans.Find("ProfilingProcedurePanel");
    Toggle component1 = this.profilingProcedurePanel.Find("ProfilingProcedureToggle").GetComponent<Toggle>();
    component1.onValueChanged.RemoveAllListeners();
    component1.onValueChanged.AddListener((UnityAction<bool>) (profiling => this.SetProfilingProcedureToggleValue(profiling)));
    component1.isOn = false;
    InputField component2 = this.profilingProcedurePanel.Find("ProfilingProcedureXMatches").GetComponent<InputField>();
    component2.onValueChanged.RemoveAllListeners();
    component2.onValueChanged.AddListener((UnityAction<string>) (numMatches => this.SetProfilingMatches(numMatches)));
    component2.placeholder.gameObject.SetActive(false);
  }

  private void SetProfilingProcedureToggleValue(bool profiling)
  {
    this.aiBot.profilingToolOn = profiling;
  }

  private void SetProfilingMatches(string numMatchesString)
  {
    int result;
    if (!int.TryParse(numMatchesString, out result))
      return;
    this.aiBot.profilingToolXMatches = result;
  }

  private void SetupReloadGameToggle()
  {
    Toggle component1 = this.menuScreenOptionsTrans.Find("ReloadGamePanel/ReloadGameToggle").GetComponent<Toggle>();
    component1.onValueChanged.RemoveAllListeners();
    component1.onValueChanged.AddListener((UnityAction<bool>) (reload => this.SetReloadGameToggleValue(reload)));
    component1.isOn = false;
    InputField component2 = this.menuScreenOptionsTrans.Find("ReloadGamePanel/ReloadGameXMatches").GetComponent<InputField>();
    component2.onValueChanged.RemoveAllListeners();
    component2.onValueChanged.AddListener((UnityAction<string>) (numMatches => this.SetReloadNumMatches(numMatches)));
    component2.text = this.aiBot.saveSlot.ToString();
    component2.placeholder.gameObject.SetActive(false);
  }

  private void SetReloadGameToggleValue(bool reload) => this.aiBot.reloadAfterXthMatch = reload;

  private void SetReloadNumMatches(string numMatchesString)
  {
    int result;
    if (!int.TryParse(numMatchesString, out result))
      return;
    this.aiBot.reloadAfterMatchNum = result;
  }

  private void SetupDeleteDBToggle()
  {
    Toggle component = this.menuScreenOptionsTrans.Find("DeleteDBPanel/DeleteDBToggle").GetComponent<Toggle>();
    component.onValueChanged.RemoveAllListeners();
    component.onValueChanged.AddListener((UnityAction<bool>) (delete => this.SetDeleteDBToggleValue(delete)));
    component.isOn = false;
  }

  private void SetDeleteDBToggleValue(bool delete) => this.aiBot.deleteDBOnReload = delete;

  private void SetupMatchEngineDropdown()
  {
    Dropdown component = this.menuScreenOptionsTrans.Find("MatchEnginePanel/MatchEngineDD").GetComponent<Dropdown>();
    component.options.Clear();
    component.AddOptions(this.GetStringOptionsFromEnum(typeof (MatchEngineType)));
    component.onValueChanged.RemoveAllListeners();
    component.onValueChanged.AddListener((UnityAction<int>) (index => this.SetMatchEngineValue(index)));
    component.value = 0;
  }

  private void SetMatchEngineValue(int index)
  {
    this.aiBot.matchEngineType = (MatchEngineType) index;
  }

  private void SetupForceResultsDropdown()
  {
    this.forceResultsDropdown = this.menuScreenOptionsTrans.Find("ForceResultPanel/ForceResultDD").GetComponent<Dropdown>();
    this.forceResultsDropdown.options.Clear();
    this.forceResultsDropdown.AddOptions(this.GetStringOptionsFromEnum(typeof (Game.DebugForceResults)));
    this.forceResultsDropdown.onValueChanged.RemoveAllListeners();
    this.forceResultsDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SetForceResultValue(index)));
    this.forceResultsDropdown.value = 0;
  }

  private void SetForceResultValue(int index)
  {
    Game.DebugForceResults debugForceResults = (Game.DebugForceResults) index;
    if (debugForceResults == Game.DebugForceResults.DRAW)
    {
      Helpers.ShowToast("This option is currently not supported");
      this.forceResultsDropdown.value = 0;
    }
    else
      Game.debugForceResults = debugForceResults;
  }

  private void SetupStartButton()
  {
    this.startBtn.onClick.RemoveAllListeners();
    this.startBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.aiBot.enabled = true;
      this.menuToggleBtn.onClick.Invoke();
      this.menuToggleBtn.GetComponent<Image>().color = Color.green;
    }));
  }

  private List<string> GetStringOptionsFromEnum(System.Type e)
  {
    List<string> stringOptionsFromEnum = new List<string>();
    foreach (object obj in Enum.GetValues(e))
      stringOptionsFromEnum.Add(obj.ToString().Replace('_', ' '));
    return stringOptionsFromEnum;
  }
}
