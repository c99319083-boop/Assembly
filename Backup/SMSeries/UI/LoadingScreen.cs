// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LoadingScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class LoadingScreen : MonoBehaviour
{
  [Header("General")]
  [SerializeField]
  private TMP_Text genericLoadingText;
  [Header("Date")]
  [SerializeField]
  private GameObject dateTimePanel;
  [SerializeField]
  private TMP_Text currentDate;
  [SerializeField]
  private TMP_Text currentTime;
  [Header("Tooltip Components")]
  [SerializeField]
  private TMP_Text tipText;
  [SerializeField]
  private Image tipImage;
  [SerializeField]
  private Image tipImageBackground;
  [SerializeField]
  private LoadingTipData loadingTipData;
  [Header("Panels")]
  [SerializeField]
  private GameObject genericLoadingPanel;
  [SerializeField]
  private LoadingModal progressPanel;
  private DateTime simStartDate;

  private void Awake()
  {
    LoadingProgress.OnReport += new Action<float, string>(this.OnProgressReported);
    this.progressPanel.OnProgressComplete += new System.Action(this.OnProgressComplete);
    this.dateTimePanel.SetActive(false);
  }

  private void OnDestroy()
  {
    LoadingProgress.OnReport -= new Action<float, string>(this.OnProgressReported);
  }

  private void OnProgressReported(float progress, string message = "")
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.gameObject.SetActive(true);
  }

  private void OnProgressComplete()
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.gameObject.SetActive(false);
  }

  public void DisplayProgress(string message)
  {
    this.TogglePanels(this.progressPanel.gameObject);
    this.DisplayToolTip();
    this.progressPanel.PopulateHeader(message);
  }

  public void DisplayToolTip()
  {
    LoadingTipData.TipDataEntry randomToolTip = this.loadingTipData.GetRandomToolTip();
    this.tipText.text = Translation.GetText(randomToolTip.translationIdentifier);
    this.tipImage.sprite = randomToolTip.sprite;
    this.tipImageBackground.sprite = randomToolTip.sprite;
  }

  public void DisplayGeneric(string loadingMessage = null)
  {
    this.TogglePanels(this.genericLoadingPanel);
    this.DisplayToolTip();
    this.genericLoadingText.SetText(loadingMessage ?? Translation.GetText("loading"));
  }

  public void UpdateDateText()
  {
    string sourceText = TimeDateHelpers.FormatDayAndTimeForVersion(Game.instance.CurrentDate);
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      this.SetSimDate();
    else
      this.currentDate.SetText(TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate));
    this.currentTime.SetText(sourceText);
    this.dateTimePanel.SetActive(true);
  }

  public void SetSimStartDate(DateTime dateTime) => this.simStartDate = dateTime;

  private void SetSimDate()
  {
    string str = TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate);
    DateTime toolsProcessingDate = App.instance.DEBUG_TOOLS_PROCESSING_DATE;
    this.currentDate.SetText($"{str} ({TimeDateHelpers.FormatShortDateForVersion(toolsProcessingDate)} | " + $"{(int) Game.instance.CurrentDate.GetProgressToDate(this.simStartDate, toolsProcessingDate)}%)");
  }

  private void TogglePanels(GameObject panel)
  {
    this.gameObject.SetActive(true);
    this.genericLoadingPanel.SetActive((UnityEngine.Object) panel == (UnityEngine.Object) this.genericLoadingPanel);
    this.progressPanel.gameObject.SetActive((UnityEngine.Object) panel == (UnityEngine.Object) this.progressPanel.gameObject);
  }
}
