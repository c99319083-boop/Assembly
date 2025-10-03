// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.BadgePreviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class BadgePreviewPanel : MonoBehaviour
{
  [SerializeField]
  private Image premiumBadgePreview;
  [SerializeField]
  private GameObject customBadgePreview;

  private void OnEnable()
  {
    CustomiseBadgeModal.OnTogglePremiumBadge += new Action<bool>(this.OnTogglePremiumBadge);
    CustomiseBadgeModal.OnSetPremiumBadgeImage += new Action<Sprite>(this.OnSetPremiumBadgeImage);
  }

  private void OnDisable()
  {
    CustomiseBadgeModal.OnTogglePremiumBadge -= new Action<bool>(this.OnTogglePremiumBadge);
    CustomiseBadgeModal.OnSetPremiumBadgeImage -= new Action<Sprite>(this.OnSetPremiumBadgeImage);
  }

  private void OnTogglePremiumBadge(bool enable)
  {
    this.premiumBadgePreview.enabled = enable;
    this.customBadgePreview.gameObject.SetActive(!enable);
  }

  private void OnSetPremiumBadgeImage(Sprite sprite) => this.premiumBadgePreview.sprite = sprite;
}
