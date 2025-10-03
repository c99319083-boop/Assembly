// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Publishing.FreeGiftEventProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.CreateClub.UI;
using SMSeries.Publishing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Publishing;

public class FreeGiftEventProductPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text productName;
  [SerializeField]
  private TMP_Text productAmount;
  [SerializeField]
  private Image productImage;
  [Header("Product Sprites")]
  [SerializeField]
  private Sprite goldSprite;
  [SerializeField]
  private Sprite boostSprite;
  [SerializeField]
  private Sprite cashTokenSprite;
  [SerializeField]
  private AvailableBadgeCustomisationAssets badgeCustomisationAssets;
  [SerializeField]
  private AvailableKitCustomisationAssets kitCustomisationAssets;
  private string itemId;

  public void Populate(Reward reward)
  {
    this.itemId = reward.ItemId;
    this.productName.SetText(reward.ProductType.GetTranslation());
    this.productAmount.SetText("{0}", (float) reward.Quantity);
    this.productImage.sprite = this.GetProductSprite(reward.ProductType);
  }

  private Sprite GetProductSprite(ShopProducts.ProductType productType)
  {
    switch (productType)
    {
      case ShopProducts.ProductType.Gold:
        return this.goldSprite;
      case ShopProducts.ProductType.CashToken:
        return this.cashTokenSprite;
      case ShopProducts.ProductType.Boosts:
        return this.boostSprite;
      case ShopProducts.ProductType.Kit:
        CustomisationAssetData kitAsset = this.kitCustomisationAssets.GetKitAsset(this.itemId);
        return !((Object) kitAsset != (Object) null) ? (Sprite) null : kitAsset.assetImage;
      case ShopProducts.ProductType.Badge:
        CustomisationAssetData badgeAsset = this.badgeCustomisationAssets.GetBadgeAsset(this.itemId);
        return !((Object) badgeAsset != (Object) null) ? (Sprite) null : badgeAsset.assetImage;
      default:
        this.productImage.enabled = false;
        return (Sprite) null;
    }
  }
}
