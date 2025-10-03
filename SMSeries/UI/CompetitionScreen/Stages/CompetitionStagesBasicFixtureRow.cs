// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionStagesBasicFixtureRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class CompetitionStagesBasicFixtureRow : MonoBehaviour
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
  private GameObject rowHighlight;
  [SerializeField]
  private GameObject homeWinnerIndicator;
  [SerializeField]
  private GameObject awayWinnerIndicator;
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
    if (fixture.IsClubMode)
    {
      this.rowHighlight.SetActive(this.HighlightFixtureRequired(fixture));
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
    this.homeTeamButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamModal(fixture, fixture.HomeTeamID)));
    this.awayTeamButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamModal(fixture, fixture.AwayTeamID)));
    this.homeTeamBadgeButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamModal(fixture, fixture.HomeTeamID)));
    this.awayTeamBadgeButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamModal(fixture, fixture.AwayTeamID)));
    this.SetWinnerIndicator(fixture);
    this.gameObject.SetActive(true);
  }

  private void SetWinnerIndicator(Fixture fixture)
  {
    if (!fixture.isPlayed || !FixtureHelperFactory.GetFixtureHelper(fixture).IsSecondLeg)
      return;
    Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fixture);
    int num1 = fixture2LegHelper.homeInLeg1OverallAggregate();
    int num2 = fixture2LegHelper.awayInLeg1OverallAggregate();
    this.homeWinnerIndicator.SetActive(num1 < num2);
    this.awayWinnerIndicator.SetActive(num2 < num1);
    if (num1 != num2)
      return;
    this.homeWinnerIndicator.SetActive((int) fixture.homePenalties > (int) fixture.awayPenalties);
    this.awayWinnerIndicator.SetActive((int) fixture.awayPenalties > (int) fixture.homePenalties);
  }

  private bool HighlightFixtureRequired(Fixture fixture)
  {
    return (int) fixture.HomeTeamID == (int) Game.GetCurrentUserClubID() || (int) fixture.AwayTeamID == (int) Game.GetCurrentUserClubID();
  }
}
