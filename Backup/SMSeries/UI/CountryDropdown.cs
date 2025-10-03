// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CountryDropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI;

public class CountryDropdown : MonoBehaviour
{
  public Action<CountryAssociationID> OnValueChanged;
  [SerializeField]
  private TMP_Dropdown dropdown;
  [SerializeField]
  private bool disableAllOption;
  private List<CountryAssociationID> countries;
  private CountryAssociationID defaultSelectedCountry;

  public CountryAssociationID SelectedCountryID
  {
    get
    {
      if (this.disableAllOption)
        return this.countries[this.dropdown.value];
      return this.dropdown.value != 0 ? this.countries[this.dropdown.value - 1] : CountryAssociationID.NoAssociation;
    }
  }

  private void Awake()
  {
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnCountryValueChanged));
  }

  private void OnCountryValueChanged(int index)
  {
    Action<CountryAssociationID> onValueChanged = this.OnValueChanged;
    if (onValueChanged == null)
      return;
    onValueChanged(this.SelectedCountryID);
  }

  public void ResetDropdown()
  {
    this.dropdown.value = 0;
    this.dropdown.RefreshShownValue();
  }

  public void Populate(
    List<CountryAssociationID> countries,
    CountryAssociationID defaultSelectedCountry = CountryAssociationID.NoAssociation)
  {
    this.defaultSelectedCountry = defaultSelectedCountry;
    this.countries = countries;
    this.PopulateDropdownOptions();
  }

  private void PopulateDropdownOptions()
  {
    if (!this.disableAllOption)
      this.AddAllOption();
    this.AddCountryOptions();
  }

  private void AddAllOption()
  {
    Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage("SM");
    this.dropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("all"), flagImage));
  }

  private void AddCountryOptions()
  {
    foreach (CountryAssociationID country in this.countries)
      this.AddCountryOption(Game.instance.g_CountryData[(int) country]);
  }

  private void AddCountryOption(CountryData countryData)
  {
    Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    this.dropdown.options.Add(new TMP_Dropdown.OptionData(countryData.Name, flagImage));
    if (countryData.ID != this.defaultSelectedCountry)
      return;
    this.dropdown.value = this.dropdown.options.Count - 1;
  }
}
