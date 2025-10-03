// Decompiled with JetBrains decompiler
// Type: MatchdayResultsFixturesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MatchdayResultsFixturesScreen : MonoBehaviour
{
  private ScrollRect scrollRect;
  private Transform fixturePanel;
  private GameObject leagueHelper;
  private GameObject LeagueClone;
  private GameObject rowHelper;
  private GameObject extraScoreRowHelper;
  private GameObject extraScoreClone;
  private FixtureHelper fixtureHelper;
  private bool loadingSpinner;
  private string leagueName;
  private CountryAssociationID countryID;
  private eCompetitionType lastCompType = eCompetitionType.None;
  private CompetitionID lastCompID = CompetitionID.None;
  private CountryAssociationID lastCountryID;
  private int firstFixtureIndex;
  private int rowCounter;
  private int extraScoreCounter;

  public void DrawMatchdayFixtures(MatchdayResultsFixturesScreenStackOpts opts)
  {
    this.scrollRect = this.transform.Find("OverviewContainer/Container/Contents/ScrollView").GetComponent<ScrollRect>();
    this.loadingSpinner = this.transform.name == "MatchDayResultsFixtures";
    Transform contents = this.transform.Find("OverviewContainer/Container/Contents");
    this.fixturePanel = contents.Find("ScrollView/Viewport/FixturePanel");
    this.leagueHelper = this.fixturePanel.Find("LeagueContainer").gameObject;
    this.TranslateHeader(contents);
    List<Fixture> list = Game.instance.g_season.Schedule.schedule[opts.scheduleIndex].Fixtures.OrderBy<Fixture, CountryAssociationID>((Func<Fixture, CountryAssociationID>) (item => item.countryid)).OrderBy<Fixture, CompetitionID>((Func<Fixture, CompetitionID>) (item => item.CompetitionID)).ToList<Fixture>();
    this.lastCountryID = ~CountryAssociationID.Undefined;
    this.firstFixtureIndex = 0;
    for (int firstFixtureIndex = this.firstFixtureIndex; firstFixtureIndex < list.Count; ++firstFixtureIndex)
    {
      if (firstFixtureIndex == 0)
      {
        this.lastCompType = list[firstFixtureIndex].competitiontype;
        this.lastCompID = list[firstFixtureIndex].CompetitionID;
        this.lastCountryID = list[firstFixtureIndex].countryid;
      }
      if (list[firstFixtureIndex].countryid == Game.instance.ManagedClubCountryId || list[firstFixtureIndex].competitiontype == eCompetitionType.Continental || list[firstFixtureIndex].competitiontype == eCompetitionType.PreSeasonComp || list[firstFixtureIndex].competitiontype == eCompetitionType.Cup && Cup.GetCupOrderIndex(list[firstFixtureIndex].CompetitionID) == 3)
      {
        this.firstFixtureIndex = firstFixtureIndex;
        this.lastCompType = list[firstFixtureIndex].competitiontype;
        this.lastCompID = list[firstFixtureIndex].CompetitionID;
        this.lastCountryID = list[firstFixtureIndex].countryid;
        break;
      }
    }
    this.WipeExistingChildren();
    this.fixturePanel.localPosition = Vector3.zero;
    this.CreateFirstLeagueClone();
    this.LoadHeaderImage(this.LeagueClone, this.lastCompType, this.lastCompID);
    this.DrawFixtureList(list);
  }

  private void TranslateHeader(Transform contents)
  {
    contents.Find("Header/Name").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("fixtures")}/{Translation.GetText("results")}";
  }

  private void WipeExistingChildren()
  {
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (Transform transform in this.fixturePanel)
    {
      if (transform.name != "LeagueContainer")
        gameObjectList.Add(transform.gameObject);
    }
    foreach (UnityEngine.Object @object in gameObjectList)
      UnityEngine.Object.Destroy(@object);
  }

  private void CreateFirstLeagueClone()
  {
    this.LeagueClone = UnityEngine.Object.Instantiate<GameObject>(this.leagueHelper, this.fixturePanel, false);
    this.LeagueClone.SetActive(true);
    this.LeagueClone.name = "League " + this.lastCompID.ToString();
    this.PopulateLeagueName();
    this.LeagueClone.transform.Find("Header/LeagueName").GetComponent<TextMeshProUGUI>().text = this.leagueName;
    if (this.lastCompType != eCompetitionType.League || this.loadingSpinner)
      return;
    this.countryID = this.lastCountryID;
    this.LeagueClone.transform.Find("Header/LeagueName").GetComponent<Button>().onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(77, (object) new CompetitionScreenAutoSelectData(this.countryID, (eLeagueDataId) this.lastCompID))));
  }

  private void DrawFixtureList(List<Fixture> fixtures)
  {
    float y1 = this.LeagueClone.transform.Find("Header").GetComponent<RectTransform>().sizeDelta.y;
    this.rowHelper = this.leagueHelper.transform.Find("FixtureRow").gameObject;
    this.extraScoreRowHelper = this.leagueHelper.transform.Find("Agg-Pen").gameObject;
    float y2 = this.rowHelper.GetComponent<RectTransform>().sizeDelta.y;
    float y3 = this.extraScoreRowHelper.GetComponent<RectTransform>().sizeDelta.y;
    this.rowCounter = 0;
    this.extraScoreCounter = 0;
    this.scrollRect.onValueChanged.RemoveAllListeners();
    for (int firstFixtureIndex = this.firstFixtureIndex; firstFixtureIndex < fixtures.Count; ++firstFixtureIndex)
    {
      Fixture fixture = fixtures[firstFixtureIndex];
      this.fixtureHelper = FixtureHelperFactory.GetFixtureHelper(fixture);
      if (!fixture.IsClubMode || fixture.countryid == Game.instance.ManagedClubCountryId || fixture.competitiontype == eCompetitionType.PreSeasonComp || fixture.competitiontype == eCompetitionType.Continental || fixture.competitiontype == eCompetitionType.Cup)
      {
        if (this.lastCompType != fixture.competitiontype || this.lastCompType == fixture.competitiontype && this.lastCompID != fixture.CompetitionID)
          this.DifferentLeagueFixtures(fixture);
        this.CreateFixtureRow(firstFixtureIndex, fixture);
      }
    }
    this.scrollRect.content.anchoredPosition = new Vector2(0.0f, -1f);
    RectTransform component = this.LeagueClone.GetComponent<RectTransform>();
    component.sizeDelta = new Vector2(component.sizeDelta.x, (float) ((double) this.rowCounter * (double) y2 + (double) this.extraScoreCounter * (double) y3) + y1);
  }

  private void PopulateLeagueName()
  {
    this.leagueName = Helpers.GetCompetitionName(this.lastCompType, this.lastCompID);
    switch (this.lastCompType)
    {
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        this.leagueName = $"{LeagueData.GetName((eLeagueDataId) this.lastCompID)} {this.leagueName}";
        break;
    }
  }

  private void DifferentLeagueFixtures(Fixture fixture)
  {
    float y1 = this.LeagueClone.transform.Find("Header").GetComponent<RectTransform>().sizeDelta.y;
    float y2 = this.rowHelper.GetComponent<RectTransform>().sizeDelta.y;
    float y3 = this.extraScoreRowHelper.GetComponent<RectTransform>().sizeDelta.y;
    RectTransform component = this.LeagueClone.GetComponent<RectTransform>();
    component.sizeDelta = new Vector2(component.sizeDelta.x, (float) ((double) this.rowCounter * (double) y2 + (double) this.extraScoreCounter * (double) y3) + y1);
    this.rowCounter = 0;
    this.extraScoreCounter = 0;
    this.LeagueClone = UnityEngine.Object.Instantiate<GameObject>(this.leagueHelper, this.fixturePanel, false);
    this.LeagueClone.SetActive(true);
    this.LeagueClone.name = "League " + fixture.CompetitionID.ToString();
    if (fixture.CompetitionID == (CompetitionID) Club.GetLeagueDataId(Game.GetCurrentUserClubID()) && fixture.competitiontype == eCompetitionType.League && fixture.countryid == Game.instance.ManagedClubCountryId)
      this.LeagueClone.transform.SetSiblingIndex(0);
    this.leagueName = Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID);
    switch (this.lastCompType)
    {
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        this.leagueName = $"{LeagueData.GetName((eLeagueDataId) fixture.CompetitionID)} {this.leagueName}";
        break;
    }
    this.LeagueClone.transform.Find("Header/LeagueName").GetComponent<TextMeshProUGUI>().text = this.leagueName;
    this.lastCompID = fixture.CompetitionID;
    this.lastCompType = fixture.competitiontype;
    this.LoadHeaderImage(this.LeagueClone, fixture.competitiontype, fixture.CompetitionID);
    if (fixture.competitiontype != eCompetitionType.League || this.loadingSpinner)
      return;
    this.LeagueClone.transform.Find("Header/LeagueName").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      global::UI.GetInstance().ChangeScreen(77, (object) new CompetitionScreenAutoSelectData(fixture.countryid, (eLeagueDataId) this.lastCompID));
      global::UI.GetInstance().ChangeScreen(77);
    }));
  }

  private void CreateFixtureRow(int i, Fixture fixture)
  {
    GameObject RowClone = UnityEngine.Object.Instantiate<GameObject>(this.rowHelper, this.LeagueClone.transform, false);
    RowClone.SetActive(true);
    RowClone.name = "Fixture " + i.ToString();
    RowClone.transform.Find("HomeName").GetComponent<TextMeshProUGUI>().text = fixture.GetHomeTeamName();
    RowClone.transform.Find("AwayName").GetComponent<TextMeshProUGUI>().text = fixture.GetAwayTeamName();
    RowClone.transform.Find("TeamHighlight").gameObject.SetActive(fixture.IsUserTeamInvolved);
    FixtureRowImageLoader imageLoader = RowClone.GetComponent<FixtureRowImageLoader>();
    Image component1 = RowClone.transform.Find("HomeImage/Image").GetComponent<Image>();
    Image component2 = RowClone.transform.Find("AwayImage/Image").GetComponent<Image>();
    imageLoader.Populate(fixture.HomeTeamID, fixture.AwayTeamID, fixture.IsInternationalMode, component1, component2);
    this.scrollRect.onValueChanged.AddListener((UnityAction<Vector2>) (v => imageLoader.CheckForVisibilty()));
    if (!this.loadingSpinner)
      this.PopuateTeamOnClick(fixture, RowClone.transform);
    if (!fixture.IsPlayed)
      this.FixtureNotPlayed(fixture, RowClone);
    else
      this.FixturePlayed(fixture, RowClone);
    ++this.rowCounter;
  }

  private void PopuateTeamOnClick(Fixture fixture, Transform row)
  {
    Button component1 = row.Find("HomeName").GetComponent<Button>();
    Button component2 = row.Find("AwayName").GetComponent<Button>();
    Button component3 = row.Find("HomeImage").GetComponent<Button>();
    Button component4 = row.Find("AwayImage").GetComponent<Button>();
    component1.onClick.RemoveAllListeners();
    component2.onClick.RemoveAllListeners();
    component3.onClick.RemoveAllListeners();
    component4.onClick.RemoveAllListeners();
    if (fixture.IsInternationalMode)
    {
      component1.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawInternationalTeamScreen(fixture.InternationalHomeTeamID)));
      component2.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawInternationalTeamScreen(fixture.InternationalAwayTeamID)));
      component3.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawInternationalTeamScreen(fixture.InternationalHomeTeamID)));
      component4.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawInternationalTeamScreen(fixture.InternationalAwayTeamID)));
    }
    else
    {
      component1.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawClubScreen(fixture.HomeTeamID)));
      component2.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawClubScreen(fixture.AwayTeamID)));
      component3.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawClubScreen(fixture.HomeTeamID)));
      component4.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().DrawClubScreen(fixture.AwayTeamID)));
    }
  }

  private void FixtureNotPlayed(Fixture fixture, GameObject RowClone)
  {
    RowClone.transform.Find("Panel/Time").GetComponent<TextMeshProUGUI>().SetText(TimeDateHelpers.FormatTimeOnly(fixture.Time));
    if (!this.fixtureHelper.IsRound2Legs() || !this.fixtureHelper.IsSecondLeg)
      return;
    this.PopulateFirstLegScore();
  }

  private void PopulateFirstLegScore()
  {
    this.extraScoreClone = UnityEngine.Object.Instantiate<GameObject>(this.extraScoreRowHelper, this.LeagueClone.transform, false);
    this.extraScoreClone.transform.Find("PenTitle").gameObject.SetActive(false);
    this.extraScoreClone.transform.Find("PenScore").gameObject.SetActive(false);
    this.extraScoreClone.transform.Find("AggTitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("mr-score-summary-leg-1-score");
    TextMeshProUGUI component = this.extraScoreClone.transform.Find("AggScore").GetComponent<TextMeshProUGUI>();
    int num = this.fixtureHelper.GetLegOneAwayScore();
    string str1 = num.ToString();
    num = this.fixtureHelper.GetLegOneHomeScore();
    string str2 = num.ToString();
    string str3 = $"{str1}-{str2}";
    component.text = str3;
    this.extraScoreClone.SetActive(true);
    ++this.extraScoreCounter;
  }

  private void FixturePlayed(Fixture fixture, GameObject RowClone)
  {
    RowClone.transform.Find("Panel/Time").gameObject.SetActive(false);
    GameObject gameObject = RowClone.transform.Find("Score").gameObject;
    gameObject.gameObject.SetActive(true);
    gameObject.transform.Find("HomeScore").GetComponent<TextMeshProUGUI>().text = fixture.homeScore.ToString();
    gameObject.transform.Find("AwayScore").GetComponent<TextMeshProUGUI>().text = fixture.awayScore.ToString();
    if (!this.loadingSpinner)
    {
      gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
      gameObject.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowMatchReportModal(fixture)));
    }
    this.PopulateExtraScore(fixture);
  }

  private void PopulateExtraScore(Fixture fixture)
  {
    bool flag = fixture.homePenalties > (short) 0 || fixture.awayPenalties > (short) 0;
    bool isSecondLeg = this.fixtureHelper.IsSecondLeg;
    if (!(flag | isSecondLeg))
      return;
    this.extraScoreClone = UnityEngine.Object.Instantiate<GameObject>(this.extraScoreRowHelper, this.LeagueClone.transform, false);
    this.extraScoreClone.SetActive(true);
    if (flag)
    {
      this.extraScoreClone.transform.Find("PenTitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("penalties");
      TextMeshProUGUI component = this.extraScoreClone.transform.Find("PenScore").GetComponent<TextMeshProUGUI>();
      short num = fixture.homePenalties;
      string str1 = num.ToString();
      num = fixture.awayPenalties;
      string str2 = num.ToString();
      string str3 = $"{str1}-{str2}";
      component.text = str3;
    }
    else
    {
      this.extraScoreClone.transform.Find("PenTitle").gameObject.SetActive(false);
      this.extraScoreClone.transform.Find("PenScore").gameObject.SetActive(false);
    }
    if (isSecondLeg)
    {
      Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fixture);
      this.extraScoreClone.transform.Find("AggTitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("aggregate-score");
      TextMeshProUGUI component1 = this.extraScoreClone.transform.Find("AggScore").GetComponent<TextMeshProUGUI>();
      int num = fixture2LegHelper.awayInLeg1Aggregate;
      string str4 = num.ToString();
      num = fixture2LegHelper.homeInLeg1Aggregate;
      string str5 = num.ToString();
      string str6 = $"{str4}-{str5}";
      component1.text = str6;
      if (fixture2LegHelper.awayGoalWin())
      {
        TextMeshProUGUI component2 = this.extraScoreClone.transform.Find("AggScore").GetComponent<TextMeshProUGUI>();
        component2.text = $"{component2.text} ({Translation.GetText("mr-score-summary-away-goals").Replace("{Club Name}", fixture2LegHelper.homeInLeg1OverallAggregate() > fixture2LegHelper.awayInLeg1OverallAggregate() ? fixture.GetAwayTeamName() : fixture.GetHomeTeamName())})";
      }
    }
    else
    {
      this.extraScoreClone.transform.Find("AggTitle").gameObject.SetActive(false);
      this.extraScoreClone.transform.Find("AggScore").gameObject.SetActive(false);
    }
    ++this.extraScoreCounter;
  }

  public void LoadHeaderImage(
    GameObject LeagueClone,
    eCompetitionType lastCompType,
    CompetitionID lastCompID)
  {
    Image component = LeagueClone.transform.Find("Header/LeagueImage/Image").GetComponent<Image>();
    switch (lastCompType)
    {
      case eCompetitionType.International:
        component.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.InternationalCup);
        break;
      case eCompetitionType.League:
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        ImageController.GetInstance().LoadImage((int) lastCompID, component, ImageType.League);
        break;
      case eCompetitionType.Cup:
        ImageController.GetInstance().LoadImage((int) lastCompID, component, ImageType.Cup);
        break;
      case eCompetitionType.Continental:
        ImageController.GetInstance().LoadImage((int) lastCompID, component, ImageType.ContiComp);
        break;
    }
  }
}
