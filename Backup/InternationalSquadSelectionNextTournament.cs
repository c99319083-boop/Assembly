// Decompiled with JetBrains decompiler
// Type: InternationalSquadSelectionNextTournament
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class InternationalSquadSelectionNextTournament : MonoBehaviour
{
  private Competition competition;

  public void Draw(Competition competition)
  {
    this.competition = competition;
    if ((Object) this.transform.Find("Header/Text") != (Object) null)
      this.transform.Find("Header/Text").GetComponent<TMP_Text>().text = Translation.GetText("next-tournament");
    if (competition != null)
      this.DrawNextCompetition();
    else
      this.DrawNoCompetition();
  }

  private void DrawNextCompetition()
  {
    this.transform.Find("Details/Name").GetComponent<TMP_Text>().text = this.competition.PackName;
    this.DrawTrophyUI();
    this.DrawLocationUI();
    this.DrawCountdownText();
  }

  private void DrawTrophyUI()
  {
    Image component = this.transform.Find("Details/Trophy").GetComponent<Image>();
    Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(this.competition.ID), component);
    component.gameObject.SetActive(true);
  }

  private void DrawLocationUI()
  {
    Image component1 = this.transform.Find("Details/Country").GetComponent<Image>();
    TMP_Text component2 = this.transform.Find("Details/Location").GetComponent<TMP_Text>();
    if (this.competition.HostAssociationID != CountryAssociationID.NoAssociation)
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam(this.competition.HostAssociationID);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, component1);
      component2.text = internationalTeam.Name;
    }
    else
    {
      component1.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.InternationalCup);
      component2.text = string.Empty;
    }
    component1.gameObject.SetActive(true);
    component2.gameObject.SetActive(true);
  }

  private void DrawCountdownText()
  {
    string str = TimeDateHelpers.FormatShortDateForVersion(this.competition.Stage != CompetitionStage.NotInitialised ? this.competition.StartDate : this.competition.GetStartDateForFutureCompetition());
    this.transform.Find("Details/Countdown/Text").GetComponent<TMP_Text>().text = str;
  }

  private void DrawNoCompetition()
  {
    this.transform.Find("Details/Name").GetComponent<TMP_Text>().text = Translation.GetText("tbd");
    this.transform.Find("Details/Trophy").gameObject.SetActive(false);
    this.transform.Find("Details/Country").gameObject.SetActive(false);
    this.transform.Find("Details/Location").gameObject.SetActive(false);
    if (!((Object) this.transform.Find("Details/Countdown/Text") != (Object) null))
      return;
    this.transform.Find("Details/Countdown/Text").gameObject.SetActive(false);
  }
}
