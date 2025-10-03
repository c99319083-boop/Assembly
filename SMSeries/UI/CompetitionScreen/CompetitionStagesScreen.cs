// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionStagesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Stages;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionStagesScreen : MonoBehaviour
{
  [SerializeField]
  private TMP_Dropdown stagesDropdown;
  [SerializeField]
  private List<CompetitionStagesSubScreen> stageScreens;
  private Competition competition;
  private int dropDownOptionIndex;
  private List<CompetitionStagesSubScreen> availableScreens = new List<CompetitionStagesSubScreen>();

  private void OnEnable() => this.PopulateStageTypeDropdown();

  private void OnDisable() => this.stagesDropdown.onValueChanged.RemoveAllListeners();

  public void OnSelectToggleTab()
  {
    if (this.competition.IsClubMode)
      global::UI.GetInstance().SetScreenId(83);
    else
      global::UI.GetInstance().SetScreenId(204);
  }

  public void Populate(Competition competition)
  {
    this.competition = competition;
    this.SetAvailableScreens();
    this.PopulateStageTypeDropdown();
    this.HideSubScreens();
    this.ActivateCorrectScreenForCurrentStage(competition);
  }

  private void SetAvailableScreens()
  {
    this.availableScreens = new List<CompetitionStagesSubScreen>();
    foreach (CompetitionStagesSubScreen stageScreen in this.stageScreens)
    {
      switch (stageScreen.ScreenType)
      {
        case CompetitionStagesSubScreen.StageScreenType.Qualifying:
          this.AddToAvailableScreensIfTrue(stageScreen, this.competition.Qualifiers.Turn.Count > 0);
          continue;
        case CompetitionStagesSubScreen.StageScreenType.GroupStage:
          this.AddToAvailableScreensIfTrue(stageScreen, this.competition.HasGroupStage);
          continue;
        case CompetitionStagesSubScreen.StageScreenType.LeaguePhase:
          this.AddToAvailableScreensIfTrue(stageScreen, this.competition.HasLeaguePhaseStage);
          continue;
        default:
          this.AddToAvailableScreensIfTrue(stageScreen, true);
          continue;
      }
    }
  }

  private void AddToAvailableScreensIfTrue(CompetitionStagesSubScreen screen, bool add)
  {
    if (!add)
      return;
    this.availableScreens.Add(screen);
  }

  private void HideSubScreens()
  {
    foreach (Component stageScreen in this.stageScreens)
      stageScreen.gameObject.SetActive(false);
  }

  private void ActivateCorrectScreenForCurrentStage(Competition competition)
  {
    switch (competition.Stage)
    {
      case CompetitionStage.GroupStage:
      case CompetitionStage.GroupStageComplete:
        this.AutoSetDropdownShowActiveStage(CompetitionStagesSubScreen.StageScreenType.GroupStage);
        break;
      case CompetitionStage.CupStage:
        this.AutoSetDropdownShowActiveStage(CompetitionStagesSubScreen.StageScreenType.Knockout);
        break;
      case CompetitionStage.LeaguePhase:
      case CompetitionStage.LeaguePhaseComplete:
        this.AutoSetDropdownShowActiveStage(CompetitionStagesSubScreen.StageScreenType.LeaguePhase);
        break;
      default:
        this.AutoSetDropdownShowActiveStage(CompetitionStagesSubScreen.StageScreenType.Overview);
        break;
    }
  }

  private void AutoSetDropdownShowActiveStage(
    CompetitionStagesSubScreen.StageScreenType screenType)
  {
    this.dropDownOptionIndex = this.GetDropDownFilterIndex(screenType);
    this.stagesDropdown.SetValueWithoutNotify(this.dropDownOptionIndex);
    this.stagesDropdown.RefreshShownValue();
    this.ToggleStageType(screenType);
  }

  private void PopulateStageTypeDropdown()
  {
    this.stagesDropdown.options.Clear();
    for (int index = 0; index < this.availableScreens.Count; ++index)
      this.stagesDropdown.options.Add(new TMP_Dropdown.OptionData(this.availableScreens[index].ScreenType.GetTranslation()));
    this.stagesDropdown.onValueChanged.RemoveAllListeners();
    this.stagesDropdown.SetValueWithoutNotify(this.dropDownOptionIndex);
    this.stagesDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnStageTypeDropdownValueChanged));
    this.stagesDropdown.RefreshShownValue();
  }

  private void OnStageTypeDropdownValueChanged(int index)
  {
    this.dropDownOptionIndex = index;
    this.ToggleStageType(this.availableScreens[index].ScreenType);
  }

  private void ToggleStageType(
    CompetitionStagesSubScreen.StageScreenType stageType)
  {
    for (int index = 0; index < this.availableScreens.Count; ++index)
    {
      CompetitionStagesSubScreen availableScreen = this.availableScreens[index];
      availableScreen.gameObject.SetActive(stageType == availableScreen.ScreenType);
      if (stageType == availableScreen.ScreenType)
        availableScreen.Populate(this.competition);
    }
  }

  private int GetDropDownFilterIndex(
    CompetitionStagesSubScreen.StageScreenType stageType)
  {
    int dropDownFilterIndex = 0;
    for (int index = 0; index < this.availableScreens.Count; ++index)
    {
      if (stageType == this.availableScreens[index].ScreenType)
      {
        dropDownFilterIndex = index;
        break;
      }
    }
    return dropDownFilterIndex;
  }
}
