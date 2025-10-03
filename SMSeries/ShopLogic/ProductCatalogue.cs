// Decompiled with JetBrains decompiler
// Type: SMSeries.ShopLogic.ProductCatalogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.ShopLogic;

[Serializable]
public class ProductCatalogue
{
  public string Type;
  public Product[] Products;

  public string GetVariant(string productID)
  {
    for (int index = 0; index < this.Products.Length; ++index)
    {
      Product product = this.Products[index];
      if (product.ProductID == productID)
        return product.Variant;
    }
    return "";
  }
}
