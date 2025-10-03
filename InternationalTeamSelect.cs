// Decompiled with JetBrains decompiler
// Type: InternationalTeamSelect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalTeamSelect : MonoBehaviour
{
  [SerializeField]
  private Transform continentParent;
  [SerializeField]
  private Transform countryParent;
  [Header("Continent Images")]
  [SerializeField]
  private Image selectedContinent;
  [SerializeField]
  private Sprite europe;
  [SerializeField]
  private Sprite americas;
  [SerializeField]
  private Sprite africa;
  [SerializeField]
  private Sprite asia;
  [Header("Selected Team Panel")]
  [SerializeField]
  private TMP_Text selectedCountry;
  [SerializeField]
  private Image selectedCountryIcon;
  [SerializeField]
  private ProgressionBar selectedCountryRating;
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text stadiumCapacity;
  [SerializeField]
  private Button takeoverButton;
  private List<InternationalTeam> EuropeanTeams = new List<InternationalTeam>();
  private List<InternationalTeam> AmericanTeams = new List<InternationalTeam>();
  private List<InternationalTeam> AsianTeams = new List<InternationalTeam>();
  private List<InternationalTeam> AfricanTeams = new List<InternationalTeam>();

  private void Awake()
  {
    this.PopulateTeams();
    this.PopulateContinents();
    AnalyticsController.LogEvent("visitPickTeam");
  }

  private List<InternationalTeam> GetContinentList(Continent continent)
  {
    List<InternationalTeam> continentList;
    switch (continent)
    {
      case Continent.Europe:
        continentList = this.EuropeanTeams;
        break;
      case Continent.SouthAmerica:
        continentList = this.AmericanTeams;
        break;
      case Continent.NorthAmerica:
        continentList = this.AmericanTeams;
        break;
      case Continent.Asia:
        continentList = this.AsianTeams;
        break;
      case Continent.Africa:
        continentList = this.AfricanTeams;
        break;
      case Continent.Australia:
        continentList = this.AsianTeams;
        break;
      default:
        continentList = (List<InternationalTeam>) null;
        break;
    }
    return continentList;
  }

  private void PopulateTeams()
  {
    foreach (InternationalTeam internationalTeam in Game.instance.g_InternationalTeam.Values)
    {
      switch (internationalTeam.ContinentID)
      {
        case Continent.Europe:
          this.EuropeanTeams.Add(internationalTeam);
          continue;
        case Continent.SouthAmerica:
          this.AmericanTeams.Add(internationalTeam);
          continue;
        case Continent.NorthAmerica:
          this.AmericanTeams.Add(internationalTeam);
          continue;
        case Continent.Asia:
          this.AsianTeams.Add(internationalTeam);
          continue;
        case Continent.Africa:
          this.AfricanTeams.Add(internationalTeam);
          continue;
        case Continent.Australia:
          this.AsianTeams.Add(internationalTeam);
          continue;
        default:
          continue;
      }
    }
  }

  private void PopulateContinents()
  {
    this.DrawContinentButton(this.continentParent.GetChild(0), Continent.Europe, this.europe);
    this.DrawContinentButton(this.continentParent.GetChild(1), Continent.SouthAmerica, this.americas);
    this.DrawContinentButton(this.continentParent.GetChild(2), Continent.Asia, this.asia);
    this.DrawContinentButton(this.continentParent.GetChild(3), Continent.Africa, this.africa);
    this.DrawCountries(this.GetContinentList(Continent.Europe));
  }

  private void DrawContinentButton(Transform row, Continent continent, Sprite sprite)
  {
    row.gameObject.SetActive(true);
    row.GetComponentInChildren<TMP_Text>().SetText(Helpers.GetContinentName(continent));
    row.Find("Badge").GetComponent<Image>().sprite = sprite;
    Toggle component = row.GetComponent<Toggle>();
    component.onValueChanged.RemoveAllListeners();
    component.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.DrawCountries(this.GetContinentList(continent));
      this.selectedContinent.sprite = sprite;
    }));
  }

  private void DrawCountries(List<InternationalTeam> teams)
  {
    int childCount = this.countryParent.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = this.countryParent.GetChild(index);
      child.gameObject.SetActive(teams.Count > index);
      if (teams.Count > index)
      {
        InternationalTeam team = teams[index];
        child.gameObject.SetActive(true);
        child.Find("LeagueText").GetComponent<TMP_Text>().SetText(team.Name);
        ImageController.GetInstance().LoadInternationalTeamImage(team, child.Find("Badge").GetComponent<Image>());
        Toggle component = child.GetComponent<Toggle>();
        component.onValueChanged.RemoveAllListeners();
        component.onValueChanged.AddListener((UnityAction<bool>) (enable =>
        {
          if (!enable)
            return;
          this.DrawSelectedCountry(team);
        }));
        if (index == 0)
        {
          component.Select();
          component.isOn = true;
        }
      }
    }
    this.DrawSelectedCountry(teams[0]);
  }

  private void DrawSelectedCountry(InternationalTeam team)
  {
    this.selectedCountry.SetText(team.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(team, this.selectedCountryIcon);
    this.selectedCountryRating.Populate(0.0f, (float) team.Squad.Top15AverageRating, 100f);
    StadiumData stadium = StadiumData.GetStadium(team.StadiumID);
    this.stadiumName.SetText(stadium.Name);
    this.stadiumCapacity.SetText("{0}", (float) stadium.Size);
    this.takeoverButton.onClick.RemoveAllListeners();
    this.takeoverButton.onClick.AddListener((UnityAction) (() =>
    {
      this.GetComponent<InternationalJobController>().TakeInternationalJob(team.AssociationID);
      ModalController.Instance().CloseModal();
    }));
  }
}
