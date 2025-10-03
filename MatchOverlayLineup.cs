// Decompiled with JetBrains decompiler
// Type: MatchOverlayLineup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using ME;
using ME.Data;
using SMSeries.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class MatchOverlayLineup : MonoBehaviour
{
  private const int MaxPitchGridCellHeight = 8;
  private const int MaxPitchGridCellWidth = 6;

  public void Init() => this.StartCoroutine(this.SetUI());

  public IEnumerator SetUI()
  {
    yield return (object) new WaitForEndOfFrame();
    MatchdayFixture matchFixture = MatchdayData.matchFixture;
    FixtureInformation.TeamData home = matchFixture.CurrentFixture.Data.home;
    FixtureInformation.TeamData away = matchFixture.CurrentFixture.Data.away;
    if ((Object) MatchOverlay.Instance.formationBoxHome != (Object) null)
    {
      FormationGrid component1 = MatchOverlay.Instance.formationBoxHome.GetComponent<FormationGrid>();
      FormationGrid component2 = MatchOverlay.Instance.formationBoxAway.GetComponent<FormationGrid>();
      this.CalculateFormationBoxPositions(component1, home);
      this.CalculateFormationBoxPositions(component2, away);
      this.GenerateLineUpNamesAndImages(component1.Players, TeamID.HOME);
      this.GenerateLineUpNamesAndImages(component2.Players, TeamID.AWAY);
      this.SetText(matchFixture, home, away);
      this.SetImages(matchFixture, matchFixture.CurrentFixture.Data.isInternationalMode);
    }
  }

  private void SetText(
    MatchdayFixture fixture,
    FixtureInformation.TeamData home,
    FixtureInformation.TeamData away)
  {
    this.transform.Find("LineUps2024/Home/BadgeBackPanel/ClubNameBackgroundHome/HomeIntroName").GetComponent<TextMeshProUGUI>().text = fixture.CurrentFixture.Data.home.name;
    this.transform.Find("LineUps2024/Away/BadgeBackPanel/ClubNameBackgroundAway/AwayIntroName").GetComponent<TextMeshProUGUI>().text = fixture.CurrentFixture.Data.away.name;
    this.transform.Find("PatterBackgroundA/MiddlePanel/comp/LeagueNameText").GetComponent<TextMeshProUGUI>().text = fixture.competitionName;
    this.transform.Find("LineUps2024/Home/FormationTitle/HomeIntroName").GetComponent<TextMeshProUGUI>().text = FormationData.Formations[home.formationID].Name;
    this.transform.Find("LineUps2024/Away/FormationTitle/AwayIntroName").GetComponent<TextMeshProUGUI>().text = FormationData.Formations[away.formationID].Name;
    this.transform.Find("TacticPitchHome/IntroLogos2024/HomeIntro/BadgeBackPanel/ClubNameBackgroundHome/HomeIntroName").GetComponent<TextMeshProUGUI>().text = fixture.CurrentFixture.Data.home.name;
    this.transform.Find("TacticPitchHome/IntroLogos2024/AwayIntro/BadgeBackPanel/ClubNameBackgroundAway/AwayIntroName").GetComponent<TextMeshProUGUI>().text = fixture.CurrentFixture.Data.away.name;
    this.transform.Find("PatterBackgroundA/MiddlePanel/stadium/Stadium").GetComponent<TextMeshProUGUI>().text = fixture.stadiumName;
    this.transform.Find("PatterBackgroundA/MiddlePanel/date/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(fixture.time);
  }

  private void SetImages(MatchdayFixture fixture, bool isInternational)
  {
    short clubDataId1 = fixture.CurrentFixture.Data.home.clubDataID;
    short clubDataId2 = fixture.CurrentFixture.Data.away.clubDataID;
    Image component1 = this.transform.Find("TacticPitchHome/IntroLogos2024/HomeIntro/BadgeBackPanel/HomeIntroBadge").GetComponent<Image>();
    Image component2 = this.transform.Find("TacticPitchHome/IntroLogos2024/AwayIntro/BadgeBackPanel/AwayIntroBadge").GetComponent<Image>();
    Image component3 = this.transform.Find("LineUps2024/Home/BadgeBackPanel/HomeIntroBadge").GetComponent<Image>();
    Image component4 = this.transform.Find("LineUps2024/Away/BadgeBackPanel/AwayIntroBadge").GetComponent<Image>();
    if (!isInternational)
    {
      ImageController.GetInstance().LoadImage((int) clubDataId1, component1, ImageType.Club);
      ImageController.GetInstance().LoadImage((int) clubDataId2, component2, ImageType.Club);
      ImageController.GetInstance().LoadImage((int) clubDataId1, component3, ImageType.Club);
      ImageController.GetInstance().LoadImage((int) clubDataId2, component4, ImageType.Club);
    }
    else
    {
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) clubDataId1), component1);
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) clubDataId2), component2);
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) clubDataId1), component3);
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) clubDataId2), component4);
    }
    this.DrawCompImage(fixture.competitionType, fixture.competitionID);
  }

  private void CalculateFormationBoxPositions(
    FormationGrid formationGrid,
    FixtureInformation.TeamData formationData)
  {
    Formation formation = FormationData.Formations[formationData.formationID];
    formationGrid.Populate(formation);
  }

  public void DrawCompImage(int compType, int compID)
  {
    if (!((Object) MatchOverlay.Instance.compImage != (Object) null))
      return;
    switch (compType)
    {
      case 2:
      case 7:
      case 8:
        ImageController.GetInstance().LoadImage(compID, MatchOverlay.Instance.compImage, ImageType.League);
        break;
      case 3:
        ImageController.GetInstance().LoadImage(compID, MatchOverlay.Instance.compImage, ImageType.Cup);
        break;
      case 4:
        ImageController.GetInstance().LoadImage(compID, MatchOverlay.Instance.compImage, ImageType.ContiComp);
        break;
    }
  }

  private void GenerateLineUpNamesAndImages(List<Transform> players, TeamID homeAway)
  {
    Assets.Character.KitData kitHelper = SeController.instance.kitHelper;
    Color color1 = homeAway == TeamID.HOME ? kitHelper.homeColour1 : kitHelper.awayColour1;
    Color color2 = homeAway == TeamID.HOME ? kitHelper.homeKeeper : kitHelper.awayKeeper;
    for (int index = 0; index < 11; ++index)
    {
      ME.Data.PlayerData playerData = homeAway == TeamID.HOME ? MatchdayData.matchFixture.CurrentFixture.Data.home.players[index + 1] : MatchdayData.matchFixture.CurrentFixture.Data.away.players[index + 1];
      bool flag = (playerData.pos & 1) != 0;
      Transform player = players[index];
      player.Find("Name/Text").GetComponent<TextMeshProUGUI>().text = playerData.shortName;
      player.Find("Shirt").GetComponent<Image>().color = flag ? color2 : color1;
      ClubKitStyle clubKitStyle = homeAway == TeamID.HOME ? kitHelper.homeKitStyle : kitHelper.awayKitStyle;
      if (clubKitStyle != ClubKitStyle.Block)
      {
        Transform transform = (Transform) null;
        switch (clubKitStyle - 1)
        {
          case ClubKitStyle.Block:
            transform = player.Find("Shirt/Stripes");
            break;
          case ClubKitStyle.Stripes:
            transform = player.Find("Shirt/Sleeves");
            break;
          case ClubKitStyle.Sleeves:
            transform = player.Find("Shirt/Halves");
            break;
          case ClubKitStyle.HalfHalf:
            transform = player.Find("Shirt/Hoops");
            break;
        }
        if ((Object) transform != (Object) null)
        {
          transform.GetComponent<Image>().color = homeAway == TeamID.HOME ? kitHelper.homeColour2 : kitHelper.awayColour2;
          transform.gameObject.SetActive(!flag);
        }
      }
    }
  }
}
