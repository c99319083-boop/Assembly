// Decompiled with JetBrains decompiler
// Type: InternationalSquadSelectionNextFixture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalSquadSelectionNextFixture : MonoBehaviour
{
  private InternationalTeam managedTeam;

  public void Draw()
  {
    this.managedTeam = Game.instance.CurrentManagedInternationalTeam;
    Fixture internationalTeam = Game.instance.g_season.Schedule.GetNextFixtureForInternationalTeam(this.managedTeam.AssociationID);
    Transform teamInfo = this.transform.Find("NextFixturePanel").Find("TeamInfo/Panel");
    CountryAssociationID opponentID = internationalTeam.InternationalOpponentId(this.managedTeam.AssociationID);
    this.transform.Find("Title").GetComponent<TMP_Text>().text = Translation.GetText("next-fixture").ToUpper();
    this.PopulateNextFixtureOpposition(internationalTeam, opponentID, teamInfo);
    this.PopulateNextFixtureInfo(internationalTeam, opponentID, teamInfo);
  }

  private void PopulateNextFixtureOpposition(
    Fixture nextFixture,
    CountryAssociationID opponentID,
    Transform teamInfo)
  {
    Image component1 = teamInfo.Find("Opposition/Container").Find("Team/Image").GetComponent<Image>();
    InternationalTeam internationalTeam;
    if (Game.instance.g_InternationalTeam.TryGetValue(opponentID, out internationalTeam))
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, component1);
    else
      component1.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Club);
    if ((Object) this.transform.Find("Header/Link (2)") != (Object) null)
    {
      Button component2 = this.transform.Find("Header/Link (2)").GetComponent<Button>();
      component2.onClick.RemoveAllListeners();
      component2.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(95)));
    }
    if (!((Object) this.transform.Find("NextFixturePanel/Comp") != (Object) null))
      return;
    Image component3 = this.transform.Find("NextFixturePanel/Comp/Image").GetComponent<Image>();
    Helpers.LoadCompetitionImage(nextFixture.competitiontype, nextFixture.CompetitionID, component3);
  }

  private void PopulateNextFixtureInfo(
    Fixture nextFixture,
    CountryAssociationID opponentID,
    Transform teamInfo)
  {
    Transform transform = teamInfo.Find("InfoPanel/Container");
    Transform formContainer = transform.transform.Find("Last6");
    InternationalTeam internationalTeam;
    if (Game.instance.g_InternationalTeam.TryGetValue(opponentID, out internationalTeam))
    {
      transform.transform.Find("HomeTeamName").GetComponent<TMP_Text>().text = internationalTeam.Name.ToUpper();
      Helpers.DrawClubForm(formContainer, (short) opponentID);
    }
    else
      transform.transform.Find("HomeTeamName").GetComponent<TMP_Text>().text = Translation.GetText("tbd").ToUpper();
    transform.transform.Find("LeagueName").GetComponent<TMP_Text>().text = Helpers.GetCompetitionName(nextFixture.competitiontype, nextFixture.CompetitionID);
    transform.transform.Find("Date").GetComponent<TMP_Text>().text = nextFixture.Time.NumericDateTime();
    transform.transform.Find("StadiumName").GetComponent<TMP_Text>().text = StadiumData.GetName(nextFixture.stadiumid);
  }
}
