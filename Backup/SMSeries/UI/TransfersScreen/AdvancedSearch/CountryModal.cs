// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.CountryModal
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
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class CountryModal : MonoBehaviour
{
  public Action<List<CountryAssociationID>> OnCountriesSelected;
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private Toggle allToggle;
  private List<Toggle> countryToggles = new List<Toggle>();
  private List<CountryAssociationID> selectedCountries = new List<CountryAssociationID>();
  private int maxCountries;
  private List<Continent> selectableContinents;

  public void Populate(List<CountryAssociationID> selectedCountries = null)
  {
    this.selectableContinents = Scouting.SelectableContinents(Game.instance.ManagedClubCountry.ContinentId);
    this.maxCountries = Scouting.GetNationsSelectable(Facilities.GetFacilityLevel(Facility.Scouting));
    if (selectedCountries != null)
      this.selectedCountries = selectedCountries;
    this.SetTitle();
    this.CreateAllOption();
    this.PopulateOptions();
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void SetTitle()
  {
    this.title.SetText(Translation.GetText("country") + " {0} / {1}", (float) this.selectedCountries.Count, (float) this.maxCountries);
  }

  private void CreateAllOption()
  {
    this.allToggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    this.allToggle.transform.Find("Text").GetComponentInChildren<TextMeshProUGUI>().SetText(Translation.GetText("all"));
    this.allToggle.transform.Find("Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage("SM");
    this.allToggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.selectedCountries.Clear();
      this.SetTitle();
      for (int index = 0; index < this.countryToggles.Count; ++index)
        this.countryToggles[index].SetIsOnWithoutNotify(false);
    }));
  }

  private void PopulateOptions()
  {
    CountryData[] values = Game.instance.g_CountryData.Values;
    for (int index = 0; index < values.Length; ++index)
    {
      if (values[index] != null)
        this.DrawCountryOption(values[index]);
    }
    this.helperRow.gameObject.SetActive(false);
  }

  private void DrawCountryOption(CountryData countryData)
  {
    if (!countryData.Popular)
      return;
    CountryAssociationID countryID = countryData.ID;
    string name = countryData.Name;
    if (!this.selectableContinents.Contains(countryData.ContinentId))
      return;
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent, false);
    toggle.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = name;
    toggle.transform.Find("Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    toggle.isOn = this.selectedCountries.Contains(countryID);
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (enable)
      {
        if (this.selectedCountries.Count < this.maxCountries)
          this.AddCountrySelection(countryID);
        else
          toggle.SetIsOnWithoutNotify(false);
      }
      else
        this.RemoveCountrySelection(countryID);
    }));
    this.countryToggles.Add(toggle);
  }

  private void AddCountrySelection(CountryAssociationID countryID)
  {
    this.allToggle.SetIsOnWithoutNotify(false);
    this.selectedCountries.Add(countryID);
    this.SetTitle();
  }

  private void RemoveCountrySelection(CountryAssociationID countryID)
  {
    if (!this.selectedCountries.Contains(countryID))
      return;
    this.selectedCountries.Remove(countryID);
    this.SetTitle();
  }

  private void OnClickConfirm()
  {
    Action<List<CountryAssociationID>> countriesSelected = this.OnCountriesSelected;
    if (countriesSelected != null)
      countriesSelected(this.selectedCountries);
    ModalController.Instance().CloseModal();
  }
}
