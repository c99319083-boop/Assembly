// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.MatchReportScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class MatchReportScreen : MonoBehaviour
{
  [Header("Home")]
  [SerializeField]
  private Image homePanel;
  [SerializeField]
  private TMP_Text homeName;
  [SerializeField]
  private Image homeImage;
  [Header("Away")]
  [SerializeField]
  private Image awayPanel;
  [SerializeField]
  private TMP_Text awayName;
  [SerializeField]
  private Image awayImage;
  [Header("Score")]
  [SerializeField]
  private TMP_Text fixtureScore;
  [SerializeField]
  private TMP_Text aggregateScore;
  [SerializeField]
  private TMP_Text penaltiesScore;
  [SerializeField]
  private GameObject extraScoresPanel;
  [Header("Fixture")]
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text attendance;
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
  [Header("Screens")]
  [SerializeField]
  private OverviewScreen overviewScreen;
  [SerializeField]
  private LineUpScreen lineUpScreen;
  [SerializeField]
  private PlayerStatsScreen playerStatsScreen;
  [Header("Continue Button")]
  [SerializeField]
  private Button continueButton;
  private Fixture fixture;
  private FixtureKitHelper fixtureKitHelper;
  private FixtureHelper fixtureHelper;
  private Fixture2LegHelper fixture2LegHelper;

  public void Populate(Fixture fixture)
  {
    if (!fixture.RestoreFromSQL())
    {
      ModalController.Instance().CloseModal(this.gameObject.name);
      Helpers.ShowToast(Translation.GetText("error"));
    }
    else
    {
      this.fixture = fixture;
      this.fixtureHelper = FixtureHelperFactory.GetFixtureHelper(this.fixture);
      this.fixtureKitHelper = new FixtureKitHelper(fixture);
      if (this.fixtureHelper.IsSecondLeg)
        this.fixture2LegHelper = new Fixture2LegHelper(fixture);
      this.PopulateTeam(this.homeName, this.homeImage, this.homePanel, (int) fixture.HomeTeamID, true);
      this.PopulateTeam(this.awayName, this.awayImage, this.awayPanel, (int) fixture.AwayTeamID, false);
      this.PopulateResults();
      this.PopulateFixtureInfo();
      this.overviewScreen.Populate(fixture);
      this.lineUpScreen.Populate(fixture);
      this.playerStatsScreen.Populate(fixture);
      if (!((Object) this.continueButton != (Object) null))
        return;
      this.continueButton.onClick.AddListener(new UnityAction(this.OnClickContinue));
    }
  }

  public void InitMatchStats(bool enable)
  {
    if (enable)
    {
      StatsOverviewController.Instance.Init(this.fixture.IsInternationalMode);
      CanvasGroup component;
      if (!StatsOverviewController.Instance.TryGetComponent<CanvasGroup>(out component))
        return;
      component.alpha = 1f;
      component.interactable = true;
      component.blocksRaycasts = true;
    }
    else
    {
      CanvasGroup component;
      if (!((Object) StatsOverviewController.Instance != (Object) null) || !StatsOverviewController.Instance.TryGetComponent<CanvasGroup>(out component))
        return;
      component.alpha = 0.0f;
      component.interactable = false;
      component.blocksRaycasts = false;
    }
  }

  private void PopulateTeam(
    TMP_Text teamName,
    Image teamImage,
    Image teamPanel,
    int clubID,
    bool isHome)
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
    Color color = isHome ? this.fixtureKitHelper.homeColour1 : this.fixtureKitHelper.awayColour1;
    teamPanel.color = color;
    teamName.color = color.IsLight() ? Color.black : Color.white;
  }

  private void PopulateResults()
  {
    this.fixtureScore.text = $"{this.fixture.homeScore}-{this.fixture.awayScore}";
    bool flag1 = this.fixtureHelper.IsRound2Legs() && this.fixtureHelper.IsSecondLeg;
    bool flag2 = this.fixtureHelper.homePenalties > (sbyte) 0 || this.fixtureHelper.awayPenalties > (sbyte) 0;
    if (flag1)
      this.aggregateScore.text = $"({this.fixture2LegHelper.awayInLeg1Aggregate} - {this.fixture2LegHelper.homeInLeg1Aggregate})";
    if (flag2)
      this.penaltiesScore.text = $"({this.fixtureHelper.homePenalties} - {this.fixtureHelper.awayPenalties})";
    this.aggregateScore.transform.parent.gameObject.SetActive(flag1);
    this.penaltiesScore.transform.parent.gameObject.SetActive(flag2);
    this.extraScoresPanel.SetActive(flag1 | flag2);
  }

  private void PopulateFixtureInfo()
  {
    this.stadiumName.SetText(StadiumData.GetName(this.fixture.stadiumid));
    this.attendance.SetText($"({Util.NumberFormatter((float) this.fixture.attendance)})");
    this.fixtureDate.SetText(TimeDateHelpers.FormatShortDateForVersion(this.fixture.Time));
    this.competitionName.SetText(Helpers.GetCompetitionName(this.fixture.competitiontype, this.fixture.CompetitionID));
    Helpers.LoadCompetitionImage(this.fixture.competitiontype, this.fixture.CompetitionID, this.competitionImage);
    bool flag = this.fixtureHelper.IsRound2Legs() && this.fixtureHelper.IsSecondLeg;
    if (flag)
      this.firstLegScore.SetText("{0} - {1}", (float) this.fixture2LegHelper.awayInLeg1Aggregate, (float) this.fixture2LegHelper.homeInLeg1Aggregate);
    this.firstLegImage.gameObject.SetActive(flag);
    this.firstLegScore.gameObject.SetActive(flag);
  }

  private void OnClickContinue()
  {
    ModalController.Instance().CloseModal();
    MatchEventManager.Instance.ForceCleanup();
    global::UI.GetInstance().ChangeScreen(19, (object) new MatchdayResultsFixturesScreenStackOpts()
    {
      scheduleIndex = Game.instance.g_season.Schedule.GetPlayedScheduleIndex()
    });
    global::UI.GetInstance().ContinueButtonClick(this.continueButton);
    Save.SaveData();
  }
}
