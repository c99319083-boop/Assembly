// Decompiled with JetBrains decompiler
// Type: TacticsPlayer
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
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class TacticsPlayer : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler,
  IPointerDownHandler,
  IPointerUpHandler
{
  private Vector3 playerStartPosition;
  private Vector2 currentMousePosition;
  private Vector3 mouseOffset;
  private bool matchTactics;
  private CanvasGroup canvasGroup;
  private RaycastHit2D[] hits2D = new RaycastHit2D[5];
  private LayoutElement layoutElement;
  private Canvas canvas;
  [SerializeField]
  private RatingIcon ratingIcon;
  [Header("Position Colours")]
  [SerializeField]
  private Color inPositionColor;
  [SerializeField]
  private Color outPositionColor;
  [SerializeField]
  private Color incorrectPositionColor;
  public int idToSwapWith = -1;

  private PlayerStatusInfo PlayerStatus
  {
    get
    {
      return !global::UI.IsClubMode ? (PlayerStatusInfo) this.internationalPlayer.Status : this.playerData.StatusInfo;
    }
  }

  private byte Fitness
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Fitness : this.playerData.Fitness;
  }

  private byte Morale => !global::UI.IsClubMode ? this.internationalPlayer.Morale : this.playerData.Morale;

  private PlayerTeamCohesion Cohesion
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Cohesion : this.playerData.TeamCohesion;
  }

  private PlayerData playerData { get; set; }

  private InternationalPlayer internationalPlayer { get; set; }

  public int PlayerID { get; set; }

  public int LineupIndex { get; set; }

  private float playerRating { get; set; }

  private float playerMatchRating { get; set; }

  public float playerFitness { get; set; }

  public int PlayerCohesion { get; set; }

  public float PlayerCohesionTraining { get; set; }

  public float PlayerCohesionTactics { get; set; }

  public int PlayerMorale { get; set; }

  public int PlayerRoleIndex { get; set; }

  public List<Tactics.PlayerRoles> playerRoles { get; set; } = new List<Tactics.PlayerRoles>();

  public Tactics.PlayerRoles CurrentPlayerRole { get; set; }

  public List<TacticsController.TacticsInstructionRole> InstructionRoles { get; set; } = new List<TacticsController.TacticsInstructionRole>();

  public TacticsController.TacticsUsage TacticsArea { get; set; }

  public bool SubbedOn { get; set; }

  public bool SubbedOff { get; set; }

  public bool PotentialSubOff { get; set; }

  public bool SentOff { get; set; }

  public int YellowCardCount { get; set; }

  public bool Injured { get; set; }

  public bool Absent { get; set; }

  public bool IsOnInternationalDuty { get; set; }

  private int playerPosition { get; set; }

  private Color outOfPositionColour { get; set; }

  private int preferredPosition { get; set; }

  private Color positionColour { get; set; }

  public bool Suspended
  {
    get
    {
      if (this.matchTactics || TacticsController.GetInstance().NextFixture == null)
        return false;
      NextFixtureInfo nextFixture = TacticsController.GetInstance().NextFixture;
      return global::UI.IsClubMode ? this.playerData.IsSuspended(this.playerData.AssociationID, nextFixture.fixture.competitiontype, nextFixture.fixture.CompetitionID) : this.playerData.IsSuspendedInternational(nextFixture.fixture.competitiontype, nextFixture.fixture.CompetitionID);
    }
  }

  [SerializeField]
  private string positionString { get; set; }

  private GameObject originalParent { get; set; }

  private int childIndex { get; set; }

  public GameObject moraleInfo { get; set; }

  private TacticsGridSpace spaceOccupied { get; set; }

  private bool HasDragReachedValidEnd { get; set; }

  private bool DoWeNeedToCheckDragIsValid { get; set; }

  public TacticsGridSpace.GridSection GetGridSection
  {
    get
    {
      return (UnityEngine.Object) this.spaceOccupied == (UnityEngine.Object) null ? TacticsGridSpace.GridSection.Middle : this.spaceOccupied.AssignedGridSection;
    }
  }

  private void Awake()
  {
    UnityEngine.Debug.Log((object) $"SM24-2117: TacticsPlayer.Awake - IsMatchTactics = {TacticsController.IsMatchTactics}");
    if (!this.matchTactics)
      UnityEngine.Debug.Log((object) $"SM24-2117: TacticsPlayer.Awake - Core Camera Exists = {(UnityEngine.Object) DontDestroySingleton<SceneController>.Instance.MainCamera != (UnityEngine.Object) null}");
    this.matchTactics = TacticsController.IsMatchTactics;
    this.playerStartPosition = this.transform.position;
    this.InitReferences();
    this.canvasGroup = this.GetComponent<CanvasGroup>();
    this.layoutElement = this.GetComponent<LayoutElement>();
    this.canvas = this.GetComponent<Canvas>();
  }

  private void OnEnable()
  {
    AdMobController.OnGiveBoostCallback += new Action<int>(this.OnPlayerBoosted);
    PlayerData.OnPlayerBoosted += new Action<int>(this.OnPlayerBoosted);
  }

  private void OnDisable()
  {
    AdMobController.OnGiveBoostCallback -= new Action<int>(this.OnPlayerBoosted);
    PlayerData.OnPlayerBoosted -= new Action<int>(this.OnPlayerBoosted);
  }

  private void OnDestroy()
  {
    TacticsController.GetInstance().onTacticsScreenShow -= new System.Action(this.RefreshCollider);
  }

  private void Start()
  {
    TacticsController.GetInstance().onTacticsScreenShow += new System.Action(this.RefreshCollider);
  }

  public void SwapOppositionTacticsPlayers(TacticsPlayer player1)
  {
    int playerId = player1.PlayerID;
    player1.PlayerID = this.PlayerID;
    this.PlayerID = playerId;
  }

  private float GetMatchRating()
  {
    int num = (int) this.playerData.ClubId == (int) SeController.instance.match.fixtureInfo.home.clubDataID ? 1 : 0;
    TeamID key = TeamID.HOME;
    if (num == 0)
      key = TeamID.AWAY;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[key].players)
    {
      if (player.Value.attributes.id == this.playerData.Id)
      {
        float matchRating = player.Value.form.get(SeController.instance.time);
        if ((double) matchRating == 0.0)
          matchRating = -1f;
        return matchRating;
      }
    }
    if (this.SubbedOff)
      return this.playerMatchRating;
    Array.IndexOf<int>(TacticsController.GetInstance().GetTacticsReference().lineUp, this.LineupIndex);
    return 0.0f;
  }

  public float GetPlayerFitness()
  {
    if (!TacticsController.IsMatchTactics)
      return (float) this.playerData.Fitness;
    int num = (int) this.playerData.ClubId == (int) SeController.instance.match.fixtureInfo.home.clubDataID ? 1 : 0;
    TeamID key = TeamID.HOME;
    if (num == 0)
      key = TeamID.AWAY;
    float playerFitness = SeController.instance.match.teams[key].GetFitnessByID(this.playerData.Id);
    if ((double) playerFitness == 0.0)
      playerFitness = TacticsController.GetInstance().MatchPlayerStats[this.LineupIndex + 1].fitness;
    return playerFitness;
  }

  private void Update()
  {
    if (this.matchTactics)
      this.UpdatePlayer();
    if (!this.DoWeNeedToCheckDragIsValid)
      return;
    if (!this.HasDragReachedValidEnd)
    {
      this.ResetPlayer();
      this.RefreshCollider();
      this.HasDragReachedValidEnd = true;
      this.DoWeNeedToCheckDragIsValid = false;
    }
    else
      this.DoWeNeedToCheckDragIsValid = false;
  }

  private void OnPlayerBoosted(int playerID)
  {
    if (this.playerData.Id != playerID)
      return;
    this.UpdateAfterBoost();
  }

  private void InitReferences()
  {
    this.moraleInfo = this.transform.Find("MoraleInfoRowPanel").gameObject;
    this.originalParent = this.transform.parent.gameObject;
    this.childIndex = this.transform.GetSiblingIndex();
  }

  public void DisableObjectsForOppositionPlayer()
  {
    if ((UnityEngine.Object) this.moraleInfo == (UnityEngine.Object) null)
      this.InitReferences();
    this.moraleInfo.SetActive(false);
    this.transform.Find("Chemistry").gameObject.SetActive(false);
  }

  public void InitPlayer(
    int playerID,
    int lineupIndex,
    TacticsController.TacticsUsage tacticsArea,
    TacticsGridSpace occupiedSpace = null)
  {
    if (TacticsController.IsMatchTactics && this.playerData != null && this.playerData.Id != playerID)
      this.idToSwapWith = this.playerData.Id;
    this.playerData = Game.playerData(playerID);
    if (global::UI.Mode == GameMode.International)
      this.internationalPlayer = InternationalController.Instance.PlayerController.CreateOrGetPlayer(this.playerData);
    this.matchTactics = TacticsController.IsMatchTactics;
    this.playerStartPosition = this.transform.position;
    this.PlayerID = playerID;
    this.LineupIndex = lineupIndex;
    this.TacticsArea = tacticsArea;
    this.InstructionRoles = TacticsController.GetInstance().GetInstructionRoles(this.PlayerID);
    this.playerPosition = this.playerData.Position;
    this.preferredPosition = this.playerData.PreferredPosition;
    this.playerMatchRating = this.matchTactics ? this.GetMatchRating() : -1f;
    this.playerFitness = this.matchTactics ? this.GetPlayerFitness() : (float) this.Fitness;
    if (global::UI.IsClubMode)
    {
      if (this.playerData == null)
        CrashReportLogging.Log($"club player has no PlayerData object - ({playerID})");
      else if (this.playerData.StatusInfo == null)
        CrashReportLogging.Log($"club player has no StatusInfo object - {this.playerData.Name} ({this.playerData.Id})");
      else if (this.playerData.StatusInfo.Cohesion == null)
        CrashReportLogging.Log($"club player has no Cohesion object - {this.playerData.Name} ({this.playerData.Id})");
    }
    else if (this.internationalPlayer == null)
      CrashReportLogging.Log($"int player has no InternationalPlayer object - ({playerID})");
    else if (this.internationalPlayer.Cohesion == null)
      CrashReportLogging.Log($"int player has no Cohesion object - {this.internationalPlayer.Data.Name} ({this.internationalPlayer.ID})");
    this.PlayerCohesion = this.Cohesion.Total;
    this.PlayerCohesionTraining = this.Cohesion.TrainingAmount;
    this.PlayerCohesionTactics = this.Cohesion.MatchAmount;
    this.PlayerMorale = (int) this.Morale;
    this.PotentialSubOff = false;
    this.Injured = !this.matchTactics ? this.playerData.IsInjured : this.Injured || this.playerData.IsInjured;
    if (global::UI.Mode == GameMode.Club)
    {
      this.Absent = this.playerData.IsAbsentFromSquad;
      this.IsOnInternationalDuty = this.playerData.IsOnInternationalDuty;
    }
    else
    {
      this.Absent = false;
      this.IsOnInternationalDuty = false;
    }
    this.spaceOccupied = occupiedSpace;
    this.playerRating = App.instance.matchdayBoost == null ? (float) this.playerData.DisplayRating : (!App.instance.matchdayBoost.GetSelectedPreMatchBoostPlayers().Contains(playerID) ? (float) this.playerData.DisplayRating : (float) App.instance.matchdayBoost.GetSelectedPreMatchNewRating(playerID));
    if (this.LineupIndex < 11 && this.LineupIndex != -1)
    {
      int formationid = (int) TacticsController.GetInstance().GetTacticsReference().inst.formationid;
      ME.Data.FormationPosData[] posData = FormationData.Formations[formationid].PosData;
      this.positionColour = Helpers.GetPositionColour((int) Tactics.GetFormationPosition(posData[this.LineupIndex].pos));
      this.positionString = Helpers.getFormationPositionName(posData[this.LineupIndex]);
      this.outOfPositionColour = this.GetOutOfPosition(this.playerPosition, posData[this.LineupIndex].pos[0], posData[this.LineupIndex].pos[1]);
      this.playerRoles = TacticsController.GetInstance().GetPlayerRoles(this.LineupIndex);
      this.PlayerRoleIndex = TacticsController.GetInstance().GetTacticsReference().inst.playerRoles[this.LineupIndex].value;
      if (this.PlayerRoleIndex > this.playerRoles.Count - 1)
        this.PlayerRoleIndex = 0;
      this.CurrentPlayerRole = this.playerRoles[this.PlayerRoleIndex];
      TacticsController.GetInstance().SetPlayerRole(this.LineupIndex, this.PlayerRoleIndex);
    }
    else
    {
      this.positionColour = this.playerData.PositionColour;
      this.positionString = this.preferredPosition <= 0 ? Helpers.GetPlayerPositionString(this.playerPosition) : Helpers.GetPlayerPositionString(this.preferredPosition);
      this.outOfPositionColour = this.inPositionColor;
    }
    if (!TacticsController.GetInstance().TacticsPlayers.Contains(this))
      TacticsController.GetInstance().TacticsPlayers.Add(this);
    if (TacticsController.IsMatchTactics)
      this.SetSubOffImage(this.SubbedOff || this.PotentialSubOff);
    this.InitPlayerVisuals();
  }

  public void InitPlayerVisuals()
  {
    try
    {
      this.transform.Find("Condition").GetComponent<ProgressBar>().currentAmount = 0.0f;
      this.transform.Find("Condition").GetComponent<ProgressBar>().maxAmount = 100f;
      this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
      this.transform.Find("Name/Text").GetComponent<TextMeshProUGUI>().text = Game.playerData(this.PlayerID).GetSurname(true);
      ImageController.GetInstance().LoadImage(this.PlayerID, this.transform.Find("Circled/PlayerImage").GetComponent<Image>(), ImageType.Player);
      this.transform.Find("Name").GetComponent<Image>().color = this.outOfPositionColour;
      this.transform.Find("Position").GetComponent<Image>().color = this.positionColour;
      if ((UnityEngine.Object) this.transform.Find("Position/Text").GetComponent<TextMeshProUGUI>() != (UnityEngine.Object) null)
        this.transform.Find("Position/Text").GetComponent<TextMeshProUGUI>().text = this.positionString;
      else
        this.transform.Find("Position/Text").GetComponent<Text>().text = this.positionString;
      this.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
      if ((UnityEngine.Object) this.moraleInfo == (UnityEngine.Object) null)
        this.InitReferences();
      if ((UnityEngine.Object) this.moraleInfo != (UnityEngine.Object) null)
      {
        this.moraleInfo.transform.Find("Donut/Image").GetComponent<Image>().sprite = global::UI.GetInstance().GetMoralSprite(this.PlayerMorale);
        this.moraleInfo.transform.Find("Donut").GetComponent<Image>().fillAmount = (float) this.PlayerMorale / 10f;
        this.moraleInfo.transform.Find("Donut").GetComponent<Image>().color = Helpers.GetDonutFillColour(this.transform.Find("MoraleInfoRowPanel/Donut").GetComponent<Image>().fillAmount);
      }
      else
        Debug.LogError((object) ("Morale info couln't be assigned on gameobject " + this.gameObject.name));
      this.transform.Find("Chemistry/Text").GetComponent<TextMeshProUGUI>().text = this.PlayerCohesion.ToString();
      this.transform.Find("Injury").gameObject.SetActive(this.Injured);
      this.transform.Find("absent").gameObject.SetActive(this.Absent);
      this.transform.Find("international").gameObject.SetActive(this.IsOnInternationalDuty);
      this.ratingIcon.Populate(this.playerRating);
      if (this.matchTactics)
      {
        this.SetSubOffImage(this.SubbedOff || this.PotentialSubOff);
        this.transform.Find("RC").gameObject.SetActive(this.SentOff || this.YellowCardCount == 2);
        this.transform.Find("YC").gameObject.SetActive(this.YellowCardCount == 1);
        this.transform.Find("MatchRating").gameObject.SetActive(true);
        if ((double) this.playerMatchRating > 0.0)
        {
          this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().text = this.playerMatchRating.ToString("F1");
          this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = App.instance.getColourForText(this.playerMatchRating);
        }
        else
        {
          this.transform.Find("MatchRating/Square/Number").GetComponent<TextMeshProUGUI>().text = "-";
          this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
        }
      }
      else
      {
        this.transform.Find("MatchRating").gameObject.SetActive(false);
        this.transform.Find("RC").gameObject.SetActive(this.Suspended);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error populating morale of {this.playerData.FullName}|{ex.ToString()}");
    }
  }

  public void UpdatePlayer()
  {
    if (this.LineupIndex < 11 && this.LineupIndex != -1)
    {
      this.positionColour = Helpers.GetPositionColour((int) Tactics.GetFormationPosition(CustomFormationController.GetInstance().CurrentFormation[this.LineupIndex].pos));
      this.positionString = Helpers.getFormationPositionName(CustomFormationController.GetInstance().CurrentFormation[this.LineupIndex]);
      this.outOfPositionColour = this.GetOutOfPosition(this.playerPosition, CustomFormationController.GetInstance().CurrentFormation[this.LineupIndex].pos[0], CustomFormationController.GetInstance().CurrentFormation[this.LineupIndex].pos[1]);
      this.playerRoles = TacticsController.GetInstance().GetUpdatedPlayerRoles(this.LineupIndex);
      this.PlayerRoleIndex = TacticsController.GetInstance().GetPlayerRoleIndex(this.LineupIndex);
      this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
      this.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
      if (this.PlayerRoleIndex > this.playerRoles.Count - 1)
        this.PlayerRoleIndex = 0;
      this.CurrentPlayerRole = this.playerRoles[this.PlayerRoleIndex];
    }
    else
    {
      this.GetComponent<Animation>().Play("CardReset");
      this.positionColour = Game.playerData(this.PlayerID).PositionColour;
      this.positionString = Helpers.GetPlayerPositionString(this.preferredPosition);
      this.outOfPositionColour = this.inPositionColor;
      this.playerRoles.Clear();
      this.CurrentPlayerRole = Tactics.PlayerRoles.EMPTY;
      this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
      this.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
    }
    this.UpdatePlayerVisuals();
  }

  public int GetPlayerPosition() => this.playerPosition;

  private void UpdateAfterBoost()
  {
    PlayerData playerData = Game.playerData(this.PlayerID);
    this.playerFitness = this.matchTactics ? this.GetPlayerFitness() : (float) this.Fitness;
    this.PlayerCohesion = this.Cohesion.Total;
    this.PlayerCohesionTraining = this.Cohesion.TrainingAmount;
    this.PlayerCohesionTactics = this.Cohesion.MatchAmount;
    this.PlayerMorale = (int) this.Morale;
    this.Injured = playerData.IsInjured;
    this.InitPlayerVisuals();
  }

  private void UpdatePlayerVisuals()
  {
    if (this.matchTactics)
    {
      this.playerFitness = this.GetPlayerFitness();
      this.playerMatchRating = this.GetMatchRating();
    }
    this.transform.Find("Name").GetComponent<Image>().color = this.outOfPositionColour;
    this.transform.Find("Position").GetComponent<Image>().color = this.positionColour;
    this.transform.Find("Position/Text").GetComponent<TextMeshProUGUI>().text = this.positionString;
    this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
    this.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
    if (!TacticsController.IsMatchTactics)
      return;
    this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
    this.transform.Find("RC").gameObject.SetActive(this.SentOff || this.YellowCardCount == 2);
    this.transform.Find("YC").gameObject.SetActive(this.YellowCardCount == 1);
    this.transform.Find("Injury").gameObject.SetActive(this.Injured);
    if ((double) this.playerMatchRating > 0.0)
    {
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().text = this.playerMatchRating.ToString("F1");
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = App.instance.getColourForText(this.playerMatchRating);
    }
    else
    {
      this.transform.Find("MatchRating/Square/Number").GetComponent<TextMeshProUGUI>().text = "-";
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
    }
  }

  public void UpdateMatchStats()
  {
    Array.IndexOf<int>(TacticsController.GetInstance().GetTacticsReference().lineUp, this.LineupIndex);
    this.playerMatchRating = this.GetMatchRating();
    this.playerFitness = this.GetPlayerFitness();
    this.transform.Find("RC").gameObject.SetActive(this.SentOff || this.YellowCardCount == 2);
    this.transform.Find("YC").gameObject.SetActive(this.YellowCardCount == 1);
    this.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = this.playerFitness;
    this.transform.Find("Injury").gameObject.SetActive(this.Injured);
    if (this.SubbedOff)
      this.GetComponent<CanvasGroup>().alpha = 0.7f;
    else
      this.GetComponent<CanvasGroup>().alpha = 1f;
    if ((double) this.playerMatchRating > 0.0)
    {
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().text = this.playerMatchRating.ToString("F1");
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = App.instance.getColourForText(this.playerMatchRating);
    }
    else
    {
      this.transform.Find("MatchRating/Square/Number").GetComponent<TextMeshProUGUI>().text = "-";
      this.transform.Find("MatchRating/Square/Number").GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
    }
  }

  public void SetLineupIndex(int lineupIndex) => this.LineupIndex = lineupIndex;

  public void OnPointerDown(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.mouseOffset = this.transform.position - UnityEngine.Input.mousePosition;
    if (!(this.transform.position != this.playerStartPosition))
      return;
    this.playerStartPosition = this.transform.position;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    CrashReportLogging.LogToThirdParty("Clicked on PlayerID: " + this.PlayerID.ToString());
    if ((UnityEngine.Object) TacticsScreen.Instance == (UnityEngine.Object) null)
      CrashReportLogging.LogToThirdParty("tactics screen instance = null");
    if (!this.matchTactics)
    {
      if (!((UnityEngine.Object) TacticsScreen.playerDragged == (UnityEngine.Object) null))
        return;
      ModalController.Instance().ShowPlayerProfileModal(this.PlayerID);
    }
    else
    {
      if (!((UnityEngine.Object) TacticsScreen.playerDragged == (UnityEngine.Object) null))
        return;
      CrashReportLogging.LogToThirdParty("Match State " + SeController.instance.match.finished.ToString());
      if (SeController.instance.match.finished != 0)
        return;
      if ((UnityEngine.Object) ModalController.Instance() != (UnityEngine.Object) null)
        CrashReportLogging.LogToThirdParty("Modal Controller is null");
      ModalController.Instance().ShowPlayerProfileMatchModal(this.PlayerID);
    }
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.GetComponent<Animation>().Play("CardDrag");
    this.StartDrag();
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.GetComponent<Animation>().PlayQueued("CardDrop");
    this.GetComponent<Animation>().PlayQueued("CardReset");
    AudioController.Instance.PlayTacticsPlayerDrop();
    this.EndDrag(eventData);
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.MouseDrag();
  }

  private void StartDrag()
  {
    this.layoutElement.ignoreLayout = true;
    this.canvas.overrideSorting = true;
    TacticsScreen.playerDragged = (TacticsPlayer) null;
    this.DoWeNeedToCheckDragIsValid = true;
    this.HasDragReachedValidEnd = false;
    this.canvasGroup.blocksRaycasts = false;
  }

  private void MouseDrag()
  {
    TacticsScreen.playerDragged = this;
    this.currentMousePosition = (Vector2) (UnityEngine.Input.mousePosition + this.mouseOffset);
    this.transform.position = (Vector3) this.currentMousePosition;
  }

  private void EndDrag(PointerEventData eventData)
  {
    this.layoutElement.ignoreLayout = false;
    this.canvas.overrideSorting = false;
    bool flag = false;
    if (Physics2D.RaycastNonAlloc((Vector2) UnityEngine.Input.mousePosition, Vector2.zero, this.hits2D) > 0)
    {
      for (int index = 0; index < this.hits2D.Length; ++index)
      {
        RaycastHit2D raycastHit2D = this.hits2D[index];
        if ((UnityEngine.Object) raycastHit2D.transform != (UnityEngine.Object) null)
        {
          TacticsPlayer component1;
          if ((UnityEngine.Object) raycastHit2D.transform != (UnityEngine.Object) this.transform && raycastHit2D.transform.TryGetComponent<TacticsPlayer>(out component1))
          {
            this.HitAnotherPlayer(component1);
            flag = true;
            break;
          }
          TacticsGridSpace component2;
          if (raycastHit2D.transform.TryGetComponent<TacticsGridSpace>(out component2))
          {
            this.HitEmptySpace(component2, this.spaceOccupied);
            flag = true;
            break;
          }
        }
      }
      this.RefreshCollider();
    }
    if (!flag)
      this.ResetPlayer();
    this.DoWeNeedToCheckDragIsValid = false;
    this.HasDragReachedValidEnd = true;
    this.canvasGroup.blocksRaycasts = true;
    TacticsScreen.playerDragged = (TacticsPlayer) null;
  }

  public void ResetPlayer()
  {
    this.transform.SetParent(this.originalParent.transform);
    this.SetSibling();
    this.transform.position = this.playerStartPosition;
  }

  private void HitEmptySpace(TacticsGridSpace newSpace, TacticsGridSpace oldSpace)
  {
    if (this.TacticsArea == TacticsController.TacticsUsage.LINEUP && (this.playerPosition & 1) == 0)
    {
      if (this.CanMoveToEmptySpace(newSpace))
      {
        Vector3 newPosition = new Vector3(newSpace.transform.position.x, newSpace.transform.position.y, 540f);
        newSpace.occupied = true;
        oldSpace.occupied = false;
        this.spaceOccupied = newSpace;
        this.transform.SetParent(this.originalParent.transform);
        this.SetSibling();
        newSpace.UpdateVisual();
        oldSpace.UpdateVisual();
        this.MoveToEmptySpace(newPosition);
        this.UpdatePlayer();
        TacticsController.Instance.hasFormationBeenAltered = true;
        if (!TacticsController.IsMatchTactics)
          CustomFormationController.Instance.SoftSaveCustomFormation();
      }
      else
        this.ResetPlayer();
    }
    else
      this.ResetPlayer();
    newSpace.RefreshCollider();
    this.RefreshCollider();
  }

  public void SwapGridSection(TacticsPlayer swappingWith)
  {
    TacticsGridSpace spaceOccupied = this.spaceOccupied;
    this.spaceOccupied = swappingWith.spaceOccupied;
    swappingWith.spaceOccupied = spaceOccupied;
  }

  private bool CanMoveToEmptySpace(TacticsGridSpace newSpace)
  {
    if ((UnityEngine.Object) newSpace == (UnityEngine.Object) null || (UnityEngine.Object) this.spaceOccupied == (UnityEngine.Object) null)
      return false;
    int num1 = CustomFormationController.Instance.GetColumnCount(newSpace.positionY) + 1;
    int num2 = CustomFormationController.Instance.GetWingCount(newSpace.AssignedGridSection) + 1;
    int num3 = CustomFormationController.Instance.GetPositionCount(this.spaceOccupied.AssignedPositionSection) - 1;
    int minimumPositionCount = CustomFormationController.Instance.GetMinimumPositionCount(this.spaceOccupied.AssignedPositionSection);
    int curDefenceCentral = CustomFormationController.Instance.curDefenceCentral;
    if (newSpace.positionY == 2 && newSpace.positionX > 0 && newSpace.positionX < 6)
      ++curDefenceCentral;
    else if (this.spaceOccupied.positionY == 2 && this.spaceOccupied.positionX > 0 && this.spaceOccupied.positionX < 6)
      --curDefenceCentral;
    if (this.spaceOccupied.AssignedGridSection != newSpace.AssignedGridSection && num2 > 3)
    {
      CustomFormationController.Instance.ShowWingError(newSpace.AssignedGridSection);
      return false;
    }
    if (this.spaceOccupied.positionY != newSpace.positionY && num1 > 5)
    {
      CustomFormationController.ShowColumnError();
      return false;
    }
    if (this.spaceOccupied.AssignedPositionSection != newSpace.AssignedPositionSection && num3 < minimumPositionCount)
    {
      CustomFormationController.Instance.ShowPositionError(this.spaceOccupied.AssignedPositionSection);
      return false;
    }
    if (curDefenceCentral >= 2)
      return true;
    CustomFormationController.Instance.ShowDefenceCenterError();
    return false;
  }

  private void HitAnotherPlayer(TacticsPlayer playerHit)
  {
    if (this.PositionsCanSwap(playerHit))
    {
      if (TacticsController.IsMatchTactics)
      {
        if (TacticsController.GetInstance().SwapPlayersMatch(this, playerHit))
        {
          this.SwapWithPlayer(playerHit);
          TacticsScreen.Instance.UpdateTeamCohesion();
        }
        else
          this.ResetPlayer();
      }
      else
      {
        this.SwapWithPlayer(playerHit);
        TacticsController.GetInstance().SwapPlayer(this, playerHit);
        TacticsScreen.Instance.UpdateTeamCohesion();
      }
      playerHit.RefreshCollider();
      this.RefreshCollider();
    }
    else
    {
      if (this.SubbedOff || (UnityEngine.Object) playerHit != (UnityEngine.Object) null && playerHit.SubbedOff)
        Helpers.ShowToast(Translation.GetText("swaperr-subbed-off-player-on-pitch"));
      if (this.SentOff || (UnityEngine.Object) playerHit != (UnityEngine.Object) null && playerHit.SentOff)
        Helpers.ShowToast(Translation.GetText("swaperr-sent-off-player-off-pitch"));
      if (!TacticsController.Instance.SubsLeft())
        Helpers.ShowToast(Translation.GetText("swaperr-used-subs"));
      if ((UnityEngine.Object) playerHit != (UnityEngine.Object) null)
        playerHit.RefreshCollider();
      this.RefreshCollider();
      this.ResetPlayer();
    }
  }

  private void RefreshCollider() => Physics2D.SyncTransforms();

  public void SwapWithPlayer(TacticsPlayer playerHit)
  {
    Vector3 position = playerHit.transform.position;
    Transform transform1 = playerHit.originalParent.transform;
    int childIndex1 = playerHit.childIndex;
    TacticsGridSpace spaceOccupied1 = playerHit.spaceOccupied;
    Vector3 playerStartPosition = this.playerStartPosition;
    Transform transform2 = this.originalParent.transform;
    int childIndex2 = this.childIndex;
    TacticsGridSpace spaceOccupied2 = this.spaceOccupied;
    this.spaceOccupied = spaceOccupied1;
    if (this.childIndex < childIndex1)
    {
      playerHit.MoveToNewPlayerPosition(playerStartPosition, transform2, childIndex2, spaceOccupied2);
      this.MoveToNewPlayerPosition(position, transform1, childIndex1, spaceOccupied1);
    }
    else
    {
      this.MoveToNewPlayerPosition(position, transform1, childIndex1, spaceOccupied1);
      playerHit.MoveToNewPlayerPosition(playerStartPosition, transform2, childIndex2, spaceOccupied2);
    }
    TacticsController.Instance.hasLineupBeenChanged = true;
  }

  private void SetSibling()
  {
    if (this.childIndex == this.transform.parent.childCount - 1)
      this.transform.SetSiblingIndex(this.childIndex - 1);
    else
      this.transform.SetSiblingIndex(this.childIndex);
  }

  private void MoveToNewPlayerPosition(
    Vector3 newPosition,
    Transform parent,
    int childIndex,
    TacticsGridSpace newTacticSpace)
  {
    this.playerStartPosition = newPosition;
    this.transform.position = this.playerStartPosition;
    this.transform.SetParent(parent);
    this.originalParent = parent.gameObject;
    this.transform.localScale = new Vector3(1f, 1f, 1f);
    this.childIndex = childIndex;
    this.SetSibling();
    this.spaceOccupied = newTacticSpace;
  }

  private void MoveToEmptySpace(Vector3 newPosition)
  {
    this.playerStartPosition = newPosition;
    this.transform.position = this.playerStartPosition;
    RectTransform component = this.GetComponent<RectTransform>();
    component.anchoredPosition3D = new Vector3(component.anchoredPosition3D.x, component.anchoredPosition3D.y, 540f);
    CustomFormationController.GetInstance().UpdateCurrentFormation(this.LineupIndex, this.spaceOccupied);
  }

  private bool PositionsCanSwap(TacticsPlayer swappingPlayer)
  {
    bool flag1 = this.TacticsArea == TacticsController.TacticsUsage.LINEUP && swappingPlayer.TacticsArea == TacticsController.TacticsUsage.LINEUP;
    if ((UnityEngine.Object) swappingPlayer == (UnityEngine.Object) null || !TacticsController.Instance.SubsLeft() && !flag1)
      return false;
    int num = (this.playerPosition & 1) != 0 ? 1 : 0;
    bool flag2 = (swappingPlayer.playerPosition & 1) != 0;
    bool flag3 = (num & (flag2 ? 1 : 0)) != 0;
    bool flag4 = num == 0 && !flag2;
    bool flag5 = this.TacticsArea != TacticsController.TacticsUsage.LINEUP && swappingPlayer.TacticsArea != 0;
    bool flag6 = !this.SubbedOff && !swappingPlayer.SubbedOff;
    bool flag7 = !this.SentOff && !swappingPlayer.SentOff;
    return (flag3 | flag4 | flag5) & flag6 && flag7 | flag1;
  }

  private Color GetOutOfPosition(int playerPos, int x, int y)
  {
    int num1 = 1;
    byte num2 = 100;
    for (int index = 0; index < 16 /*0x10*/; ++index)
    {
      if (index > 0)
        num1 <<= 1;
      if ((playerPos & num1) != 0)
      {
        byte num3 = FormationData.Grid_outtapos_multi[index, y, x];
        if ((int) num3 < (int) num2)
          num2 = num3;
      }
    }
    if (num2 <= (byte) 1)
      return this.inPositionColor;
    return num2 < (byte) 15 ? this.outPositionColor : this.incorrectPositionColor;
  }

  public void ShouldSubOnBeOn()
  {
    if (!TacticsController.GetInstance().InStartingLineUp(this.PlayerID))
      return;
    this.transform.Find("SubOn").gameObject.SetActive(false);
  }

  public void CheckIfSubbed()
  {
    if (!this.transform.Find("SubOn").gameObject.activeInHierarchy)
      return;
    TacticsController.GetInstance().SetSubbedOn(this.PlayerID);
  }

  public bool IsPotentialSubOn() => this.transform.Find("SubOn").gameObject.activeInHierarchy;

  public void SetSubOnImage(bool on) => this.transform.Find("SubOn").gameObject.SetActive(on);

  public void SetSubOffImage(bool on)
  {
    this.transform.Find("SubOff").gameObject.SetActive(on);
    if (!this.PotentialSubOff || on)
      return;
    this.transform.Find("SubOff").gameObject.SetActive(true);
  }

  public bool StatsStillValid()
  {
    return (double) this.Fitness == (double) this.playerFitness && (int) this.Morale == this.PlayerMorale && this.Cohesion.Total == this.PlayerCohesion;
  }
}
