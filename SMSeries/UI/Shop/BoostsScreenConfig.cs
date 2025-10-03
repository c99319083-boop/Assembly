// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.BoostsScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class BoostsScreenConfig
{
  private static BoostsScreenConfig instance;
  public FirebaseProduct[] Items;

  public static BoostsScreenConfig Instance
  {
    get
    {
      if (BoostsScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        BoostsScreenConfig.instance = RemoteConfig.GetJSON<BoostsScreenConfig>(RemoteKeys.BoostsScreenConfig, "{\"Items\":[{\"ProductID\":\"sm25_boost_1\",\"Image\":\"sm25_boost_1\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_boost_2\",\"Image\":\"sm25_boost_2\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_boost_3\",\"Image\":\"sm25_boost_3\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_boost_4\",\"Image\":\"sm25_boost_4\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null}]}");
      return BoostsScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmBoost>> GetAvailableProducts()
  {
    InGameItemsContainer inGameItems = CustomerDataController.Instance.CustomerDataHolder.Metadata.InGameItems;
    List<AvailableProduct<SmBoost>> availableProducts = new List<AvailableProduct<SmBoost>>();
    BoostsScreenConfig instance = BoostsScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string productId = instance.Items[index].ProductID;
      SmBoost boostItem = inGameItems.GetBoostItem(productId);
      AvailableProduct<SmBoost> availableProduct = new AvailableProduct<SmBoost>()
      {
        ProductID = productId,
        Product = boostItem
      };
      availableProducts.Add(availableProduct);
    }
    return availableProducts;
  }

  public static SmBoost GetCheapestAvailableProduct()
  {
    return BoostsScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmBoost>, long>((Func<AvailableProduct<SmBoost>, long>) (x => x.Product.Cost)).FirstOrDefault<AvailableProduct<SmBoost>>().Product;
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

  public FirebaseProduct GetHighestValueProduct()
  {
    List<AvailableProduct<SmBoost>> list = BoostsScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmBoost>, long>((Func<AvailableProduct<SmBoost>, long>) (x => x.Product.Boosts)).ToList<AvailableProduct<SmBoost>>();
    return BoostsScreenConfig.Instance.GetFirebaseProduct(list[list.Count - 1].ProductID);
  }
}
