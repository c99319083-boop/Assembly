// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.BundlesScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class BundlesScreenConfig
{
  private static BundlesScreenConfig instance;
  public string StarterBundleID;
  public int StarterBundlePosition;
  public FirebaseProduct[] Items;

  public static BundlesScreenConfig Instance
  {
    get
    {
      if (BundlesScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        BundlesScreenConfig.instance = RemoteConfig.GetJSON<BundlesScreenConfig>(RemoteKeys.BundlesScreenConfig, "{\"StarterBundleID\":\"sm25_bundle_starter_offer\",\"StarterBundlePosition\":1,\"Items\":[{\"ProductID\":\"sm25_bundle_super\",\"Image\":\"sm25_bundle_super\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":null},{\"ProductID\":\"sm25_bundle_mega\",\"Image\":\"sm25_bundle_mega\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":null},{\"ProductID\":\"sm25_bundle_champion\",\"Image\":\"sm25_bundle_champion\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":null},{\"ProductID\":\"sm25_bundle_ultimate\",\"Image\":\"sm25_bundle_ultimate\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":null}]}");
      return BundlesScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmBundle>> GetAvailableProducts()
  {
    InGameItemsContainer inGameItems = CustomerDataController.Instance.CustomerDataHolder.Metadata.InGameItems;
    List<AvailableProduct<SmBundle>> availableProducts = new List<AvailableProduct<SmBundle>>();
    BundlesScreenConfig instance = BundlesScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string productId = instance.Items[index].ProductID;
      SmBundle bundleItem = inGameItems.GetBundleItem(productId);
      AvailableProduct<SmBundle> availableProduct = new AvailableProduct<SmBundle>()
      {
        ProductID = productId,
        Product = bundleItem
      };
      availableProducts.Add(availableProduct);
    }
    return availableProducts;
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

  public FirebaseProduct GetStarterBundleReplacementProduct()
  {
    for (int index = 0; index < this.Items.Length; ++index)
    {
      if (!this.Items[index].ProductID.Contains("sm25_bundle_starter_offer"))
        return this.Items[index];
    }
    return (FirebaseProduct) null;
  }

  public static string GetProductName(string productID)
  {
    switch (productID)
    {
      case "sm25_bundle_champion":
      case "sm25_bundle_champion_a":
      case "sm25_bundle_champion_offer":
      case "sm25_bundle_champion_offer_a":
        return Translation.GetText("champion-bundle");
      case "sm25_bundle_mega":
      case "sm25_bundle_mega_a":
      case "sm25_bundle_mega_offer":
      case "sm25_bundle_mega_offer_a":
        return Translation.GetText("mega-bundle");
      case "sm25_bundle_starter_offer":
      case "sm25_bundle_starter_offer_a":
        return Translation.GetText("starter-bundle");
      case "sm25_bundle_super":
      case "sm25_bundle_super_a":
      case "sm25_bundle_super_offer":
      case "sm25_bundle_super_offer_a":
        return Translation.GetText("super-bundle");
      case "sm25_bundle_ultimate":
      case "sm25_bundle_ultimate_a":
      case "sm25_bundle_ultimate_offer":
      case "sm25_bundle_ultimate_offer_a":
        return Translation.GetText("ultimate-bundle");
      default:
        return "";
    }
  }

  public FirebaseProduct GetStarterBundleItem()
  {
    return new FirebaseProduct()
    {
      ProductID = this.StarterBundleID,
      Image = "sm25_bundle_super"
    };
  }

  public FirebaseProduct GetHighestValueProduct()
  {
    List<AvailableProduct<SmBundle>> list = BundlesScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmBundle>, long>((Func<AvailableProduct<SmBundle>, long>) (x => x.Product.Gold)).ToList<AvailableProduct<SmBundle>>();
    return BundlesScreenConfig.Instance.GetFirebaseProduct(list[list.Count - 1].ProductID);
  }
}
