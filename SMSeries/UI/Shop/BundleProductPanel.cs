// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.BundleProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class BundleProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text productTitle;
  [Header("Bundle Contents")]
  [SerializeField]
  private TMP_Text boostContents;
  [SerializeField]
  private TMP_Text goldContents;
  [SerializeField]
  private TMP_Text cashTokenContents;
  [Header("Prices")]
  [SerializeField]
  private TMP_Text productPrice;
  [SerializeField]
  private TMP_Text newPrice;
  [Header("Sales")]
  [SerializeField]
  private TMP_Text infoBanner;
  [SerializeField]
  private TMP_Text saleBanner;
  private string buyNowString;
  private string productID;
  private SmBundle bundleProduct;
  private bool canHaveSpecialOffer;
  private string specialOfferType;
  private bool firebaseSpecialOffer;
  private List<AvailableProduct<SmBundle>> availableBundles;

  private bool UserSpecialOffer { get; set; }

  protected override void Awake()
  {
    base.Awake();
    ShopController.OnPurchaseProcessed += new Action<string>(this.CheckPurchasedStarterBundle);
  }

  private void OnDestroy()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.CheckPurchasedStarterBundle);
  }

  private void CheckPurchasedStarterBundle(string productId)
  {
    if (!productId.Contains("sm25_bundle_starter_offer") || !(this.productID == productId))
      return;
    this.PopulateProduct(BundlesScreenConfig.Instance.GetStarterBundleReplacementProduct());
  }

  private void GetReferences()
  {
    this.canHaveSpecialOffer = CustomerDataController.Instance.CanHaveSpecialOffer();
    this.specialOfferType = CustomerDataController.Instance.GetSpecialOfferType();
    this.buyNowString = Translation.GetText("buy-now");
  }

  private void Update()
  {
    if (!this.UserSpecialOffer)
      return;
    this.UpdateSpecialOfferCountdown();
  }

  public override void PopulateProduct(FirebaseProduct bundleItem)
  {
    this.GetReferences();
    this.productID = bundleItem.ProductID;
    if (this.productID == "SpecialOfferBundle")
    {
      this.firebaseSpecialOffer = true;
      this.productID = this.GetSpecialOfferID();
      this.EnableSpecialOfferUI();
    }
    this.bundleProduct = ShopProducts.InGameItems.GetBundleItem(this.productID);
    this.productID = this.bundleProduct.ProductID;
    this.productTitle.SetText(BundlesScreenConfig.GetProductName(this.productID));
    this.PopulateProductImage(bundleItem.Image);
    this.PopulateBackgroundImage(bundleItem.Style);
    this.PopulateBannerText(this.productID, bundleItem.InfoBanner);
    this.PopulateSaleUI(bundleItem.InfoBanner);
    this.PopulateBundleContents();
    this.PopulateSavingsPercentage();
  }

  private void PopulateSavingsPercentage()
  {
    this.saleBanner.transform.parent.gameObject.SetActive(true);
    this.saleBanner.SetText(Translation.SingularReplace("percent-off", (-this.bundleProduct.GetSavingsPercentage()).ToString()));
  }

  private void PopulateSaleUI(string infoBanner)
  {
    this.DisablePanelSaleUI();
    string saleProductID;
    if (!ShopProducts.TryGetCorrespondingSaleProductID(this.productID, out saleProductID) || ((ShopProducts.IsBundleProductOnSale(this.productID) ? 1 : 0) | (!this.canHaveSpecialOffer ? (false ? 1 : 0) : (this.specialOfferType == saleProductID ? 1 : 0))) == 0 && !this.firebaseSpecialOffer)
      return;
    this.productID = this.EnableSaleUI(infoBanner, saleProductID);
  }

  private void DisablePanelSaleUI()
  {
    this.productPrice.SetText(ShopController.Instance.GetPriceText(this.productID));
    this.productPrice.gameObject.SetActive(true);
    this.newPrice.gameObject.SetActive(false);
  }

  private string EnableSaleUI(string infoBanner, string saleProductID)
  {
    if (this.productID == "sm25_bundle_starter_offer")
    {
      this.EnableStarterBundleUI();
    }
    else
    {
      this.bundleProduct = CustomerDataController.Instance.CustomerDataHolder.Metadata.InGameItems.GetBundleItem(saleProductID);
      this.EnableStandardSaleUI(saleProductID);
      this.productID = this.bundleProduct.ProductID;
    }
    if (this.specialOfferType == saleProductID)
      this.PopulateBannerText(saleProductID, infoBanner);
    return saleProductID;
  }

  private void EnableStarterBundleUI()
  {
    this.productPrice.SetText(ShopController.Instance.GetPriceText(this.productID));
    this.productPrice.gameObject.SetActive(true);
    this.newPrice.gameObject.SetActive(false);
    this.EnableSaleBackground();
  }

  private void EnableStandardSaleUI(string saleProductID)
  {
    this.productPrice.gameObject.SetActive(false);
    this.newPrice.gameObject.SetActive(true);
    this.EnableSaleBackground();
    this.newPrice.SetText(ShopController.Instance.GetPriceText(saleProductID));
  }

  private void PopulateBannerText(string productID, string infoBannerText)
  {
    this.infoBanner.SetText("");
    bool flag = !string.IsNullOrEmpty(infoBannerText);
    if (flag)
      this.infoBanner.SetText(Translation.GetText(infoBannerText));
    this.infoBanner.transform.parent.gameObject.SetActive(flag);
    if (!(this.specialOfferType == productID))
      return;
    this.EnableSpecialOfferUI();
  }

  private void EnableSpecialOfferUI()
  {
    this.UserSpecialOffer = true;
    this.infoBanner.transform.parent.gameObject.SetActive(true);
    this.EnableSaleBackground();
    this.UpdateSpecialOfferCountdown();
  }

  private void PopulateBundleContents()
  {
    this.cashTokenContents.SetText(this.bundleProduct.CashTokens.ToString());
    this.goldContents.SetText(string.Format("{0:#,###0}", (object) this.bundleProduct.Gold));
    this.boostContents.SetText(this.bundleProduct.Boosts.ToString());
  }

  protected override void OnClickProduct()
  {
    ShopHelpers.PurchaseInAppProduct(this.productID, this.productPrice.gameObject);
  }

  private void UpdateSpecialOfferCountdown()
  {
    TimeSpan timeSpan = CustomerDataController.Instance.GetSpecialOfferEndTime() - CustomerDataController.Instance.ServerTime;
    if (timeSpan.TotalSeconds >= 0.0)
      this.infoBanner.SetText("{0:00}:{1:00}:{2:00}", (float) (timeSpan.Days * 24 + timeSpan.Hours), (float) timeSpan.Minutes, (float) timeSpan.Seconds);
    else
      this.infoBanner.SetText(this.buyNowString);
  }

  private string GetSpecialOfferID()
  {
    this.availableBundles = BundlesScreenConfig.GetAvailableProducts();
    if (!CustomerDataController.Instance.CanHaveSpecialOffer())
      return this.GetRandomSpecialOfferProductID();
    this.productID = CustomerDataController.Instance.GetSpecialOfferType();
    return this.productID == "sm25_bundle_starter_offer" ? BundlesScreenConfig.Instance.StarterBundleID : this.GetUserSpecialOfferProductID();
  }

  private string GetUserSpecialOfferProductID()
  {
    string productID = this.productID.Replace("_0", "");
    foreach (AvailableProduct<SmBundle> availableBundle in this.availableBundles)
    {
      if (availableBundle.ProductID.Contains(productID))
        productID = availableBundle.ProductID;
    }
    string saleProductID;
    if (ShopProducts.TryGetCorrespondingSaleProductID(productID, out saleProductID))
      productID = saleProductID;
    return productID;
  }

  private string GetRandomSpecialOfferProductID()
  {
    return this.availableBundles[Game.Rand.Next(0, this.availableBundles.Count - 1)].ProductID;
  }
}
