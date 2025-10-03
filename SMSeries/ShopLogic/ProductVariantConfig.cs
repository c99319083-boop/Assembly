// Decompiled with JetBrains decompiler
// Type: SMSeries.ShopLogic.ProductVariantConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.ShopLogic;

[Serializable]
public class ProductVariantConfig
{
  public SMSeries.ShopLogic.ProductCatalogue[] ProductCatalogue;

  public string GetVariant(string productID)
  {
    SMSeries.ShopLogic.ProductCatalogue catalogue = this.GetCatalogue(ShopProducts.GetProductType(productID));
    if (catalogue != null)
      return catalogue.GetVariant(productID).ToUpper();
    CrashReportLogging.Log($"Shop - Failed attempt to find a Product Catalogue for productId: {productID}.\nUpdate ProductVariantConfig in Firebase Remote Config. Using Id {productID}");
    return productID;
  }

  private SMSeries.ShopLogic.ProductCatalogue GetCatalogue(ShopProducts.ProductType productType)
  {
    for (int index = 0; index < this.ProductCatalogue.Length; ++index)
    {
      SMSeries.ShopLogic.ProductCatalogue catalogue = this.ProductCatalogue[index];
      if (catalogue.Type == productType.ToString())
        return catalogue;
    }
    return (SMSeries.ShopLogic.ProductCatalogue) null;
  }
}
