// Decompiled with JetBrains decompiler
// Type: ManagerCreation.HeadCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Head Asset", menuName = "Manager Creation/Clothing/Accessories/Create Head Asset")]
public class HeadCreationAssetData : AccessoryCreationAssetData
{
  public HeadAssetID assetID;
  public PlayerModelStaticData.HeadType HeadType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetHeadAsset(this);
    ManagerEditor3D.Instance.SetHairAsset((HairCreationAssetData) null);
    base.OnSelectProduct();
  }

  public override void OnDeselectProduct()
  {
    ManagerEditor3D.Instance.SetHeadAsset((HeadCreationAssetData) null);
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.NewSaveData.HeadID.ToString() == this.ProductID;
  }
}
