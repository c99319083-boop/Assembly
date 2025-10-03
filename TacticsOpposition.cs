// Decompiled with JetBrains decompiler
// Type: TacticsOpposition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using SMSeries.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class TacticsOpposition : MonoBehaviour
{
  private static TacticsOpposition instance;
  public cTactics OppTactics;
  public bool HaveTacticsChanged;
  public FixtureInformation.FixtureData fixtureInfo;
  private cTeamStats oppTeamStats;
  private short oppClubID = -1;
  public GameObject TacticsControls;
  [SerializeField]
  private GameObject oppFormationContainer;
  [SerializeField]
  private GameObject usersFormationContainer;
  [SerializeField]
  private GameObject oppSubsContainer;
  [SerializeField]
  private GameObject usersSubsContainer;
  private Button viewOppBtn;
  private bool playersDrawn;
  private bool setupImage;
  private bool OppHomeTeam;
  private Dictionary<int, GameObject> opponentObjects;
  private Dictionary<int, int> opponentIndices;
  private Dictionary<int, bool> isPlayerOnLeftWing;
  private int[] originalLineup;
  public bool oppTacticsChange;
  private List<int> PlayerIndices = new List<int>();
  private List<int> SubIndices = new List<int>();
  private bool LoggedNullReference;
  private List<int> subbedOnIndices = new List<int>();
  private List<int> subbedOffIndices = new List<int>();
  private HashSet<cSubStats> subsProcessed;

  public static TacticsOpposition Instance
  {
    get
    {
      if ((UnityEngine.Object) TacticsOpposition.instance == (UnityEngine.Object) null)
        TacticsOpposition.instance = TacticsParent.Instance.GetComponent<TacticsOpposition>();
      return TacticsOpposition.instance;
    }
  }

  public int[] GetOppositionFormationPositions()
  {
    int[] formationPositions = new int[3];
    ME.Data.FormationData.FormationDataFor2DPitch formation = FormationData.GetFormation((int) this.OppTactics.inst.formationid);
    for (int index = 0; index < formation.positions.Length; ++index)
    {
      if (formation.positions[index].pos[1] > 5)
        ++formationPositions[2];
      else if (formation.positions[index].pos[1] <= 2 && formation.positions[index].pos[1] > 0)
        ++formationPositions[0];
      else if (formation.positions[index].pos[1] > 0)
        ++formationPositions[1];
    }
    return formationPositions;
  }

  public cTeamStats OppTeamStats
  {
    get
    {
      if (this.oppTeamStats == null)
      {
        SeController.instance.InitOppositionTactics();
        this.oppTeamStats = SeController.instance.match.matchStats.teams[SeController.instance.match.oppositionTeam];
      }
      return this.oppTeamStats;
    }
    set => this.oppTeamStats = value;
  }

  private short OppClubID
  {
    get
    {
      if (this.oppClubID == (short) -1 && this.fixtureInfo != null)
        this.oppClubID = this.fixtureInfo.away.clubDataID;
      return this.oppClubID;
    }
    set => this.oppClubID = value;
  }

  private void InitOppTactics()
  {
    this.oppFormationContainer = OppositionTacticsParent.Instance.PlayersOnPitchParent;
    this.usersFormationContainer = this.transform.Find("ScreenContainer/ScreenContent/TacticPitch/Formation").gameObject;
    this.oppSubsContainer = OppositionTacticsParent.Instance.SubsParent;
    this.usersSubsContainer = this.transform.Find("ScreenContainer/ScreenContent/Subs").gameObject;
    this.viewOppBtn = OppositionTacticsParent.Instance.OpenButton.GetComponent<Button>();
    this.viewOppBtn.onClick.AddListener((UnityAction) (() =>
    {
      if (OppositionTacticsParent.Instance.IsOppositionOpen())
        return;
      TacticsScreen.Instance.CloseAllPanels();
      this.CheckForSubs();
      this.DrawOppTactics();
      OppositionTacticsParent.Instance.OpenOppositionTactics();
      OppositionTacticsParent.Instance.gameObject.SetActive(true);
    }));
    OppositionTacticsParent.Instance.CloseButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      OppositionTacticsParent.Instance.CloseOppositionTactics();
      TacticsScreen.Instance.CloseAllPanels();
    }));
  }

  private void Awake() => this.InitOppTactics();

  public bool IsPlayerOnLeftWing(int id)
  {
    if (this.isPlayerOnLeftWing == null)
    {
      this.isPlayerOnLeftWing = new Dictionary<int, bool>();
      this.CalculateIfPlayersOnLeft();
    }
    return this.isPlayerOnLeftWing.ContainsKey(id) && this.isPlayerOnLeftWing[id];
  }

  public void SetOppClubDetails()
  {
    if (this.setupImage || this.fixtureInfo == null)
      return;
    if ((int) this.fixtureInfo.home.clubDataID == (this.fixtureInfo.isInternationalMode ? (int) Game.instance.CurrentManagedAssociationId : (int) Game.instance.CurrentManagedClubId))
    {
      this.OppClubID = this.fixtureInfo.away.clubDataID;
      this.OppHomeTeam = false;
    }
    else
    {
      this.OppClubID = this.fixtureInfo.home.clubDataID;
      this.OppHomeTeam = true;
    }
    this.setupImage = true;
  }

  private void OnDisable()
  {
    this.usersFormationContainer.SetActive(true);
    this.oppFormationContainer.SetActive(false);
    this.playersDrawn = false;
  }

  private void Update()
  {
    if (this.oppFormationContainer.activeInHierarchy && !this.playersDrawn)
      this.DrawOppTactics();
    if (this.HaveTacticsChanged)
    {
      this.DrawOppTactics();
      this.HaveTacticsChanged = false;
    }
    if (!this.playersDrawn)
      return;
    this.CheckForSubs();
  }

  public void SetAdjustedLineupsAndRefresh(int[] ids, int[] lineupIndices)
  {
    if (this.opponentIndices == null)
    {
      this.opponentIndices = new Dictionary<int, int>();
      for (int index = 0; index < ids.Length; ++index)
        this.opponentIndices.Add(ids[index], lineupIndices[index]);
    }
    else
    {
      for (int index = 0; index < ids.Length; ++index)
        this.opponentIndices[ids[index]] = lineupIndices[index];
    }
    this.PlayerIndices.Clear();
    this.SubIndices.Clear();
    for (int index = 0; index < ids.Length; ++index)
    {
      if (index < 11)
        this.PlayerIndices.Add(ids[index]);
      else
        this.SubIndices.Add(ids[index]);
    }
    int index1 = 0;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
      index1 = 1;
    Game.instance.g_tm[index1].lineup = ids;
    this.oppTacticsChange = true;
    this.CheckForSubs();
    this.DrawOppTactics();
  }

  private void DrawOppTactics()
  {
    this.InitPlayersOnPitch();
    this.InitSubs();
  }

  private void InitSubs()
  {
    if (this.SubIndices.Count == 0)
      this.PopulatePlayerIndices();
    int index1 = 0;
    int index2 = 0;
    while (index1 < TacticsController.GetInstance().GetPlayerIDTactics().lineUp.Length - 11)
    {
      int subIndex = this.SubIndices[index1];
      int LineupIndex = index1 + 11;
      if (this.opponentIndices != null && this.opponentIndices.ContainsKey(subIndex))
        LineupIndex = Array.IndexOf<int>(this.OppTactics.lineUp, this.opponentIndices[subIndex]);
      GameObject gameObject = this.oppSubsContainer.transform.GetChild(index2).gameObject;
      this.InitPlayerVisuals(subIndex, LineupIndex, gameObject);
      if (!this.opponentObjects.ContainsKey(subIndex))
        this.opponentObjects.Add(subIndex, gameObject);
      else
        this.opponentObjects[subIndex] = gameObject;
      if (!this.opponentIndices.ContainsKey(subIndex))
        this.opponentIndices.Add(subIndex, LineupIndex);
      ++index1;
      ++index2;
    }
  }

  public void CalculateIfPlayersOnLeft()
  {
    this.isPlayerOnLeftWing = new Dictionary<int, bool>();
    ME.Data.PlayerData[] playerDataArray = !this.OppHomeTeam ? this.fixtureInfo.away.players : this.fixtureInfo.home.players;
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) this.OppTactics.inst.formationid].PosData;
    for (int index = 0; index < playerDataArray.Length; ++index)
    {
      if (index + 1 < playerDataArray.Length)
      {
        int id = playerDataArray[index + 1].id;
        if (index < posData.GetLength(0))
        {
          ME.Data.FormationPosData formationPosData = posData[index];
          int num = TacticsController.SwitchPosXFormationData(formationPosData.pos[0]);
          int po = formationPosData.pos[1];
          if (num >= 2)
            this.isPlayerOnLeftWing.Add(id, true);
          else
            this.isPlayerOnLeftWing.Add(id, false);
        }
        else
          this.isPlayerOnLeftWing.Add(id, false);
      }
    }
  }

  private void PopulatePlayerIndices()
  {
    if (this.LoggedNullReference)
      return;
    this.NullCheck((object) this.oppFormationContainer, "oppFormationContainer", "SM25-1947");
    this.NullCheck((object) this.oppFormationContainer.transform, "oppFormationContainer.transform", "SM25-1947");
    for (int index = 0; index < this.oppFormationContainer.transform.childCount - 1; ++index)
    {
      if (this.OppHomeTeam)
      {
        ME.Data.PlayerData player = this.fixtureInfo.home.players[index + 1];
        this.NullCheck((object) player, $"home.players[{index + 1}]", "SM25-1947", "PlayerIndices");
        if (!this.PlayerIndices.Contains(player.id))
          this.PlayerIndices.Add(player.id);
      }
      else
      {
        ME.Data.PlayerData player = this.fixtureInfo.away.players[index + 1];
        this.NullCheck((object) player, $"away.players[{index + 1}]", "SM25-1947", "PlayerIndices");
        if (!this.PlayerIndices.Contains(player.id))
          this.PlayerIndices.Add(player.id);
      }
    }
    TacticsController instance = TacticsController.GetInstance();
    this.NullCheck((object) instance, "TacticsController", "SM25-1947");
    cTactics playerIdTactics = instance.GetPlayerIDTactics();
    this.NullCheck((object) playerIdTactics, "tactics", "SM25-1947");
    int[] lineUp = playerIdTactics.lineUp;
    this.NullCheck((object) lineUp, "tacticsLineup", "SM25-1947");
    for (int index = 11; index < lineUp.Length; ++index)
    {
      if (this.OppHomeTeam)
      {
        ME.Data.PlayerData player = this.fixtureInfo.home.players[index + 1];
        this.NullCheck((object) player, $"home.players[{index + 1}]", "SM25-1947", "SubIndices");
        if (!this.SubIndices.Contains(player.id))
          this.SubIndices.Add(player.id);
      }
      else
      {
        ME.Data.PlayerData player = this.fixtureInfo.away.players[index + 1];
        this.NullCheck((object) player, $"away.players[{index + 1}]", "SM25-1947", "SubIndices");
        if (!this.SubIndices.Contains(player.id))
          this.SubIndices.Add(player.id);
      }
    }
    if (this.originalLineup != null)
      return;
    this.NullCheck((object) this.PlayerIndices, "PlayerIndices", "SM25-1947");
    this.NullCheck((object) this.SubIndices, "SubIndices", "SM25-1947");
    this.originalLineup = new int[this.PlayerIndices.Count + this.SubIndices.Count];
    for (int index = 0; index < this.PlayerIndices.Count; ++index)
      this.originalLineup[index] = this.PlayerIndices[index];
    for (int index = 0; index < this.SubIndices.Count; ++index)
      this.originalLineup[index + this.PlayerIndices.Count] = this.SubIndices[index];
  }

  private void NullCheck(object objectToCheck, string objectName, string ticket, string debugInfo = "")
  {
    if (!CrashReportLogging.NullCheck(objectToCheck, objectName, ticket, debugInfo))
      return;
    this.LoggedNullReference = true;
  }

  private void InitPlayersOnPitch()
  {
    if (this.PlayerIndices.Count == 0)
      this.PopulatePlayerIndices();
    if (this.opponentObjects == null)
      this.opponentObjects = new Dictionary<int, GameObject>();
    if (this.opponentIndices == null)
      this.opponentIndices = new Dictionary<int, int>();
    Rect rect = this.oppFormationContainer.GetComponent<RectTransform>().rect;
    float num1 = rect.height / 7f;
    rect = this.oppFormationContainer.GetComponent<RectTransform>().rect;
    float num2 = rect.width / 9f;
    float num3 = num2 / 2f;
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) this.OppTactics.inst.formationid].PosData;
    int index1 = 0;
    int LineupIndex = 0;
    while (index1 < this.oppFormationContainer.transform.childCount - 1)
    {
      int playerIndex = this.PlayerIndices[index1];
      int num4 = index1;
      int index2 = index1 + 1;
      if ((UnityEngine.Object) SeController.instance == (UnityEngine.Object) null)
        index2 = index1;
      if (this.opponentIndices != null && this.opponentIndices.ContainsKey(playerIndex))
        num4 = Array.IndexOf<int>(this.OppTactics.lineUp, this.opponentIndices[playerIndex]);
      ME.Data.FormationPosData formationPosData = posData[LineupIndex];
      int num5 = TacticsController.SwitchPosXFormationData(formationPosData.pos[0]);
      float po = (float) formationPosData.pos[1];
      if (index1 > 0)
        po -= 0.5f;
      RectTransform component = this.oppFormationContainer.transform.GetChild(index2).GetComponent<RectTransform>();
      component.anchorMin = new Vector2(0.0f, 0.5f);
      component.anchorMax = new Vector2(0.0f, 0.5f);
      component.anchoredPosition = new Vector2(num2 * po + num3, num1 * (float) num5);
      this.InitPlayerVisuals(playerIndex, LineupIndex, this.oppFormationContainer.transform.GetChild(index2).gameObject);
      this.oppFormationContainer.transform.GetChild(index2).gameObject.SetActive(true);
      if (!this.opponentObjects.ContainsKey(playerIndex))
        this.opponentObjects.Add(playerIndex, this.oppFormationContainer.transform.GetChild(index2).gameObject);
      else
        this.opponentObjects[playerIndex] = this.oppFormationContainer.transform.GetChild(index2).gameObject;
      if (!this.opponentIndices.ContainsKey(playerIndex))
        this.opponentIndices.Add(playerIndex, num4);
      ++index1;
      ++LineupIndex;
    }
    this.playersDrawn = true;
  }

  private string OppName()
  {
    return SeController.instance.match.managedTeam == TeamID.HOME ? this.fixtureInfo.away.name : this.fixtureInfo.home.name;
  }

  public void InitPlayerVisuals(
    int PlayerID,
    int LineupIndex,
    GameObject playerObj,
    bool subOnOverride = false,
    bool subOffOverride = false,
    Sprite playerImageOverride = null)
  {
    if (this.OppClubID == (short) -1)
      this.SetOppClubDetails();
    OppositionTacticsParent.Instance.formationNameText.text = $"{this.OppName()} {FormationData.Formations[(int) this.OppTactics.inst.formationid].Name}";
    int lineupInd = this.OppTactics.lineUp[LineupIndex];
    PlayerData playerData = Game.playerData(PlayerID);
    int position = playerData.Position;
    playerObj.transform.Find("Name/Text").GetComponent<TextMeshProUGUI>().text = playerData.GetSurname(true);
    Color black = Color.black;
    if (this.OppClubID != (short) -1)
      Helpers.HexToColour(Game.instance.g_ClubData[(int) this.OppClubID].HomeColour1);
    if (!TacticsController.IsMatchTactics)
      Helpers.SetPlayerRatingAndColour(playerObj.transform.Find("RatingHexagon").gameObject, (float) playerData.DisplayRating);
    else
      playerObj.GetComponentInChildren<RatingIcon>().Populate((float) playerData.DisplayRating);
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) this.OppTactics.inst.formationid].PosData;
    playerObj.GetComponent<TacticsPlayer>().DisableObjectsForOppositionPlayer();
    if (LineupIndex < 11)
    {
      playerObj.transform.Find("Position").GetComponent<Image>().color = Helpers.GetPositionColour((int) Tactics.GetFormationPosition(posData[LineupIndex].pos));
      playerObj.transform.Find("Position/Text").GetComponent<TextMeshProUGUI>().text = Helpers.getFormationPositionName(posData[LineupIndex]);
    }
    else
    {
      playerObj.transform.Find("Position").GetComponent<Image>().color = playerData.PositionColour;
      playerObj.transform.Find("Position/Text").GetComponent<TextMeshProUGUI>().text = Helpers.GetPlayerPositionString(playerData.PreferredPosition);
    }
    if ((UnityEngine.Object) playerImageOverride == (UnityEngine.Object) null)
      ImageController.GetInstance().LoadImage(playerData.Id, playerObj.transform.Find("Circled/PlayerImage").GetComponent<Image>(), ImageType.Player);
    else
      playerObj.transform.Find("Circled/PlayerImage").GetComponent<Image>().sprite = playerImageOverride;
    if (this.HasPlayerBeenSubbedOff(PlayerID))
    {
      playerObj.transform.Find("SubOff").gameObject.SetActive(true);
      playerObj.transform.Find("SubOn").gameObject.SetActive(false);
    }
    else if (this.HasPlayerBeenSubbedOn(PlayerID))
    {
      playerObj.transform.Find("SubOff").gameObject.SetActive(false);
      playerObj.transform.Find("SubOn").gameObject.SetActive(true);
    }
    else
    {
      playerObj.transform.Find("SubOff").gameObject.SetActive(false);
      playerObj.transform.Find("SubOn").gameObject.SetActive(false);
    }
    int yellowCardCount = this.GetYellowCardCount(PlayerID, lineupInd);
    int redCardCount = this.GetRedCardCount(PlayerID, lineupInd);
    playerObj.transform.Find("RC").gameObject.SetActive(false);
    playerObj.transform.Find("YC").gameObject.SetActive(false);
    if (yellowCardCount > 1 || redCardCount > 0)
      playerObj.transform.Find("RC").gameObject.SetActive(true);
    else if (yellowCardCount == 1)
      playerObj.transform.Find("YC").gameObject.SetActive(true);
    cPlayerStats[] playerStats = this.OppTeamStats.playerStats;
    for (int i = 1; i < playerStats.Length; i++)
    {
      this.OppTeamStats.sub.Exists((Predicate<cSubStats>) (x => x.playerOff == i));
      bool flag = this.OppTeamStats.sub.Exists((Predicate<cSubStats>) (x => x.playerOn == i));
      if (LineupIndex + 1 == i)
      {
        if (i <= 11)
        {
          playerObj.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().text = playerStats[i].performance.ToString("F1");
          playerObj.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = App.instance.getColourForText(playerStats[i].performance);
        }
        else
        {
          playerObj.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().text = flag ? playerStats[i].performance.ToString("F1") : "-";
          if (flag)
            playerObj.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = App.instance.getColourForText(playerStats[i].performance);
          else
            playerObj.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
        }
        playerObj.transform.Find("Condition").GetComponent<ProgressBar>().currentAmount = 0.0f;
        playerObj.transform.Find("Condition").GetComponent<ProgressBar>().maxAmount = 100f;
        playerObj.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = SeController.instance.match.teams[SeController.instance.match.oppositionTeam].GetFitnessByID(PlayerID);
        playerObj.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(playerObj.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
      }
    }
  }

  public int GetYellowCardCount(int id, int lineupInd)
  {
    int playerNum = 0;
    if (this.originalLineup != null)
    {
      for (int index = 0; index < this.originalLineup.Length; ++index)
      {
        if (this.originalLineup[index] == id)
        {
          playerNum = index;
          break;
        }
      }
    }
    else
      playerNum = lineupInd;
    return SeController.instance.match.teams[SeController.instance.match.oppositionTeam].squad.getYCs(playerNum).Count;
  }

  public int GetRedCardCount(int id, int lineupInd)
  {
    int playerNum = 0;
    if (this.originalLineup != null)
    {
      for (int index = 0; index < this.originalLineup.Length; ++index)
      {
        if (this.originalLineup[index] == id)
        {
          playerNum = index;
          break;
        }
      }
    }
    else
      playerNum = lineupInd;
    return SeController.instance.match.teams[SeController.instance.match.oppositionTeam].squad.isSentOff(playerNum) ? 1 : 0;
  }

  public bool HasPlayerBeenSentOff(int ind)
  {
    return SeController.instance.match.teams[SeController.instance.match.oppositionTeam].squad.isSentOff(ind);
  }

  private bool HasPlayerBeenSubbedOn(int id) => this.subbedOnIndices.Contains(id);

  public bool HasPlayerBeenSubbedOffByIndex(int index)
  {
    foreach (KeyValuePair<int, int> opponentIndex in this.opponentIndices)
    {
      if (opponentIndex.Value == index)
        return this.HasPlayerBeenSubbedOff(opponentIndex.Key);
    }
    return false;
  }

  public bool HasPlayerBeenSubbedOff(int id) => this.subbedOffIndices.Contains(id);

  private void CheckForSubs()
  {
    if ((UnityEngine.Object) SeController.instance == (UnityEngine.Object) null)
      return;
    if (this.SubIndices.Count == 0 || this.PlayerIndices.Count == 0)
      this.PopulatePlayerIndices();
    if (this.subsProcessed == null)
      this.subsProcessed = new HashSet<cSubStats>();
    if (!SeController.instance.matchRunning)
      return;
    List<cSubStats> sub = SeController.instance.match.matchStats.teams[this.GetOpposingTeam()].sub;
    for (int index1 = 0; index1 < sub.Count; ++index1)
    {
      if (!this.subsProcessed.Contains(sub[index1]))
      {
        FixtureInformation.TeamData teamData = SeController.instance.fixtureInfo.Data.home;
        if (SeController.instance.match.oppositionTeam == TeamID.AWAY)
          teamData = SeController.instance.fixtureInfo.Data.away;
        int id1 = teamData.players[sub[index1].playerOn].id;
        int id2 = teamData.players[sub[index1].playerOff].id;
        if (this.PlayerIndices.Contains(id2) && this.SubIndices.Contains(id1))
        {
          int index2 = this.PlayerIndices.IndexOf(id2);
          int index3 = this.SubIndices.IndexOf(id1);
          this.PlayerIndices[index2] = id1;
          this.SubIndices[index3] = id2;
        }
        this.SetPlayerOnLeftWing(id1, this.IsPlayerOnLeftWing(id2));
        this.subbedOffIndices.Add(id2);
        this.subbedOnIndices.Add(id1);
        this.subsProcessed.Add(sub[index1]);
      }
    }
  }

  private void SetPlayerOnLeftWing(int playerID, bool isOnLeft)
  {
    if (this.isPlayerOnLeftWing.ContainsKey(playerID))
      this.isPlayerOnLeftWing[playerID] = isOnLeft;
    else
      this.isPlayerOnLeftWing.Add(playerID, isOnLeft);
  }

  private TeamID GetOpposingTeam() => !this.OppHomeTeam ? TeamID.AWAY : TeamID.HOME;
}
