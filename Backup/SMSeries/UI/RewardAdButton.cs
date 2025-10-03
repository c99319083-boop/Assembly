// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RewardAdButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class RewardAdButton : Button
{
  private const float EnabledAlpha = 1f;
  private const float DisabledAlpha = 0.5f;
  public TextMeshProUGUI adsRemainingText;
  public CanvasGroup canvasGroup;
  private bool adLimitEnabled;

  protected override void Awake()
  {
    this.gameObject.SetActive(false);
    if (!Application.isPlaying)
      return;
    this.adLimitEnabled = AdMobController.Instance.AdsLimitEnabled;
    this.adsRemainingText.gameObject.SetActive(this.adLimitEnabled);
  }

  protected override void OnEnable() => this.gameObject.SetActive(false);

  protected override void OnDisable()
  {
    base.OnDisable();
    AdMobController.OnRewardAdWatched -= new System.Action(this.Populate);
  }

  private void Populate()
  {
    if (!this.adLimitEnabled)
      return;
    this.SetAdsRemainingText();
    this.ValidateInteractiveState();
  }

  private void SetAdsRemainingText()
  {
    this.adsRemainingText.SetText("{0}/{1}", (float) AdMobController.Instance.AdsRemaining, (float) AdMobController.Instance.AdsLimit);
  }

  private void ValidateInteractiveState()
  {
    if (!AdMobController.Instance.RewardAdLimitReached)
      return;
    this.canvasGroup.alpha = 0.5f;
  }

  public void ToggleInteractable(bool enable)
  {
    this.canvasGroup.alpha = enable ? 1f : 0.5f;
    if (enable && this.adLimitEnabled && AdMobController.Instance.RewardAdLimitReached)
      this.canvasGroup.alpha = 0.5f;
    this.interactable = enable;
  }
}
