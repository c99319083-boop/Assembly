// Decompiled with JetBrains decompiler
// Type: SmBundle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using SMSeries.UI.Shop;
using System;

#nullable disable
public class SmBundle : SmProduct
{
  [JsonProperty("Credits")]
  public long Gold { get; set; }

  [JsonProperty("CashTokens")]
  public long CashTokens { get; set; }

  [JsonProperty("Boosts")]
  public long Boosts { get; set; }

  [JsonProperty("PurchaseTotal")]
  public double PurchaseTotal { get; set; }

  public double GetSavingsPercentage()
  {
    SmBundle bundleItem = ShopProducts.InGameItems.GetBundleItem(this.ProductID);
    SmGold availableProduct1 = GoldScreenConfig.GetCheapestAvailableProduct();
    float num1 = (float) availableProduct1.PurchaseTotal / (float) availableProduct1.Gold;
    SmCashToken availableProduct2 = CashTokenScreenConfig.GetCheapestAvailableProduct();
    float num2 = (float) (availableProduct2.Cost / availableProduct2.CashTokens) * num1;
    SmBoost availableProduct3 = BoostsScreenConfig.GetCheapestAvailableProduct();
    float num3 = (float) (availableProduct3.Cost / availableProduct3.Boosts) * num1;
    float num4 = (float) ((double) bundleItem.CashTokens * (double) num2 + (double) bundleItem.Boosts * (double) num3 + (double) bundleItem.Gold * (double) num1);
    return Math.Floor((bundleItem.PurchaseTotal / (double) num4 - 1.0) * 100.0);
  }
}
