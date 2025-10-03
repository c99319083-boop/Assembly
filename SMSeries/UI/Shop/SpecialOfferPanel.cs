// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.SpecialOfferPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class SpecialOfferPanel : MonoBehaviour
{
  private SpecialOfferConfig config;
  private bool vipProductActive;

  private void Awake()
  {
    this.config = RemoteConfig.GetJSON<SpecialOfferConfig>(RemoteKeys.SpecialOfferConfig, "{\"Items\":[{\"ProductID\":\"UltimateEdition\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"SpecialOfferBundle\",\"Image\":\"sm25_bundle_ultimate\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]}");
    this.PopulateProduct();
  }

  private void OnEnable()
  {
    ShopController.OnPurchaseProcessed += new Action<string>(this.CheckPurchasedVIP);
    this.CheckVIPStatus();
  }

  private void OnDisable()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.CheckPurchasedVIP);
  }

  private void OnApplicationPause(bool pause)
  {
    if (pause)
      return;
    this.CheckVIPStatus();
  }

  private void CheckVIPStatus()
  {
    if (!CustomerDataController.Instance.IsUltimateEditionUser || !this.vipProductActive)
      return;
    this.ResetProducts();
  }

  private void CheckPurchasedVIP(string productID)
  {
    if (!ShopProducts.IsVIPProduct(productID) || !this.vipProductActive)
      return;
    this.ResetProducts();
  }

  private void PopulateProduct()
  {
    int num = Game.instance.RandomRange(0, 2);
    FirebaseProduct product = (FirebaseProduct) null;
    if (num == 0)
    {
      string vertexOffer = CustomerDataController.Instance.VertexOffer;
      ShopProducts.ProductType productType = ShopProducts.GetProductType(vertexOffer);
      if (!string.IsNullOrEmpty(vertexOffer) && productType != ShopProducts.ProductType.None)
        product = new FirebaseProduct(vertexOffer);
    }
    if (product == null)
    {
      for (int index = 0; index < this.config.Items.Length; ++index)
      {
        product = this.config.Items[index];
        if (this.ProductValidForUser(product.ProductID))
          break;
      }
    }
    this.PopulateProductUI(product);
    this.vipProductActive = product.ProductID == "UltimateEdition";
  }

  private void PopulateProductUI(FirebaseProduct product)
  {
    ProductPanel productPanel = ProductPanel.CreateProductPanel(product.ProductID, this.transform, true);
    if ((UnityEngine.Object) productPanel == (UnityEngine.Object) null)
    {
      CrashReportLogging.Log("Shop - Failed to create Product Panel UI for productId: " + product.ProductID);
      product = new FirebaseProduct("sm25_gold_1");
      productPanel = ProductPanel.CreateProductPanel("sm25_gold_1", this.transform);
    }
    productPanel.PopulateProduct(product);
    productPanel.GetComponent<RectTransform>().StretchToParent();
  }

  private bool ProductValidForUser(string productId)
  {
    return CustomerDataController.Instance.IsUltimateEditionUser ? productId != "UltimateEdition" && productId != "EnhancedEdition" : !CustomerDataController.Instance.IsEnhancedEditionUser || productId != "EnhancedEdition";
  }

  private void ResetProducts()
  {
    foreach (Component component in this.transform)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    this.PopulateProduct();
  }
}
