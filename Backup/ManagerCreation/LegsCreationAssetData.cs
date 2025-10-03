// Decompiled with JetBrains decompiler
// Type: ManagerCreation.LegsCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Legs Asset", menuName = "Manager Creation/Clothing/Create Legs Asset")]
public class LegsCreationAssetData : CreationAssetData
{
  public LegsAssetID assetID;
  public PlayerModelStaticData.LegsType LegsType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetLegsAsset(this);
    base.OnSelectProduct();
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.NewSaveData.LegsID.ToString() == this.ProductID;
  }

  public static string GetProductName(LegsAssetID assetID)
  {
    switch (assetID)
    {
      case LegsAssetID.TrousersSuitBlack:
      case LegsAssetID.TrousersSuitGrey:
      case LegsAssetID.TrousersSuitPurple:
        return Translation.GetText("manager-custom-legs-trousers");
      case LegsAssetID.TracksuitPlainRed:
      case LegsAssetID.TracksuitPlainBlue:
        return Translation.GetText("manager-custom-legs-tracksuit");
      case LegsAssetID.JeansBootCutDarkWash:
      case LegsAssetID.JeansBootCutLightWash:
        return Translation.GetText("manager-custom-legs-jeans");
      default:
        return "?";
    }
  }
}
