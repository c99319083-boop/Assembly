// Decompiled with JetBrains decompiler
// Type: SMProfiler.SMProfilerUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMProfiler;

public class SMProfilerUI : MonoBehaviour
{
  [SerializeField]
  private Text displayText;
  [SerializeField]
  private GameObject memoryWarningPanel;
  [SerializeField]
  private GameObject summaryPanel;
  private SMProfiler.SMProfiler controller;

  private bool IsReportSummaryDisplayed => this.summaryPanel.activeSelf;

  private void OnEnable() => this.controller = this.GetComponent<SMProfiler.SMProfiler>();

  public void RefreshButtonOnClick()
  {
    if (!((Object) this.displayText != (Object) null))
      return;
    string str = this.controller.Refresh();
    this.displayText.GetComponent<Text>().text = str;
  }

  public void ViewReportSummaryOnClick()
  {
    this.ToggleReportSummary();
    if (!this.IsReportSummaryDisplayed)
      return;
    string reportSummary = this.controller.GetReportSummary();
    this.summaryPanel.transform.Find("Scroll/Viewport/Content/Text").GetComponent<Text>().text = reportSummary;
  }

  private void ToggleReportSummary() => this.summaryPanel.SetActive(!this.summaryPanel.activeSelf);

  public void CopyToClipboardOnClick()
  {
    GUIUtility.systemCopyBuffer = this.summaryPanel.transform.Find("Scroll/Viewport/Content/Text").GetComponent<Text>().text;
  }

  public void ShowMemoryWarningPanel(bool show) => this.memoryWarningPanel.SetActive(show);
}
