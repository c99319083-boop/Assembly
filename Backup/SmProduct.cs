// Decompiled with JetBrains decompiler
// Type: SmProduct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;

#nullable disable
public class SmProduct
{
  [JsonProperty("ProductID")]
  public string ProductID { get; set; }

  [JsonProperty("SaleProductID")]
  public string SaleProductID { get; set; }

  [JsonProperty("ProductType")]
  public string ProductTypeID { get; set; }

  public ShopProducts.ProductType GetProductType()
  {
    ShopProducts.ProductType result;
    return Enum.TryParse<ShopProducts.ProductType>(this.ProductTypeID, true, out result) ? result : ShopProducts.ProductType.Gold;
  }
}
