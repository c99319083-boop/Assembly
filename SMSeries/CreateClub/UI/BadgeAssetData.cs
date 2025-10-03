// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.BadgeAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Badge Asset", menuName = "Create Club/Badge/Create Premium Badge Asset")]
public class BadgeAssetData : CustomisationAssetData
{
  [SerializeField]
  private BadgeAssetData.BadgeAssetID assetID = BadgeAssetData.BadgeAssetID.None;

  public override string ProductID => this.assetID.ToString();

  public bool UserOwnsBadge()
  {
    return this.assetID != BadgeAssetData.BadgeAssetID.PreRegReward ? ShopProducts.InGameItems.HasPurchasedNonConsumableProduct(this.ProductID) || CustomerDataController.Instance.CustomerDataHolder.Userdata.Badges.Contains(this.ProductID) : CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.IsPreRegUser || CustomerDataController.Instance.CustomerDataHolder.Userdata.Badges.Contains(this.ProductID);
  }

  public enum BadgeAssetID
  {
    None = -1, // 0xFFFFFFFF
    PreRegReward = 0,
    sm_badge_xmas_santa = 1,
    sm_badge_xmas_snowman = 2,
    sm_badge_sm26 = 3,
    sm_badge_sm26_2 = 4,
    sm_badge_inv = 5,
    sm_badge_generic_1 = 6,
  }
}
