// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.SavesProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class SavesProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text contentAmount;
  [SerializeField]
  private TMP_Text price;
  private string productID;
  private SmSaves product;

  public override void PopulateProduct(FirebaseProduct savesItem)
  {
    this.product = ShopProducts.InGameItems.GetSavesItem(savesItem.ProductID, out this.productID);
    this.contentAmount.SetText(TranslationHelpers.GetTallyAmount(this.product.SaveSlots));
    this.PopulateProductImage(savesItem.Image);
    this.PopulateBackgroundImage(savesItem.Style);
    this.price.SetText(ShopController.Instance.GetPriceText(this.productID));
    this.PopulateInfoBanner(savesItem.InfoBanner);
    this.PopulateExtraAmount(savesItem.ExtraAmount);
  }

  protected override void OnClickProduct()
  {
    ShopHelpers.PurchaseInAppProduct(this.productID, this.gameObject);
  }
}
