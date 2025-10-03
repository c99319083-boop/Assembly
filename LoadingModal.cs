// Decompiled with JetBrains decompiler
// Type: LoadingModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class LoadingModal : MonoBehaviour
{
  public const string ModalName = "LoadingModal(Clone)";
  public System.Action OnProgressComplete;
  [SerializeField]
  private TMP_Text headerText;
  [SerializeField]
  private TMP_Text loadingMessageText;
  [SerializeField]
  private TMP_Text progressText;
  [SerializeField]
  private Image progressBar;

  private void OnEnable()
  {
    LoadingProgress.OnReport += new Action<float, string>(this.UpdateProgress);
    this.progressBar.fillAmount = 0.0f;
  }

  private void OnDisable()
  {
    LoadingProgress.OnReport -= new Action<float, string>(this.UpdateProgress);
  }

  public void PopulateHeader(string header)
  {
    this.headerText.SetText(string.IsNullOrEmpty(header) ? "" : header);
  }

  private void UpdateProgress(float progress, string message = "")
  {
    this.loadingMessageText.SetText(string.IsNullOrEmpty(message) ? Translation.GetText("loading") : message);
    this.progressText.SetText("{0:00}%", progress);
    this.progressBar.fillAmount = Mathf.InverseLerp(0.0f, 100f, progress);
    if ((double) progress < 100.0)
      return;
    System.Action progressComplete = this.OnProgressComplete;
    if (progressComplete == null)
      return;
    progressComplete();
  }
}
