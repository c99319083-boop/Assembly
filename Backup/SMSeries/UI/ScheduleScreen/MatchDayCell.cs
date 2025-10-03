// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.MatchDayCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.MatchScreens.MatchReport;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class MatchDayCell : FixtureCell
{
  [SerializeField]
  [Range(0.0f, 1f)]
  private float placeholderFixtureOpacity = 0.3f;
  [Header("Components")]
  [SerializeField]
  private Image opponentImage;
  [SerializeField]
  private TMP_Text opponentName;
  [SerializeField]
  private Image competitionImage;
  [SerializeField]
  private Image competitionImageBackground;
  [SerializeField]
  private Button button;
  [Header("Modal Reference")]
  [SerializeField]
  private GameObject matchReportModal;
  [Header("Results")]
  [SerializeField]
  private Image resultsPanel;
  [SerializeField]
  private TMP_Text resultsText;
  private FixtureScheduleInfo fixtureInfo;
  private Fixture fixture;
  private short teamID;

  public void Populate(FixtureScheduleInfo fixtureInfo, short teamID)
  {
    this.fixtureInfo = fixtureInfo;
    this.fixture = fixtureInfo.Fixture;
    this.teamID = teamID;
    this.PopulateCompetitionImage();
    this.PopulateOpponent();
    this.PopulateResults();
  }

  public void PopulatePlaceholder(FixtureScheduleInfo fixtureInfo)
  {
    this.fixtureInfo = fixtureInfo;
    this.fixture = fixtureInfo.Fixture;
    this.PopulateCompetitionImage();
    this.opponentImage.enabled = false;
    this.resultsPanel.gameObject.SetActive(false);
    this.opponentName.SetText("");
    this.GetComponent<CanvasGroup>().alpha = this.placeholderFixtureOpacity;
  }

  private void PopulateOpponent()
  {
    if (this.fixtureInfo.Fixture.IsInternationalMode)
      this.PopulateInternational();
    else
      this.PopulateClub();
  }

  private void PopulateInternational()
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) this.fixtureInfo.OpponentID);
    if (internationalTeam == null)
    {
      this.opponentName.text = Translation.GetText("tba");
      this.opponentImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Club);
    }
    else
    {
      this.opponentName.text = internationalTeam.ShortName;
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.opponentImage);
      this.button.onClick.AddListener((UnityAction) (() =>
      {
        if (this.fixture.isPlayed)
          this.ShowMatchReport();
        else
          global::UI.GetInstance().DrawInternationalTeamScreen((CountryAssociationID) this.fixtureInfo.OpponentID);
      }));
    }
  }

  private void PopulateClub()
  {
    short opponentID = this.fixtureInfo.OpponentID;
    this.opponentName.SetText(Club.GetShortName(opponentID));
    ImageController.GetInstance().LoadImage((int) opponentID, this.opponentImage, ImageType.Club);
    this.button.onClick.AddListener((UnityAction) (() =>
    {
      if (this.fixture.isPlayed)
        this.ShowMatchReport();
      else
        global::UI.GetInstance().DrawClubScreen(opponentID);
    }));
  }

  private void PopulateResults()
  {
    if (this.fixture.isPlayed)
    {
      this.resultsPanel.color = CalendarScheduleSetup.SetRowColourBasedOnResult(this.fixture, (int) this.teamID);
      this.resultsText.SetText("{0}-{1}", (float) this.fixture.homeScore, (float) this.fixture.awayScore);
    }
    this.resultsPanel.gameObject.SetActive(this.fixture.isPlayed);
  }

  private void PopulateCompetitionImage()
  {
    if (this.fixture.IsInternationalMode && this.fixture.competitiontype != eCompetitionType.InternationalFriendly)
    {
      CupID internationalCompetition = Competition.GetCupIDForInternationalCompetition(this.fixture.CompetitionID);
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) internationalCompetition, this.competitionImage);
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) internationalCompetition, this.competitionImageBackground);
    }
    else if (this.fixture.competitiontype == eCompetitionType.Cup)
    {
      Cup cupFromId = Game.instance.g_season.GetCupFromID(this.fixtureInfo.CompetitionID);
      Helpers.LoadCompetitionImage(eCompetitionType.Cup, (CompetitionID) cupFromId.CupDataID, this.competitionImage);
      Helpers.LoadCompetitionImage(eCompetitionType.Cup, (CompetitionID) cupFromId.CupDataID, this.competitionImageBackground);
    }
    else
    {
      Helpers.LoadCompetitionImage(this.fixtureInfo.CompetitionType, this.fixtureInfo.CompetitionID, this.competitionImage);
      Helpers.LoadCompetitionImage(this.fixtureInfo.CompetitionType, this.fixtureInfo.CompetitionID, this.competitionImageBackground);
    }
  }

  public void ShowMatchReport()
  {
    ModalController.Instance().DisplayModal(this.matchReportModal).GetComponent<MatchReportScreen>().Populate(this.fixture);
  }
}
