// Decompiled with JetBrains decompiler
// Type: ManagerCreation.FacialHairCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Facial Hair Asset", menuName = "Manager Creation/Hair/Create Facial Hair Asset")]
public class FacialHairCreationAssetData : CreationAssetData
{
  public FacialHairAssetID assetID;
  public PlayerModelStaticData.BeardType BeardType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetFacialHairAsset(this);
    ManagerEditor3D.Instance.SetFacialHairColour(Helpers.HexToColour(ManagerEditor3D.Instance.NewSaveData.FacialHairColour));
    base.OnSelectProduct();
  }

  public override void OnDeselectProduct()
  {
    if (ManagerEditor3D.Instance.NewSaveData.FacialHairID != this.assetID)
      return;
    ManagerEditor3D.Instance.SetFacialHairAsset((FacialHairCreationAssetData) null);
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.NewSaveData.FacialHairID.ToString() == this.ProductID;
  }

  public static string GetProductName(FacialHairAssetID assetID)
  {
    switch (assetID)
    {
      case FacialHairAssetID.None:
        return Translation.GetText("manager-custom-facehair-clean");
      case FacialHairAssetID.Beard_Long:
        return Translation.GetText("manager-custom-facehair-long");
      case FacialHairAssetID.Beard_Medium:
        return Translation.GetText("manager-custom-facehair-medium");
      case FacialHairAssetID.Beard_Short:
        return Translation.GetText("manager-custom-facehair-short");
      default:
        return "?";
    }
  }
}
