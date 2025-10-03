// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FixturePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class FixturePanel : MonoBehaviour
{
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private TMP_Text date;
  [SerializeField]
  private TMP_Text location;
  [SerializeField]
  private Image competitionImage;
  private Fixture fixture;
  private short managedTeamID;
  private short opponentID;

  public void Populate(Fixture fixture, short managedTeamID)
  {
    this.managedTeamID = managedTeamID;
    this.fixture = fixture;
    this.PopulateTeam(fixture.OpponentId(managedTeamID));
    this.PopulateFixture();
    this.gameObject.SetActive(true);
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
    Club club = Game.clubData(this.opponentID);
    ImageController.GetInstance().LoadImage((int) club.ID, this.teamImage, ImageType.Club);
    this.teamName.text = club.ShortName;
  }

  public void OnClickFixture()
  {
    if (!this.fixture.TeamsInitialised)
      return;
    if (this.fixture.IsClubMode)
      ModalController.Instance().ShowOppositionClubModal((int) this.opponentID);
    else
      ModalController.Instance().ShowInternationalTeamModal(Game.GetInternationalTeam((int) this.opponentID));
  }

  private void PopulateInternational()
  {
    if (this.fixture.TeamsInitialised)
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam((int) this.opponentID);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
      this.teamName.text = internationalTeam.ShortName;
    }
    else
      this.teamName.text = Translation.GetText("tba");
  }

  private void PopulateFixture()
  {
    this.date.SetText(this.fixture.Time.NumericDate());
    this.location.SetText(this.fixture.FixtureLocation(this.managedTeamID));
    this.PopulateCompetitionImage();
  }

  private void PopulateCompetitionImage()
  {
    if (this.fixture.IsInternationalMode && this.fixture.competitiontype != eCompetitionType.InternationalFriendly)
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(this.fixture.CompetitionID), this.competitionImage);
    else
      Helpers.LoadCompetitionImage(this.fixture.competitiontype, this.fixture.CompetitionID, this.competitionImage);
  }
}
