// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.AvailableBadgeCustomisationAssets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Available Create Club Badge Customisation Assets", menuName = "Create Club/Badge/Available Create Club Badge Customisation Asset List")]
public class AvailableBadgeCustomisationAssets : ScriptableObject
{
  [SerializeField]
  private List<CustomisationAssetData> premiumBadgeAssets = new List<CustomisationAssetData>();
  [SerializeField]
  private List<BadgeStyleAssetData> badgeStyleAssets = new List<BadgeStyleAssetData>();
  [SerializeField]
  private List<MotifStyleAssetData> motifStyleAssets = new List<MotifStyleAssetData>();

  public List<CustomisationAssetData> GetBadgeAssets() => this.premiumBadgeAssets;

  public CustomisationAssetData GetBadgeAsset(string productId)
  {
    for (int index = 0; index < this.premiumBadgeAssets.Count; ++index)
    {
      if (this.premiumBadgeAssets[index].ProductID == productId)
        return this.premiumBadgeAssets[index];
    }
    return (CustomisationAssetData) null;
  }

  public List<BadgeStyleAssetData> GetBadgeStyleAssets() => this.badgeStyleAssets;

  public List<MotifStyleAssetData> GetMotifAssets() => this.motifStyleAssets;

  public MotifStyleAssetData GetMotifAsset(MotifStyleAssetID assetID)
  {
    for (int index = 0; index < this.motifStyleAssets.Count; ++index)
    {
      MotifStyleAssetData motifStyleAsset = this.motifStyleAssets[index];
      if (motifStyleAsset.ProductID == assetID.ToString())
        return motifStyleAsset;
    }
    return (MotifStyleAssetData) null;
  }
}
