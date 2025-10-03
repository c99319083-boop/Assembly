// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AdvancedSearchScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AdvancedSearchScreen : MonoBehaviour
{
  public static Action<ScoutingOptions> OnScoutOptionsConfirmed;
  [Header("Position")]
  [SerializeField]
  private GameObject positionModal;
  [SerializeField]
  private TMP_Text selectedPosition;
  private List<int> selectedPositionValues = new List<int>();
  [Header("Roles")]
  [SerializeField]
  private GameObject rolesModal;
  [SerializeField]
  private Button rolesButton;
  [SerializeField]
  private TMP_Text selectedRole;
  private int selectedRoleID;
  [Header("Attributes")]
  [SerializeField]
  private GameObject attributesModal;
  [SerializeField]
  private Button attributesButton;
  [SerializeField]
  private TMP_Text selectedAttributes;
  private List<AttributeSearch> selectedAttributeValues = new List<AttributeSearch>();
  [Header("Age")]
  [SerializeField]
  private GameObject ageModal;
  [SerializeField]
  private TMP_Text selectedAges;
  private int selectedMinAge = 15;
  private int selectedMaxAge = 35;
  [Header("Value")]
  [SerializeField]
  private GameObject valueModal;
  [SerializeField]
  private TMP_Text selectedValues;
  private int selectedMinMonetaryValue;
  private int selectedMaxMonetaryValue = 150000;
  [Header("Contract Expiry")]
  [SerializeField]
  private GameObject contractExpiryModal;
  [SerializeField]
  private TMP_Text selectedExpiryLength;
  private ContractSearchEnquiry selectedContractExpiry = ContractSearchEnquiry.Any;
  [Header("Transfer Status")]
  [SerializeField]
  private GameObject transferStatusModal;
  [SerializeField]
  private TMP_Text selectedTransferStatus;
  private eTransferSearchStatus selectedStatusValue;
  [Header("Chemistry Status")]
  [SerializeField]
  private GameObject chemistryStatusModal;
  [SerializeField]
  private TMP_Text selectedChemistryStatus;
  private ChemistrySearchStatus selectedChemistryValue;
  [Header("Country")]
  [SerializeField]
  private GameObject countryModal;
  [SerializeField]
  private TMP_Text selectedCountries;
  private List<CountryAssociationID> selectedCountriesValue = new List<CountryAssociationID>();
  [Header("League")]
  [SerializeField]
  private GameObject leagueModal;
  [SerializeField]
  private Button leagueButton;
  [SerializeField]
  private TMP_Text selectedLeague;
  private List<LeagueData> validLeagues = new List<LeagueData>();
  private eLeagueDataId selectedLeagueValue = eLeagueDataId.NoLeague;
  [Header("Nationality")]
  [SerializeField]
  private TMP_Text selectedNationality;
  private CountryAssociationID selectedNationalityValue = CountryAssociationID.NoAssociation;
  [Header("Interested")]
  [SerializeField]
  private TMP_Text selectedInterestedSetting;
  [SerializeField]
  private Toggle interestedToggle;
  private bool interested;
  private PlayerSearch playerSearch = new PlayerSearch();
  private bool goalkeeperSearch;

  private void Awake() => this.OnReset();

  private void OnEnable()
  {
    this.leagueButton.interactable = this.validLeagues.Count > 0;
    this.rolesButton.interactable = this.selectedPositionValues.Count > 0;
    this.attributesButton.interactable = this.selectedPositionValues.Count > 0;
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(214);

  public void ShowPositionModal()
  {
    PositionModal component = ModalController.Instance().DisplayModal(this.positionModal).GetComponent<PositionModal>();
    component.Populate(this.selectedPositionValues);
    component.OnPositionsSelected += new Action<List<int>>(this.SetSelectedPositions);
  }

  private void SetSelectedPositions(List<int> selectedPositionValues)
  {
    this.selectedPositionValues = selectedPositionValues;
    this.selectedPosition.SetText(selectedPositionValues.Count <= 0 ? Translation.GetText("any") : "");
    for (int index = 0; index < selectedPositionValues.Count; ++index)
    {
      TMP_Text selectedPosition = this.selectedPosition;
      selectedPosition.text = $"{selectedPosition.text} {Helpers.GetPlayerPositionString(selectedPositionValues[index])}";
    }
    bool goalkeeperSearch = this.goalkeeperSearch;
    this.goalkeeperSearch = selectedPositionValues.Contains(1);
    this.rolesButton.interactable = selectedPositionValues.Count > 0;
    this.attributesButton.interactable = selectedPositionValues.Count > 0;
    if (selectedPositionValues.Count > 0 && goalkeeperSearch == this.goalkeeperSearch)
      return;
    this.SetSelectedRole(0);
    this.SetSelectedAttributes(new List<AttributeSearch>());
  }

  public void ShowRoleModal()
  {
    RoleModal component = ModalController.Instance().DisplayModal(this.rolesModal).GetComponent<RoleModal>();
    component.Populate(this.selectedRoleID, this.goalkeeperSearch);
    component.OnRoleSelected += new Action<int>(this.SetSelectedRole);
  }

  private void SetSelectedRole(int roleID)
  {
    this.selectedRoleID = roleID;
    this.selectedRole.SetText(Helpers.GetPlayerDescriptionString(roleID));
  }

  public void ShowAttributesModal()
  {
    AttributeModal component = ModalController.Instance().DisplayModal(this.attributesModal).GetComponent<AttributeModal>();
    component.Populate(this.selectedAttributeValues);
    component.OnAttributesSelected += new Action<List<AttributeSearch>>(this.SetSelectedAttributes);
  }

  private void SetSelectedAttributes(List<AttributeSearch> selectedAttributeValues)
  {
    this.selectedAttributeValues = selectedAttributeValues;
    this.selectedAttributes.SetText(selectedAttributeValues.Count <= 0 ? Translation.GetText("any") : "");
    for (int index = 0; index < selectedAttributeValues.Count; ++index)
    {
      TMP_Text selectedAttributes = this.selectedAttributes;
      selectedAttributes.text = $"{selectedAttributes.text} {AttributesFunctions.GetAttributeName(selectedAttributeValues[index].attributeID, false)}";
    }
  }

  public void ShowContractExpiryModal()
  {
    ContractExpiryModal component = ModalController.Instance().DisplayModal(this.contractExpiryModal).GetComponent<ContractExpiryModal>();
    component.Populate();
    component.OnExpiryLengthSelected += new Action<ContractSearchEnquiry>(this.SetSelectedContractExpiry);
  }

  private void SetSelectedContractExpiry(ContractSearchEnquiry value)
  {
    this.selectedContractExpiry = value;
    this.selectedExpiryLength.SetText(ContractLengthSearch.GetContractSearchStringFromSliderVal((int) value));
  }

  public void ShowAgeModal()
  {
    AgeModal component = ModalController.Instance().DisplayModal(this.ageModal).GetComponent<AgeModal>();
    component.Populate(15, 35, this.selectedMinAge, this.selectedMaxAge);
    component.OnAgesSelected += new Action<int, int>(this.SetSelectedAges);
  }

  private void SetSelectedAges(int minimum, int maximum)
  {
    this.selectedMinAge = minimum;
    this.selectedMaxAge = maximum;
    this.selectedAges.SetText("{0}-{1}", (float) minimum, (float) maximum);
  }

  public void ShowValueModal()
  {
    ValueModal component = ModalController.Instance().DisplayModal(this.valueModal).GetComponent<ValueModal>();
    component.Populate(0, 150000, this.selectedMinMonetaryValue, this.selectedMaxMonetaryValue);
    component.OnValuesSelected += new Action<int, int>(this.SetSelectedValues);
  }

  private void SetSelectedValues(int minimum, int maximum)
  {
    this.selectedMinMonetaryValue = minimum;
    this.selectedMaxMonetaryValue = maximum;
    this.selectedValues.SetText($"{MonetaryHelpers.GetValueText((double) minimum)}-{MonetaryHelpers.GetValueText((double) maximum)}");
  }

  public void ShowTransferStatusModal()
  {
    TransferStatusModal component = ModalController.Instance().DisplayModal(this.transferStatusModal).GetComponent<TransferStatusModal>();
    component.Populate(this.selectedStatusValue);
    component.OnTransferStatusSelected += new Action<eTransferSearchStatus>(this.SetSelectedTransferStatus);
  }

  private void SetSelectedTransferStatus(eTransferSearchStatus transferStatus)
  {
    this.selectedStatusValue = transferStatus;
    this.selectedTransferStatus.SetText(transferStatus.GetTranslation());
  }

  public void ShowChemistryStatusModal()
  {
    ChemistryStatusModal component = ModalController.Instance().DisplayModal(this.chemistryStatusModal).GetComponent<ChemistryStatusModal>();
    component.Populate(this.selectedChemistryValue);
    component.OnChemistryStatusSelected += new Action<ChemistrySearchStatus>(this.SetSelectedChemistryStatus);
  }

  private void SetSelectedChemistryStatus(ChemistrySearchStatus chemistryStatus)
  {
    if (!((UnityEngine.Object) this.selectedChemistryStatus != (UnityEngine.Object) null))
      return;
    this.selectedChemistryValue = chemistryStatus;
    this.selectedChemistryStatus.SetText(chemistryStatus.GetTranslation());
  }

  public void ShowCountryModal()
  {
    CountryModal component = ModalController.Instance().DisplayModal(this.countryModal).GetComponent<CountryModal>();
    component.Populate(this.selectedCountriesValue);
    component.OnCountriesSelected += new Action<List<CountryAssociationID>>(this.SetSelectedCountries);
  }

  private void SetSelectedCountries(List<CountryAssociationID> selectedCountries)
  {
    this.selectedCountriesValue = selectedCountries;
    this.selectedCountries.SetText(selectedCountries.Count <= 0 ? Translation.GetText("any") : "");
    for (int index = 0; index < selectedCountries.Count; ++index)
    {
      TMP_Text selectedCountries1 = this.selectedCountries;
      selectedCountries1.text = $"{selectedCountries1.text} {Game.instance.g_CountryData[(int) selectedCountries[index]].Name}";
    }
    this.SetSelectedLeague((LeagueData) null);
    this.leagueButton.interactable = selectedCountries.Count > 0;
    this.GetLeaguesForSelectedCountries();
  }

  private void GetLeaguesForSelectedCountries()
  {
    this.validLeagues.Clear();
    for (int index = 0; index < this.selectedCountriesValue.Count; ++index)
    {
      Association association;
      if (Game.instance.g_association.TryGetValue(this.selectedCountriesValue[index], out association))
        this.validLeagues.AddRange((IEnumerable<LeagueData>) association.LeaguesInAssociation);
    }
  }

  public void ShowLeagueModal()
  {
    LeagueModal component = ModalController.Instance().DisplayModal(this.leagueModal).GetComponent<LeagueModal>();
    component.Populate(this.validLeagues, this.selectedLeagueValue);
    component.OnLeagueSelected += new Action<LeagueData>(this.SetSelectedLeague);
  }

  private void SetSelectedLeague(LeagueData leagueData)
  {
    if (leagueData != null)
    {
      this.selectedLeagueValue = leagueData.Id;
      this.selectedLeague.SetText(leagueData.Name);
    }
    else
    {
      this.selectedLeagueValue = eLeagueDataId.NoLeague;
      this.selectedLeague.SetText(Translation.GetText("any"));
    }
  }

  public void ShowNationalityModal()
  {
    NationalityModal nationalityModal = ModalController.Instance().ShowNationalitySelectModal();
    nationalityModal.Populate(this.selectedNationalityValue);
    nationalityModal.OnNationalitySelected += new Action<CountryAssociationID>(this.SetSelectedNationality);
  }

  private void SetSelectedNationality(CountryAssociationID countryAssociationID)
  {
    this.selectedNationalityValue = countryAssociationID;
    if (countryAssociationID != CountryAssociationID.NoAssociation)
      this.selectedNationality.SetText(Game.instance.g_CountryData[(int) countryAssociationID].GetNationality());
    else
      this.selectedNationality.SetText(Translation.GetText("any"));
  }

  public void SetSelectedInterestedStatus(bool enable)
  {
    this.interested = enable;
    this.selectedInterestedSetting.SetText(this.interested ? Translation.GetText("interested") : Translation.GetText("any"));
  }

  private void ResetInterestedStatus()
  {
    this.interested = false;
    this.interestedToggle.GetComponent<SlideToggle>().OnValueChanged(false);
    this.selectedInterestedSetting.SetText(Translation.GetText("any"));
  }

  public void OnReset()
  {
    this.SetSelectedPositions(new List<int>());
    this.SetSelectedAttributes(new List<AttributeSearch>());
    this.SetSelectedRole(0);
    this.SetSelectedAges(15, 35);
    this.SetSelectedValues(0, 150000000);
    this.SetSelectedTransferStatus(eTransferSearchStatus.Any);
    this.SetSelectedChemistryStatus(ChemistrySearchStatus.Any);
    this.SetSelectedContractExpiry(ContractSearchEnquiry.Any);
    this.SetSelectedCountries(new List<CountryAssociationID>());
    this.SetSelectedLeague((LeagueData) null);
    this.SetSelectedNationality(CountryAssociationID.NoAssociation);
    this.ResetInterestedStatus();
  }

  public void OnConfirmScoutReport()
  {
    ScoutingOptions scoutingOptions = new ScoutingOptions()
    {
      MinAge = this.selectedMinAge,
      MaxAge = this.selectedMaxAge,
      contractLength = this.selectedContractExpiry.GetMonthIntegerValue(),
      country = this.selectedCountriesValue,
      league = this.selectedLeagueValue,
      nationality = this.selectedNationalityValue,
      transferStatus = (int) this.selectedStatusValue,
      chemistryStatus = this.selectedChemistryValue,
      MinValue = this.selectedMinMonetaryValue,
      MaxValue = this.selectedMaxMonetaryValue,
      positions = this.selectedPositionValues,
      roleID = this.selectedRoleID,
      attributes = this.selectedAttributeValues
    };
    Action<ScoutingOptions> optionsConfirmed = AdvancedSearchScreen.OnScoutOptionsConfirmed;
    if (optionsConfirmed == null)
      return;
    optionsConfirmed(scoutingOptions);
  }

  private void SetPlayerSearch()
  {
    this.playerSearch.Reset();
    this.playerSearch.minAge = this.selectedMinAge;
    this.playerSearch.maxAge = this.selectedMaxAge;
    this.playerSearch.ContractSearchStatus = this.selectedContractExpiry;
    this.playerSearch.countryID = this.selectedCountriesValue.Count > 0 ? this.selectedCountriesValue[0] : CountryAssociationID.NoAssociation;
    this.playerSearch.leagueID = this.selectedLeagueValue;
    this.playerSearch.natID = this.selectedNationalityValue;
    this.playerSearch.TransferSearchStatus = this.selectedStatusValue;
    this.playerSearch.minVal = this.selectedMinMonetaryValue;
    this.playerSearch.maxVal = this.selectedMaxMonetaryValue;
    this.playerSearch.selectedPositions.AddRange((IEnumerable<int>) this.selectedPositionValues);
    this.playerSearch.roleID = this.selectedRoleID;
    this.playerSearch.selectedAttributes = this.selectedAttributeValues;
    this.playerSearch.interestedOnly = this.interested;
  }

  public void OnConfirmAdvancedSearch()
  {
    this.SetPlayerSearch();
    global::UI.GetInstance().ChangeScreen(92);
    this.Search(this.playerSearch);
  }

  public void OnConfirmInternationalSquadSearch()
  {
    this.SetPlayerSearch();
    this.playerSearch.natID = Game.instance.CurrentManagedInternationalTeam.AssociationID;
    this.playerSearch.interestedOnly = false;
    this.Search(this.playerSearch);
  }

  private async void Search(PlayerSearch playerSearch)
  {
    global::UI.GetInstance().ShowGenericLoading();
    playerSearch.SearchTask = playerSearch.Search();
    if (playerSearch.SearchTask != null)
      await playerSearch.SearchTask;
    playerSearch.DisposeSearchTask();
    global::UI.GetInstance().HideGenericLoading();
  }
}
