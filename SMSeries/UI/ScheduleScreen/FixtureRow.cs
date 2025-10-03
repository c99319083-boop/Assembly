// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.FixtureRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.MatchScreens.MatchReport;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class FixtureRow : MonoBehaviour
{
  public const string DateFormat = "dd MMMM yyyy";
  [SerializeField]
  private Image opponentImage;
  [SerializeField]
  private TMP_Text opponentName;
  [SerializeField]
  private TMP_Text location;
  [SerializeField]
  private Image competitionImage;
  [SerializeField]
  private TMP_Text competitionName;
  [SerializeField]
  private TMP_Text date;
  [SerializeField]
  private Image scorePanel;
  [SerializeField]
  private TMP_Text score;
  [SerializeField]
  private Button matchReportButton;
  private short teamID;
  private short opponentID;
  private Fixture fixture;
  private GameObject matchReportModal;

  public void Populate(Fixture fixture, short teamID, GameObject matchReportModal)
  {
    this.fixture = fixture;
    this.teamID = teamID;
    this.matchReportModal = matchReportModal;
    this.transform.name = fixture.Time.ToString("dd MMMM yyyy");
    this.PopulateTeam(fixture.OpponentId(teamID));
    this.PopulateCompetitionImage();
    this.location.text = fixture.FixtureLocation(teamID);
    this.date.text = fixture.Time.DateMonthYear();
    if (fixture.isPlayed)
      this.PopulatePlayedFixtureDetails();
    else
      this.score.text = "";
    this.matchReportButton.gameObject.SetActive(fixture.isPlayed);
    this.gameObject.SetActive(true);
    this.scorePanel.enabled = fixture.isPlayed;
  }

  private void PopulateTeam(short opponentID)
  {
    this.opponentID = opponentID;
    if (this.fixture.IsClubMode)
      this.PopulateClub();
    else
      this.PopulateInternational();
  }

  private void PopulateClub()
  {
    short id = this.fixture.OpponentId(this.teamID);
    this.opponentName.text = Club.GetName(id);
    ImageController.GetInstance().LoadImage((int) id, this.opponentImage, ImageType.Club);
  }

  private void PopulateInternational()
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) this.opponentID);
    if (internationalTeam == null)
    {
      this.opponentName.text = Translation.GetText("tba");
      this.opponentImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Club);
    }
    else
    {
      this.opponentName.text = internationalTeam.ShortName;
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.opponentImage);
    }
  }

  private void PopulateCompetitionImage()
  {
    if (this.fixture.IsInternationalMode && this.fixture.competitiontype != eCompetitionType.InternationalFriendly)
    {
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(this.fixture.CompetitionID), this.competitionImage);
      this.competitionName.text = Helpers.GetCompetitionName(eCompetitionType.International, this.fixture.CompetitionID);
    }
    else
    {
      Helpers.LoadCompetitionImage(this.fixture.competitiontype, this.fixture.CompetitionID, this.competitionImage);
      this.competitionName.text = Helpers.GetCompetitionName(this.fixture.competitiontype, this.fixture.CompetitionID);
    }
  }

  private void PopulatePlayedFixtureDetails()
  {
    this.scorePanel.color = CalendarScheduleSetup.SetRowColourBasedOnResult(this.fixture, (int) this.teamID);
    this.score.SetText("{0}-{1}", (float) this.fixture.homeScore, (float) this.fixture.awayScore);
  }

  public void OnClickFixture()
  {
    if (this.fixture.IsClubMode)
      ModalController.Instance().ShowOppositionClubModal((int) this.opponentID);
    else
      ModalController.Instance().ShowInternationalTeamModal(Game.GetInternationalTeam((int) this.opponentID));
  }

  public void ShowMatchReport()
  {
    ModalController.Instance().DisplayModal(this.matchReportModal).GetComponent<MatchReportScreen>().Populate(this.fixture);
  }
}
