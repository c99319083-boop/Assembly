// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.FirebaseProduct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class FirebaseProduct
{
  public string ProductID;
  public string Image;
  public string Style;
  public string ExtraAmount;
  public string InfoBanner;

  public ShopProducts.ProductType ProductType => ShopProducts.GetProductType(this.ProductID);

  public FirebaseProduct()
  {
  }

  public FirebaseProduct(string productID)
  {
    this.ProductID = productID;
    this.Image = productID;
  }

  public static string ValidateProductId(string productId)
  {
    switch (productId)
    {
      case "UltimateEdition":
        return SmUltimateEdition.ActiveEditionId;
      case "EnhancedEdition":
        return SmEnhancedEdition.ActiveEditionId;
      default:
        return productId;
    }
  }

  public static FirebaseProduct GetFirebaseProduct(
    ShopProducts.ProductType productType,
    string productID)
  {
    switch (productType)
    {
      case ShopProducts.ProductType.Gold:
        return GoldScreenConfig.Instance.GetFirebaseProduct(productID);
      case ShopProducts.ProductType.Cash:
        return CashScreenConfig.Instance.GetFirebaseProduct(productID);
      case ShopProducts.ProductType.CashToken:
        return CashTokenScreenConfig.Instance.GetFirebaseProduct(productID);
      case ShopProducts.ProductType.Boosts:
        return BoostsScreenConfig.Instance.GetFirebaseProduct(productID);
      case ShopProducts.ProductType.Saves:
        return SavesScreenConfig.Instance.GetFirebaseProduct(productID);
      case ShopProducts.ProductType.Bundle:
        return BundlesScreenConfig.Instance.GetFirebaseProduct(productID);
      default:
        return (FirebaseProduct) null;
    }
  }
}
