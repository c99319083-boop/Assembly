// Decompiled with JetBrains decompiler
// Type: TacticsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using SMSeries.UI;
using SMSeries.UI.TeamScreen.Tactics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class TacticsScreen : MonoBehaviour
{
  private static TacticsScreen instance;
  public static TacticsPlayer playerDragged;
  [SerializeField]
  private Button saveFormationButton;
  [SerializeField]
  private Button boostsButton;
  [SerializeField]
  private Button rolesButton;
  [SerializeField]
  private Button autoPickButton;
  [SerializeField]
  private Button instructionsButton;
  [SerializeField]
  private Button formationButton;
  [SerializeField]
  private ProgressionBar chemestryProgressBar;
  [SerializeField]
  private GameObject playerRolesPanel;
  [SerializeField]
  private GameObject helperRow;
  [Header("Match Engine")]
  [SerializeField]
  private GameObject formationModal;
  [SerializeField]
  private GameObject instructionsModal;
  [SerializeField]
  private GameObject playerRolesModal;
  [SerializeField]
  private List<Image> pitchLines;
  [Header("Desktop")]
  [SerializeField]
  private TeamInfoPanel teamInfoPanel;
  [SerializeField]
  private TMP_Text noUpcomingFixtureText;
  public bool setCustomFormation;
  public GameObject tacticsContainerTop;
  public GameObject tacticsContainerBottom;
  public Text teamCohesionBeforeBoost;
  private Transform blankSpaceContainer;
  private GameObject posZones;
  private RectTransform formationContainer;
  private GameObject subsContainer;
  private Transform squadContainer;
  private byte formationID;
  private float menatalityValue;
  private float backlineValue;
  private GameObject instructionsScreen;
  private bool initialised;
  public bool hasFormationChanged;

  public static TacticsScreen Instance
  {
    get
    {
      if ((UnityEngine.Object) TacticsScreen.instance == (UnityEngine.Object) null)
        TacticsScreen.instance = TacticsParent.Instance.GetComponent<TacticsScreen>();
      if ((UnityEngine.Object) TacticsScreen.instance == (UnityEngine.Object) null)
        TacticsScreen.instance = TacticsParent.Instance.GetComponentInChildren<TacticsScreen>();
      return TacticsScreen.instance;
    }
  }

  private IEnumerator Start()
  {
    yield return (object) new WaitForEndOfFrame();
    global::Tactics.RefreshFormationPositionNames();
    this.InitScreen();
  }

  private void Update()
  {
    if (!((UnityEngine.Object) this.posZones != (UnityEngine.Object) null))
      return;
    if ((UnityEngine.Object) TacticsScreen.playerDragged != (UnityEngine.Object) null && !this.posZones.activeInHierarchy)
      this.posZones.SetActive(true);
    if (!((UnityEngine.Object) TacticsScreen.playerDragged == (UnityEngine.Object) null) || !this.posZones.activeInHierarchy)
      return;
    this.posZones.SetActive(false);
  }

  private void OnEnable()
  {
    TacticsController.GetInstance().FixFormationIfInvalid();
    if (this.initialised)
    {
      this.CloseAllPanels();
      if (!TacticsController.IsMatchTactics && this.ScreenNeedsUpdate())
      {
        TacticsController.Instance = (TacticsController) null;
        this.UpdateTacticsScreen();
      }
    }
    if (TacticsController.IsMatchTactics && TacticsControlParentSM.Instance.AreControlsVisible())
      TacticsController.Instance.CacheModifiedTactics();
    TacticsController.OnFormationChanged += new Action<int>(this.ChangeFormation);
    CustomFormationController.OnSoftSaveFormation += new System.Action(this.UpdateSoftSaveUI);
    this.PopulateOpposition(global::UI.IsClubMode ? Game.instance.CurrentManagedClubId : (short) Game.instance.CurrentManagedAssociationId);
  }

  private void OnDisable()
  {
    TacticsController.OnFormationChanged -= new Action<int>(this.ChangeFormation);
    CustomFormationController.OnSoftSaveFormation -= new System.Action(this.UpdateSoftSaveUI);
  }

  private void PopulateOpposition(short managedTeamID)
  {
    if (TacticsController.IsMatchTactics)
      return;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(managedTeamID, global::UI.Mode);
    bool flag = nextFixtureForTeam != null && nextFixtureForTeam.fixture != (Fixture) null;
    if (flag)
    {
      short num = nextFixtureForTeam.fixture.OpponentId(managedTeamID);
      if (global::UI.IsClubMode)
        this.teamInfoPanel.Populate(Game.clubData(num));
      else
        this.teamInfoPanel.Populate(Game.GetInternationalTeam((int) num));
    }
    this.teamInfoPanel.gameObject.SetActive(flag);
    this.noUpcomingFixtureText.gameObject.SetActive(!flag);
  }

  private bool ScreenNeedsUpdate()
  {
    return TacticsController.GameMode != global::UI.Mode || (int) TacticsController.CurrentTeamID != (int) global::UI.GetInstance().GetUserTeamIdFromGameMode() || !TacticsController.GetInstance().TacticsAreValid();
  }

  public void InitScreen()
  {
    if (!this.initialised)
    {
      if (!TacticsController.IsMatchTactics)
      {
        this.InitReferences();
        TacticsController.GetInstance().InitMainSceneTactics(true);
      }
      this.InitTacticsScreen();
    }
    if (!TacticsController.IsMatchTactics)
      return;
    TacticsController.GetInstance().GetTacticsReference();
    this.ReInitialiseTactics();
  }

  public void HidePitchLines()
  {
    for (int index = 0; index < this.pitchLines.Count; ++index)
      this.pitchLines[index].enabled = false;
  }

  public void ShowPitchLines()
  {
    for (int index = 0; index < this.pitchLines.Count; ++index)
      this.pitchLines[index].enabled = true;
  }

  public void CallAnimationsForTactics()
  {
    foreach (Component component in this.tacticsContainerTop.transform)
      component.GetComponent<Animator>().Play("StrategyBoxShow");
    foreach (Component component in this.tacticsContainerBottom.transform)
      component.GetComponent<Animator>().Play("StrategyBoxShow");
  }

  private void InitReferences()
  {
    this.formationContainer = this.transform.Find("ScreenContainer/ScreenContent/TacticPitch/Formation").GetComponent<RectTransform>();
    this.subsContainer = this.transform.Find("ScreenContainer/ScreenContent/Subs").gameObject;
    this.blankSpaceContainer = this.transform.Find("ScreenContainer/ScreenContent/TacticPitch/Formation/BlankSpace");
    this.posZones = this.transform.Find("ScreenContainer/ScreenContent/PosZones").gameObject;
    this.formationButton.onClick.AddListener(new UnityAction(this.OnClickFormationsButton));
    if ((UnityEngine.Object) this.instructionsButton != (UnityEngine.Object) null)
      this.instructionsButton.onClick.AddListener(new UnityAction(this.OnClickInstructionsButton));
    this.rolesButton.onClick.AddListener(new UnityAction(this.OnClickRolesButton));
    if ((UnityEngine.Object) this.saveFormationButton != (UnityEngine.Object) null)
      this.saveFormationButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowSaveFormationModal));
    if ((UnityEngine.Object) this.boostsButton != (UnityEngine.Object) null)
      this.boostsButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowBoostSquadModal()));
    this.squadContainer = this.transform.Find("ScreenContainer/ScreenContent/Squad/ScrollView/Viewport/Panel");
    this.chemestryProgressBar.Populate(0.0f, (float) Game.instance.CurrentManagedClub.TeamCohesion.StartingLineUpCohesion, 100f);
    if (!((UnityEngine.Object) this.autoPickButton != (UnityEngine.Object) null))
      return;
    this.autoPickButton.onClick.AddListener(new UnityAction(this.AutoPickTeam));
  }

  private void OnClickFormationsButton()
  {
    if (TacticsController.IsMatchTactics)
      this.formationModal.SetActive(!this.formationModal.activeSelf);
    else
      ModalController.Instance().ShowFormationSelectModal();
  }

  private void OnClickInstructionsButton()
  {
    if (TacticsController.IsMatchTactics)
      this.instructionsModal.SetActive(!this.instructionsModal.activeSelf);
    else
      ModalController.Instance().ShowTeamInstructionsModal();
  }

  private void OnClickRolesButton()
  {
    if (TacticsController.IsMatchTactics)
      this.playerRolesModal.SetActive(!this.playerRolesModal.activeSelf);
    else
      ModalController.Instance().ShowTeamRolesSelectModal();
  }

  public void InitTacticsScreen()
  {
    if (TacticsController.IsMatchTactics)
      this.InitReferences();
    Translation.TranslateTacticsScreen(this.gameObject);
    this.formationID = TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText((int) this.formationID));
    this.menatalityValue = (float) TacticsController.GetInstance().GetTacticsReference().inst.mentality.value;
    this.backlineValue = (float) TacticsController.GetInstance().GetTacticsReference().inst.backline.value;
    this.InitBlankSpaces();
    this.InitPlayersOnPitch();
    this.InitSubs();
    this.UpdateTeamCohesion();
    if (!TacticsController.IsMatchTactics)
      this.InitSquad();
    else
      this.InitMatchTacticsScreen();
    TacticsController.Instance.AutoPickIfInvalid();
    this.initialised = true;
  }

  public void UpdateTacticsScreen()
  {
    TacticsController.GetInstance().InitMainSceneTactics();
    this.RefreshTacticsVisuals();
  }

  public void RefreshTacticsVisuals()
  {
    this.InitBlankSpaces();
    this.InitPlayersOnPitch();
    this.InitSubs();
    this.InitSquad();
    this.UpdateTeamCohesion();
  }

  private void InitMatchTacticsScreen()
  {
    if ((UnityEngine.Object) TacticsParent.Instance.instructionsPanel != (UnityEngine.Object) null)
      this.instructionsScreen = TacticsParent.Instance.instructionsPanel;
    this.squadContainer.gameObject.SetActive(false);
    if (!((UnityEngine.Object) this.saveFormationButton != (UnityEngine.Object) null))
      return;
    this.saveFormationButton.gameObject.SetActive(false);
  }

  public bool DoesPlayerHavePendingCustomFormation(TeamID team)
  {
    if (team != SeController.instance.match.managedTeam || !this.setCustomFormation || SeController.instance.IsMatchPaused)
      return false;
    this.setCustomFormation = false;
    return true;
  }

  private void AutoPickTeam() => TacticsController.GetInstance().AutoPickTeam();

  private void InitPlayersOnPitch()
  {
    float num1 = this.formationContainer.rect.width / 9f;
    float num2 = this.formationContainer.rect.height / 7f;
    float num3 = num1 / 2f;
    Formation formation = FormationData.Formations[(int) this.formationID];
    int index1 = 0;
    int index2 = 0;
    while (index1 < this.formationContainer.transform.childCount - 1)
    {
      int playerID = TacticsController.GetInstance().GetPlayerIDTactics().lineUp[index1];
      if (playerID != -1)
      {
        int lineupIndex = index1;
        ME.Data.FormationPosData formationValues = formation.PosData[index2];
        int num4 = TacticsController.SwitchPosXFormationData(formationValues.pos[0]);
        double menatalityValue = (double) this.menatalityValue;
        int po1 = formationValues.pos[1];
        double backlineValue = (double) this.backlineValue;
        if (formationValues.pos[1] > 1)
        {
          int po2 = formationValues.pos[1];
        }
        float po3 = (float) formationValues.pos[1];
        if (index1 > 0)
          po3 -= 0.5f;
        Transform child = this.formationContainer.transform.GetChild(index1 + 1);
        RectTransform component = child.GetComponent<RectTransform>();
        component.anchorMin = new Vector2(0.0f, 0.5f);
        component.anchorMax = new Vector2(0.0f, 0.5f);
        component.anchoredPosition = new Vector2(num1 * po3 + num3, num2 * (float) num4);
        TacticsGridSpace occupiedSpace = CustomFormationController.GetInstance().TacticSpaces.FirstOrDefault<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.positionX == formationValues.pos[0] && i.positionY == formationValues.pos[1]));
        child.gameObject.SetActive(true);
        child.GetComponent<TacticsPlayer>().InitPlayer(playerID, lineupIndex, TacticsController.TacticsUsage.LINEUP, occupiedSpace);
      }
      ++index1;
      ++index2;
    }
    if (TacticsController.IsMatchTactics)
      this.PerformSubBoolValidityCheck();
    CustomFormationController.GetInstance().SetCurrentWingAndPositionCounts();
  }

  private void PerformSubBoolValidityCheck()
  {
    int num1 = 0;
    int num2 = 0;
    while (num1 < this.formationContainer.transform.childCount - 1)
    {
      TacticsPlayer component = this.formationContainer.transform.GetChild(num1 + 1).GetComponent<TacticsPlayer>();
      int indexInLineup1 = this.GetIndexInLineup(component.PlayerID, TacticsController.Instance.GetPlayerIDTactics().lineUp);
      int indexInLineup2 = this.GetIndexInLineup(component.PlayerID, TacticsController.Instance.MatchPlayerIdTactics.lineUp);
      if (indexInLineup1 != indexInLineup2 && indexInLineup1 < 11 && indexInLineup2 >= 11)
        component.SetSubOnImage(true);
      ++num1;
      ++num2;
    }
  }

  public int GetIndexInLineup(int val, int[] lineUp)
  {
    for (int indexInLineup = 0; indexInLineup < lineUp.Length; ++indexInLineup)
    {
      if (lineUp[indexInLineup] == val)
        return indexInLineup;
    }
    return -1;
  }

  private TacticsPlayer GetTacticsPlayerByID(int idToGet)
  {
    int num1 = 0;
    int num2 = 0;
    while (num1 < this.formationContainer.transform.childCount - 1)
    {
      TacticsPlayer component = this.formationContainer.transform.GetChild(num1 + 1).GetComponent<TacticsPlayer>();
      if (component.PlayerID == idToGet)
        return component;
      ++num1;
      ++num2;
    }
    return (TacticsPlayer) null;
  }

  private void InitBlankSpaces()
  {
    float x = this.formationContainer.rect.width / 9f;
    float y = this.formationContainer.rect.height / 7f;
    Vector2 vector2 = new Vector2(x, y);
    float num1 = x / 2f;
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) this.formationID].PosData;
    for (int index = 0; index < this.blankSpaceContainer.childCount; ++index)
    {
      RectTransform component = this.blankSpaceContainer.GetChild(index).GetComponent<RectTransform>();
      if (index < CustomFormationController.CustomFormationSpaces.Length)
      {
        FormationPosData formationValues = CustomFormationController.CustomFormationSpaces[index];
        int num2 = TacticsController.SwitchPosXFormationData(formationValues.pos[0]);
        double menatalityValue = (double) this.menatalityValue;
        int po1 = formationValues.pos[1];
        double backlineValue = (double) this.backlineValue;
        if (formationValues.pos[1] > 1)
        {
          int po2 = formationValues.pos[1];
        }
        float po3 = (float) formationValues.pos[1];
        if ((double) po3 > 1.0)
          po3 -= 0.5f;
        component.anchorMin = new Vector2(0.0f, 0.5f);
        component.anchorMax = new Vector2(0.0f, 0.5f);
        component.anchoredPosition = new Vector2(x * po3 + num1, y * (float) num2);
        bool occupy = ((IEnumerable<ME.Data.FormationPosData>) posData).Any<ME.Data.FormationPosData>((Func<ME.Data.FormationPosData, bool>) (p => p.pos[0] == formationValues.pos[0] && p.pos[1] == formationValues.pos[1]));
        component.GetComponent<TacticsGridSpace>().InitSpace(formationValues, occupy);
        component.sizeDelta = vector2;
      }
      else
        component.gameObject.SetActive(false);
    }
  }

  private void InitSubs()
  {
    foreach (Component component in this.subsContainer.transform)
      component.gameObject.SetActive(false);
    int index1 = 11;
    int index2 = 0;
    while (index1 < TacticsController.GetInstance().GetPlayerIDTactics().lineUp.Length)
    {
      int playerID = TacticsController.GetInstance().GetPlayerIDTactics().lineUp[index1];
      int lineupIndex = index1;
      GameObject gameObject = this.subsContainer.transform.GetChild(index2).gameObject;
      gameObject.SetActive(true);
      gameObject.transform.GetComponent<TacticsPlayer>().InitPlayer(playerID, lineupIndex, TacticsController.TacticsUsage.SUB);
      ++index1;
      ++index2;
    }
  }

  private void InitSquad()
  {
    if ((UnityEngine.Object) SeController.instance != (UnityEngine.Object) null)
      return;
    this.squadContainer.DisableAllChildren();
    int index1 = 0;
    int index2 = 0;
    while (index1 < TacticsController.GetInstance().squadPlayers.Count)
    {
      int squadPlayer = TacticsController.GetInstance().squadPlayers[index1];
      int lineupIndex = -1;
      Transform transform = index2 < this.squadContainer.childCount ? this.squadContainer.GetChild(index2) : UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.squadContainer).transform;
      transform.GetComponent<TacticsPlayer>().InitPlayer(squadPlayer, lineupIndex, TacticsController.TacticsUsage.SQUAD);
      transform.gameObject.SetActive(true);
      ++index1;
      ++index2;
    }
  }

  internal void OnCustomFormationSave(int formationId)
  {
    this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText(formationId));
  }

  public void UpdateSoftSaveUI()
  {
    this.formationID = TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText(32 /*0x20*/));
  }

  public void CloseMatchTacticsScreen()
  {
    if (!TacticsController.IsMatchTactics)
      return;
    this.instructionsScreen.SetActive(false);
  }

  public void CloseAllPanels()
  {
    if ((UnityEngine.Object) OppositionTacticsParent.Instance != (UnityEngine.Object) null)
      OppositionTacticsParent.Instance.CloseOppositionTactics();
    if (!TacticsController.IsMatchTactics)
      return;
    this.instructionsScreen.SetActive(false);
    this.formationModal.SetActive(false);
    this.playerRolesModal.SetActive(false);
  }

  public void OverrideUIFormationName(string name)
  {
    this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(name);
  }

  private void ChangeFormation(int formationID)
  {
    this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText(formationID));
    Dictionary<int, TacticsScreen.TacticsPlayerCardInfo> dictionary = new Dictionary<int, TacticsScreen.TacticsPlayerCardInfo>();
    TacticsPlayer[] componentsInChildren = this.formationContainer.GetComponentsInChildren<TacticsPlayer>();
    if (TacticsController.IsMatchTactics)
    {
      for (int index = 0; index < componentsInChildren.Length; ++index)
        dictionary.Add(componentsInChildren[index].PlayerID, new TacticsScreen.TacticsPlayerCardInfo(componentsInChildren[index].YellowCardCount, componentsInChildren[index].SentOff, componentsInChildren[index].Injured));
    }
    this.formationID = (byte) formationID;
    TacticsController.GetInstance().GetTacticsReference().inst.formationid = this.formationID;
    this.InitBlankSpaces();
    this.InitPlayersOnPitch();
    CustomFormationController.GetInstance().InitCurrentFormation();
    if (TacticsController.IsMatchTactics)
    {
      TacticsController.GetInstance().UpdateAllPlayersMatchStats();
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if (dictionary.ContainsKey(componentsInChildren[index].PlayerID))
        {
          TacticsScreen.TacticsPlayerCardInfo tacticsPlayerCardInfo = dictionary[componentsInChildren[index].PlayerID];
          componentsInChildren[index].YellowCardCount = tacticsPlayerCardInfo.yellowCards;
          componentsInChildren[index].SentOff = tacticsPlayerCardInfo.sentOff;
          componentsInChildren[index].Injured = tacticsPlayerCardInfo.injured;
        }
      }
    }
    TacticsController.Instance.hasFormationBeenAltered = true;
  }

  public void CustomFormationSetInMatch()
  {
    if (!this.hasFormationChanged)
      return;
    CustomFormationController.GetInstance().SoftSaveCustomFormation();
    TacticsController.Instance.SetFormationID(32 /*0x20*/);
    if (TacticsController.IsMatchTactics)
      TacticsController.GetInstance().UpdateAllPlayersMatchStats();
    this.setCustomFormation = true;
  }

  public void UpdateTeamCohesion()
  {
    if (!((UnityEngine.Object) this.chemestryProgressBar != (UnityEngine.Object) null))
      return;
    float startingLineUpCohesion = (float) Game.instance.CurrentManagedClub.TeamCohesion.StartingLineUpCohesion;
    if ((double) this.chemestryProgressBar.CurrentValue == (double) startingLineUpCohesion)
      return;
    this.chemestryProgressBar.Populate(0.0f, startingLineUpCohesion, 100f);
  }

  public void ReInitialiseTactics()
  {
    if (TacticsController.IsMatchTactics)
      TacticsController.Instance.OnMatchResetTactics();
    if (!TacticsController.IsMatchTactics)
    {
      this.InitSquad();
      int formationid = (int) TacticsController.GetInstance().GetTacticsReference().inst.formationid;
      this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText(formationid));
      this.formationID = (byte) formationid;
    }
    this.formationID = TacticsController.GetInstance().GetTacticsReference(false).inst.formationid;
    if (TacticsController.IsMatchTactics)
      this.formationButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Helpers.GetFormationButtonText((int) this.formationID));
    if (TacticsController.IsMatchTactics)
    {
      TacticsController.Instance.CopyTacticsData(TacticsController.Instance.MatchTactics, TacticsController.Instance.ModifiedMatchTactics);
      TacticsController.Instance.CopyTacticsData(TacticsController.Instance.MatchPlayerIdTactics, TacticsController.Instance.ModifiedMatchPlayerIdTactics);
      this.formationID = (byte) TacticsController.Instance.CachedFormation;
      CustomFormationController.Instance.InitCurrentFormation();
    }
    this.menatalityValue = (float) TacticsController.GetInstance().GetTacticsReference().inst.mentality.value;
    this.backlineValue = (float) TacticsController.GetInstance().GetTacticsReference().inst.backline.value;
    this.InitBlankSpaces();
    this.InitPlayersOnPitch();
    this.InitSubs();
    this.UpdateTeamCohesion();
    if (!TacticsController.IsMatchTactics)
      return;
    for (int index = 0; index < TacticsController.Instance.TacticsPlayers.Count; ++index)
    {
      TacticsController.Instance.TacticsPlayers[index].UpdateMatchStats();
      TacticsController.Instance.TacticsPlayers[index].UpdatePlayer();
      int indexInLineup1 = this.GetIndexInLineup(TacticsController.Instance.TacticsPlayers[index].PlayerID, TacticsController.Instance.MatchPlayerIdTactics.lineUp);
      this.GetIndexInLineup(TacticsController.Instance.TacticsPlayers[index].PlayerID, TacticsController.Instance.ModifiedMatchPlayerIdTactics.lineUp);
      int indexInLineup2 = this.GetIndexInLineup(TacticsController.Instance.TacticsPlayers[index].PlayerID, TacticsController.Instance.MainSceneTactics.lineUp);
      if (indexInLineup1 != indexInLineup2)
      {
        if (indexInLineup1 > 10 && indexInLineup2 <= 10 || TacticsController.Instance.TacticsPlayers[index].SubbedOff || TacticsController.Instance.TacticsPlayers[index].PotentialSubOff)
        {
          TacticsController.Instance.TacticsPlayers[index].SetSubOffImage(true);
          TacticsController.Instance.TacticsPlayers[index].SetSubOnImage(false);
        }
        else if (indexInLineup1 <= 10 && indexInLineup2 > 10)
        {
          TacticsController.Instance.TacticsPlayers[index].SetSubOnImage(true);
          TacticsController.Instance.TacticsPlayers[index].SetSubOffImage(false);
        }
      }
      else if (TacticsController.Instance.TacticsPlayers[index].SubbedOff || TacticsController.Instance.TacticsPlayers[index].PotentialSubOff)
      {
        TacticsController.Instance.TacticsPlayers[index].SetSubOffImage(true);
        TacticsController.Instance.TacticsPlayers[index].SetSubOnImage(false);
      }
      else if (!TacticsController.Instance.IsPlayerSubbedOn(TacticsController.Instance.TacticsPlayers[index].PlayerID))
        TacticsController.Instance.TacticsPlayers[index].SetSubOnImage(false);
    }
    RolesScreen.SetRolesScreenNeedsRefresh();
  }

  private struct TacticsPlayerCardInfo(int yellowCards, bool isSentOff, bool injured)
  {
    public int yellowCards = yellowCards;
    public bool sentOff = isSentOff;
    public bool injured = injured;
  }
}
