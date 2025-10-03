// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Reward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
namespace SMSeries.Publishing;

public class Reward
{
  [JsonProperty("ProductId")]
  public string ItemId { get; set; }

  [JsonProperty("Quantity")]
  public int Quantity { get; set; }

  public ShopProducts.ProductType ProductType
  {
    get
    {
      if (this.ItemId.Contains("Credits"))
        return ShopProducts.ProductType.Gold;
      if (this.ItemId.Contains("Boosts"))
        return ShopProducts.ProductType.Boosts;
      if (this.ItemId.Contains("CashTokens"))
        return ShopProducts.ProductType.CashToken;
      if (this.ItemId.Contains("_kit_"))
        return ShopProducts.ProductType.Kit;
      if (this.ItemId.Contains("_badge_"))
        return ShopProducts.ProductType.Badge;
      return this.ItemId.Contains("_manager_") ? ShopProducts.ProductType.ManagerCosmetic : ShopProducts.ProductType.None;
    }
  }
}
