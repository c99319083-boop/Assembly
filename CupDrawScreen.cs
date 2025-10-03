// Decompiled with JetBrains decompiler
// Type: CupDrawScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class CupDrawScreen : MonoBehaviour
{
  public CompetitionID compid = CompetitionID.None;
  private Transform cupDrawContents;
  private int currFixtureToShow;
  private int currGroup;
  private int currTeam;
  private List<CupGroup> groups;
  private bool useNextGroup;
  private bool isContiCup;

  public void DrawGroupDrawScreen(Competition comp)
  {
    GameObject gameObject = this.transform.Find("Container/Headers").gameObject;
    this.cupDrawContents = this.transform.Find("Container/CupDraw");
    this.cupDrawContents.gameObject.SetActive(true);
    this.transform.Find("Container/Contents").gameObject.SetActive(false);
    gameObject.transform.Find("Row/CupDetails").GetComponent<TextMeshProUGUI>().text = $"{comp.Name} - {Translation.GetText("draw")}";
    gameObject.transform.Find("Row/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate);
    gameObject.transform.Find("Buttons").gameObject.SetActive(false);
    this.groups = comp.Groups;
    this.cupDrawContents.Find("GroupTable/HeaderRow/Title").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("Group")} {Helpers.GetCupGroupLetter(0).ToString()}";
    this.cupDrawContents.Find("NextTeam").GetComponent<Button>().onClick.AddListener(new UnityAction(this.showNextTeam));
    this.cupDrawContents.Find("FinishDrawButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.FinishContinentalDraw(comp.ID)));
    this.cupDrawContents.Find("NextTeam/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("cup-draw-next-team");
    this.cupDrawContents.Find("FinishDrawButton/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("cup-draw-finish");
    ImageController.GetInstance().LoadImage((int) comp.ID, this.cupDrawContents.Find("PotImage").GetComponent<Image>(), ImageType.ContiComp);
  }

  public void DrawCupDrawScreen(Cup cup)
  {
    string str = string.Empty;
    eCompetitionType competitiontype = cup.Turn[0].Fixture[0].competitiontype;
    GameObject gameObject1 = this.transform.Find("Container/Contents").gameObject;
    gameObject1.SetActive(true);
    this.transform.Find("Container/CupDraw").gameObject.SetActive(false);
    List<Fixture> fixtureList = new List<Fixture>();
    if (competitiontype == eCompetitionType.Continental)
    {
      this.isContiCup = true;
      this.compid = cup.Turn[0].Fixture[0].CompetitionID;
      fixtureList = cup.Turn[3].Fixture;
      str = $"{Competition.GetName(this.compid)} {Translation.GetText("playoff")} - {Translation.GetText("draw")}";
    }
    else if (competitiontype == eCompetitionType.Cup && cup.CupDataID == 105)
      global::UI.GetInstance().ChangeScreen(4, forceRedraw: true);
    else if (competitiontype == eCompetitionType.Cup)
    {
      int turnIndex = Schedule.GetDomesticCupRoundsDataForManagedClub(cup.CupDataID)[(int) cup.CurrentRound].TurnIndex;
      fixtureList = cup.Turn[turnIndex].Fixture;
      str = $"{cup.Name} {cup.GetRoundName((int) cup.CurrentRound)} - {Translation.GetText("draw")}";
    }
    Transform transform1 = this.transform.Find("Container/Headers");
    transform1.Find("Row/CupDetails").GetComponent<TextMeshProUGUI>().text = str;
    transform1.Find("Row/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate);
    transform1.Find("Buttons").gameObject.SetActive(true);
    Button component1 = transform1.Find("Buttons/NextTeamBtn").GetComponent<Button>();
    component1.onClick.RemoveAllListeners();
    component1.onClick.AddListener(new UnityAction(this.showNextFixture));
    component1.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("next"));
    component1.gameObject.SetActive(true);
    Button component2 = transform1.Find("Buttons/AutoDrawBtn").GetComponent<Button>();
    component2.onClick.RemoveAllListeners();
    component2.onClick.AddListener(new UnityAction(this.setupAutoComplete));
    component2.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("cup-draw-auto"));
    component2.gameObject.SetActive(true);
    Button component3 = transform1.Find("Buttons/CompleteBtn").GetComponent<Button>();
    component3.onClick.RemoveAllListeners();
    component3.onClick.AddListener(new UnityAction(this.showAllFixtures));
    component3.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("cup-draw-complete"));
    component3.gameObject.SetActive(true);
    Button component4 = transform1.Find("Buttons/FinishDrawBtn").GetComponent<Button>();
    component4.onClick.AddListener((UnityAction) (() => this.FinishCupDraw(cup)));
    component4.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("continue"));
    component4.gameObject.SetActive(false);
    this.compid = CompetitionID.None;
    GameObject gameObject2 = gameObject1.transform.Find("ScrollView").gameObject.transform.Find("Viewport/Panel").gameObject;
    GameObject gameObject3 = gameObject2.transform.Find("HelperRow").gameObject;
    int childCount = gameObject2.transform.childCount;
    for (int index = 1; index < childCount; ++index)
      Object.Destroy((Object) gameObject2.transform.GetChild(index).gameObject);
    for (int index = 0; index < fixtureList.Count; ++index)
    {
      Fixture fixture = fixtureList[index];
      Transform transform2 = Object.Instantiate<GameObject>(gameObject3, gameObject3.transform.parent).transform;
      transform2.name = "Fixture " + index.ToString();
      ImageController.GetInstance().LoadImage((int) fixture.HomeTeamID, transform2.Find("HomeTeamImage/Image").GetComponent<Image>(), ImageType.Club);
      ImageController.GetInstance().LoadImage((int) fixture.AwayTeamID, transform2.Find("AwayTeamImage/Image").GetComponent<Image>(), ImageType.Club);
      transform2.Find("HomeTeam").GetComponent<TextMeshProUGUI>().text = Club.GetName(fixture.HomeTeamID);
      transform2.Find("AwayTeam").GetComponent<TextMeshProUGUI>().text = Club.GetName(fixture.AwayTeamID);
      transform2.Find("HomeTeamLeague").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(Club.GetLeagueDataId(fixture.HomeTeamID));
      transform2.Find("AwayTeamLeague").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(Club.GetLeagueDataId(fixture.AwayTeamID));
      bool flag = (int) fixture.HomeTeamID == (int) Game.GetCurrentUserClubID() || (int) fixture.AwayTeamID == (int) Game.GetCurrentUserClubID();
      transform2.Find("TeamHighlight").gameObject.SetActive(flag);
    }
    this.currFixtureToShow = fixtureList.Count - 1;
  }

  public void showNextFixture()
  {
    Transform transform = this.transform.Find("Container/Contents/ScrollView/Viewport/Panel");
    if (this.currFixtureToShow >= 0)
    {
      transform.Find("Fixture " + this.currFixtureToShow.ToString()).gameObject.SetActive(true);
      --this.currFixtureToShow;
    }
    else
    {
      this.CancelInvoke();
      this.showFinishDraw();
    }
  }

  public void setupAutoComplete() => this.InvokeRepeating("showNextFixture", 0.2f, 1f);

  public void showAllFixtures()
  {
    Transform transform = this.transform.Find("Container/Contents/ScrollView/Viewport/Panel");
    int childCount = transform.childCount;
    for (int index = 1; index < childCount; ++index)
    {
      Transform child = transform.GetChild(index);
      child.gameObject.SetActive(true);
      child.Find("AwayTeamImage").gameObject.SetActive(true);
      child.Find("AwayTeamLeague").gameObject.SetActive(true);
      child.Find("AwayTeam").gameObject.SetActive(true);
    }
    this.showFinishDraw();
  }

  public void showFinishDraw()
  {
    Transform transform = this.transform.Find("Container/Headers/Buttons");
    transform.Find("NextTeamBtn").gameObject.SetActive(false);
    transform.Find("AutoDrawBtn").gameObject.SetActive(false);
    transform.Find("CompleteBtn").gameObject.SetActive(false);
    transform.Find("FinishDrawBtn").gameObject.SetActive(true);
  }

  public void showNextTeam()
  {
    if (this.useNextGroup)
    {
      this.useNextGroup = false;
      ++this.currGroup;
      this.currTeam = 0;
      if (this.currGroup >= this.groups.Count)
      {
        this.cupDrawContents.Find("NextTeam").gameObject.SetActive(false);
        return;
      }
      this.removeOldGroupRows();
      this.cupDrawContents.Find("GroupTable/HeaderRow/Title").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("Group")} {Helpers.GetCupGroupLetter(this.currGroup).ToString()}";
    }
    CupGroup group = this.groups[this.currGroup];
    int index = (int) group.ClubIndex[this.currTeam];
    this.cupDrawContents.Find("PickedTeam/Name").GetComponent<TextMeshProUGUI>().text = Club.GetName(group.TeamIDs[index]);
    ImageController.GetInstance().LoadImage((int) group.TeamIDs[index], this.cupDrawContents.Find("PickedTeam/Logo").GetComponent<Image>(), ImageType.Club);
    this.cupDrawContents.Find("PickedTeam").gameObject.SetActive(true);
    GameObject gameObject1 = this.cupDrawContents.Find("GroupTable/HelperRow").gameObject;
    GameObject gameObject2 = this.cupDrawContents.Find("GroupTable").gameObject;
    GameObject gameObject3 = Object.Instantiate<GameObject>(gameObject1);
    gameObject3.transform.SetParent(gameObject2.transform);
    gameObject3.transform.localScale = gameObject1.transform.localScale;
    gameObject3.SetActive(true);
    gameObject3.name = "Group " + this.currTeam.ToString();
    gameObject3.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = Club.GetName(group.TeamIDs[index]);
    bool flag = (int) group.TeamIDs[index] == (int) Game.GetCurrentUserClubID();
    gameObject3.transform.Find("TeamHighlight").gameObject.SetActive(flag);
    ImageController.GetInstance().LoadImage((int) group.TeamIDs[index], gameObject3.transform.Find("Logo/Image").GetComponent<Image>(), ImageType.Club);
    ++this.currTeam;
    if (this.currTeam < group.TeamIDs.Count)
      return;
    this.useNextGroup = true;
  }

  private void removeOldGroupRows()
  {
    GameObject gameObject = this.cupDrawContents.Find("GroupTable").gameObject;
    int childCount = gameObject.transform.childCount;
    for (int index = 2; index < childCount; ++index)
      Object.Destroy((Object) gameObject.transform.GetChild(index).gameObject);
  }

  public void FinishContinentalDraw(CompetitionID competitionID)
  {
    global::UI.GetInstance().ChangeScreen(83, (object) new CompetitionScreenAutoSelectData(competitionID, false));
  }

  public void FinishCupDraw(Cup cup)
  {
    if (this.isContiCup)
      global::UI.GetInstance().ChangeScreen(4);
    else
      global::UI.GetInstance().ChangeScreen(79, (object) new CompetitionScreenAutoSelectData(cup.AssocID, cup.CupDataID));
  }
}
