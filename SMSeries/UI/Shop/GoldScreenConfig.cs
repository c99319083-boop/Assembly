// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.GoldScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class GoldScreenConfig
{
  private static GoldScreenConfig instance;
  public string LayoutID;
  public FirebaseProduct[] Items;

  public static GoldScreenConfig Instance
  {
    get
    {
      if (GoldScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        GoldScreenConfig.instance = RemoteConfig.GetJSON<GoldScreenConfig>(RemoteKeys.GoldScreenConfig, "{\"LayoutID\":\"GoldConfig_1\",\"Items\":[{\"ProductID\":\"sm25_gold_1\",\"Image\":\"sm25_gold_1\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_2\",\"Image\":\"sm25_gold_2\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":\"sale\"},{\"ProductID\":\"sm25_gold_3\",\"Image\":\"sm25_gold_3\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_gold_4\",\"Image\":\"sm25_gold_4\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_gold_5\",\"Image\":\"sm25_gold_5\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_gold_6\",\"Image\":\"sm25_gold_6\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null}]}");
      return GoldScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmGold>> GetAvailableProducts()
  {
    List<AvailableProduct<SmGold>> availableProducts = new List<AvailableProduct<SmGold>>();
    GoldScreenConfig instance = GoldScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string productId = instance.Items[index].ProductID;
      SmGold goldItem = ShopProducts.InGameItems.GetGoldItem(productId);
      AvailableProduct<SmGold> availableProduct = new AvailableProduct<SmGold>()
      {
        ProductID = productId,
        Product = goldItem
      };
      availableProducts.Add(availableProduct);
    }
    return availableProducts;
  }

  public static SmGold GetCheapestAvailableProduct()
  {
    return GoldScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmGold>, double>((Func<AvailableProduct<SmGold>, double>) (x => x.Product.PurchaseTotal)).FirstOrDefault<AvailableProduct<SmGold>>().Product;
  }

  public FirebaseProduct GetFirebaseProduct(string productID)
  {
    for (int index = 0; index < this.Items.Length; ++index)
    {
      if (this.Items[index].ProductID == productID)
        return this.Items[index];
    }
    return (FirebaseProduct) null;
  }

  public FirebaseProduct GetRecommendedProduct(float amount)
  {
    List<AvailableProduct<SmGold>> list = GoldScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmGold>, long>((Func<AvailableProduct<SmGold>, long>) (x => x.Product.Gold)).ToList<AvailableProduct<SmGold>>();
    List<AvailableProduct<SmGold>> availableProductList = list;
    AvailableProduct<SmGold> availableProduct = availableProductList[availableProductList.Count - 1];
    for (int index = 0; index < list.Count; ++index)
    {
      if ((double) list[index].Product.Gold >= (double) amount)
      {
        availableProduct = list[index];
        break;
      }
    }
    return GoldScreenConfig.Instance.GetFirebaseProduct(availableProduct.ProductID);
  }

  public FirebaseProduct GetHighestValueProduct()
  {
    List<AvailableProduct<SmGold>> list = GoldScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmGold>, long>((Func<AvailableProduct<SmGold>, long>) (x => x.Product.Gold)).ToList<AvailableProduct<SmGold>>();
    return GoldScreenConfig.Instance.GetFirebaseProduct(list[list.Count - 1].ProductID);
  }
}
