// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseBadgeColourListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseBadgeColourListener : MonoBehaviour
{
  [SerializeField]
  private BadgeSection badgeSection;
  private Image image;

  private void OnEnable()
  {
    this.image = this.GetComponent<Image>();
    CustomiseBadgeModal.OnColourSelected += new Action<BadgeSection, Color>(this.SetImageColor);
  }

  private void OnDisable()
  {
    CustomiseBadgeModal.OnColourSelected -= new Action<BadgeSection, Color>(this.SetImageColor);
  }

  private void SetImageColor(BadgeSection badgeSection, Color color)
  {
    if (this.badgeSection != badgeSection)
      return;
    this.image.color = color;
  }
}
