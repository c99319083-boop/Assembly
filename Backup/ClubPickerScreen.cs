// Decompiled with JetBrains decompiler
// Type: ClubPickerScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.MainMenu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ClubPickerScreen : MonoBehaviour
{
  [SerializeField]
  private ProgressionBar clubRatingBar;
  [SerializeField]
  private Transform teamInfo;
  [SerializeField]
  private Image selectedLeagueIcon;
  [Header("Buttons")]
  [SerializeField]
  private Button takeControlButton;
  [SerializeField]
  private Button backBtn;
  private int leagueIndex;
  private CountryAssociationID countryCodeSelected = CountryAssociationID.NoAssociation;
  private eLeagueDataId leagueCodeSelected = eLeagueDataId.NoLeague;
  private List<CountryAssociationID> countriesSelected = new List<CountryAssociationID>();
  private Dictionary<CountryAssociationID, List<eLeagueDataId>> leaguesSelected = new Dictionary<CountryAssociationID, List<eLeagueDataId>>();
  private Dictionary<eLeagueDataId, List<short>> clubsSelected = new Dictionary<eLeagueDataId, List<short>>();

  public static int ContinentSelectedForFlags { get; set; }

  public static short ClubIdPicked { get; private set; }

  private void OnEnable()
  {
    SaveLoadModal.OnModalClosed += new System.Action(this.OnSaveModalClosed);
    AudioController.Instance.PlayModalShow();
  }

  private void OnDisable() => SaveLoadModal.OnModalClosed -= new System.Action(this.OnSaveModalClosed);

  private void Awake()
  {
    this.backBtn.onClick.AddListener(new UnityAction(this.DisplayContinentSelect));
    this.takeControlButton.onClick.AddListener(new UnityAction(this.OnClickConfirmSave));
  }

  public void PickClubById(short clubId)
  {
    Club club = Game.clubData(clubId);
    this.countryCodeSelected = LeagueData.GetAssocID(club.LeagueID);
    this.leagueCodeSelected = club.LeagueID;
    ClubPickerScreen.ClubIdPicked = clubId;
  }

  private void DrawLeaguesFromSelectedCountries()
  {
    if (this.countriesSelected.Count == 0)
      return;
    this.DrawClubPicker(this.leagueCodeSelected, this.countryCodeSelected);
  }

  public void SelectContinent(List<CountryAssociationID> continentCountries)
  {
    this.countriesSelected = continentCountries;
    if (this.countriesSelected.Count != 0)
    {
      this.PopulateAvailableLeaguesClubs();
      this.DrawClubPicker(this.leagueCodeSelected, this.countryCodeSelected);
      this.transform.Find("ClubPicker").gameObject.SetActive(true);
      this.transform.Find("ClubPicker/Header/BackBtn").gameObject.SetActive(true);
    }
    else
      Helpers.ShowToast(Translation.GetText("please-select-country"));
  }

  public void PopulateAvailableLeaguesClubs()
  {
    this.countryCodeSelected = ~CountryAssociationID.Undefined;
    this.leagueCodeSelected = ~eLeagueDataId.NoLeague;
    this.leagueIndex = 0;
    Game.instance.ChosenCountries = new List<CountryAssociationID>();
    this.leaguesSelected = new Dictionary<CountryAssociationID, List<eLeagueDataId>>();
    this.clubsSelected = new Dictionary<eLeagueDataId, List<short>>();
    for (int index = 0; index < this.countriesSelected.Count; ++index)
    {
      CountryAssociationID key1 = this.countriesSelected[index];
      Game.instance.ChosenCountries.Add(key1);
      foreach (eLeagueDataId key2 in Game.instance.g_LeagueData.Keys)
      {
        if (Game.instance.g_LeagueData[key2].AssociationID == key1)
        {
          if (this.leaguesSelected.ContainsKey(key1))
            this.leaguesSelected[key1].Add(key2);
          else
            this.leaguesSelected.Add(key1, new List<eLeagueDataId>()
            {
              key2
            });
          foreach (short clubId in Game.instance.g_LeagueData[key2].ClubIdList)
          {
            if (this.clubsSelected.ContainsKey(key2))
              this.clubsSelected[key2].Add(clubId);
            else
              this.clubsSelected.Add(key2, new List<short>()
              {
                clubId
              });
          }
          if (this.clubsSelected.ContainsKey(key2))
            this.clubsSelected[key2] = this.clubsSelected[key2].OrderBy<short, string>((Func<short, string>) (clubid => Club.GetName(clubid))).ToList<short>();
        }
      }
    }
    this.countryCodeSelected = this.countriesSelected[0];
    this.leagueCodeSelected = this.leaguesSelected[this.countryCodeSelected][0];
    ClubPickerScreen.ClubIdPicked = this.clubsSelected[this.leagueCodeSelected][0];
  }

  public void DrawClubPicker(eLeagueDataId leagueID = eLeagueDataId.NoLeague, CountryAssociationID countryID = CountryAssociationID.NoAssociation)
  {
    Game.instance.SetStartDate(leagueID);
    if (leagueID > ~eLeagueDataId.NoLeague && countryID > ~CountryAssociationID.Undefined)
    {
      this.countryCodeSelected = countryID;
      this.leagueCodeSelected = leagueID;
      for (int index = 0; index < this.leaguesSelected[this.countryCodeSelected].Count; ++index)
      {
        if (this.leaguesSelected[this.countryCodeSelected][index] == this.leagueCodeSelected)
          this.leagueIndex = index;
      }
    }
    this.DrawCountries();
    this.DrawLeagues();
    this.DrawClubs();
  }

  private void OnClickConfirmSave()
  {
    if (!Save.IsSaveSlotOccupied(1))
    {
      Save.CurrentSlot = 1;
      Save.ResetSlot(1);
      this.PickClub(ClubPickerScreen.ClubIdPicked);
    }
    else
      ModalController.Instance().ShowSaveLoadModal(false, SaveType.Career);
  }

  private void OnSaveModalClosed()
  {
    if (Save.CurrentSlot != -1 || !((UnityEngine.Object) this != (UnityEngine.Object) null))
      return;
    BackButtonAction.ResetBackBtnFunction();
    BackButtonAction.SetBackBtnFunction(new System.Action(this.DisplayContinentSelect));
  }

  public void DrawCountries()
  {
    Transform transform = this.transform.Find("ClubPicker/Continent/CountryList/ScrollView/Viewport/Panel");
    for (int index = 0; index < 30; ++index)
    {
      Toggle component = transform.GetChild(index).GetComponent<Toggle>();
      component.gameObject.SetActive(index < this.countriesSelected.Count);
      if (index < this.countriesSelected.Count)
      {
        CountryAssociationID countryID = this.countriesSelected[index];
        CountryData countryData = Game.instance.g_CountryData[(int) countryID];
        component.GetComponentInChildren<TextMeshProUGUI>().SetText(CountryData.GetName(countryID));
        component.transform.Find("Badge").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
        component.onValueChanged.RemoveAllListeners();
        component.onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnCountrySelected(countryID, enable)));
        component.isOn = countryID == this.countryCodeSelected;
      }
    }
  }

  private void OnCountrySelected(CountryAssociationID associationID, bool enable)
  {
    if (!enable)
      return;
    this.leagueIndex = 0;
    this.countryCodeSelected = associationID;
    this.leagueCodeSelected = this.leaguesSelected[associationID][0];
    this.DrawLeaguesFromSelectedCountries();
  }

  private void DrawLeagues()
  {
    Transform leaguePanel = global::UI.screens[2].transform.Find("ClubPicker").Find("Team/LeagueIconBG/HeaderBar");
    GameObject gameObject1 = leaguePanel.Find("Cell0/LeftBtn").gameObject;
    GameObject gameObject2 = leaguePanel.Find("Cell0/RightBtn").gameObject;
    gameObject1.GetComponent<Button>().onClick.RemoveAllListeners();
    gameObject2.GetComponent<Button>().onClick.RemoveAllListeners();
    int index1 = 0;
    for (int index2 = 0; index2 < this.leaguesSelected[this.countryCodeSelected].Count; ++index2)
    {
      if (this.leaguesSelected[this.countryCodeSelected][index2] == this.leagueCodeSelected)
        index1 = index2;
    }
    leaguePanel.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().SetText(Game.instance.g_LeagueData[this.leaguesSelected[this.countryCodeSelected][index1]].Name);
    if (this.leaguesSelected[this.countryCodeSelected].Count > 1)
    {
      gameObject1.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        leaguePanel.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().SetText(this.ChangeLeague(this.leagueIndex - 1));
        this.DrawClubs();
      }));
      gameObject2.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        leaguePanel.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().SetText(this.ChangeLeague(this.leagueIndex + 1));
        this.DrawClubs();
      }));
    }
    gameObject1.SetActive(this.leaguesSelected[this.countryCodeSelected].Count > 1);
    gameObject2.SetActive(this.leaguesSelected[this.countryCodeSelected].Count > 1);
    ClubPickerScreen.ClubIdPicked = this.clubsSelected[this.leagueCodeSelected][0];
  }

  private string ChangeLeague(int leagueSelectedIndex)
  {
    if (leagueSelectedIndex > this.leaguesSelected[this.countryCodeSelected].Count - 1)
      leagueSelectedIndex = 0;
    else if (leagueSelectedIndex < 0)
      leagueSelectedIndex = this.leaguesSelected[this.countryCodeSelected].Count - 1;
    this.leagueIndex = leagueSelectedIndex;
    this.leagueCodeSelected = this.leaguesSelected[this.countryCodeSelected][this.leagueIndex];
    return Game.instance.g_LeagueData[this.leagueCodeSelected].Name;
  }

  private void DrawClubs()
  {
    Transform transform1 = this.transform.Find("ClubPicker");
    ImageController.GetInstance().LoadImage((int) this.leagueCodeSelected, this.selectedLeagueIcon, ImageType.League);
    Transform transform2 = transform1.Find("Team/TeamList/ScrollView/Viewport/Panel");
    for (int index = 0; index < 29; ++index)
    {
      Toggle component = transform2.GetChild(index).GetComponent<Toggle>();
      this.DrawClubOption(component, index);
      component.isOn = index == 0;
      if (index == 0)
        component.onValueChanged?.Invoke(true);
    }
  }

  private void DrawClubOption(Toggle toggle, int i)
  {
    if (i < (int) Game.instance.g_LeagueData[this.leagueCodeSelected].NumClubs)
    {
      Club clubData = Game.clubData(this.clubsSelected[this.leagueCodeSelected][i]);
      ImageController.GetInstance().LoadImage((int) this.clubsSelected[this.leagueCodeSelected][i], toggle.transform.Find("Badge").GetComponent<Image>(), ImageType.Club);
      toggle.GetComponentInChildren<TextMeshProUGUI>().SetText(Club.GetName(this.clubsSelected[this.leagueCodeSelected][i]));
      toggle.onValueChanged.RemoveAllListeners();
      toggle.onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnToggleClub(clubData, enable)));
    }
    toggle.gameObject.SetActive(i < (int) Game.instance.g_LeagueData[this.leagueCodeSelected].NumClubs);
  }

  private void OnToggleClub(Club clubData, bool enable)
  {
    if (!enable)
      return;
    ImageController.GetInstance().LoadImage((int) clubData.ID, this.teamInfo.Find("TopPanel/TeamBadge/Image").GetComponent<Image>(), ImageType.Club);
    this.teamInfo.Find("TeamName/Cell0/Text").GetComponent<TextMeshProUGUI>().SetText(clubData.Name);
    this.teamInfo.Find("Stadium/Title").GetComponent<TextMeshProUGUI>().SetText(StadiumData.GetName((int) clubData.StadiumDataId));
    this.teamInfo.Find("Capacity/Panel/Value").GetComponent<TextMeshProUGUI>().SetText(Club.GetStadiumSize(clubData.ID).ToString("n0"));
    this.teamInfo.Find("Expected/Panel/Value").GetComponent<TextMeshProUGUI>().SetText(ClubAmbition.GetExpectedLeagueObjective(this.clubsSelected[this.leagueCodeSelected].Count, this.CalculateExpectedPosition(clubData)));
    int displayStartBalance = Economy.GetDisplayStartBalance(Game.clubData(clubData.ID));
    this.teamInfo.Find("Budget/Panel/Value").GetComponent<TextMeshProUGUI>().SetText($"{MonetaryHelpers.GetValueText((double) displayStartBalance * 0.9)} - {MonetaryHelpers.GetValueText((double) displayStartBalance * 1.05)}");
    ClubPickerScreen.ClubIdPicked = clubData.ID;
    this.PopulateClubRating(clubData);
  }

  private int CalculateExpectedPosition(Club clubData)
  {
    int averageDisplayRating = clubData.squad.Top15AverageDisplayRating;
    int num = 0;
    for (int index = 0; index < this.clubsSelected[this.leagueCodeSelected].Count; ++index)
    {
      if (Game.clubData(this.clubsSelected[this.leagueCodeSelected][index]).squad.Top15AverageDisplayRating > averageDisplayRating)
        ++num;
    }
    return num + 1;
  }

  private void PopulateClubRating(Club clubData)
  {
    this.clubRatingBar.Populate((float) clubData.squad.Top15AverageDisplayRating, 100f);
  }

  public async void PickClub(short clubId)
  {
    global::UI.GetInstance().loadingScreen.DisplayProgress(Translation.GetText("loading-save-game"));
    GameObject.Find("ClubPicker").SetActive(false);
    LoadingProgress.Report(5f, Translation.GetText("loading-schedule-data"));
    Save.saveVersion = 20;
    Save.buildVersion = Application.version;
    AnalyticsController.TrackNewGameEvent(clubId);
    UnityEngine.Resources.UnloadUnusedAssets();
    await App.instance.Init(clubId, -1);
    global::UI.GetInstance().DeleteStartingScreens();
    global::UI.GetInstance().DrawInGameUI();
    this.HideClubPickerUI();
    PlayerPrefs.SetInt("Auto-Save", 1);
    this.RunNewUserLandingScreenAnalyticsTest();
  }

  private async void RunNewUserLandingScreenAnalyticsTest()
  {
    if (PlayerPrefs.HasKey("NewUserLandingScreen"))
      return;
    PlayerPrefs.SetInt("NewUserLandingScreen", 1);
    long registrationDate = CustomerDataController.Instance.CustomerDataHolder.Userdata.RegistrationDate;
    DateTime date = Constants.UnixEpochTime.AddMilliseconds((double) registrationDate).Date;
    if (!(CustomerDataController.Instance.ServerTime.Date == date))
      return;
    try
    {
      global::UI.GetInstance().ShowGenericLoading();
      while (global::UI.GetInstance().g_currentscreen != 14)
        await Game.instance.Continue();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"ClubPickerScreen.PickClub() - exception: {ex.Message} {ex.StackTrace}");
    }
    finally
    {
      global::UI.GetInstance().HideGenericLoading();
      TutorialController.ClearTutorialHistoryForScreen(4);
    }
  }

  private void HideClubPickerUI()
  {
    GameObject gameObject = global::UI.GetInstance().ClubPickerScreen.gameObject;
    global::UI.GetInstance().HideGenericLoading();
    gameObject.SetActive(false);
  }

  public void DisplayContinentSelect()
  {
    this.transform.Find("ClubPicker").gameObject.SetActive(false);
    this.transform.Find("ContinentPicker").gameObject.SetActive(true);
    this.StartCoroutine(this.AddBackBtnFuncToContiScreen());
  }

  private IEnumerator AddBackBtnFuncToContiScreen()
  {
    yield return (object) new WaitForEndOfFrame();
    BackButtonAction.SetBackBtnFunction(new System.Action(ContinetalPickerScreen.GoBack));
  }
}
