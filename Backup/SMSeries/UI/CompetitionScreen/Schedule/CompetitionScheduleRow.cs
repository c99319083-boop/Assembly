// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionScheduleRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionScheduleRow : MonoBehaviour
{
  [SerializeField]
  private Image homeTeamImage;
  [SerializeField]
  private Image awayTeamImage;
  [SerializeField]
  private TMP_Text homeTeamText;
  [SerializeField]
  private TMP_Text awayTeamText;
  [SerializeField]
  private GameObject scoreCell;
  [SerializeField]
  private GameObject matchTimeCell;
  [SerializeField]
  private GameObject rowHighlight;
  [SerializeField]
  private GameObject homeConference;
  [SerializeField]
  private GameObject awayConference;
  [SerializeField]
  private Button homeTeamButton;
  [SerializeField]
  private Button homeTeamBadgeButton;
  [SerializeField]
  private Button awayTeamButton;
  [SerializeField]
  private Button awayTeamBadgeButton;

  public void Populate(Fixture fixture)
  {
    this.rowHighlight.SetActive(this.HighlightFixtureRequired(fixture));
    if (fixture.IsClubMode)
    {
      this.homeTeamText.SetText(Club.GetName(fixture.HomeTeamID, nonPlayerRelated: true));
      this.awayTeamText.SetText(Club.GetName(fixture.AwayTeamID, nonPlayerRelated: true));
      ImageController.GetInstance().LoadImage((int) fixture.HomeTeamID, this.homeTeamImage, ImageType.Club);
      ImageController.GetInstance().LoadImage((int) fixture.AwayTeamID, this.awayTeamImage, ImageType.Club);
    }
    else
    {
      InternationalTeam internationalTeam1 = Game.GetInternationalTeam((int) fixture.HomeTeamID);
      InternationalTeam internationalTeam2 = Game.GetInternationalTeam((int) fixture.AwayTeamID);
      this.homeTeamText.SetText(internationalTeam1 != null ? internationalTeam1.Name : Translation.GetText("tba"));
      this.awayTeamText.SetText(internationalTeam2 != null ? internationalTeam2.Name : Translation.GetText("tba"));
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam1, this.homeTeamImage);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam2, this.awayTeamImage);
    }
    this.DisplayConferenceIndicators(fixture);
    this.scoreCell.GetComponent<CompetitionScheduleRowScore>().Populate(fixture);
    this.matchTimeCell.GetComponent<CompetitionScheduleRowTime>().Populate(fixture);
    this.homeTeamButton.onClick.AddListener((UnityAction) (() => this.OnClickTeamButton(fixture, fixture.HomeTeamID)));
    this.awayTeamButton.onClick.AddListener((UnityAction) (() => this.OnClickTeamButton(fixture, fixture.AwayTeamID)));
    this.homeTeamBadgeButton.onClick.AddListener((UnityAction) (() => this.OnClickTeamButton(fixture, fixture.HomeTeamID)));
    this.awayTeamBadgeButton.onClick.AddListener((UnityAction) (() => this.OnClickTeamButton(fixture, fixture.AwayTeamID)));
    this.gameObject.SetActive(true);
  }

  private void OnClickTeamButton(Fixture fixture, short teamId)
  {
    if (teamId == (short) -1)
      return;
    ModalController.Instance().ShowTeamModal(fixture, teamId);
  }

  private bool HighlightFixtureRequired(Fixture fixture)
  {
    return (int) fixture.HomeTeamID == (int) Game.GetCurrentUserClubID() || (int) fixture.AwayTeamID == (int) Game.GetCurrentUserClubID();
  }

  private void DisplayConferenceIndicators(Fixture fixture)
  {
    if (fixture.CompetitionID == (CompetitionID) 98)
    {
      Transform transform1 = this.homeConference.transform.Find(Game.clubData(fixture.HomeTeamID).Conference.ToString());
      Transform transform2 = this.awayConference.transform.Find(Game.clubData(fixture.AwayTeamID).Conference.ToString());
      this.homeConference.SetActive(true);
      this.awayConference.SetActive(true);
      transform1.gameObject.SetActive(true);
      transform2.gameObject.SetActive(true);
    }
    else
    {
      this.homeConference.SetActive(false);
      this.homeConference.transform.DisableAllChildren();
      this.awayConference.SetActive(false);
      this.awayConference.transform.DisableAllChildren();
    }
  }
}
