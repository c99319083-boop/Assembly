// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchDay.MatchPreviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchDay;

public class MatchPreviewScreen : MonoBehaviour
{
  [Header("Home")]
  [SerializeField]
  private TeamShirtIcon homeShirtIcon;
  [SerializeField]
  private ManagerBanner homeManager;
  [SerializeField]
  private FormationGrid homeFormation;
  [SerializeField]
  private List<MatchPreviewSub> homeSubs;
  [SerializeField]
  private TMP_Text homeName;
  [SerializeField]
  private Image homeImage;
  [SerializeField]
  private Image homeBanner;
  private Team homeTeam;
  [Header("Away")]
  [SerializeField]
  private TeamShirtIcon awayShirtIcon;
  [SerializeField]
  private ManagerBanner awayManager;
  [SerializeField]
  private FormationGrid awayFormation;
  [SerializeField]
  private List<MatchPreviewSub> awaySubs;
  [SerializeField]
  private TMP_Text awayName;
  [SerializeField]
  private Image awayImage;
  [SerializeField]
  private Image awayBanner;
  private Team awayTeam;
  [Header("Fixture")]
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text competitionName;
  [SerializeField]
  private Image competitionImage;
  [SerializeField]
  private TMP_Text fixtureDate;
  [SerializeField]
  private Image firstLegImage;
  [SerializeField]
  private TMP_Text firstLegScore;
  [Header("Components")]
  [SerializeField]
  private Button quickMatchButton;
  [SerializeField]
  private Button fullMatchButton;
  private FixtureKitHelper fixtureKitHelper;
  private FixtureHelper fixtureHelper;
  private Fixture2LegHelper fixture2LegHelper;
  private Fixture fixture;
  private bool adAlreadyShown;

  private void OnEnable()
  {
    this.Populate();
    this.adAlreadyShown = false;
  }

  private void Populate()
  {
    this.fixture = Game.instance.g_matchday_nextfix;
    this.fixtureHelper = FixtureHelperFactory.GetFixtureHelper(this.fixture);
    this.fixtureKitHelper = new FixtureKitHelper(this.fixture);
    this.homeTeam = Game.instance.g_tm[0];
    this.awayTeam = Game.instance.g_tm[1];
    this.PopulateHomeInfo();
    this.PopulateAwayInfo();
    this.PopulateFixtureInfo();
    this.SetPlayerPrefs();
    this.quickMatchButton.onClick.RemoveAllListeners();
    this.quickMatchButton.onClick.AddListener(new UnityAction(this.QuickMatchOnClick));
    this.fullMatchButton.onClick.RemoveAllListeners();
    this.fullMatchButton.onClick.AddListener(new UnityAction(this.PlayMatchOnClick));
    AdsController.Instance.adMobInterstitialsController.SetupAdClosedEvent((System.Action) (() => this.ShowMatch()));
  }

  private void PopulateHomeInfo()
  {
    this.PopulateTeam(this.homeName, this.homeImage, (int) this.homeTeam.teamID, true);
    this.homeBanner.color = this.fixtureKitHelper.homeColour1;
    this.homeName.color = this.fixtureKitHelper.homeColour1.IsLight() ? Color.black : Color.white;
    this.homeShirtIcon.Populate(new TeamShirtData(this.fixtureKitHelper.homeColour1, this.fixtureKitHelper.homeColour2, this.fixtureKitHelper.homeKitStyle));
    this.PopulateManager(this.homeManager, this.homeTeam.teamID);
    this.homeFormation.Populate(FormationData.Formations[(int) this.homeTeam.formationid]);
    this.PopulatePlayerCards(this.homeFormation.Players, this.homeTeam.lineup);
    this.PopulateSubs(this.homeSubs, this.homeTeam.lineup, this.fixtureKitHelper.homeColour1);
  }

  private void PopulateAwayInfo()
  {
    this.PopulateTeam(this.awayName, this.awayImage, (int) this.awayTeam.teamID, false);
    this.awayBanner.color = this.fixtureKitHelper.awayColour1;
    this.awayName.color = this.fixtureKitHelper.awayColour1.IsLight() ? Color.black : Color.white;
    this.awayShirtIcon.Populate(new TeamShirtData(this.fixtureKitHelper.awayColour1, this.fixtureKitHelper.awayColour2, this.fixtureKitHelper.awayKitStyle));
    this.PopulateManager(this.awayManager, this.awayTeam.teamID);
    this.awayFormation.Populate(FormationData.Formations[(int) this.awayTeam.formationid]);
    this.PopulatePlayerCards(this.awayFormation.Players, this.awayTeam.lineup);
    this.PopulateSubs(this.awaySubs, this.awayTeam.lineup, this.fixtureKitHelper.awayColour1);
  }

