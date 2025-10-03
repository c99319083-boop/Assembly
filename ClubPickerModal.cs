// Decompiled with JetBrains decompiler
// Type: ClubPickerModal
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
public class ClubPickerModal : MonoBehaviour
{
  [SerializeField]
  private ProgressionBar clubRatingBar;
  [Header("Country")]
  [SerializeField]
  private Transform countryListParent;
  [Header("League")]
  [SerializeField]
  private TMP_Text selectedLeagueName;
  [SerializeField]
  private Image selectedLeagueIcon;
  [SerializeField]
  private Button previousLeagueButton;
  [SerializeField]
  private Button nextLeagueButton;
  [Header("Club")]
  [SerializeField]
  private Transform clubListParent;
  [SerializeField]
  private TMP_Text selectedClubName;
  [SerializeField]
  private Image selectedClubIcon;
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text capacity;
  [SerializeField]
  private Button confirmButton;
  private List<CountryAssociationID> chosenCountries = new List<CountryAssociationID>();
  private Dictionary<CountryAssociationID, List<eLeagueDataId>> leaguesSelected = new Dictionary<CountryAssociationID, List<eLeagueDataId>>();
  private Dictionary<eLeagueDataId, List<short>> clubsSelected = new Dictionary<eLeagueDataId, List<short>>();
  private Action<short> clubSelectedClick;
  private List<short> omittedClubs;

  public void ShowContinentClubPickerForModal(
    Continent continentID,
    Action<short> clubSelectedClick,
    List<short> omittedClubs = null)
  {
    this.clubSelectedClick = clubSelectedClick;
    this.omittedClubs = omittedClubs;
    Continent secondContinentId = this.GetSecondContinentID(continentID);
    this.DrawContinentClubPicker(continentID, secondContinentId);
  }

  private Continent GetSecondContinentID(Continent continentID)
  {
    if (continentID == Continent.SouthAmerica)
      return Continent.NorthAmerica;
    return continentID == Continent.NorthAmerica ? Continent.SouthAmerica : Continent.NoContinent;
  }

  public void DrawContinentClubPicker(Continent continentID, Continent continentID2)
  {
    this.PopulateCountriesData(continentID, continentID2);
    this.PopulateAvailableLeagues();
    this.DrawCountries();
  }

  private void PopulateCountriesData(Continent continentID, Continent continentID2)
  {
    this.chosenCountries.Clear();
    for (int id = 4; id < Game.instance.g_CountryData.Count(); ++id)
    {
      CountryData countryData = Game.instance.g_CountryData[id];
      if (countryData.ContinentId == continentID && countryData.Popular || countryData.ContinentId == continentID2 && countryData.Popular)
        this.chosenCountries.Add((CountryAssociationID) id);
    }
    if (this.omittedClubs == null)
      return;
    CountryAssociationID clubAssociationId = Game.CurrentUserClubAssociationID;
    if (!this.chosenCountries.Contains(clubAssociationId))
      return;
    this.chosenCountries.Remove(clubAssociationId);
    this.chosenCountries.Insert(0, clubAssociationId);
  }

  private void PopulateAvailableLeagues()
  {
    this.leaguesSelected.Clear();
    this.clubsSelected.Clear();
    for (int index = 0; index < this.chosenCountries.Count; ++index)
    {
      CountryAssociationID chosenCountry = this.chosenCountries[index];
      foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
      {
        if (Game.instance.g_LeagueData[key].AssociationID == chosenCountry)
        {
          if (this.leaguesSelected.ContainsKey(chosenCountry))
            this.leaguesSelected[chosenCountry].Add(key);
          else
            this.leaguesSelected.Add(chosenCountry, new List<eLeagueDataId>()
            {
              key
            });
          foreach (short clubId in Game.instance.g_LeagueData[key].ClubIdList)
          {
            if (this.clubsSelected.ContainsKey(key))
              this.clubsSelected[key].Add(clubId);
            else
              this.clubsSelected.Add(key, new List<short>()
              {
                clubId
              });
          }
          if (this.clubsSelected.ContainsKey(key))
            this.clubsSelected[key].Sort((Comparison<short>) ((a, b) => Club.GetClubWikiID(a).CompareTo(Club.GetClubWikiID(b))));
        }
      }
    }
  }

