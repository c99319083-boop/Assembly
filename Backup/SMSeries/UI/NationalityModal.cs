// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.NationalityModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class NationalityModal : MonoBehaviour
{
  private const int MinimumPlayersRequiredForButton = 25;
  public Action<CountryAssociationID> OnNationalitySelected;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private CountryAssociationID selectedCountyID;

  public void Populate(CountryAssociationID selectedCountry = CountryAssociationID.NoAssociation, bool includeAllOption = true)
  {
    this.selectedCountyID = selectedCountry;
    if (includeAllOption)
      this.CreateAllOption();
    this.PopulateOptions();
    this.PopulateConfirmButton();
  }

  private void CreateAllOption()
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.transform.Find("Text").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("all");
    toggle.transform.Find("Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage("SM");
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.selectedCountyID = CountryAssociationID.NoAssociation;
    }));
  }

  private void PopulateOptions()
  {
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null && countryData.TotalPlayerCount >= 25)
        this.CreateNationalityOption(countryData);
    }
    this.helperRow.gameObject.SetActive(false);
  }

  private void CreateNationalityOption(CountryData countryData)
  {
    CountryAssociationID countryID = countryData.ID;
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.transform.Find("Text").GetComponentInChildren<TextMeshProUGUI>().text = countryData.GetNationality();
    toggle.transform.Find("Image").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.selectedCountyID = countryID;
      toggle.transform.Find("Highlight").gameObject.SetActive(true);
    }));
    if (countryID != this.selectedCountyID)
      return;
    toggle.Select();
    toggle.isOn = true;
  }

  private void PopulateConfirmButton()
  {
    this.confirmButton.onClick.RemoveAllListeners();
    this.confirmButton.onClick.AddListener((UnityAction) (() =>
    {
      Action<CountryAssociationID> nationalitySelected = this.OnNationalitySelected;
      if (nationalitySelected != null)
        nationalitySelected(this.selectedCountyID);
      ModalController.Instance().CloseModal();
    }));
  }
}
