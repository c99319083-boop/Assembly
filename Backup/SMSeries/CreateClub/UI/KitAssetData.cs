// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.KitAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Kit Asset", menuName = "Create Club/Kit/Create Premium Kit Asset")]
public class KitAssetData : CustomisationAssetData
{
  [SerializeField]
  private KitAssetData.KitAssetID assetID = KitAssetData.KitAssetID.None;

  public override string ProductID => this.assetID.ToString();

  public bool UserOwnsKit()
  {
    return this.assetID != KitAssetData.KitAssetID.PreRegReward ? ShopProducts.InGameItems.HasPurchasedNonConsumableProduct(this.ProductID) || CustomerDataController.Instance.CustomerDataHolder.Userdata.Kits.Contains(this.ProductID) : CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.IsPreRegUser || CustomerDataController.Instance.CustomerDataHolder.Userdata.Kits.Contains(this.ProductID);
  }

  public enum KitAssetID
  {
    None = -1, // 0xFFFFFFFF
    PreRegReward = 0,
    sm_kit_xmas_santa = 1,
    sm_kit_xmas_elf = 2,
    sm_kit_sm26_home = 3,
    sm_kit_sm26_away = 4,
    sm_kit_inv_home = 5,
    sm_kit_inv_away = 6,
    sm_kit_generic_1 = 7,
  }
}