  private void DrawCountries()
  {
    int childCount = this.countryListParent.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      GameObject gameObject = this.countryListParent.GetChild(index).gameObject;
      gameObject.SetActive(index < this.chosenCountries.Count);
      if (index < this.chosenCountries.Count)
      {
        CountryData countryData = Game.instance.g_CountryData[(int) this.chosenCountries[index]];
        gameObject.SetActive(true);
        gameObject.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Game.instance.g_CountryData[(int) this.chosenCountries[index]].Name);
        gameObject.transform.Find("Badge").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
        int countryIndex = index;
        gameObject.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        gameObject.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable =>
        {
          if (!enable)
            return;
          this.PopulateAvailableLeagues();
          this.DrawLeague(this.chosenCountries[countryIndex], 0);
        }));
      }
    }
    this.DrawLeague(this.chosenCountries[0], 0);
  }

  private void DrawLeague(CountryAssociationID countryID, int leagueIndex)
  {
    eLeagueDataId eLeagueDataId = this.leaguesSelected[countryID][leagueIndex];
    this.selectedLeagueName.SetText(LeagueData.GetName(eLeagueDataId));
    ImageController.GetInstance().LoadImage((int) eLeagueDataId, this.selectedLeagueIcon, ImageType.League);
    if (this.leaguesSelected[countryID].Count > 1)
    {
      this.previousLeagueButton.onClick.RemoveAllListeners();
      if (leagueIndex <= 0)
        this.previousLeagueButton.onClick.AddListener((UnityAction) (() => this.DrawLeague(countryID, this.leaguesSelected[countryID].Count - 1)));
      else
        this.previousLeagueButton.onClick.AddListener((UnityAction) (() => this.DrawLeague(countryID, leagueIndex - 1)));
      this.nextLeagueButton.onClick.RemoveAllListeners();
      if (leagueIndex >= this.leaguesSelected[countryID].Count - 1)
        this.nextLeagueButton.onClick.AddListener((UnityAction) (() => this.DrawLeague(countryID, 0)));
      else
        this.nextLeagueButton.onClick.AddListener((UnityAction) (() => this.DrawLeague(countryID, leagueIndex + 1)));
    }
    this.previousLeagueButton.interactable = this.leaguesSelected[countryID].Count > 1;
    this.nextLeagueButton.interactable = this.leaguesSelected[countryID].Count > 1;
    if (this.omittedClubs != null)
    {
      for (int index = 0; index < this.omittedClubs.Count; ++index)
      {
        if (this.clubsSelected[eLeagueDataId].Contains(this.omittedClubs[index]))
          this.clubsSelected[eLeagueDataId].Remove(this.omittedClubs[index]);
      }
    }
    for (int index = 0; index < 29; ++index)
    {
      Toggle component = this.clubListParent.GetChild(index).GetComponent<Toggle>();
      component.gameObject.SetActive(index < this.clubsSelected[eLeagueDataId].Count);
      if (index < this.clubsSelected[eLeagueDataId].Count)
      {
        short clubID = this.clubsSelected[eLeagueDataId][index];
        component.transform.Find("LeagueText").GetComponent<TextMeshProUGUI>().SetText(Club.GetName(this.clubsSelected[eLeagueDataId][index]));
        ImageController.GetInstance().LoadImage((int) this.clubsSelected[eLeagueDataId][index], component.transform.Find("Badge").GetComponent<Image>(), ImageType.Club);
        component.onValueChanged.RemoveAllListeners();
        component.onValueChanged.AddListener((UnityAction<bool>) (enable =>
        {
          if (!enable)
            return;
          this.DrawClub(clubID);
        }));
        if (index == 0)
          component.onValueChanged?.Invoke(true);
      }
    }
  }

  private void DrawClub(short clubID)
  {
    Club club = Game.clubData(clubID);
    this.selectedClubName.SetText(club.Name);
    ImageController.GetInstance().LoadImage((int) clubID, this.selectedClubIcon, ImageType.Club);
    this.PopulateClubRating(clubID);
    this.stadiumName.SetText(StadiumData.GetName((int) club.StadiumDataId));
    this.capacity.SetText(Club.GetStadiumSize(club.ID).ToString("n0"));
    this.confirmButton.onClick.RemoveAllListeners();
    this.confirmButton.onClick.AddListener((UnityAction) (() => this.ClubButtonClicked(clubID)));
  }

  private void ClubButtonClicked(short clubID)
  {
    if (this.clubSelectedClick != null)
      this.clubSelectedClick(clubID);
    else
      global::UI.GetInstance().DrawClubScreen(clubID);
  }

  private void PopulateClubRating(short clubID)
  {
    this.clubRatingBar.Populate(0.0f, (float) Game.clubData(clubID).squad.Top15AverageDisplayRating, 100f);
  }
}
