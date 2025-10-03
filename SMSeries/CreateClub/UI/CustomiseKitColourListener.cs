// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseKitColourListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseKitColourListener : MonoBehaviour
{
  [SerializeField]
  private KitSection kitSection;
  private Image image;

  private void OnEnable()
  {
    this.image = this.GetComponent<Image>();
    CustomiseKitModal.OnColourSelected += new Action<KitSection, Color>(this.SetImageColor);
  }

  private void OnDisable()
  {
    CustomiseKitModal.OnColourSelected -= new Action<KitSection, Color>(this.SetImageColor);
  }

  private void SetImageColor(KitSection kitSection, Color color)
  {
    if (this.kitSection != kitSection)
      return;
    this.image.color = color;
  }
}
