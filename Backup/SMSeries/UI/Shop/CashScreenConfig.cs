// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.CashScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class CashScreenConfig
{
  private static CashScreenConfig instance;
  public FirebaseProduct[] Items;

  public static CashScreenConfig Instance
  {
    get
    {
      if (CashScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        CashScreenConfig.instance = RemoteConfig.GetJSON<CashScreenConfig>(RemoteKeys.CashScreenConfig, "{\"Items\":[{\"ProductID\":\"sm25_cash_1\",\"Image\":\"sm25_cash_1\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_2\",\"Image\":\"sm25_cash_2\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_3\",\"Image\":\"sm25_cash_3\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_4\",\"Image\":\"sm25_cash_4\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_5\",\"Image\":\"sm25_cash_5\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_6\",\"Image\":\"sm25_cash_6\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null}]}");
      return CashScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmCash>> GetAvailableProducts()
  {
    List<AvailableProduct<SmCash>> availableProducts = new List<AvailableProduct<SmCash>>();
    CashScreenConfig instance = CashScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string productId = instance.Items[index].ProductID;
      SmCash cashItem = ShopProducts.InGameItems.GetCashItem(productId);
      AvailableProduct<SmCash> availableProduct = new AvailableProduct<SmCash>()
      {
        ProductID = productId,
        Product = cashItem
      };
      availableProducts.Add(availableProduct);
    }
    return availableProducts;
  }

  public static SmCash GetCheapestAvailableProduct()
  {
    return CashScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCash>, long>((Func<AvailableProduct<SmCash>, long>) (x => x.Product.Cost)).FirstOrDefault<AvailableProduct<SmCash>>().Product;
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
    List<AvailableProduct<SmCash>> list = CashScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCash>, long>((Func<AvailableProduct<SmCash>, long>) (x => x.Product.Cash)).ToList<AvailableProduct<SmCash>>();
    return CashScreenConfig.Instance.GetFirebaseProduct(list[list.Count - 1].ProductID);
  }
}
