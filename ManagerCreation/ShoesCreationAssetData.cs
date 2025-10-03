// Decompiled with JetBrains decompiler
// Type: ManagerCreation.ShoesCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Shoes Asset", menuName = "Manager Creation/Clothing/Create Shoes Asset")]
public class ShoesCreationAssetData : CreationAssetData
{
  public ShoesAssetID assetID;
  public PlayerModelStaticData.FeetType FeetType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetShoesAsset(this);
    base.OnSelectProduct();
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.NewSaveData.ShoesID.ToString() == this.ProductID;
  }

  public static string GetProductName(ShoesAssetID assetID)
  {
    switch (assetID)
    {
      case ShoesAssetID.SmartLacedBlack:
      case ShoesAssetID.SmartLacedBrown:
        return Translation.GetText("manager-custom-feet-dressshoe");
      case ShoesAssetID.TrainerSambaBlueRed:
      case ShoesAssetID.TrainerSambaBlackWhite:
        return Translation.GetText("manager-custom-feet-trainer");
      default:
        return "?";
    }
  }
}
