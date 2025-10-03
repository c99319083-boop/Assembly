// Decompiled with JetBrains decompiler
// Type: MatchFixturePicker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
public class MatchFixturePicker : MonoBehaviour
{
  public GameObject clubSelectScreen;
  public GameObject tacticsSelectScreen;
  [Space]
  public RectTransform homeCountryScrollview;
  public RectTransform awayCountryScrollview;
  public RectTransform homeLeagueScrollview;
  public RectTransform awayLeagueScrollview;
  public RectTransform homeClubScrollview;
  public RectTransform awayClubScrollview;
  [Space]
  public Button next1Button;
  public Button next2Button;
  public Button backButton;
  public Button changeViewButton;
  [Space]
  public InputField customPlayerInput;
  [Space]
  private cTactics homeTacticsObject;
  private cTactics awayTacticsObject;
  private CountryAssociationID homeCountryID = CountryAssociationID.NoAssociation;
  private CountryAssociationID awayCountryID = CountryAssociationID.NoAssociation;
  private eLeagueDataId homeLeagueID;
  private eLeagueDataId awayLeagueID;
  private short homeClubID = -1;
  private short awayClubID = -1;
  public Game fakeGame;
  public global::UI UIRef;
  public Fixture fakeFixture;
  private bool homeTacticsShown;

  private void Awake()
  {
    this.UIRef.OverlayCanvas = GameObject.Find("OverlayCanvas");
    this.UIRef.GameCanvas = GameObject.Find("Canvas");
  }

  private void Start()
  {
    this.next1Button.onClick.AddListener((UnityAction) (() => this.OpenTactics()));
    this.next2Button.onClick.AddListener((UnityAction) (() => this.LoadIntoMatch()));
    this.changeViewButton.onClick.AddListener((UnityAction) (() => this.SwapTacticsView()));
    this.SwapTacticsView();
    this.StartCoroutine(this.Init());
  }

  private IEnumerator Init()
  {
    MatchFixturePicker matchFixturePicker = this;
    if (!DataPackController.GetInstance().IsCorrectDataPackLoaded())
    {
      yield return (object) matchFixturePicker.StartCoroutine(DataPackController.GetInstance().LoadSelectedNamePack());
      if (!DataPackController.GetInstance().IsCorrectDataPackLoaded())
        Helpers.ShowToast(MatchdayData.instance.GetTranslation.Execute("error-server"));
      else
        matchFixturePicker.DrawCountries();
    }
    else
      matchFixturePicker.DrawCountries();
  }

  private void Update()
  {
    if (this.homeClubID != (short) -1 && this.awayClubID != (short) -1)
      this.next1Button.interactable = true;
    else
      this.next1Button.interactable = false;
  }

  private void DrawCountries()
  {
    this.DestroyNonTemplateRows(this.homeCountryScrollview);
    this.DestroyNonTemplateRows(this.awayCountryScrollview);
    this.GenerateCountryRows();
  }

  private void DrawLeague(bool home)
  {
    if (home)
    {
      this.DestroyNonTemplateRows(this.homeLeagueScrollview);
      this.GenerateHomeLeagueRows();
    }
    else
    {
      this.DestroyNonTemplateRows(this.awayLeagueScrollview);
      this.GenerateAwayLeagueRows();
    }
  }

  private void DrawClubs(bool home)
  {
    if (home)
    {
      this.DestroyNonTemplateRows(this.homeClubScrollview);
      this.GenerateHomeClubRows();
    }
    else
    {
      this.DestroyNonTemplateRows(this.awayClubScrollview);
      this.GenerateAwayClubRows();
    }
  }

  private void DestroyNonTemplateRows(RectTransform parent)
  {
    int childCount = parent.childCount;
    while (childCount > 1)
    {
      --childCount;
      Object.Destroy((Object) parent.GetChild(childCount).gameObject);
    }
  }