  private void PopulateTeam(TMP_Text teamName, Image teamImage, int clubID, bool isHome)
  {
    if (this.fixture.IsClubMode)
    {
      ImageController.GetInstance().LoadImage(clubID, teamImage, ImageType.Club);
    }
    else
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam(clubID);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, teamImage);
    }
    teamName.text = isHome ? this.fixture.GetHomeTeamName() : this.fixture.GetAwayTeamName();
  }

  private void PopulateSubs(List<MatchPreviewSub> subs, int[] lineup, Color color)
  {
    int index1 = 0;
    int index2 = 11;
    while (index1 < subs.Count)
    {
      subs[index1].Populate(lineup[index2], color);
      ++index1;
      ++index2;
    }
  }

  private void PopulateManager(ManagerBanner manager, short teamId)
  {
    int managerId = global::UI.Mode == GameMode.Club ? Game.clubData(teamId).GetManagerId() : Game.GetInternationalTeam((int) teamId).ManagerID;
    manager.Populate(managerId);
  }

  private void PopulatePlayerCards(List<Transform> players, int[] lineup)
  {
    for (int index = 0; index < players.Count; ++index)
      players[index].GetComponent<MatchPreviewPlayer>().Populate(lineup[index]);
  }

  private void PopulateFixtureInfo()
  {
    this.stadiumName.text = StadiumData.GetName(this.fixture.stadiumid);
    this.fixtureDate.text = TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate);
    this.competitionName.text = Helpers.GetCompetitionName(this.fixture.competitiontype, this.fixture.CompetitionID);
    Helpers.LoadCompetitionImage(this.fixture.competitiontype, this.fixture.CompetitionID, this.competitionImage);
    this.PopulateSecondLegInfo();
  }

  private void PopulateSecondLegInfo()
  {
    bool isSecondLeg = this.fixtureHelper.IsSecondLeg;
    if (isSecondLeg)
    {
      this.fixture2LegHelper = new Fixture2LegHelper(this.fixture);
      this.firstLegScore.SetText("{0} - {1}", (float) this.fixture2LegHelper.awayInLeg1Aggregate, (float) this.fixture2LegHelper.homeInLeg1Aggregate);
    }
    this.firstLegImage.gameObject.SetActive(isSecondLeg);
    this.firstLegScore.gameObject.SetActive(isSecondLeg);
  }

  private void QuickMatchOnClick()
  {
    PlayerPrefs.SetInt("LastHighlightMode_1.0.5", PlayerPrefs.GetInt("HighlightMode_1.0.5"));
    PlayerPrefs.SetInt("HighlightMode_1.0.5", 5);
    App.instance.SkipMatch = true;
    this.ShowMatch();
    AnalyticsController.LogEvent("matchPlayMode", "playMode", "Quick");
  }

  private void PlayMatchOnClick()
  {
    if (PlayerPrefs.HasKey("LastMatchSpeed"))
      PlayerPrefs.SetInt("MatchSpeed", PlayerPrefs.GetInt("LastMatchSpeed"));
    if (PlayerPrefs.HasKey("LastHighlightMode_1.0.5"))
      PlayerPrefs.SetInt("HighlightMode_1.0.5", PlayerPrefs.GetInt("LastHighlightMode_1.0.5"));
    App.instance.SkipMatch = false;
    this.ShowMatch();
    AnalyticsController.LogEvent("matchPlayMode", "playMode", "Full");
  }

  private void ShowMatchOrAd()
  {
    CrashReportLogging.Log("SM25-987 - Calling ShowMatchOrAd");
    if (AdsController.Instance.ShouldShowInterstitial() && !this.adAlreadyShown)
    {
      this.ShowAd();
      this.adAlreadyShown = true;
    }
    else
      this.ShowMatch();
  }

  private void ShowAd()
  {
    this.StartCoroutine(this.DelayActivateButtons(5f));
    if (AdsController.Instance.InterstitialAdsShown > 4)
    {
      ModalController.Instance().ShowSocialChannelModal();
      AdsController.Instance.InterstitialAdsShown = 0;
    }
    else
    {
      CrashReportLogging.Log("SM25-987 - Calling ShowInterstitial");
      ++AdsController.Instance.InterstitialAdsShown;
      AdsController.Instance.ShowInterstitial();
    }
  }

  private void ShowMatch()
  {
    CrashReportLogging.Log("SM25-987 - Calling ShowMatch");
    global::UI.GetInstance().ContinueButtonClick(this.fullMatchButton, this.quickMatchButton);
  }

  private IEnumerator DelayActivateButtons(float time)
  {
    this.fullMatchButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("loading");
    this.fullMatchButton.interactable = false;
    this.quickMatchButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("loading");
    this.quickMatchButton.interactable = false;
    yield return (object) new WaitForSeconds(time);
    this.fullMatchButton.interactable = true;
    this.fullMatchButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("play-match");
    this.quickMatchButton.interactable = true;
    this.quickMatchButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("quick-play");
  }

  private void SetPlayerPrefs()
  {
    if (PlayerPrefs.HasKey("MatchSpeed") && PlayerPrefs.GetInt("MatchSpeed") != 5)
      PlayerPrefs.SetInt("LastMatchSpeed", PlayerPrefs.GetInt("MatchSpeed"));
    else
      PlayerPrefs.SetInt("LastMatchSpeed", 4);
    if (PlayerPrefs.HasKey("HighlightMode_1.0.5") && PlayerPrefs.GetInt("HighlightMode_1.0.5") != 5)
      PlayerPrefs.SetInt("LastHighlightMode_1.0.5", PlayerPrefs.GetInt("HighlightMode_1.0.5"));
    else
      PlayerPrefs.SetInt("LastHighlightMode_1.0.5", 1);
  }

  public void ForceMatchStart() => this.ShowMatchOrAd();
}
