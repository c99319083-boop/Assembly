// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.ScheduleButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class ScheduleButton : PanelButton
{
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private TMP_Text location;
  [SerializeField]
  private TMP_Text fixtureDate;
  [SerializeField]
  private TMP_Text stadium;
  [SerializeField]
  private TMP_Text competition;
  [SerializeField]
  private Image competitionImage;
  [SerializeField]
  private GameObject endOfSeasonButton;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.GetCurrentUserClubID());
    if (nextFixtureForTeam != null)
    {
      Fixture fixture = nextFixtureForTeam.fixture;
      this.PopulateNextFixtureInfo(Game.GetCurrentUserClubID(), fixture);
    }
    this.endOfSeasonButton.SetActive(nextFixtureForTeam == null);
  }

  private void PopulateNextFixtureInfo(short teamID, Fixture fixture)
  {
    short num = fixture.OpponentId(teamID);
    ImageController.GetInstance().LoadImage((int) num, this.teamLogo, ImageType.Club);
    this.teamName.SetText(Game.clubData(num).Name);
    this.location.SetText($"({fixture.FixtureLocation(teamID)})");
    this.fixtureDate.SetText(fixture.Time.HourMinDateMonthYear());
    this.stadium.SetText(StadiumData.GetName(fixture.stadiumid));
    this.competition.SetText(Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID));
    Helpers.LoadCompetitionImage(fixture.competitiontype, fixture.CompetitionID, this.competitionImage);
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(95);
}
