// Decompiled with JetBrains decompiler
// Type: CreateClubPickerScreen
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
public class CreateClubPickerScreen : MonoBehaviour
{
  [HideInInspector]
  public CreateClubScreen createClubScreen;
  [SerializeField]
  private Button CloseBtn;
  [SerializeField]
  private Button ConfirmBtn;
  [SerializeField]
  private GameObject LeaguePanel;
  private eLeagueDataId SelectedLeague = CreateClubPickerScreen.SelectableLeagues[CreateClubPickerScreen.Leagues.England];

  private static Dictionary<CreateClubPickerScreen.Leagues, eLeagueDataId> SelectableLeagues { get; set; } = new Dictionary<CreateClubPickerScreen.Leagues, eLeagueDataId>()
  {
    {
      CreateClubPickerScreen.Leagues.England,
      eLeagueDataId.ENG_NATIONAL_LEAGUE
    },
    {
      CreateClubPickerScreen.Leagues.Scotland,
      eLeagueDataId.SCO_LEAGUE_TWO
    },
    {
      CreateClubPickerScreen.Leagues.France,
      eLeagueDataId.FRA_NATIONAL
    },
    {
      CreateClubPickerScreen.Leagues.Germany,
      eLeagueDataId.GER_3_LIGA
    },
    {
      CreateClubPickerScreen.Leagues.Spain,
      eLeagueDataId.SPA_LA_LIGA_2
    },
    {
      CreateClubPickerScreen.Leagues.Turkey,
      eLeagueDataId.TUR_1_LIG
    },
    {
      CreateClubPickerScreen.Leagues.Brazil,
      eLeagueDataId.BRA_SERIE_B
    },
    {
      CreateClubPickerScreen.Leagues.Italy,
      eLeagueDataId.ITA_SERIE_B
    },
    {
      CreateClubPickerScreen.Leagues.USA,
      eLeagueDataId.USA_MLS
    }
  };

  private void Start()
  {
    this.DrawLeagues();
    this.CloseBtn.onClick.AddListener(new UnityAction(this.GoBack));
    this.ConfirmBtn.onClick.AddListener(new UnityAction(this.OnClickConfirmSave));
  }

  private void OnClickConfirmSave()
  {
    if (!Save.IsSaveSlotOccupied(0))
    {
      Save.CurrentSlot = 0;
      Save.ResetSlot(0);
      this.PickClub();
    }
    else
      ModalController.Instance().ShowSaveLoadModal(false, SaveType.CreateClub);
  }

  public async void PickClub()
  {
    this.createClubScreen.DestroyCaCTexture();
    short randomClubFromLeague = this.GetRandomClubFromLeague();
    global::UI.GetInstance().loadingScreen.DisplayProgress(Translation.GetText("loading-save-game"));
    ChosenCountriesManager.Populate(Game.instance.g_LeagueData[this.SelectedLeague].Country.ContinentId);
    LoadingProgress.Report(5f, Translation.GetText("loading-schedule-data"));
    Save.saveVersion = 20;
    Save.buildVersion = Application.version;
    AnalyticsController.TrackNewGameEvent(randomClubFromLeague);
    UnityEngine.Resources.UnloadUnusedAssets();
    await App.instance.Init(randomClubFromLeague, -1);
    CreateClub.SaveBadgeImage();
    global::UI.GetInstance().DeleteStartingScreens();
    global::UI.GetInstance().DrawInGameUI();
    PlayerPrefs.SetInt("Auto-Save", 1);
    this.RunNewUserLandingScreenAnalyticsTest();
  }

  private short GetRandomClubFromLeague()
  {
    List<short> clubIdList = LeagueData.GetLeagueData(this.SelectedLeague).ClubIdList;
    return clubIdList[Game.Rand.Next(0, clubIdList.Count)];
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
      DebugSM.LogError($"ClubPickerScreen.PickClub() - exception: {ex.Message} {ex.StackTrace}");
    }
    finally
    {
      global::UI.GetInstance().HideGenericLoading();
      TutorialController.ClearTutorialHistoryForScreen(4);
    }
  }

  public void GoBack()
  {
    this.createClubScreen.StartCoroutine(this.createClubScreen.ResetBackBtnFunc());
    this.transform.parent.Find("Content").gameObject.SetActive(true);
    this.gameObject.SetActive(false);
  }

  private void DrawLeagues()
  {
    for (int index = 0; index < CreateClubPickerScreen.SelectableLeagues.Count; ++index)
    {
      eLeagueDataId league = CreateClubPickerScreen.SelectableLeagues[(CreateClubPickerScreen.Leagues) index];
      Transform transform = this.LeaguePanel.transform.GetChild(index).transform;
      CountryAssociationID associationId = Game.instance.g_LeagueData[league].AssociationID;
      transform.GetComponentInChildren<TextMeshProUGUI>().text = LeagueData.GetName(league);
      transform.Find("Badge").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(Game.instance.g_CountryData[(int) associationId].Code);
      transform.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
      transform.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable =>
      {
        if (!enable)
          return;
        this.SelectedLeague = league;
      }));
    }
  }

  private enum Leagues
  {
    England,
    Scotland,
    France,
    Germany,
    Spain,
    Turkey,
    Brazil,
    Italy,
    USA,
  }
}
