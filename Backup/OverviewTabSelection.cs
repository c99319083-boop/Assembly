// Decompiled with JetBrains decompiler
// Type: OverviewTabSelection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class OverviewTabSelection : MonoBehaviour
{
  [SerializeField]
  private GameObject overView;
  [SerializeField]
  private GameObject ratings;
  [SerializeField]
  private GameObject stats;
  [SerializeField]
  private GameObject latestScores;
  [SerializeField]
  private GameObject tactics;
  [SerializeField]
  private GameObject menu;
  [SerializeField]
  private GameObject settings;
  [SerializeField]
  private GameObject playButton;
  [SerializeField]
  public Button showOverview;
  [SerializeField]
  public Button showRatings;
  [SerializeField]
  public Button showStats;
  [SerializeField]
  public Button showLatestScores;
  [SerializeField]
  public Button showTactics;
  [SerializeField]
  public Button showSettings;
  [SerializeField]
  public Button play;
  [SerializeField]
  private CanvasGroup playButtonCG;
  [SerializeField]
  private Image confirmImage;
  private GameObject lastOpened;
  private TabsBlue myTabs;
  private Image playButtonImage;
  private Button lastButtonClicked;
  private static OverviewTabSelection instance;
  [SerializeField]
  private Sprite pauseIcon;
  [SerializeField]
  private Sprite playIcon;
  private PulseImage playPulse;
  private bool firstTacticsClick;

  public void DeactivateContent()
  {
    this.ratings.SetActive(false);
    this.stats.SetActive(false);
    this.latestScores.SetActive(false);
    this.tactics.SetActive(false);
    this.settings.SetActive(false);
  }

  public static OverviewTabSelection Instance
  {
    get
    {
      if ((Object) OverviewTabSelection.instance == (Object) null)
      {
        OverviewTabSelection.instance = Object.FindObjectOfType<OverviewTabSelection>(true);
        OverviewTabSelection.instance.Init();
      }
      return OverviewTabSelection.instance;
    }
  }

  private void Init()
  {
    this.myTabs = this.GetComponent<TabsBlue>();
    this.showOverview.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("overview");
    if ((Object) SeController.instance != (Object) null && SeController.highlightMode == 5)
      this.overView = QuickMatchOverviewParent.Instance.gameObject;
    this.showOverview.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.overView);
      this.myTabs.TabSelected(this.showOverview.gameObject);
      this.StartCoroutine(SeController.instance.PauseGame());
      this.lastButtonClicked = this.showOverview;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
      MatchEventParent.Instance.OnOverviewOpen();
      AssistantManager_UI2.Instance.DisablePitchView();
    }));
    this.showRatings.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("menu-ratings");
    this.showRatings.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.ratings);
      this.myTabs.TabSelected(this.showRatings.gameObject);
      RatingsParent.Instance.UpdatePlayerStats();
      this.StartCoroutine(SeController.instance.PauseGame());
      this.lastButtonClicked = this.showRatings;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
      RatingsParent.Instance.ForceScrollToTop();
    }));
    this.showStats.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("stats");
    this.showStats.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.stats);
      this.myTabs.TabSelected(this.showStats.gameObject);
      StatsOverviewController.Instance.Init(SeController.instance.fixtureInfo.Data.isInternationalMode);
      StatsOverviewController.Instance.Refresh();
      StatsOverviewController.Instance.RefreshPlayerFilterButtons();
      this.StartCoroutine(SeController.instance.PauseGame());
      this.lastButtonClicked = this.showStats;
      MatchEventManager.Instance.AddPlayersNotInDataYet();
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
    }));
    this.showLatestScores.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("menu-latestScores");
    this.showLatestScores.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.latestScores);
      this.myTabs.TabSelected(this.showLatestScores.gameObject);
      this.StartCoroutine(SeController.instance.PauseGame());
      this.lastButtonClicked = this.showLatestScores;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
    }));
    this.showSettings.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("menu-controls");
    this.showSettings.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.settings);
      this.myTabs.TabSelected(this.showSettings.gameObject);
      this.StartCoroutine(SeController.instance.PauseGame());
      this.lastButtonClicked = this.showSettings;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
    }));
    this.showTactics.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("tactics");
    this.showTactics.onClick.AddListener((UnityAction) (() =>
    {
      this.OpenCanvasGroup(this.tactics);
      this.myTabs.TabSelected(this.showTactics.gameObject);
      TacticsScreen.Instance.CloseAllPanels();
      TacticsParent.Instance.gameObject.SetActive(true);
      TacticsControlParentSM.Instance.SetButtonState();
      this.StartCoroutine(SeController.instance.PauseGame());
      TacticsController.Instance.OnTacticsScreenShow();
      this.FirstTacticsClick();
      this.lastButtonClicked = this.showTactics;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
    }));
    this.playPulse = this.play.GetComponentInChildren<PulseImage>();
    this.play.onClick.AddListener((UnityAction) (() =>
    {
      this.PlayPauseClick();
      this.OpenCanvasGroup(this.overView);
      this.myTabs.SelectTab(this.showOverview.gameObject);
      this.lastButtonClicked = this.showOverview;
      this.SetButtonBackground(this.lastButtonClicked.gameObject);
      if (!((Object) AssistantManager_UI2.Instance != (Object) null))
        return;
      AssistantManager_UI2.Instance.DisablePitchView();
    }));
    if ((Object) SeController.instance != (Object) null && SeController.highlightMode == 5)
    {
      this.showSettings.gameObject.SetActive(false);
      this.showTactics.gameObject.SetActive(false);
    }
    this.playButtonImage = this.play.transform.GetChild(0).GetComponent<Image>();
    this.OpenCanvasGroup(this.overView);
  }

  public void FirstTacticsClick()
  {
    if (this.firstTacticsClick)
      return;
    TacticsScreen.Instance.InitScreen();
    SeController.instance.InitOppositionTactics();
    TacticsOpposition.Instance.SetOppClubDetails();
    TacticsController.Instance.hasFormationBeenAltered = false;
    TacticsController.Instance.hasLineupBeenChanged = false;
    TacticsController.Instance.havePositionsBeenChanged = false;
    TacticsController.Instance.MatchTactics = cSoccerEngine.instance.match.getTeamTactics(cSoccerEngine.instance.match.managedTeam, false);
    this.firstTacticsClick = true;
  }

  public bool CanUnpauseByClickingAnywhere()
  {
    return !OverviewParent.Instance.isOpen() || (Object) this.lastButtonClicked == (Object) null || (Object) this.lastButtonClicked == (Object) this.showOverview;
  }

  private void Update()
  {
    if ((Object) SeController.instance != (Object) null && SeController.instance.IsMatchPaused)
    {
      if (!this.playPulse.IsPulsing())
        this.playPulse.StartPulsing();
      this.playButtonImage.sprite = this.playIcon;
    }
    else
    {
      if (this.playPulse.IsPulsing())
        this.playPulse.StopPulsing();
      this.playButtonImage.sprite = this.pauseIcon;
    }
    this.playButtonCG.alpha = 1f - this.GetConfirmButtonAlpha();
    if (MemoryOptions.GetMemoryOptionEnabled(MemoryOption.Type.DISABLE_STATS))
      this.showStats.gameObject.SetActive(false);
    else
      this.showStats.gameObject.SetActive(true);
  }

  public float GetConfirmButtonAlpha() => this.confirmImage.color.a;

  private IEnumerator ActivateTacticsAfterGamePause()
  {
    OverviewTabSelection overviewTabSelection = this;
    yield return (object) new WaitForSeconds(0.1f);
    if (SeController.instance.IsMatchPaused)
    {
      TacticsParent.Instance.gameObject.SetActive(true);
      overviewTabSelection.OpenCanvasGroup(overviewTabSelection.tactics);
      overviewTabSelection.myTabs.TabSelected(overviewTabSelection.showTactics.gameObject);
      TacticsScreen.Instance.CloseAllPanels();
      TacticsParent.Instance.controlsPanel.SetActive(true);
      TacticsController.Instance.OnTacticsScreenShow();
      overviewTabSelection.FirstTacticsClick();
      overviewTabSelection.SetButtonBackground(overviewTabSelection.showTactics.gameObject);
      overviewTabSelection.lastButtonClicked = overviewTabSelection.showTactics;
      TacticsControlsParent.Instance.SetBlocksRaycast(true);
      MatchMinimap.instance.SetPlayerUIVisible(false);
      if ((Object) SeController.instance != (Object) null && SeController.highlightMode == 5)
      {
        QuickMatchButtonParent.Instance.HideButtons();
        overviewTabSelection.showTactics.gameObject.SetActive(true);
      }
      TacticsControlsParent.Instance.SetVisible(true);
    }
    else
      overviewTabSelection.StartCoroutine(overviewTabSelection.ActivateTacticsAfterGamePause());
  }

  public void ForceTacticsTabOpen()
  {
    this.StartCoroutine(SeController.instance.PauseGame());
    if ((double) OverviewParent.Instance.GetAlpha() < 1.0)
      OverviewParent.Instance.ShowOverview();
    if (TacticsParent.Instance.gameObject.transform.parent.gameObject.activeInHierarchy)
      return;
    TacticsParent.Instance.gameObject.SetActive(true);
    this.OpenCanvasGroup(this.tactics);
    this.myTabs.TabSelected(this.showTactics.gameObject);
    TacticsScreen.Instance.CloseAllPanels();
    TacticsParent.Instance.controlsPanel.SetActive(true);
    TacticsControlParentSM.Instance.SetButtonState();
    TacticsControlParentSM.Instance.SetToForceConfirmDisplay(SeController.instance.match.engineState);
    TacticsController.Instance.OnTacticsScreenShow();
    this.FirstTacticsClick();
    this.SetButtonBackground(this.showTactics.gameObject);
    this.lastButtonClicked = this.showTactics;
    TacticsControlsParent.Instance.SetBlocksRaycast(true);
    this.DisablePlayButton(true);
    if ((Object) SeController.instance != (Object) null && SeController.highlightMode == 5)
    {
      QuickMatchButtonParent.Instance.HideButtons();
      this.showTactics.gameObject.SetActive(true);
    }
    TacticsControlsParent.Instance.SetVisible(true);
  }

  public void TurnOffLastGroup(GameObject opening)
  {
    if ((Object) this.lastOpened == (Object) null || (Object) opening == (Object) this.lastOpened)
      return;
    if ((Object) opening != (Object) this.overView)
      MatchEventParent.Instance.OnOverviewClose();
    if (this.lastOpened.GetComponent<Animator>().GetBool("Showing"))
    {
      this.lastOpened.GetComponent<Animator>().Play("Hide");
      this.lastOpened.GetComponent<Animator>().SetBool("Showing", false);
    }
    if ((bool) (Object) this.lastOpened.GetComponent<BoxCollider2D>())
      this.lastOpened.GetComponent<BoxCollider2D>().enabled = false;
    this.lastOpened.GetComponent<CanvasGroup>().blocksRaycasts = false;
    this.lastOpened.SetActive(false);
    opening.SetActive(true);
  }

  public void OpenCanvasGroup(GameObject obj)
  {
    this.TurnOffLastGroup(obj);
    obj.GetComponent<CanvasGroup>().blocksRaycasts = true;
    if (!obj.GetComponent<Animator>().GetBool("Showing"))
    {
      obj.GetComponent<Animator>().SetBool("Showing", true);
      obj.GetComponent<Animator>().Play("ShowCanvas");
    }
    this.lastOpened = obj;
    if (!(bool) (Object) this.lastOpened.GetComponent<BoxCollider2D>())
      return;
    this.lastOpened.GetComponent<BoxCollider2D>().enabled = true;
  }

  public void Hide(bool hideMenu = false)
  {
    this.TurnOffLastGroup(this.lastOpened);
    if (!hideMenu)
      return;
    this.menu.SetActive(false);
  }

  public void Show()
  {
    if ((Object) this.lastOpened != (Object) null)
      this.OpenCanvasGroup(this.lastOpened);
    this.menu.SetActive(true);
  }

  public void ForceOverviewTab()
  {
    OverviewParent.Instance.ShowOverview();
    this.OpenCanvasGroup(this.overView);
    this.myTabs.TabSelected(this.showOverview.gameObject);
    this.SetButtonBackground(this.showOverview.gameObject);
    MatchEventParent.Instance.OnOverviewOpen();
  }

  public void PlayPauseClick()
  {
    if (SeController.instance.IsMatchPaused)
    {
      SeController.instance.UnPauseGame();
      this.playPulse.StopPulsing();
    }
    else
      this.PauseGame();
    SeController.instance.EndCutsceneCheck();
  }

  public void PauseGame()
  {
    this.StartCoroutine(SeController.instance.PauseGame());
    this.playPulse.StartPulsing();
  }

  public void DisablePlayButton(bool hide = false)
  {
    if (hide)
    {
      this.playButton.SetActive(false);
    }
    else
    {
      this.playButton.GetComponent<CanvasGroup>().alpha = 0.5f;
      this.playButton.GetComponent<CanvasGroup>().interactable = true;
    }
  }

  public void EnablePlayButton()
  {
    this.playButton.SetActive(true);
    this.playButton.GetComponent<CanvasGroup>().interactable = true;
    this.playButton.GetComponent<CanvasGroup>().alpha = 1f;
  }

  public void SetButtonBackground(GameObject button)
  {
    this.showOverview.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    this.showRatings.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    this.showStats.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    this.showLatestScores.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    this.showTactics.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    this.showSettings.transform.GetChild(0).GetComponent<Image>().color = Color.clear;
    button.transform.GetChild(0).GetComponent<Image>().color = Color.white;
  }
}
