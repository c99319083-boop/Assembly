// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.AdFreeProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class AdFreeProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text adFreeDescription;
  [SerializeField]
  private TMP_Text savesAmount;
  [SerializeField]
  private TMP_Text price;
  private SmEnhancedEdition product;

  private bool OnSale => ShopProducts.IsEnhancedEditionProductOnSale();

  public void PopulateProduct()
  {
    this.PopulateProduct(new FirebaseProduct()
    {
      ProductID = SmEnhancedEdition.ActiveEditionId
    });
  }

  public override void PopulateProduct(FirebaseProduct firebaseProduct)
  {
    string productID = FirebaseProduct.ValidateProductId(firebaseProduct.ProductID);
    string saleProductID;
    if (ShopProducts.TryGetCorrespondingSaleProductID(productID, out saleProductID) && this.OnSale)
    {
      productID = saleProductID;
      this.EnableSaleBackground();
    }
    this.product = ShopProducts.InGameItems.GetEnhancedEditionItem(productID);
    this.title.SetText(Translation.SingularReplace("iap-adfree", "SM26"));
    this.PopulateContents();
    this.price.SetText(ShopController.Instance.GetPriceText(this.product.ProductID));
  }

  private void PopulateContents()
  {
    this.adFreeDescription.SetText(Translation.GetText(RemoteConfig.GetValue(RemoteKeys.AdFreeDescriptionString, "ad-free")));
    this.savesAmount.SetText(Translation.SingularReplace("iap-name-save-slots", this.product.SaveSlots.ToString()));
  }

  protected override void OnClickProduct()
  {
    ShopHelpers.PurchaseInAppProduct(this.product.ProductID, this.gameObject);
  }
}
