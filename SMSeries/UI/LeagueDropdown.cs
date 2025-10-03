// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LeagueDropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class LeagueDropdown : MonoBehaviour
{
  public Action<ChosenLeague> OnValueChanged;
  [SerializeField]
  private TMP_Dropdown dropdown;
  [SerializeField]
  private bool disableAllOption;
  [SerializeField]
  private Image placeholderImage;
  private List<ChosenLeague> leagues;
  private eLeagueDataId defaultSelectedLeague;
  private int defaultSelectionIndex;

  public ChosenLeague SelectedLeague
  {
    get
    {
      if (this.disableAllOption)
        return this.leagues[this.dropdown.value];
      return this.dropdown.value != 0 ? this.leagues[this.dropdown.value - 1] : (ChosenLeague) null;
    }
  }

  private void Awake()
  {
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnLeagueValueChanged));
  }

  private void OnLeagueValueChanged(int index)
  {
    Action<ChosenLeague> onValueChanged = this.OnValueChanged;
    if (onValueChanged == null)
      return;
    onValueChanged(this.SelectedLeague);
  }

  public void Populate(List<ChosenLeague> leagues, eLeagueDataId defaultSelectedLeague = eLeagueDataId.NoLeague)
  {
    this.defaultSelectedLeague = defaultSelectedLeague;
    this.leagues = leagues;
    bool flag = leagues.Count > 0;
    this.dropdown.options.Clear();
    if (flag)
    {
      if (!this.disableAllOption)
        this.AddAllOption();
      this.AddLeagueOptions();
    }
    this.ResetDropdown();
    this.SelectDefaultLeague();
    this.dropdown.interactable = flag;
  }

  private void ResetDropdown()
  {
    this.dropdown.value = 0;
    this.dropdown.RefreshShownValue();
  }

  private void SelectDefaultLeague()
  {
    if (this.defaultSelectedLeague == eLeagueDataId.NoLeague)
      return;
    this.dropdown.SetValueWithoutNotify(this.defaultSelectionIndex);
  }

  private void AddAllOption()
  {
    Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage("SM");
    this.dropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("all"), flagImage));
  }

  private void AddLeagueOptions()
  {
    for (int index = 0; index < this.leagues.Count; ++index)
      this.AddLeagueOption(this.leagues[index]);
  }

  private void AddLeagueOption(ChosenLeague league)
  {
    string name = LeagueData.GetName(league.LeagueDataID);
    Helpers.LoadCompetitionImage(eCompetitionType.League, (CompetitionID) league.LeagueDataID, this.placeholderImage);
    Sprite sprite = this.placeholderImage.sprite;
    this.dropdown.options.Add(new TMP_Dropdown.OptionData(name, sprite));
    if (league.LeagueDataID != this.defaultSelectedLeague)
      return;
    this.defaultSelectionIndex = this.dropdown.options.Count - 1;
  }
}
