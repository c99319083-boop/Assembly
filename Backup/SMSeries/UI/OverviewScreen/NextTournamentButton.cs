// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.NextTournamentButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class NextTournamentButton : PanelButton
{
  [SerializeField]
  private Image hostImage;
  [SerializeField]
  private Image trophyImage;
  [SerializeField]
  private TMP_Text tournamentInfo;
  private Competition competition;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    this.competition = Game.instance.CurrentManagedInternationalTeam.NextCompetition();
    this.Populate();
  }

  public void Populate()
  {
    if (this.competition != null)
      this.PopulateNextCompetition();
    else
      this.PopulateNoCompetition();
  }

  private void PopulateNextCompetition()
  {
    this.PopulateTrophy();
    this.PopulateLocation();
  }

  private void PopulateTrophy()
  {
    Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(this.competition.ID), this.trophyImage);
    this.trophyImage.gameObject.SetActive(true);
  }

  private void PopulateLocation()
  {
    this.tournamentInfo.text = this.competition.PackName + "\n";
    if (this.competition.HostAssociationID != CountryAssociationID.NoAssociation)
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam(this.competition.HostAssociationID);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.hostImage);
      this.tournamentInfo.text += internationalTeam.Name;
    }
    else
    {
      this.hostImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.InternationalCup);
      this.tournamentInfo.text += string.Empty;
    }
    string str = TimeDateHelpers.FormatShortDateForVersion(this.competition.Stage != CompetitionStage.NotInitialised ? this.competition.StartDate : this.competition.GetStartDateForFutureCompetition());
    TMP_Text tournamentInfo = this.tournamentInfo;
    tournamentInfo.text = $"{tournamentInfo.text}\n{str}";
  }

  private void PopulateNoCompetition()
  {
    this.tournamentInfo.SetText(Translation.GetText("tbd"));
    this.trophyImage.gameObject.SetActive(false);
    this.hostImage.gameObject.SetActive(false);
  }

  protected override void OnClickButton()
  {
    CompetitionScreenAutoSelectData opts = this.competition != null ? new CompetitionScreenAutoSelectData(this.competition.ID, true) : (CompetitionScreenAutoSelectData) null;
    global::UI.GetInstance().ChangeScreen(203, (object) opts);
  }
}
