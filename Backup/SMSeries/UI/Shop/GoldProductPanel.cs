// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.GoldProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class GoldProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text contentAmount;
  [SerializeField]
  private TMP_Text price;
  [SerializeField]
  private GameObject currencyIcon;
  [Header("Sale UI")]
  [SerializeField]
  private GameObject oldAmountParent;
  [SerializeField]
  private TMP_Text preSaleContentAmount;
  private string productID;
  private SmGold product;
  private SmGold saleProduct;

  private bool AllGoldSale => ShopProducts.AreAllGoldProductsOnSale();

  public override void PopulateProduct(FirebaseProduct firebaseProduct)
  {
    if (firebaseProduct.ProductID != "Offerwall")
      this.PopulateGoldProduct(firebaseProduct);
    else
      this.PopulateOfferWall(firebaseProduct);
  }

  private void PopulateGoldProduct(FirebaseProduct firebaseProduct)
  {
    this.product = ShopProducts.InGameItems.GetGoldItem(firebaseProduct.ProductID);
    this.productID = this.product.ProductID;
    this.transform.name = firebaseProduct.ProductID;
    this.contentAmount.SetText(string.Format("{0:#,###0}", (object) this.product.Gold));
    this.PopulateProductImage(firebaseProduct.Image);
    this.PopulateBackgroundImage(firebaseProduct.Style);
    this.PopulateSaleUI();
    this.price.SetText(ShopController.Instance.GetPriceText(this.productID));
    this.PopulateInfoBanner(firebaseProduct.InfoBanner);
    this.PopulateExtraAmount(firebaseProduct.ExtraAmount);
  }

  private void PopulateSaleUI()
  {
    this.DisableSaleUI();
    string saleProductID;
    if (!ShopProducts.TryGetCorrespondingSaleProductID(this.productID, out saleProductID))
      return;
    this.saleProduct = ShopProducts.InGameItems.GetGoldItem(saleProductID);
    if ((this.AllGoldSale ? 1 : (ShopProducts.IsGoldProductOnSale(this.productID) ? 1 : 0)) == 0)
      return;
    this.EnableSaleUI();
    this.productID = saleProductID;
  }

  private void EnableSaleUI()
  {
    this.preSaleContentAmount.SetText(string.Format("{0:#,###0}", (object) this.product.Gold));
    this.contentAmount.SetText(string.Format("{0:#,###0}", (object) this.saleProduct.Gold));
    this.oldAmountParent.SetActive(true);
    this.EnableSaleBackground();
  }

  private void DisableSaleUI() => this.oldAmountParent.SetActive(false);

  protected override void OnClickProduct()
  {
    ShopHelpers.PurchaseInAppProduct(this.productID, this.gameObject);
  }

  private void PopulateOfferWall(FirebaseProduct firebaseProduct)
  {
  }
}
