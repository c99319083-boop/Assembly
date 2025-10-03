// Decompiled with JetBrains decompiler
// Type: ManagerCreation.TorsoCreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

[CreateAssetMenu(fileName = "Manager Torso Asset", menuName = "Manager Creation/Clothing/Create Torso Asset")]
public class TorsoCreationAssetData : CreationAssetData
{
  public TorsoAssetID assetID;
  public PlayerModelStaticData.TorsoType TorsoType;

  public override string ProductID => this.assetID.ToString();

  public override void OnSelectProduct()
  {
    ManagerEditor3D.Instance.SetTorsoAsset(this);
    base.OnSelectProduct();
  }

  public override bool IsSelected()
  {
    return ManagerEditor3D.Instance.NewSaveData.TorsoID.ToString() == this.ProductID;
  }

  public static string GetProductName(TorsoAssetID assetID)
  {
    switch (assetID)
    {
      case TorsoAssetID.SuitBlazerTieBlack:
      case TorsoAssetID.SuitBlazerTieGrey:
      case TorsoAssetID.SuitBlazerTiePurple:
        return Translation.GetText("manager-custom-torso-blazer");
      case TorsoAssetID.JumperCrewDBlue:
      case TorsoAssetID.JumperCrewBeige:
        return Translation.GetText("manager-custom-torso-jumper");
      case TorsoAssetID.ShirtLongWhite:
      case TorsoAssetID.ShirtLongPeach:
        return Translation.GetText("manager-custom-torso-shirt");
      case TorsoAssetID.TracksuitZippedRed:
      case TorsoAssetID.TracksuitZippedBlue:
        return Translation.GetText("manager-custom-torso-tracksuit");
      case TorsoAssetID.TShirtShortWhite:
      case TorsoAssetID.TShirtShortBlack:
      case TorsoAssetID.TShirtShortBlue:
        return Translation.GetText("manager-custom-torso-tshirt");
      default:
        return "?";
    }
  }
}
