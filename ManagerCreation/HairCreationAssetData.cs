// Decompiled with JetBrains decompiler
// Type: ManagerCreation.HairCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Hair Asset", menuName = "Manager Creation/Hair/Create Hair Asset")]
public class HairCreationAssetData : CreationAssetData
{
  public HairAssetID assetID;
  public PlayerModelStaticData.HairType HairType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetHairAsset(this);
    ManagerEditor3D.Instance.SetHeadAsset((HeadCreationAssetData) null);
    ManagerEditor3D.Instance.SetHairColour(Helpers.HexToColour(ManagerEditor3D.Instance.NewSaveData.HairColour));
    base.OnSelectProduct();
  }

  public override void OnDeselectProduct()
  {
    if (ManagerEditor3D.Instance.NewSaveData.HairID != this.assetID)
      return;
    ManagerEditor3D.Instance.SetHairAsset((HairCreationAssetData) null);
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.LastSelectedHairID != HairAssetID.None ? ManagerEditor3D.Instance.LastSelectedHairID == this.assetID : ManagerEditor3D.Instance.NewSaveData.HairID.ToString() == this.ProductID;
  }

  public static string GetProductName(HairAssetID assetID)
  {
    switch (assetID)
    {
      case HairAssetID.None:
        return Translation.GetText("manager-custom-hair-bald");
      case HairAssetID.Hair_M_HTSS:
        return Translation.GetText("manager-custom-hair-sideswept");
      case HairAssetID.Hair_M_HTCS:
        return Translation.GetText("manager-custom-hair-modcut");
      case HairAssetID.Hair_M_HA:
        return Translation.GetText("manager-custom-hair-afrohigh");
      case HairAssetID.Hair_M_Bun:
        return Translation.GetText("manager-custom-hair-bun");
      case HairAssetID.Hair_M_Curly:
        return Translation.GetText("manager-custom-hair-lcurly");
      case HairAssetID.Hair_M_Dreads:
        return Translation.GetText("manager-custom-hair-dreads");
      case HairAssetID.Hair_M_Long:
        return Translation.GetText("manager-custom-hair-long");
      case HairAssetID.Hair_M_LTSS:
        return Translation.GetText("manager-custom-hair-fringe");
      case HairAssetID.Hair_M_Mohawk:
        return Translation.GetText("manager-custom-hair-mohawk");
      case HairAssetID.Hair_M_SACS:
        return Translation.GetText("manager-custom-hair-afroshort");
      case HairAssetID.Hair_M_STCS:
        return Translation.GetText("manager-custom-hair-taper");
      case HairAssetID.Hair_M_VSTCS:
        return Translation.GetText("manager-custom-hair-buzz");
      default:
        return "?";
    }
  }
}
