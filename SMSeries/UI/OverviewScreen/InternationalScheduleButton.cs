// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.InternationalScheduleButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class InternationalScheduleButton : PanelButton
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
  private List<OverviewFixtureRow> fixturePanels;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    short internationalTeamId = (short) Game.CurrentUserInternationalTeamId;
    List<FixtureScheduleInfo> internationalScheduleInfo = Game.instance.g_season.Schedule.GetInternationalScheduleInfo((CountryAssociationID) internationalTeamId, true);
    bool flag = false;
    int index1 = 0;
    if (internationalScheduleInfo.Count > 0)
    {
      for (int index2 = 0; index2 < internationalScheduleInfo.Count && index1 != this.fixturePanels.Count; ++index2)
      {
        FixtureScheduleInfo fixtureScheduleInfo = internationalScheduleInfo[index2];
        if (!fixtureScheduleInfo.isPlaceholder)
        {
          Fixture fixture = fixtureScheduleInfo.Fixture;
          if (fixture != (Fixture) null && !fixture.isPlayed && fixture.TeamsInitialised)
          {
            if (!flag)
            {
              this.PopulateNextFixtureInfo(internationalTeamId, fixture);
              flag = true;
            }
            else
            {
              int num = (int) fixture.OpponentId(internationalTeamId);
              this.fixturePanels[index1].Populate(fixture, fixture.OpponentId(internationalTeamId));
              this.fixturePanels[index1].gameObject.SetActive(true);
              ++index1;
            }
          }
        }
      }
    }
    else
      this.DisableNextFixtureInfo();
    if (!flag)
      this.PopulateNoUpcomingFixture();
    this.DisableUnusedFixturePanels(index1);
  }

  private void DisableUnusedFixturePanels(int index)
  {
    for (int index1 = index; index1 < this.fixturePanels.Count; ++index1)
      this.fixturePanels[index1].gameObject.SetActive(false);
  }

  private void PopulateNextFixtureInfo(short teamID, Fixture fixture)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((CountryAssociationID) fixture.OpponentId(teamID));
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamLogo);
    this.teamName.SetText(internationalTeam.Name);
    this.location.SetText($"({fixture.FixtureLocation(teamID)})");
    this.fixtureDate.SetText(fixture.Time.HourMinDateMonthYear());
    this.stadium.SetText(StadiumData.GetName(fixture.stadiumid));
    this.competition.SetText(Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID));
    if (fixture.competitiontype != eCompetitionType.InternationalFriendly)
      this.competitionImage.sprite = TrophyImageController.GetInstance().GetInternationalTrophyImage(fixture.CompetitionID);
    else
      Helpers.LoadCompetitionImage(fixture.competitiontype, fixture.CompetitionID, this.competitionImage);
  }

  private void PopulateNoUpcomingFixture()
  {
    this.teamName.SetText(Translation.GetText("tbd"));
    this.location.SetText("-");
    this.fixtureDate.SetText("-");
    this.stadium.SetText("-");
    this.competition.SetText("-");
  }

  private void DisableNextFixtureInfo()
  {
    this.teamName.SetText(Translation.GetText("no-upcoming-fix"));
    this.fixtureDate.SetText("");
    this.stadium.SetText("");
    this.competition.SetText("");
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(95);
}
