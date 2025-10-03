// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.AvailableKitCustomisationAssets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Available Create Club Kit Customisation Assets", menuName = "Create Club/Kit/Available Create Club Kit Customisation Asset List")]
public class AvailableKitCustomisationAssets : ScriptableObject
{
  [SerializeField]
  private List<KitStyleAssetData> kitStyleAssets = new List<KitStyleAssetData>();
  [SerializeField]
  private List<CustomisationAssetData> kitAssets = new List<CustomisationAssetData>();

  public List<KitStyleAssetData> GetKitStyleAssets() => this.kitStyleAssets;

  public List<CustomisationAssetData> GetKitAssets() => this.kitAssets;

  public KitStyleAssetData GetKitStyleAsset(KitStyleAssetID assetID)
  {
    for (int index = 0; index < this.kitStyleAssets.Count; ++index)
    {
      KitStyleAssetData kitStyleAsset = this.kitStyleAssets[index];
      if (kitStyleAsset.assetID == assetID)
        return kitStyleAsset;
    }
    return (KitStyleAssetData) null;
  }

  public CustomisationAssetData GetKitAsset(string assetID)
  {
    for (int index = 0; index < this.kitAssets.Count; ++index)
    {
      CustomisationAssetData kitAsset = this.kitAssets[index];
      if (kitAsset.ProductID == assetID)
        return kitAsset;
    }
    return (CustomisationAssetData) null;
  }
}
