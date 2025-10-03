// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.CashTokenScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class CashTokenScreenConfig
{
  private static CashTokenScreenConfig instance;
  public FirebaseProduct[] Items;

  public static CashTokenScreenConfig Instance
  {
    get
    {
      if (CashTokenScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        CashTokenScreenConfig.instance = RemoteConfig.GetJSON<CashTokenScreenConfig>(RemoteKeys.CashTokenScreenConfig, "{\"Items\":[{\"ProductID\":\"sm25_cash_token_1\",\"Image\":\"sm25_cash_token_1\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_token_2\",\"Image\":\"sm25_cash_token_2\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_token_3\",\"Image\":\"sm25_cash_token_3\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_cash_token_4\",\"Image\":\"sm25_cash_token_4\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null}]}");
      return CashTokenScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmCashToken>> GetAvailableProducts()
  {
    InGameItemsContainer inGameItems = CustomerDataController.Instance.CustomerDataHolder.Metadata.InGameItems;
    List<AvailableProduct<SmCashToken>> availableProducts = new List<AvailableProduct<SmCashToken>>();
    CashTokenScreenConfig instance = CashTokenScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string productId = instance.Items[index].ProductID;
      SmCashToken cashTokenItem = inGameItems.GetCashTokenItem(productId);
      AvailableProduct<SmCashToken> availableProduct = new AvailableProduct<SmCashToken>()
      {
        ProductID = productId,
        Product = cashTokenItem
      };
      availableProducts.Add(availableProduct);
    }
    return availableProducts;
  }

  public static SmCashToken GetCheapestAvailableProduct()
  {
    return CashTokenScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCashToken>, long>((Func<AvailableProduct<SmCashToken>, long>) (x => x.Product.Cost)).FirstOrDefault<AvailableProduct<SmCashToken>>().Product;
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
    List<AvailableProduct<SmCashToken>> list = CashTokenScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCashToken>, long>((Func<AvailableProduct<SmCashToken>, long>) (x => x.Product.CashTokens)).ToList<AvailableProduct<SmCashToken>>();
    return CashTokenScreenConfig.Instance.GetFirebaseProduct(list[list.Count - 1].ProductID);
  }
}
