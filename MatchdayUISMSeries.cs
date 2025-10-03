// Decompiled with JetBrains decompiler
// Type: MatchdayUISMSeries
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using ME.MatchdayEvent;
using SMSeries.UI.MatchEngine;
using SMSeries.UI.MatchScreens.MatchReport;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MatchdayUISMSeries : MatchdayUIBase
{
  private bool isUltraThinScreen;
  private float screenMargin;
  public GameObject matchPlayerStatsScreen;
  public GameObject skipOverlay;
  public GameObject matchControlButtons;
  public GameObject playerStatsPanel;
  public GameObject tacticsControls;
  public GameObject tacticsConfirmButton;
  public GameObject matchMinimap;
  private GameObject replayUIOverlay;
  private List<int> homePlayerIds;
  private List<int> awayPlayerIds;
  private Team oppTeamData;
  private GameObject liveTable;
  private GameObject liveScores;
  private GameObject allGames;
  public bool HasMadeTacticsChoice;
  private GameObject matchStatsPanel;
  private float timeSinceLastStatsUpdate;

  public override void Load(Canvas matchCanvas)
  {
    base.Load(matchCanvas);
    float num1 = 1.77777779f;
    double num2 = (double) Screen.width / (double) Screen.height;
    double num3 = num2 / (double) num1;
    this.matchOverviewScreen = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("UI/OverviewModeNew" + "_Desktop"), matchCanvas.transform, false);
    this.matchOverviewScreen.name = "OverviewModeNew(Clone)";
    MatchdayUIBase.matchOverlayObject = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("UI/MatchOverlay"), matchCanvas.transform, false);
    MatchdayUIBase.matchOverlayObject.transform.Find("EndContinueButton").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("next");
    MatchdayUIBase.matchOverlayObject.name = "MatchOverlay";
    MatchdayUIBase.matchOverlayComponent = MatchdayUIBase.matchOverlayObject.GetComponent<MatchOverlay>();
    this.matchPlayerStatsScreen = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("UI/PlayerStatsScreen"), matchCanvas.transform, false);
    UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("UI"));
    if (num2 > (double) num1 + 0.05000000074505806)
    {
      this.isUltraThinScreen = true;
      Vector2 vector2 = new Vector2(1920f, 1080f);
      vector2.x = 1080f / (float) Screen.height * (float) Screen.width;
      Rect safeArea = Screen.safeArea;
      this.screenMargin = Mathf.Max(1080f / (float) Screen.height * safeArea.xMin, (float) (1080.0 / (double) Screen.height * ((double) Screen.width - (double) safeArea.xMax)));
      matchCanvas.GetComponent<CanvasScaler>().referenceResolution = vector2;
    }
    this.matchPlayerStatsScreen.SetActive(false);
    int num4 = SeController.highlightMode == 5 ? 1 : 0;
    if (num4 != 0)
      QuickMatchButtonParent.Instance.ShowButtons();
    this.topPanel = MatchdayUIBase.matchOverlayObject.transform.Find("MatchDayTopPanel").gameObject;
    MatchdayUIBase.overviewScreen = this.matchOverviewScreen.transform.Find("OverviewPanel/Container/Overview").gameObject;
    if (num4 != 0)
      MatchdayUIBase.overviewScreen.SetActive(false);
    if (MatchdayFeatures.Instance.ShouldUseFeature(MatchdayFeature.Tactics))
    {
      MatchdayUIBase.tacticsScreen = this.matchOverviewScreen.GetComponentInChildren<TacticsScreen>(true).gameObject;
      this.tacticsControls = TacticsControlParentSM.Instance.gameObject;
      this.tacticsConfirmButton = this.tacticsControls.transform.Find("ConfirmBtn").gameObject;
      this.tacticsConfirmButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.TacticsScreenConfirm()));
      this.tacticsControls.transform.Find("ResetBtn").gameObject.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        TacticsController.Instance.ResetAllChangeChecks();
        MatchdayUIBase.tacticsScreen.GetComponent<TacticsScreen>().ReInitialiseTactics();
      }));
      this.tacticsControls.transform.Find("CancelBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        TacticsController.Instance.ResetAllChangeChecks();
        this.TacticsScreenCancel();
      }));
    }
    this.SetupMatchControls();
    RatingsParent.Instance.InitPlayerStatsView(SeController.instance.fixtureInfo);
    OverviewParent.Instance.HideOverview();
    SeController.instance.SetTopPanel();
    SeController.instance.match.initDomBar();
    this.SetOverviewBadges();
    this.SetupMatchOverlay();
    this.SetupLiveGames();
    SeController.instance.OnUnityUpdate += new Action<float>(this.updateMatchStats);
    RatingsTableElement.SetFitnessBar = new Action<GameObject, float>(this.SetFitnessBarValues);
    MatchStateUIEventGenerator.events.AddListener<MatchdayScoreEvent>(new MatchdayEventManager.EventDelegate<MatchdayScoreEvent>(this.OnGoalEvent));
    MatchdayData.instance.CanUnpauseOverview.Register(new DelegateHandlerOut<bool>.Delegate(OverviewTabSelection.Instance.CanUnpauseByClickingAnywhere));
    OverviewParent.Instance.HideOverview();
    MatchdayUIBase.matchOverlayObject.GetComponent<MatchOverlayLineup>().Init();
    SettingsScreen.Populate();
    SeController.instance.InitCurrentMatchesData();
    SeController.instance.replayUIOverlay = GameObject.Find("OverlayCanvasMatch/MatchOverlay/ReplayOverlay");
    this.replayUIOverlay.SetActive(false);
  }

  private void SetFitnessBarValues(GameObject bar, float val)
  {
    ProgressBar component = bar.GetComponent<ProgressBar>();
    component.targetAmount = val;
    component.maxAmount = 100f;
    component.SetBarColor(MatchdayHelpers.getColourForFitnessText(val));
  }

  private void SetupLiveGames()
  {
    this.liveTable = OverviewParent.Instance.liveTable.gameObject;
    this.liveScores = OverviewParent.Instance.liveScores.gameObject;
    this.allGames = OverviewParent.Instance.allGames.gameObject;
  }

  public void LoadClubBadgeIntoImage(short teamId, Image image)
  {
    if (!this.matchdayData.GetFixtureInfoData().isInternationalMode)
    {
      ImageController.GetInstance().LoadImage((int) teamId, image, ImageType.Club);
    }
    else
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam((int) teamId);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, image);
    }
  }

  private void SetOverviewBadges()
  {
    FixtureInformation.FixtureData fixtureInfoData = this.matchdayData.GetFixtureInfoData();
    if (SeController.highlightMode == 5)
    {
      Image component1 = QuickMatchOverviewParent.Instance.homeTeamIcon.GetComponent<Image>();
      Image component2 = QuickMatchOverviewParent.Instance.awayTeamIcon.GetComponent<Image>();
      this.LoadClubBadgeIntoImage(fixtureInfoData.home.clubDataID, component1);
      this.LoadClubBadgeIntoImage(fixtureInfoData.away.clubDataID, component2);
    }
    else
    {
      Image component3 = MatchEventParent.Instance.transform.Find("ScorePanel/HomeTeamImage").GetComponent<Image>();
      Image component4 = MatchEventParent.Instance.transform.Find("ScorePanel/AwayTeamImage").GetComponent<Image>();
      this.LoadClubBadgeIntoImage(fixtureInfoData.home.clubDataID, component3);
      this.LoadClubBadgeIntoImage(fixtureInfoData.away.clubDataID, component4);
    }
  }

  public void UpdateOverviewScore()
  {
  }

  public void TacticsScreenConfirm()
  {
    TacticsController.Instance.CacheModifiedTactics();
    MatchMinimap.instance.SetPlayerUIVisible(true);
    SeController.instance.ApplyTacticsChanges();
    TacticsController.Instance.CopyTacticsData(TacticsController.Instance.ModifiedMatchTactics, TacticsController.Instance.MatchTactics);
    TacticsController.Instance.CopyTacticsData(TacticsController.Instance.ModifiedMatchPlayerIdTactics, TacticsController.Instance.MatchPlayerIdTactics);
    OverviewTabSelection.Instance.EnablePlayButton();
    TacticsController.Instance.hasFormationBeenAltered = false;
    TacticsController.Instance.hasLineupBeenChanged = false;
    TacticsController.Instance.haveInstructionsBeenChanged = false;
    TacticsController.Instance.havePositionsBeenChanged = false;
    TacticsScreen.Instance.CustomFormationSetInMatch();
    for (int index = 0; index < TacticsController.GetInstance().TacticsPlayers.Count; ++index)
    {
      if (SeController.highlightMode == 5)
      {
        QuickMatchButtonParent.Instance.ShowButtons();
        OverviewTabSelection.Instance.showTactics.gameObject.SetActive(false);
      }
      OverviewTabSelection.Instance.EnablePlayButton();
      OverviewTabSelection.Instance.Show();
      OverviewTabSelection.Instance.ForceOverviewTab();
      SeController.instance.SkipRestOfSendOff();
      TacticsControlsParent.Instance.SetBlocksRaycast(false);
      SeController.instance.UnPauseGame();
      TacticsController.Instance.ClearTacticsCache();
    }
    if (!TacticsController.IsMatchTactics)
      return;
    TacticsController.Instance.ConfirmedTactics();
  }

  public void TacticsScreenCancel()
  {
    MatchdayUIBase.tacticsScreen.GetComponent<TacticsScreen>().ReInitialiseTactics();
    OverviewTabSelection.Instance.ForceOverviewTab();
    TacticsControlParentSM.Instance.ForceDisplayConfirm = false;
    OverviewTabSelection.Instance.EnablePlayButton();
    OverviewTabSelection.Instance.Show();
    TacticsController.Instance.ClearTacticsCache();
  }

  public override void OnMatchOutroStart(MatchStartOutro e)
  {
  }

  public override void OnShowMatchOverDialog(SetAndShowMatchOver e)
  {
    OverviewParent.Instance.gameObject.SetActive(false);
  }

  private IEnumerator ShowMatchOverDialogCoroutine(
    float delay,
    bool hasShootout,
    cMatchStats matchStats,
    MatchdayFixture fixture)
  {
    yield return (object) new WaitForSeconds(delay);
  }

  public void SetPostMatchMom(PlayerData playerData)
  {
  }

  public void SetOppTeamData(Team oppTeamData) => this.oppTeamData = oppTeamData;

  private void SetMatchControlsVisible(bool val)
  {
    SeController.instance.matchControlsShown = val;
    MatchControlsParent.Instance.transform.Find("Panel/ControlsBackground").GetComponent<BoxCollider2D>().enabled = SeController.instance.matchControlsShown;
    this.topPanel.transform.Find("MatchControls/Controls").GetComponent<Image>().color = (Color) (SeController.instance.matchControlsShown ? new Color32((byte) 36, (byte) 39, (byte) 49, (byte) 0) : new Color32((byte) 36, (byte) 39, (byte) 49, (byte) 0));
  }

  public void SetupMatchControls()
  {
    SeController.instance.SetControlsVisible += new Action<bool>(this.SetMatchControlsVisible);
    SeController.instance.OnPause += new System.Action(this.OnPause);
    SeController.instance.showPlayerNames = PlayerPrefs.GetInt("ShowPlayerNames", 1);
    SeController.instance.showPlayerFitness = PlayerPrefs.GetInt("ShowPlayerFitness", 1);
  }

  private void InitMatchStatsView(FixtureInformation fixInfo)
  {
    GameObject gameObject1 = GameObject.Find("OverlayCanvasMatch");
    GameObject gameObject2 = gameObject1.transform.Find("OverviewModeNew(Clone)").gameObject;
    gameObject1.GetComponent<CanvasScaler>().SetCanvasReferenceSize();
    this.matchStatsPanel = OverviewParent.Instance.matchStatsPanel.gameObject;
    OverviewParent.Instance.latestScoresTitle.GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("live-games");
    if (MatchdayConstants.LIVE_SCORES_ENABLED)
    {
      GameObject gameObject3 = OverviewParent.Instance.leagueTableHeader.gameObject;
      gameObject3.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("team").ToUpper();
      gameObject3.transform.Find("games-played").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("p").ToUpper();
      gameObject3.transform.Find("goal-difference").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("gd").ToUpper();
      gameObject3.transform.Find("points").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("pts").ToUpper();
    }
    if (SeController.highlightMode == 5)
      this.matchStatsPanel = QuickMatchOverviewParent.Instance.matchStatsPanel.gameObject;
    try
    {
      this.matchStatsPanel.transform.Find("Stat1/StatName").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("possession");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("shots");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle1/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("shots-on-target");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle2/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("yellow-cards");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle3/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("red-cards");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle4/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("shots-blocked");
      this.matchStatsPanel.transform.Find("Panel/StatsBarCircle5/Text").GetComponent<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("attr-corners");
      Color homeColour1 = SeController.instance.kitHelper.homeColour1;
      Color homeColour2 = SeController.instance.kitHelper.homeColour2;
      Color awayColour1 = SeController.instance.kitHelper.awayColour1;
      Color awayColour2 = SeController.instance.kitHelper.awayColour2;
      if (SeController.highlightMode == 5)
      {
        this.matchStatsPanel.transform.Find("Stat1/StatBars").GetChild(1).GetComponent<Image>().color = awayColour1;
        this.matchStatsPanel.transform.Find("Stat1/StatBars").GetChild(0).GetComponent<Image>().color = homeColour1;
      }
      else
      {
        this.matchStatsPanel.transform.Find("Stat1/StatBars").GetChild(1).GetComponent<Image>().color = homeColour1;
        this.matchStatsPanel.transform.Find("Stat1/StatBars").GetChild(0).GetComponent<Image>().color = awayColour1;
      }
      foreach (Transform transform in this.matchStatsPanel.transform.Find("Panel"))
      {
        transform.Find("Circle/Away").GetComponent<Image>().color = awayColour1;
        transform.Find("Circle/Home").GetComponent<Image>().color = homeColour1;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Error generating stats screen(probs in quick mode)" + ex.ToString()));
    }
  }

  public void SetupMatchOverlay()
  {
    this.InitMatchOverlay(SeController.instance.fixtureInfo);
    this.InitMatchStatsView(SeController.instance.fixtureInfo);
  }

  private void updateMatchStats(float time)
  {
    if (SeController.InFastMode)
    {
      this.UpdateStatsPanel(QuickMatchOverviewParent.Instance.matchStatsPanel);
    }
    else
    {
      this.timeSinceLastStatsUpdate += SeController.UnityDeltaTime;
      if ((double) this.timeSinceLastStatsUpdate <= 0.5)
        return;
      this.UpdateStatsPanel(this.matchStatsPanel.transform);
      this.timeSinceLastStatsUpdate = 0.0f;
    }
  }

  public void updateStatsBarWidth(GameObject statBar, float homeValue, float awayValue)
  {
    try
    {
      if ((UnityEngine.Object) statBar.GetComponent<StatPanel>() != (UnityEngine.Object) null)
      {
        statBar.GetComponent<StatPanel>().PopulateInstant(homeValue, awayValue);
      }
      else
      {
        RectTransform component1 = statBar.transform.Find("Home").GetComponent<RectTransform>();
        RectTransform component2 = statBar.transform.Find("Away").GetComponent<RectTransform>();
        float width = statBar.transform.GetComponent<RectTransform>().rect.width;
        if ((double) homeValue != 0.0 || (double) awayValue != 0.0)
        {
          component1.sizeDelta = new Vector2((float) ((double) width * ((double) homeValue / ((double) homeValue + (double) awayValue)) - 5.0), component1.sizeDelta.y);
          component2.sizeDelta = new Vector2((float) ((double) width * ((double) awayValue / ((double) homeValue + (double) awayValue)) - 5.0), component2.sizeDelta.y);
        }
        else
        {
          component1.sizeDelta = new Vector2((float) ((double) width / 2.0 - 5.0), component1.sizeDelta.y);
          component2.sizeDelta = new Vector2((float) ((double) width / 2.0 - 5.0), component2.sizeDelta.y);
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error updating stat bar widths (probs in quick mode) name {statBar.name}|{ex.ToString()}");
    }
  }

  private void UpdateStatsPanel(Transform statsPanel)
  {
    float num1 = SeController.instance.sm.matchStats.teams[TeamID.HOME].realPoss + SeController.instance.sm.matchStats.teams[TeamID.AWAY].realPoss;
    float num2 = (double) num1 != 0.0 ? (float) ((double) SeController.instance.sm.matchStats.teams[TeamID.HOME].realPoss / (double) num1 * 100.0) : 0.0f;
    float num3 = (double) num1 != 0.0 ? (float) ((double) SeController.instance.sm.matchStats.teams[TeamID.AWAY].realPoss / (double) num1 * 100.0) : 0.0f;
    try
    {
      statsPanel.Find("Stat1/HomeText").GetComponent<TextMeshProUGUI>().text = num2.ToString("n0") + " % ";
      statsPanel.Find("Stat1/AwayText").GetComponent<TextMeshProUGUI>().text = num3.ToString("n0") + " % ";
      this.updateStatsBarWidth(statsPanel.transform.Find("Stat1/StatBars").gameObject, SeController.instance.sm.matchStats.teams[TeamID.HOME].realPoss, SeController.instance.sm.matchStats.teams[TeamID.AWAY].realPoss);
      statsPanel.Find("Panel/StatsBarCircle/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].shot.ToString();
      statsPanel.Find("Panel/StatsBarCircle/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].shot.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].shot, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].shot);
      statsPanel.Find("Panel/StatsBarCircle1/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].shotot.ToString();
      statsPanel.Find("Panel/StatsBarCircle1/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].shotot.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle1").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].shotot, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].shotot);
      statsPanel.Find("Panel/StatsBarCircle5/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].corner.ToString();
      statsPanel.Find("Panel/StatsBarCircle5/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].corner.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle5").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].corner, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].corner);
      statsPanel.Find("Panel/StatsBarCircle2/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].yc.ToString();
      statsPanel.Find("Panel/StatsBarCircle2/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].yc.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle2").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].yc, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].yc);
      statsPanel.Find("Panel/StatsBarCircle3/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].rc.ToString();
      statsPanel.Find("Panel/StatsBarCircle3/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].rc.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle3").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].rc, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].rc);
      statsPanel.Find("Panel/StatsBarCircle4/HomeText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.HOME].shotBlocked.ToString();
      statsPanel.Find("Panel/StatsBarCircle4/AwayText").GetComponent<TextMeshProUGUI>().text = SeController.instance.sm.matchStats.teams[TeamID.AWAY].shotBlocked.ToString();
      this.updateStatsBarWidth(statsPanel.Find("Panel/StatsBarCircle4").gameObject, (float) SeController.instance.sm.matchStats.teams[TeamID.HOME].shotBlocked, (float) SeController.instance.sm.matchStats.teams[TeamID.AWAY].shotBlocked);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Error updating stats panel (probs in quick mode overview)" + ex.ToString()));
    }
  }

  private void InitMatchOverlay(FixtureInformation fixInfo)
  {
    int clubDataId1 = (int) fixInfo.Data.home.clubDataID;
    int clubDataId2 = (int) fixInfo.Data.away.clubDataID;
    GameObject topPanel = this.topPanel;
    if (MatchdayData.instance.IsRunningStandalone())
      return;
    GameObject gameObject = OverviewParent.Instance.lastFiveDisplay.gameObject;
    gameObject.transform.Find("Home").GetComponent<Image>().color = SeController.instance.kitHelper.homeColour1;
    gameObject.transform.Find("Away").GetComponent<Image>().color = SeController.instance.kitHelper.awayColour1;
    this.replayUIOverlay = GameObject.Find("OverlayCanvasMatch/MatchOverlay/ReplayOverlay");
    this.replayUIOverlay.SetActive(false);
    if (fixInfo.Data.isLeg2)
    {
      StringBuilderHelper.StartBuilder("(");
      StringBuilderHelper.AppendToBuilder((fixInfo.Data.leg1AwayScore + (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score).ToString());
      StringBuilderHelper.AppendToBuilder(" - ");
      StringBuilderHelper.AppendToBuilder((fixInfo.Data.leg1HomeScore + (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score).ToString());
      StringBuilderHelper.AppendToBuilder(")");
      topPanel.transform.Find("ScorePanel/agg").gameObject.SetActive(true);
      topPanel.transform.Find("ScorePanel/agg/aggregatescore").GetComponent<TextMeshProUGUI>().text = StringBuilderHelper.FinishBuilder();
    }
    else
      topPanel.transform.Find("ScorePanel/agg").gameObject.SetActive(false);
    this.skipOverlay = UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("UI/MatchSkipOverlay"), this.matchCanvas.transform, false);
    this.skipOverlay.transform.Find("Skip/SkipText").GetComponent<TextMeshProUGUI>().text = Translation.GetText("click-to-skip");
    this.skipOverlay.transform.Find("Skip").gameObject.SetActive(false);
    SeController.instance.ShowSkip += new Action<bool>(this.ShowSkip);
  }

  private void ShowSkip(bool setActive)
  {
    this.skipOverlay.transform.Find("Skip").gameObject.SetActive(setActive);
  }

  private void OnPause()
  {
    if (SeController.highlightMode == 5)
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPauseQuick");
    else
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPause");
  }

  private void OnGoalEvent(MatchdayScoreEvent e)
  {
    if (e.WasHome)
      OverviewParent.Instance.homeTeamScore.GetComponent<TextMeshProUGUI>().SetText("{0}", (float) cMatch.instance.matchStats.teams[TeamID.HOME].score);
    else
      OverviewParent.Instance.awayTeamScore.GetComponent<TextMeshProUGUI>().SetText("{0}", (float) cMatch.instance.matchStats.teams[TeamID.AWAY].score);
  }
}
