// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseBadgeStyleListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseBadgeStyleListener : MonoBehaviour
{
  [SerializeField]
  private BadgeStyleAssetID assetID;
  private GameObject badge;

  private void OnEnable()
  {
    this.badge = this.transform.Find("Badge").gameObject;
    CustomiseBadgeModal.OnBadgeStyleSelected += new Action<BadgeStyleAssetID>(this.SetBadgeStyle);
  }

  private void OnDisable()
  {
    CustomiseBadgeModal.OnBadgeStyleSelected -= new Action<BadgeStyleAssetID>(this.SetBadgeStyle);
  }

  private void SetBadgeStyle(BadgeStyleAssetID assetID)
  {
    this.badge.SetActive(this.assetID == assetID);
  }
}