  private void GenerateCountryRows()
  {
    List<string> countrydataPlayableList = MatchdayConstants.g_countrydata_playable_list;
    GameObject gameObject1 = this.homeCountryScrollview.GetChild(0).gameObject;
    GameObject gameObject2 = this.awayCountryScrollview.GetChild(0).gameObject;
    gameObject1.SetActive(true);
    gameObject2.SetActive(true);
    for (int index1 = 0; index1 < countrydataPlayableList.Count; ++index1)
    {
      int index2 = index1;
      string str = countrydataPlayableList[index2];
      CountryAssociationID countryID = CountryData.GetCountryIDFromCode(str);
      if (!(str == "ROM") && !(str == "EGY"))
      {
        GameObject gameObject3 = Object.Instantiate<GameObject>(gameObject1, this.homeCountryScrollview.transform, false);
        gameObject3.transform.Find("Logo").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(str);
        gameObject3.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
        {
          if (!value)
            return;
          this.homeCountryID = countryID;
          this.DrawLeague(true);
        }));
        GameObject gameObject4 = Object.Instantiate<GameObject>(gameObject2, this.awayCountryScrollview.transform, false);
        gameObject4.transform.Find("Logo").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(str);
        gameObject4.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
        {
          if (!value)
            return;
          this.awayCountryID = countryID;
          this.DrawLeague(false);
        }));
      }
    }
    gameObject1.SetActive(false);
    gameObject2.SetActive(false);
  }

  private void GenerateHomeLeagueRows()
  {
    GameObject gameObject1 = this.homeLeagueScrollview.GetChild(0).gameObject;
    gameObject1.SetActive(true);
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      eLeagueDataId leagueID = key;
      if (Game.instance.g_LeagueData[leagueID].AssociationID == this.homeCountryID)
      {
        GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1, this.homeLeagueScrollview.transform, false);
        ImageController.GetInstance().LoadImage((int) leagueID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.League);
        gameObject2.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
        {
          if (!value)
            return;
          this.homeLeagueID = leagueID;
          this.DrawClubs(true);
        }));
      }
    }
    gameObject1.SetActive(false);
  }

  private void GenerateAwayLeagueRows()
  {
    GameObject gameObject1 = this.awayLeagueScrollview.GetChild(0).gameObject;
    gameObject1.SetActive(true);
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      eLeagueDataId leagueID = key;
      if (Game.instance.g_LeagueData[leagueID].AssociationID == this.awayCountryID)
      {
        GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1, this.awayLeagueScrollview.transform, false);
        ImageController.GetInstance().LoadImage((int) leagueID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.League);
        gameObject2.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
        {
          if (!value)
            return;
          this.awayLeagueID = leagueID;
          this.DrawClubs(false);
        }));
      }
    }
    gameObject1.SetActive(false);
  }

  private void GenerateHomeClubRows()
  {
    GameObject gameObject1 = this.homeClubScrollview.GetChild(0).gameObject;
    gameObject1.SetActive(true);
    for (int index = 0; index < (int) Game.instance.g_LeagueData[this.homeLeagueID].NumClubs; ++index)
    {
      GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1, this.homeClubScrollview.transform, false);
      ImageController.GetInstance().LoadImage((int) this.homeLeagueID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.League);
      short clubID = Game.instance.g_LeagueData[this.homeLeagueID].ClubIdList[index];
      ImageController.GetInstance().LoadImage((int) clubID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.Club);
      gameObject2.transform.Find("ClubName").GetComponent<Text>().text = Club.GetName(clubID);
      gameObject2.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
      {
        if (!value)
          return;
        this.homeClubID = clubID;
      }));
    }
    gameObject1.SetActive(false);
  }

  private void GenerateAwayClubRows()
  {
    GameObject gameObject1 = this.awayClubScrollview.GetChild(0).gameObject;
    gameObject1.SetActive(true);
    for (int index = 0; index < (int) Game.instance.g_LeagueData[this.awayLeagueID].NumClubs; ++index)
    {
      GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1, this.awayClubScrollview.transform, false);
      ImageController.GetInstance().LoadImage((int) this.awayLeagueID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.League);
      short clubID = Game.instance.g_LeagueData[this.awayLeagueID].ClubIdList[index];
      ImageController.GetInstance().LoadImage((int) clubID, gameObject2.transform.Find("Logo").GetComponent<Image>(), ImageType.Club);
      gameObject2.transform.Find("ClubName").GetComponent<Text>().text = Club.GetName(clubID);
      gameObject2.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
      {
        if (!value)
          return;
        this.awayClubID = clubID;
      }));
    }
    gameObject1.SetActive(false);
  }

  private void OpenTactics()
  {
    this.homeTacticsObject = this.GetTeamTactics(true);
    this.awayTacticsObject = this.GetTeamTactics(false);
    this.clubSelectScreen.SetActive(false);
    this.tacticsSelectScreen.SetActive(true);
  }

  public cTactics GetTeamTactics(bool home)
  {
    cSquad cSquad;
    int[] lineup;
    if (home)
    {
      cSquad = new cSquad(TeamID.HOME, MatchdayData.matchFixture.CurrentFixture.Data.home);
      lineup = Game.instance.g_tm[0].lineup;
    }
    else
    {
      cSquad = new cSquad(TeamID.AWAY, MatchdayData.matchFixture.CurrentFixture.Data.away);
      lineup = Game.instance.g_tm[1].lineup;
    }
    cSquad.init(new cMatchSetup());
    ME.Data.PlayerData[] players = cSquad.teamInfo.players;
    int length = 18;
    int[] lineUp = new int[length];
    cTactics.Instructions currentInstStringKeys = cSquad.getCurrentInstStringKeys();
    bool pending = false;
    for (int index = 0; index < length; ++index)
      lineUp[index] = lineup[index];
    return new cTactics(inst: currentInstStringKeys, lineUp: lineUp, pending: pending)
    {
      lineUp = lineUp,
      inst = currentInstStringKeys,
      pending = pending
    };
  }

  private void SwapTacticsView()
  {
    this.homeTacticsShown = !this.homeTacticsShown;
    this.changeViewButton.GetComponentInChildren<Text>().text = this.homeTacticsShown ? "Home" : "Away";
  }

  private void LoadIntoMatch()
  {
    UnityEngine.Debug.LogError((object) nameof (LoadIntoMatch));
    MatchdayData.instance.hasCustomFixture = true;
    Team team1 = this.TacticsToTeam(this.homeTacticsObject, new Team());
    team1.teamID = this.homeClubID;
    Game.instance.g_tm[0] = team1;
    Team team2 = this.TacticsToTeam(this.awayTacticsObject, new Team());
    team2.teamID = this.awayClubID;
    Game.instance.g_tm[1] = team2;
    Object.DontDestroyOnLoad((Object) Game.instance);
    string sceneName = "Match";
    if (MatchTimeOfDay.IsNightMatch())
      sceneName = "MatchNight";
    SceneManager.LoadScene(sceneName);
  }

  private Team TacticsToTeam(cTactics tacticsIn, Team teamOut)
  {
    teamOut.attackingstyle = tacticsIn.inst.attackingstyle.value;
    teamOut.attforwards = tacticsIn.inst.attforwards.value;
    teamOut.attmidfielders = tacticsIn.inst.attmidfielders.value;
    teamOut.attwingers = tacticsIn.inst.attwingers.value;
    teamOut.backline = tacticsIn.inst.backline.value;
    teamOut.captain = tacticsIn.inst.captain.value;
    teamOut.cornertakerleft = tacticsIn.inst.cornertakerleft.value;
    teamOut.cornertakerright = tacticsIn.inst.cornertakerright.value;
    teamOut.counterattack = tacticsIn.inst.counterattack;
    teamOut.creativity = tacticsIn.inst.creativity.value;
    teamOut.deadballtakerleft = tacticsIn.inst.deadballtakerleft.value;
    teamOut.deadballtakerright = tacticsIn.inst.deadballtakerright.value;
    teamOut.formationid = tacticsIn.inst.formationid;
    teamOut.lineup = tacticsIn.lineUp;
    teamOut.menbehindball = tacticsIn.inst.menbehindball;
    teamOut.mentality = tacticsIn.inst.mentality.value;
    teamOut.passingstyleid = tacticsIn.inst.passingstyleid.value;
    teamOut.penaltytaker = tacticsIn.inst.penaltytaker.value;
    teamOut.playerRoles = new int[11];
    for (int index = 0; index < 11; ++index)
      teamOut.playerRoles[index] = tacticsIn.inst.playerRoles[index].value;
    teamOut.playoffside = tacticsIn.inst.playoffside;
    teamOut.pressingid = tacticsIn.inst.pressingid.value;
    teamOut.tacklingstyle = tacticsIn.inst.tacklingstyle.value;
    teamOut.tempoid = tacticsIn.inst.tempoid.value;
    teamOut.tightmarking = tacticsIn.inst.tightmarking;
    teamOut.useplaymaker = tacticsIn.inst.useplaymaker;
    teamOut.usetargetman = tacticsIn.inst.usetargetman;
    teamOut.width = tacticsIn.inst.width.value;
    return teamOut;
  }
}
