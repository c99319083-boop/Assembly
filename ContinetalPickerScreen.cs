// Decompiled with JetBrains decompiler
// Type: ContinetalPickerScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ContinetalPickerScreen : MonoBehaviour
{
  public ClubPickerScreen clubPicker;

  public List<CountryAssociationID> EuropeCountryIDList { get; private set; }

  public List<CountryAssociationID> AmericasCountryIDList { get; private set; }

  public List<CountryAssociationID> AsiaCountryIDList { get; private set; }

  private void OnEnable() => AudioController.Instance.PlayModalShow();

  private void Awake()
  {
    this.EuropeCountryIDList = ChosenCountriesManager.eu_countries_only;
    this.AmericasCountryIDList = ChosenCountriesManager.american_countries_only;
    this.AsiaCountryIDList = ChosenCountriesManager.asia_countries_only;
    this.Populate();
  }

  public static void GoBack()
  {
    global::UI.screens[2].SetActive(false);
    global::UI.screens[0].SetActive(true);
    global::UI.GetInstance().g_currentscreen = 0;
    BackButtonAction.ResetBackBtnFunction();
  }

  private void Populate()
  {
    this.PopulateBackButton();
    this.PopulateSelectButtons();
    this.PopulateFlags();
  }

  private void PopulateBackButton()
  {
    this.transform.Find("Header/BackBtn").GetComponent<Button>().onClick.AddListener(new UnityAction(ContinetalPickerScreen.GoBack));
  }

  private void PopulateSelectButtons()
  {
    Button component1 = this.transform.Find("ContentContainerWhite/Europe/SelectBtn").GetComponent<Button>();
    Button component2 = this.transform.Find("ContentContainerWhite/Americas/SelectBtn").GetComponent<Button>();
    Button component3 = this.transform.Find("ContentContainerWhite/Asia/SelectBtn").GetComponent<Button>();
    component1.onClick.AddListener((UnityAction) (() => this.SelectContinent(ContinetalPickerScreen.Continent.Europe, this.EuropeCountryIDList)));
    component2.onClick.AddListener((UnityAction) (() => this.SelectContinent(ContinetalPickerScreen.Continent.Americas, this.AmericasCountryIDList)));
    component3.onClick.AddListener((UnityAction) (() => this.SelectContinent(ContinetalPickerScreen.Continent.Asia, this.AsiaCountryIDList)));
  }

  private void SelectContinent(
    ContinetalPickerScreen.Continent continent,
    List<CountryAssociationID> countries)
  {
    BackButtonAction.ResetBackBtnFunction();
    BackButtonAction.SetBackBtnFunction(new System.Action(this.clubPicker.DisplayContinentSelect));
    ClubPickerScreen.ContinentSelectedForFlags = (int) continent;
    this.clubPicker.SelectContinent(countries);
    this.gameObject.SetActive(false);
    AnalyticsController.LogEvent("newCareerContinent", nameof (continent), continent.ToString());
  }

  private void PopulateFlags()
  {
    this.PopulateEUFlags();
    this.PopulateAsiaFlags();
    this.PopulateAmericasFlags();
  }

  private void PopulateEUFlags()
  {
    this.PopulateFlagsForContinent(this.transform.Find("ContentContainerWhite/Europe/ContentElementPanel"), this.EuropeCountryIDList);
  }

  private void PopulateAmericasFlags()
  {
    this.PopulateFlagsForContinent(this.transform.Find("ContentContainerWhite/Americas/ContentElementPanel"), this.AmericasCountryIDList);
  }

  private void PopulateAsiaFlags()
  {
    this.PopulateFlagsForContinent(this.transform.Find("ContentContainerWhite/Asia/ContentElementPanel"), this.AsiaCountryIDList);
  }

  private void PopulateFlagsForContinent(Transform parent, List<CountryAssociationID> countries)
  {
    GameObject gameObject1 = parent.Find("FlagBox").gameObject;
    for (int index = 1; index < parent.childCount; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) parent.GetChild(index).gameObject);
    for (int index = 0; index < countries.Count; ++index)
    {
      GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, parent);
      gameObject2.transform.Find("FlagImage").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(Game.instance.g_CountryData[(int) countries[index]].Code);
      gameObject2.SetActive(true);
    }
  }

  public enum Continent
  {
    Europe = 1,
    Americas = 2,
    Asia = 3,
  }
}
