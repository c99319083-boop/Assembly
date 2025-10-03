// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionsScreen : ScreenBase
{
  [Header("Dropdowns")]
  [SerializeField]
  private TMP_Dropdown clubInternationalDropdown;
  [Header("Dropdowns")]
  [SerializeField]
  private TMP_Dropdown countryDropdown;
  [Header("Dropdowns")]
  [SerializeField]
  private TMP_Dropdown competitionDropdown;
  [Header("Dropdowns")]
  [SerializeField]
  private TMP_Dropdown filterDropdown;
  [Header("Screens")]
  [SerializeField]
  private CompetitionTablesScreen tablesScreen;
  [SerializeField]
  private CompetitionStagesScreen stagesScreen;
  [SerializeField]
  private CompetitionStatsScreen statsScreen;
  [SerializeField]
  private CompetitionScheduleScreen scheduleScreen;
  [SerializeField]
  private CompetitionAwardsScreen awardsScreen;
  [SerializeField]
  private CompetitionHistoryScreen historyScreen;
  [Header("Tabs")]
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private Toggle tabTables;
  [SerializeField]
  private Toggle tabStages;
  [SerializeField]
  private Toggle tabSchedule;
  [SerializeField]
  private Toggle tabStats;
  [SerializeField]
  private Toggle tabAwards;
  [SerializeField]
  private Toggle tabHistory;
  private CompetitionType competitionType;
  private CountryAssociationID selectedCountry = CountryAssociationID.NoAssociation;
  private List<ICompetitionScreenData> screenData = new List<ICompetitionScreenData>();
  private List<ChosenLeague> loadedLeagues = new List<ChosenLeague>();
  private List<Competition> continentalCompetitions = new List<Competition>();
  private List<Competition> internationalCompetitions = new List<Competition>();
  private List<Cup> cupsLoaded = new List<Cup>();
  private List<Competition> competitions = new List<Competition>();

  private void Awake()
  {
    this.PopulateGameModeDropdown();
    this.PopulateCountryDropdown();
    this.competitionDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnCompetitionDropdownValueChanged));
    this.tabTables.onValueChanged.AddListener(new UnityAction<bool>(this.OnVisitLeagueTableScreen));
    foreach (KeyValuePair<CompetitionID, Competition> gCompetition in Game.instance.g_competitions)
    {
      if (gCompetition.Value.IsClubMode)
        this.continentalCompetitions.Add(gCompetition.Value);
      else if (gCompetition.Value.IsInternationalMode)
        this.internationalCompetitions.Add(gCompetition.Value);
    }
  }

  private void OnDestroy() => this.competitionDropdown.onValueChanged.RemoveAllListeners();

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 77)
      this.tablesScreen.RemoveListeners();
    switch (screenID - 76)
    {
      case 0:
      case 3:
      case 6:
label_8:
        this.SelectToggle(this.tabSchedule);
        break;
      case 1:
        this.SelectToggle(this.tabTables);
        this.OnVisitLeagueTableScreen(true);
        break;
      case 2:
      case 5:
      case 8:
label_9:
        this.SelectToggle(this.tabStats);
        break;
      case 4:
      case 7:
label_7:
        this.SelectToggle(this.tabStages);
        break;
      case 9:
      case 10:
      case 11:
label_10:
        this.SelectToggle(this.tabHistory);
        break;
      default:
        switch (screenID - 203)
        {
          case 0:
            goto label_8;
          case 1:
            goto label_7;
          case 2:
            goto label_9;
          case 3:
            goto label_10;
          default:
            if (screenID == 215)
            {
              this.SelectToggle(this.tabAwards);
              break;
            }
            break;
        }
        break;
    }
    this.AutoSelectCompetitionType(screenID);
    if (optionalScreenData == null)
      return;
    CompetitionScreenAutoSelectData data = (CompetitionScreenAutoSelectData) optionalScreenData;
    this.AutoSelectCountry(data.GetCountryIndex());
    this.AutoSelectLeagueOrCompetition(data);
  }

  private void AutoSelectCompetitionType(int screenID)
  {
    int competitionType = (int) this.GetCompetitionType(screenID);
    this.clubInternationalDropdown.value = competitionType;
    this.OnGameModeDropdownValueChanged(competitionType);
  }

  private void AutoSelectCountry(int countryIndex)
  {
    this.countryDropdown.value = countryIndex;
    this.OnCountryDropdownValueChanged(countryIndex);
  }

  private void AutoSelectLeagueOrCompetition(CompetitionScreenAutoSelectData data)
  {
    int index = 0;
    switch (this.competitionType)
    {
      case CompetitionType.Leagues:
        index = data.GetLeagueIndex(this.loadedLeagues);
        break;
      case CompetitionType.DomesticCups:
        index = data.GetDomesticCupIndex(this.cupsLoaded);
        break;
      case CompetitionType.Continental:
        index = data.GetCompetitionIndex(this.continentalCompetitions, false);
        break;
      case CompetitionType.International:
        index = data.GetCompetitionIndex(this.internationalCompetitions, true);
        break;
    }
    this.competitionDropdown.value = index;
    this.OnCompetitionDropdownValueChanged(index);
  }

  private CompetitionType GetCompetitionType(int screenID)
  {
    CompetitionType competitionType;
    switch (screenID)
    {
      case 79:
      case 80 /*0x50*/:
      case 81:
      case 86:
        competitionType = CompetitionType.DomesticCups;
        break;
      case 82:
      case 83:
      case 84:
      case 85:
        competitionType = CompetitionType.Continental;
        break;
      case 203:
      case 204:
      case 205:
      case 206:
        competitionType = CompetitionType.International;
        break;
      default:
        competitionType = CompetitionType.Leagues;
        break;
    }
    return competitionType;
  }

  private void PopulateGameModeDropdown()
  {
    this.clubInternationalDropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("search-tab-Leagues")));
    this.clubInternationalDropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("domestic-cups")));
    this.clubInternationalDropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("continental-cups")));
    this.clubInternationalDropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("international-cups")));
    this.clubInternationalDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnGameModeDropdownValueChangedByUser));
    this.OnGameModeDropdownValueChanged(0);
  }

  private void OnGameModeDropdownValueChangedByUser(int index)
  {
    this.OnGameModeDropdownValueChanged(index);
    this.TrackScreenVisitEventAfterCompTypeChange();
  }

  private void TrackScreenVisitEventAfterCompTypeChange()
  {
    if (this.tablesScreen.gameObject.activeSelf)
      this.tablesScreen.OnSelectToggleTab();
    else if (this.stagesScreen.gameObject.activeSelf)
      this.stagesScreen.OnSelectToggleTab();
    else if (this.statsScreen.gameObject.activeSelf)
      this.statsScreen.OnSelectToggleTab();
    else if (this.scheduleScreen.gameObject.activeSelf)
      this.scheduleScreen.OnSelectToggleTab();
    else if (this.awardsScreen.gameObject.activeSelf)
    {
      this.awardsScreen.OnSelectToggleTab();
    }
    else
    {
      if (!this.historyScreen.gameObject.activeSelf)
        return;
      this.historyScreen.OnSelectToggleTab();
    }
  }

  private void OnGameModeDropdownValueChanged(int index)
  {
    this.competitionType = (CompetitionType) index;
    this.countryDropdown.gameObject.SetActive(this.competitionType == CompetitionType.Leagues || this.competitionType == CompetitionType.DomesticCups);
    this.countryDropdown.value = 0;
    this.OnCountryDropdownValueChanged(0);
  }

  private void PopulateCountryDropdown()
  {
    foreach (CountryAssociationID chosenCountry in Game.instance.ChosenCountries)
    {
      Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage(Game.instance.g_CountryData[(int) chosenCountry].Code);
      this.countryDropdown.options.Add(new TMP_Dropdown.OptionData(Game.instance.g_CountryData[(int) chosenCountry].Name, flagImage));
    }
    this.countryDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnCountryDropdownValueChanged));
    this.countryDropdown.value = 0;
  }

  private void OnCountryDropdownValueChanged(int index)
  {
    this.loadedLeagues = (List<ChosenLeague>) null;
    this.cupsLoaded = (List<Cup>) null;
    this.competitions = (List<Competition>) null;
    this.competitionDropdown.ClearOptions();
    this.selectedCountry = Game.instance.ChosenCountries[index];
    if (this.competitionType == CompetitionType.Leagues)
      this.loadedLeagues = Game.instance.g_association[this.selectedCountry].GetAllLeagues();
    else if (this.competitionType == CompetitionType.DomesticCups)
      this.cupsLoaded = Game.instance.g_association[this.selectedCountry].CupList;
    else
      this.competitions = this.competitionType == CompetitionType.Continental ? this.continentalCompetitions : this.internationalCompetitions;
    this.PopulateCompetitionDropdown(this.loadedLeagues, this.cupsLoaded, this.competitions);
  }

  private void PopulateCompetitionDropdown(
    List<ChosenLeague> leagues,
    List<Cup> cups,
    List<Competition> continentalCompetitions)
  {
    this.screenData.Clear();
    int index1 = 0;
    if (leagues != null)
    {
      for (int index2 = 0; index2 < leagues.Count; ++index2)
      {
        LeagueData league = LeagueData.GetLeague(leagues[index2].LeagueDataID);
        Sprite leagueTrophyImage = TrophyImageController.GetInstance().GetLeagueTrophyImage(league.Id);
        this.competitionDropdown.options.Add(new TMP_Dropdown.OptionData(league.Name, leagueTrophyImage));
        this.screenData.Add((ICompetitionScreenData) league);
      }
    }
    if (cups != null && cups.Count > 0)
    {
      for (int index3 = 0; index3 < cups.Count; ++index3)
      {
        Sprite cupTrophyImage = TrophyImageController.GetInstance().GetCupTrophyImage(cups[index3]);
        this.competitionDropdown.options.Add(new TMP_Dropdown.OptionData(CupData.GetName(cups[index3].CupDataID), cupTrophyImage));
        this.screenData.Add((ICompetitionScreenData) cups[index3]);
      }
    }
    if (continentalCompetitions != null)
    {
      for (int index4 = 0; index4 < continentalCompetitions.Count; ++index4)
      {
        if (continentalCompetitions[index4].ID != CompetitionID.ScottishLeagueCup)
        {
          Sprite contiTrophyImage = TrophyImageController.GetInstance().GetContiTrophyImage(continentalCompetitions[index4].ID);
          this.competitionDropdown.options.Add(new TMP_Dropdown.OptionData(Competition.GetName(continentalCompetitions[index4].ID), contiTrophyImage));
          this.screenData.Add((ICompetitionScreenData) continentalCompetitions[index4]);
          if (continentalCompetitions[index4].IsClubMode && continentalCompetitions[index4].IsClubInCurrentCompetition(Game.instance.CurrentManagedClubId))
            index1 = this.competitionDropdown.options.Count - 1;
        }
      }
    }
    this.competitionDropdown.value = index1;
    this.OnCompetitionDropdownValueChanged(index1);
    this.competitionDropdown.RefreshShownValue();
  }

  private void OnCompetitionDropdownValueChanged(int index) => this.UpdateScreen(index);

  private void UpdateScreen(int index)
  {
    if (this.screenData.Count <= 0)
      return;
    ICompetitionScreenData data = this.screenData[index];
    this.scheduleScreen.Populate(this.competitionType, data.GetSchedule());
    this.historyScreen.Populate(this.competitionType, data.GetHonours());
    this.statsScreen.Populate(this.competitionType, data.GetPlayerStats());
    if (data is LeagueData leagueData)
      this.awardsScreen.Populate(this.selectedCountry, leagueData.GetPlayerAwards(), leagueData.GetManagerAwards());
    this.scheduleScreen.gameObject.SetActive(false);
    this.historyScreen.gameObject.SetActive(false);
    this.statsScreen.gameObject.SetActive(false);
    this.awardsScreen.gameObject.SetActive(false);
    this.LoadCorrectViewsForCompetitionType(data);
  }

  private void LoadCorrectViewsForCompetitionType(ICompetitionScreenData data)
  {
    switch (this.competitionType)
    {
      case CompetitionType.Leagues:
        this.LoadViewsForLeagueCompetition(data);
        break;
      case CompetitionType.DomesticCups:
        this.LoadViewsForDomesticCupCompetition(data);
        break;
      case CompetitionType.Continental:
        this.LoadViewsForContinentalCompetition(data);
        break;
      case CompetitionType.International:
        this.LoadViewsForInternationalCompetition(data);
        break;
    }
  }

  private void LoadViewsForContinentalCompetition(ICompetitionScreenData data)
  {
    this.stagesScreen.Populate((Competition) data);
    this.tablesScreen.gameObject.SetActive(false);
    this.tabTables.gameObject.SetActive(false);
    this.tabAwards.gameObject.SetActive(false);
    this.tabStages.gameObject.SetActive(true);
    this.SelectFirstTabForView(this.tabStages);
  }

  private void LoadViewsForLeagueCompetition(ICompetitionScreenData data)
  {
    this.stagesScreen.gameObject.SetActive(false);
    this.tablesScreen.Populate(data.GetChosenLeague());
    this.tabTables.gameObject.SetActive(true);
    this.tabAwards.gameObject.SetActive(true);
    this.tabStages.gameObject.SetActive(false);
    this.SelectFirstTabForView(this.tabTables);
  }

  private void LoadViewsForDomesticCupCompetition(ICompetitionScreenData data)
  {
    Competition competitionForStagesView = data.GetCompetitionForStagesView();
    if (competitionForStagesView != null)
      this.stagesScreen.Populate(competitionForStagesView);
    this.tablesScreen.gameObject.SetActive(false);
    this.tabTables.gameObject.SetActive(false);
    this.tabAwards.gameObject.SetActive(false);
    this.tabStages.gameObject.SetActive(competitionForStagesView != null);
    this.stagesScreen.gameObject.SetActive(false);
    Toggle firstActiveToggle = this.toggleGroup.GetFirstActiveToggle();
    if ((Object) firstActiveToggle != (Object) null)
    {
      firstActiveToggle.isOn = true;
      firstActiveToggle.onValueChanged?.Invoke(true);
    }
    else
    {
      this.tabSchedule.isOn = true;
      this.scheduleScreen.Show();
    }
  }

  private void LoadViewsForInternationalCompetition(ICompetitionScreenData data)
  {
    this.stagesScreen.Populate((Competition) data);
    this.tablesScreen.gameObject.SetActive(false);
    this.tabTables.gameObject.SetActive(false);
    this.tabAwards.gameObject.SetActive(false);
    this.tabStages.gameObject.SetActive(true);
    this.SelectFirstTabForView(this.tabStages);
  }

  private void SelectFirstTabForView(Toggle defaultToggle)
  {
    Toggle toggle = this.toggleGroup.GetFirstActiveToggle();
    if ((Object) toggle == (Object) null)
      toggle = defaultToggle;
    toggle.isOn = true;
    toggle.onValueChanged?.Invoke(true);
  }

  private void OnVisitLeagueTableScreen(bool enable)
  {
    if (!enable || !(this.screenData[this.competitionDropdown.value] is LeagueData leagueData))
      return;
    EventManager.Instance.Trigger<OnVisitLeagueTableScreenEvent>(new OnVisitLeagueTableScreenEvent(leagueData));
  }

  protected override void OnToggleSideBar(bool enable)
  {
    base.OnToggleSideBar(enable);
    this.clubInternationalDropdown.gameObject.SetActive(!enable);
  }
}
