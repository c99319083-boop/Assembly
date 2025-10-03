// Decompiled with JetBrains decompiler
// Type: AssistantManager_UI2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class AssistantManager_UI2 : MonoBehaviour
{
  [HideInInspector]
  public bool matchQuitting;
  private static AssistantManager_UI2 instance;
  private List<AssistantManagerAction> actionsShowing;
  private int renderingIndex;
  private const string headerText = "menu-assistantManager";
  [SerializeField]
  private GameObject displayParent;
  [SerializeField]
  private GameObject noActions;
  [SerializeField]
  private GameObject secondaryAction;
  [SerializeField]
  private Button nextShout;
  [SerializeField]
  private Button previousShout;
  [SerializeField]
  private TextMeshProUGUI messageText;
  [SerializeField]
  private TextMeshProUGUI timeText;
  [SerializeField]
  private TextMeshProUGUI noActionText;
  [SerializeField]
  private TextMeshProUGUI oneActionText;
  [SerializeField]
  private TextMeshProUGUI twoActionText;
  [SerializeField]
  private TextMeshProUGUI shoutDisplayed;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private Button oneActionFirst;
  [SerializeField]
  private Button twoActionFirst;
  [SerializeField]
  private Button twoActionSecond;
  [SerializeField]
  private GameObject assistantManagerDisplayPitch;
  [SerializeField]
  private MiniStatsView statsView;
  [SerializeField]
  private Color buttonColor;

  public static AssistantManager_UI2 Instance
  {
    get
    {
      if ((UnityEngine.Object) AssistantManager_UI2.instance == (UnityEngine.Object) null)
      {
        AssistantManager_UI2.instance = UnityEngine.Object.FindObjectOfType<AssistantManager_UI2>(true);
        AssistantManager_UI2.instance.InitUI();
      }
      return AssistantManager_UI2.instance;
    }
  }

  public void NullifyInstance()
  {
    this.oneActionFirst.onClick.RemoveAllListeners();
    this.twoActionFirst.onClick.RemoveAllListeners();
    this.twoActionSecond.onClick.RemoveAllListeners();
    this.nextShout.onClick.RemoveAllListeners();
    this.previousShout.onClick.RemoveAllListeners();
    AssistantManager_UI2.instance = (AssistantManager_UI2) null;
  }

  private void Awake()
  {
    this.displayParent.SetActive(false);
    this.nextShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    this.previousShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
  }

  private void Update()
  {
    if ((UnityEngine.Object) SeController.instance == (UnityEngine.Object) null || this.matchQuitting || !SeController.instance.matchRunning || SeController.instance.IsMatchPaused || !SeController.instance.matchRunning || !this.GetMiniStatsView().gameObject.activeInHierarchy)
      return;
    this.DisablePitchView();
  }

  private void InitUI()
  {
    this.nextShout.onClick.AddListener(new UnityAction(this.OnNextShoutClick));
    this.previousShout.onClick.AddListener(new UnityAction(this.OnPreviousShoutClick));
    this.actionsShowing = new List<AssistantManagerAction>();
  }

  public List<AssistantManagerAction> GetDisplayedActions() => this.actionsShowing;

  public void RemoveAction(AssistantManagerAction action)
  {
    if (!this.actionsShowing.Contains(action))
      return;
    this.actionsShowing.Remove(action);
    this.OnActionRemoved();
  }

  private void OnActionRemoved()
  {
    this.renderingIndex = 0;
    this.RenderAdvice();
  }

  public void RenderAction(AssistantManagerAction toRender)
  {
    if (this.actionsShowing == null)
      this.actionsShowing = new List<AssistantManagerAction>();
    toRender.TimeSuggested = SeController.instance.match.simTimeToMatchTime(SeController.instance.match.TimeOnClock);
    this.actionsShowing.Add(toRender);
    this.renderingIndex = this.actionsShowing.Count - 1;
    this.SetButtonText();
    this.RenderAdvice();
  }

  private void Start()
  {
    this.header.text = MatchdayData.instance.GetTranslation.Execute("menu-assistantManager");
  }

  private void SetupUIComponents(AssistantManagerAction toRender)
  {
    this.noActionText.enabled = false;
    this.oneActionText.enabled = false;
    this.twoActionText.enabled = false;
    this.oneActionFirst.onClick.RemoveAllListeners();
    this.twoActionFirst.onClick.RemoveAllListeners();
    this.twoActionSecond.onClick.RemoveAllListeners();
    this.oneActionFirst.gameObject.SetActive(false);
    this.twoActionFirst.gameObject.SetActive(false);
    this.twoActionSecond.gameObject.SetActive(false);
    if (!toRender.HasPrimaryAction() && !toRender.HasSecondaryAction())
    {
      this.messageText = this.noActionText;
      this.noActionText.enabled = true;
    }
    else if (toRender.HasSecondaryAction() || toRender.HasPrimaryAction())
    {
      this.messageText = this.oneActionText;
      this.oneActionText.enabled = true;
      this.oneActionFirst.gameObject.SetActive(true);
      this.oneActionFirst.onClick.RemoveAllListeners();
      if (toRender.HasPrimaryAction())
      {
        this.oneActionFirst.onClick.AddListener((UnityAction) (() => toRender.PerformPrimaryAction()));
        this.oneActionFirst.GetComponentInChildren<TextMeshProUGUI>().text = toRender.GetPrimaryActionText();
      }
      else
      {
        if (!toRender.HasSecondaryAction())
          return;
        this.oneActionFirst.onClick.AddListener((UnityAction) (() => toRender.PerformSecondaryAction()));
        this.oneActionFirst.GetComponentInChildren<TextMeshProUGUI>().text = toRender.GetSecondaryActionText();
      }
    }
    else
    {
      this.messageText = this.twoActionText;
      this.twoActionText.enabled = true;
      this.twoActionFirst.gameObject.SetActive(true);
      this.twoActionSecond.gameObject.SetActive(true);
      this.twoActionSecond.onClick.AddListener((UnityAction) (() => toRender.PerformPrimaryAction()));
      this.twoActionSecond.GetComponentInChildren<TextMeshProUGUI>().text = toRender.GetPrimaryActionText();
      this.twoActionSecond.onClick.AddListener((UnityAction) (() => toRender.PerformSecondaryAction()));
      this.twoActionSecond.GetComponentInChildren<TextMeshProUGUI>().text = toRender.GetSecondaryActionText();
    }
  }

  public void EnablePitchView()
  {
    OverviewTabSelection.Instance.PauseGame();
    this.assistantManagerDisplayPitch.SetActive(true);
  }

  public void DisablePitchView() => this.assistantManagerDisplayPitch.SetActive(false);

  public void SetGamePaused(bool isPaused)
  {
    this.oneActionFirst.GetComponent<BoxCollider2D>().enabled = isPaused;
  }

  public MiniStatsView GetMiniStatsView() => this.statsView;

  private void SetButtonText()
  {
    this.nextShout.gameObject.GetComponent<Image>().color = this.buttonColor;
    this.previousShout.gameObject.GetComponent<Image>().color = this.buttonColor;
    if (this.actionsShowing.Count <= 1)
    {
      this.nextShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
      this.previousShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    }
    else if (this.renderingIndex == 0)
    {
      this.previousShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    }
    else
    {
      if (this.renderingIndex != this.actionsShowing.Count - 1)
        return;
      this.nextShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    }
  }

  private void DismissAdvice()
  {
    this.actionsShowing.RemoveAt(this.GetRenderingIndex());
    this.RenderAdvice();
  }

  private void OnPreviousShoutClick()
  {
    try
    {
      if (this.renderingIndex <= 0)
        return;
      --this.renderingIndex;
      this.DisablePitchView();
      this.SetButtonText();
      this.RenderAdvice();
    }
    catch
    {
    }
  }

  private void OnNextShoutClick()
  {
    try
    {
      if (this.renderingIndex >= this.actionsShowing.Count - 1)
        return;
      ++this.renderingIndex;
      this.DisablePitchView();
      this.SetButtonText();
      this.RenderAdvice();
    }
    catch
    {
    }
  }

  private void RenderAdvice()
  {
    if (this.actionsShowing.Count == 0)
    {
      this.displayParent.SetActive(false);
      this.nextShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
      this.previousShout.gameObject.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    }
    else
    {
      this.shoutDisplayed.text = StringBuilderHelper.MultiArgumentBuilder((this.GetRenderingIndex() + 1).ToString(), "/", this.actionsShowing.Count.ToString());
      this.displayParent.SetActive(true);
      this.SetupUIComponents(this.actionsShowing[this.GetRenderingIndex()]);
      this.timeText.text = this.FormatTime(this.actionsShowing[this.GetRenderingIndex()].TimeSuggested);
      this.messageText.text = this.actionsShowing[this.GetRenderingIndex()].GetMessageToDisplay();
    }
    this.SetButtonText();
  }

  private int GetRenderingIndex()
  {
    if (this.renderingIndex < 0)
      this.renderingIndex = 0;
    else if (this.renderingIndex > this.actionsShowing.Count - 1)
      this.renderingIndex = this.actionsShowing.Count - 1;
    return this.renderingIndex;
  }

  private string FormatTime(float val)
  {
    TimeSpan timeSpan = TimeSpan.FromSeconds((double) val);
    return $"{timeSpan.Hours * 60 + timeSpan.Minutes:D1}:{timeSpan.Seconds:D2}";
  }
}
