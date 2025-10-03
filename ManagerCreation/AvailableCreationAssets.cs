// Decompiled with JetBrains decompiler
// Type: ManagerCreation.AvailableCreationAssets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Available Manager Creation Assets", menuName = "Manager Creation/Available Creation Assets List")]
public class AvailableCreationAssets : ScriptableObject
{
  [SerializeField]
  private List<CreationAssetData> hairAssets = new List<CreationAssetData>();
  [SerializeField]
  private List<CreationAssetData> facialHairAssets = new List<CreationAssetData>();
  [SerializeField]
  private List<CreationAssetData> accessoryAssets = new List<CreationAssetData>();
  [SerializeField]
  private List<CreationAssetData> torsoAssets = new List<CreationAssetData>();
  [SerializeField]
  private List<CreationAssetData> legsAssets = new List<CreationAssetData>();
  [SerializeField]
  private List<CreationAssetData> shoesAssets = new List<CreationAssetData>();

  public List<CreationAssetData> GetAssetsForType(CustomisationType type)
  {
    switch (type)
    {
      case CustomisationType.Hair:
        return this.hairAssets;
      case CustomisationType.FacialHair:
        return this.facialHairAssets;
      case CustomisationType.Accessory:
        return this.accessoryAssets;
      case CustomisationType.Torso:
        return this.torsoAssets;
      case CustomisationType.Legs:
        return this.legsAssets;
      case CustomisationType.Shoes:
        return this.shoesAssets;
      default:
        return new List<CreationAssetData>();
    }
  }

  public CreationAssetData GetHeadAsset(HeadAssetID assetID)
  {
    for (int index = 0; index < this.accessoryAssets.Count; ++index)
    {
      CreationAssetData accessoryAsset = this.accessoryAssets[index];
      if (accessoryAsset.ProductID == assetID.ToString())
        return accessoryAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetHairAsset(HairAssetID assetID)
  {
    for (int index = 0; index < this.hairAssets.Count; ++index)
    {
      CreationAssetData hairAsset = this.hairAssets[index];
      if (hairAsset.ProductID == assetID.ToString())
        return hairAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetFacialHairAsset(FacialHairAssetID assetID)
  {
    for (int index = 0; index < this.facialHairAssets.Count; ++index)
    {
      CreationAssetData facialHairAsset = this.facialHairAssets[index];
      if (facialHairAsset.ProductID == assetID.ToString())
        return facialHairAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetShoulderAsset(ShoulderAssetID assetID)
  {
    for (int index = 0; index < this.accessoryAssets.Count; ++index)
    {
      CreationAssetData accessoryAsset = this.accessoryAssets[index];
      if (accessoryAsset.ProductID == assetID.ToString())
        return accessoryAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetTorsoAsset(TorsoAssetID assetID)
  {
    for (int index = 0; index < this.torsoAssets.Count; ++index)
    {
      CreationAssetData torsoAsset = this.torsoAssets[index];
      if (torsoAsset.ProductID == assetID.ToString())
        return torsoAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetLegsAsset(LegsAssetID assetID)
  {
    for (int index = 0; index < this.legsAssets.Count; ++index)
    {
      CreationAssetData legsAsset = this.legsAssets[index];
      if (legsAsset.ProductID == assetID.ToString())
        return legsAsset;
    }
    return (CreationAssetData) null;
  }

  public CreationAssetData GetShoesAsset(ShoesAssetID assetID)
  {
    for (int index = 0; index < this.shoesAssets.Count; ++index)
    {
      CreationAssetData shoesAsset = this.shoesAssets[index];
      if (shoesAsset.ProductID == assetID.ToString())
        return shoesAsset;
    }
    return this.shoesAssets[0];
  }
}
