// Decompiled with JetBrains decompiler
// Type: ShopProducts
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Shop;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public static class ShopProducts
{
  public const string PreRegistrationReward = "sm25_prereg_reward";
  public const string VertexProduct = "Vertex";
  public const string SpecialOfferBundle = "SpecialOfferBundle";
  public const string EnhancedEdition25 = "sm25_enhanced_edition";
  public const string EnhancedEdition25A = "sm25_enhanced_edition_a";
  public const string EnhancedEdition25Offer = "sm25_enhanced_edition_offer";
  public const string EnhancedEdition25OfferA = "sm25_enhanced_edition_offer_a";
  public const string EnhancedEdition26 = "sm26_enhanced_edition";
  public const string EnhancedEdition26Offer = "sm26_enhanced_edition_offer";
  public const string EnhancedEdition26A = "sm26_enhanced_edition_a";
  public const string EnhancedEdition26OfferA = "sm26_enhanced_edition_offer_a";
  public const string UltimateEdition25 = "sm25_ultimate_edition";
  public const string UltimateEdition25A = "sm25_ultimate_edition_a";
  public const string UltimateEdition25Offer = "sm25_ultimate_edition_offer";
  public const string UltimateEdition25OfferA = "sm25_ultimate_edition_offer_a";
  public const string UltimateEdition26 = "sm26_ultimate_edition";
  public const string UltimateEdition26Offer = "sm26_ultimate_edition_offer";
  public const string UltimateEdition26A = "sm26_ultimate_edition_a";
  public const string UltimateEdition26OfferA = "sm26_ultimate_edition_offer_a";
  public const string Gold1 = "sm25_gold_1";
  public const string Gold2 = "sm25_gold_2";
  public const string Gold3 = "sm25_gold_3";
  public const string Gold4 = "sm25_gold_4";
  public const string Gold5 = "sm25_gold_5";
  public const string Gold6 = "sm25_gold_6";
  public const string Gold1A = "sm25_gold_1_a";
  public const string Gold2A = "sm25_gold_2_a";
  public const string Gold3A = "sm25_gold_3_a";
  public const string Gold4A = "sm25_gold_4_a";
  public const string Gold5A = "sm25_gold_5_a";
  public const string Gold6A = "sm25_gold_6_a";
  public const string Gold1Offer = "sm25_gold_1_offer";
  public const string Gold2Offer = "sm25_gold_2_offer";
  public const string Gold3Offer = "sm25_gold_3_offer";
  public const string Gold4Offer = "sm25_gold_4_offer";
  public const string Gold5Offer = "sm25_gold_5_offer";
  public const string Gold6Offer = "sm25_gold_6_offer";
  public const string Gold1OfferA = "sm25_gold_1_offer_a";
  public const string Gold2OfferA = "sm25_gold_2_offer_a";
  public const string Gold3OfferA = "sm25_gold_3_offer_a";
  public const string Gold4OfferA = "sm25_gold_4_offer_a";
  public const string Gold5OfferA = "sm25_gold_5_offer_a";
  public const string Gold6OfferA = "sm25_gold_6_offer_a";
  public const string CashToken1 = "sm25_cash_token_1";
  public const string CashToken2 = "sm25_cash_token_2";
  public const string CashToken3 = "sm25_cash_token_3";
  public const string CashToken4 = "sm25_cash_token_4";
  public const string Cash1 = "sm25_cash_1";
  public const string Cash2 = "sm25_cash_2";
  public const string Cash3 = "sm25_cash_3";
  public const string Cash4 = "sm25_cash_4";
  public const string Cash5 = "sm25_cash_5";
  public const string Cash6 = "sm25_cash_6";
  public const string EnhancedCashStart = "sm25_newgamecash_1";
  public const string LegendaryCashStart = "sm25_newgamecash_2";
  public const string SavesSlot1 = "sm25_saves_1";
  public const string SavesSlot2 = "sm25_saves_2";
  public const string SavesSlot3 = "sm25_saves_3";
  public const string SavesSlot4 = "sm25_saves_4";
  public const string SuperBundle = "sm25_bundle_super";
  public const string MegaBundle = "sm25_bundle_mega";
  public const string ChampionBundle = "sm25_bundle_champion";
  public const string UltimateBundle = "sm25_bundle_ultimate";
  public const string SuperBundleA = "sm25_bundle_super_a";
  public const string MegaBundleA = "sm25_bundle_mega_a";
  public const string ChampionBundleA = "sm25_bundle_champion_a";
  public const string UltimateBundleA = "sm25_bundle_ultimate_a";
  public const string StarterBundleOffer = "sm25_bundle_starter_offer";
  public const string SuperBundleOffer = "sm25_bundle_super_offer";
  public const string MegaBundleOffer = "sm25_bundle_mega_offer";
  public const string ChampionBundleOffer = "sm25_bundle_champion_offer";
  public const string UltimateBundleOffer = "sm25_bundle_ultimate_offer";
  public const string StarterBundleOfferA = "sm25_bundle_starter_offer_a";
  public const string SuperBundleOfferA = "sm25_bundle_super_offer_a";
  public const string MegaBundleOfferA = "sm25_bundle_mega_offer_a";
  public const string ChampionBundleOfferA = "sm25_bundle_champion_offer_a";
  public const string UltimateBundleOfferA = "sm25_bundle_ultimate_offer_a";
  public const string Boosts1 = "sm25_boost_1";
  public const string Boosts2 = "sm25_boost_2";
  public const string Boosts3 = "sm25_boost_3";
  public const string Boosts4 = "sm25_boost_4";
  public const string GiveawayEventRedeemAll = "sms_multi_reward";

  public static InGameItemsContainer InGameItems
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Metadata.InGameItems;
  }

  public static List<string> ConsumableProducts { get; } = new List<string>()
  {
    "sm25_gold_1",
    "sm25_gold_2",
    "sm25_gold_3",
    "sm25_gold_4",
    "sm25_gold_5",
    "sm25_gold_6",
    "sm25_gold_1_offer",
    "sm25_gold_2_offer",
    "sm25_gold_3_offer",
    "sm25_gold_4_offer",
    "sm25_gold_5_offer",
    "sm25_gold_6_offer",
    "sm25_saves_1",
    "sm25_saves_2",
    "sm25_saves_3",
    "sm25_saves_4",
    "sm25_bundle_super",
    "sm25_bundle_mega",
    "sm25_bundle_champion",
    "sm25_bundle_ultimate",
    "sm25_bundle_starter_offer",
    "sm25_bundle_super_offer",
    "sm25_bundle_mega_offer",
    "sm25_bundle_champion_offer",
    "sm25_bundle_ultimate_offer",
    "sm25_newgamecash_1",
    "sm25_newgamecash_2",
    "sms_multi_reward"
  };

  public static List<string> NonConsumableProducts { get; } = new List<string>()
  {
    "sm25_prereg_reward",
    SmEnhancedEdition.ActiveEditionId,
    SmEnhancedEdition.ActiveEditionOfferId,
    SmUltimateEdition.ActiveEditionId,
    SmUltimateEdition.ActiveEditionOfferId
  };

  public static bool AnyGoldProductOnSale
  {
    get
    {
      List<AvailableProduct<SmGold>> availableProducts = GoldScreenConfig.GetAvailableProducts();
      bool goldProductOnSale = ShopProducts.AreAllGoldProductsOnSale();
      for (int index = 0; index < availableProducts.Count; ++index)
      {
        if (ShopProducts.IsGoldProductOnSale(availableProducts[index].ProductID))
          goldProductOnSale = true;
      }
      return goldProductOnSale;
    }
  }

  public static bool AnyBundleProductOnSale
  {
    get
    {
      List<AvailableProduct<SmBundle>> availableProducts = BundlesScreenConfig.GetAvailableProducts();
      bool flag1 = ShopProducts.IsBundleProductOnSale("sm25_bundle_super");
      bool flag2 = CustomerDataController.Instance.CanHaveSpecialOffer() && CustomerDataController.Instance.GetSpecialOfferType() == "sm25_bundle_starter_offer";
      bool flag3 = ShopProducts.AreAllBundleProductsOnSale();
      for (int index = 0; index < availableProducts.Count; ++index)
      {
        if (ShopProducts.IsBundleProductOnSale(availableProducts[index].ProductID))
          flag3 = true;
      }
      return ShopProducts.AreAllBundleProductsOnSale() | flag1 | flag2 | flag3;
    }
  }

  public static bool IsNonConsumable(string productId)
  {
    return ShopProducts.NonConsumableProducts.Contains(productId);
  }

  public static bool AreAllGoldProductsOnSale()
  {
    return ((!ShopController.WithinSaleWindow() ? 0 : (RemoteConfig.GetValue(RemoteKeys.AllGoldSale, false) ? 1 : 0)) | (ShopController.EligibleForNewUserSale() ? 1 : 0)) != 0;
  }

  public static bool IsGoldProductOnSale(string productID)
  {
    if (ShopController.WithinSaleWindow())
    {
      switch (productID)
      {
        case "sm25_gold_1":
        case "sm25_gold_1_a":
        case "sm25_gold_1_offer":
        case "sm25_gold_1_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold1, false);
        case "sm25_gold_2":
        case "sm25_gold_2_a":
        case "sm25_gold_2_offer":
        case "sm25_gold_2_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold2, false);
        case "sm25_gold_3":
        case "sm25_gold_3_a":
        case "sm25_gold_3_offer":
        case "sm25_gold_3_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold3, false);
        case "sm25_gold_4":
        case "sm25_gold_4_a":
        case "sm25_gold_4_offer":
        case "sm25_gold_4_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold4, false);
        case "sm25_gold_5":
        case "sm25_gold_5_a":
        case "sm25_gold_5_offer":
        case "sm25_gold_5_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold5, false);
        case "sm25_gold_6":
        case "sm25_gold_6_a":
        case "sm25_gold_6_offer":
        case "sm25_gold_6_offer_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleGold6, false);
      }
    }
    return false;
  }

  public static SmGold GetRecommendedGoldItem(float amountRequired, out string productID)
  {
    IOrderedEnumerable<AvailableProduct<SmGold>> source = GoldScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmGold>, long>((Func<AvailableProduct<SmGold>, long>) (x => x.Product.Gold));
    foreach (AvailableProduct<SmGold> availableProduct in (IEnumerable<AvailableProduct<SmGold>>) source)
    {
      string productID1 = availableProduct.ProductID;
      SmGold recommendedGoldItem = availableProduct.Product;
      string saleProductID;
      if (ShopProducts.TryGetCorrespondingSaleProductID(productID1, out saleProductID) && (ShopProducts.IsGoldProductOnSale(productID1) || ShopProducts.AreAllGoldProductsOnSale()))
      {
        productID1 = saleProductID;
        recommendedGoldItem = ShopProducts.InGameItems.GetGoldItem(saleProductID);
      }
      if ((double) recommendedGoldItem.Gold >= (double) amountRequired)
      {
        productID = productID1;
        return recommendedGoldItem;
      }
    }
    AvailableProduct<SmGold> availableProduct1 = source.FirstOrDefault<AvailableProduct<SmGold>>();
    productID = availableProduct1.ProductID;
    return availableProduct1.Product;
  }

  public static SmCash GetRecommendedCashItem(float amountRequired, out string productID)
  {
    IOrderedEnumerable<AvailableProduct<SmCash>> source = CashScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCash>, long>((Func<AvailableProduct<SmCash>, long>) (x => x.Product.Cash));
    foreach (AvailableProduct<SmCash> availableProduct in (IEnumerable<AvailableProduct<SmCash>>) source)
    {
      string productId = availableProduct.ProductID;
      SmCash product = availableProduct.Product;
      if ((double) product.Cash >= (double) amountRequired)
      {
        productID = productId;
        return product;
      }
    }
    AvailableProduct<SmCash> availableProduct1 = source.FirstOrDefault<AvailableProduct<SmCash>>();
    productID = availableProduct1.ProductID;
    return availableProduct1.Product;
  }

  public static SmCashToken GetRecommendedCashTokenProduct(
    float amountRequired,
    out string productID)
  {
    IOrderedEnumerable<AvailableProduct<SmCashToken>> source = CashTokenScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmCashToken>, long>((Func<AvailableProduct<SmCashToken>, long>) (x => x.Product.CashTokens));
    foreach (AvailableProduct<SmCashToken> availableProduct in (IEnumerable<AvailableProduct<SmCashToken>>) source)
    {
      string productId = availableProduct.ProductID;
      SmCashToken product = availableProduct.Product;
      if ((double) SmCashToken.GetCashValue(product.CashTokens) >= (double) amountRequired)
      {
        productID = productId;
        return product;
      }
    }
    AvailableProduct<SmCashToken> availableProduct1 = source.FirstOrDefault<AvailableProduct<SmCashToken>>();
    productID = availableProduct1.ProductID;
    return availableProduct1.Product;
  }

  public static SmBoost GetRecommendedBoostItem(float amountRequired, out string productID)
  {
    IOrderedEnumerable<AvailableProduct<SmBoost>> source = BoostsScreenConfig.GetAvailableProducts().OrderBy<AvailableProduct<SmBoost>, long>((Func<AvailableProduct<SmBoost>, long>) (x => x.Product.Boosts));
    foreach (AvailableProduct<SmBoost> availableProduct in (IEnumerable<AvailableProduct<SmBoost>>) source)
    {
      string productId = availableProduct.ProductID;
      SmBoost product = availableProduct.Product;
      if ((double) product.Boosts >= (double) amountRequired)
      {
        productID = productId;
        return product;
      }
    }
    AvailableProduct<SmBoost> availableProduct1 = source.FirstOrDefault<AvailableProduct<SmBoost>>();
    productID = availableProduct1.ProductID;
    return availableProduct1.Product;
  }

  public static bool AreAllBundleProductsOnSale()
  {
    return ShopController.WithinSaleWindow() && RemoteConfig.GetValue(RemoteKeys.AllBundlesSale, false);
  }

  public static bool IsBundleProductOnSale(string productID)
  {
    int num = CustomerDataController.Instance.CanHaveSpecialOffer() ? 1 : 0;
    string specialOfferType = CustomerDataController.Instance.GetSpecialOfferType();
    if (num != 0 && specialOfferType == productID)
      return true;
    if (ShopController.WithinSaleWindow())
    {
      if (ShopProducts.AreAllBundleProductsOnSale())
        return true;
      switch (productID)
      {
        case "sm25_bundle_champion":
        case "sm25_bundle_champion_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleChampionBundle, false);
        case "sm25_bundle_mega":
        case "sm25_bundle_mega_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleMegaBundle, false);
        case "sm25_bundle_super":
        case "sm25_bundle_super_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleSuperBundle, false);
        case "sm25_bundle_ultimate":
        case "sm25_bundle_ultimate_a":
          return RemoteConfig.GetValue(RemoteKeys.SaleUltimateBundle, false);
      }
    }
    return false;
  }

  public static bool IsEnhancedEditionProductOnSale()
  {
    return ShopController.WithinSaleWindow() && RemoteConfig.GetValue(RemoteKeys.AdFreeSale, false);
  }

  public static bool IsUltimateEditionProductOnSale()
  {
    return ShopController.WithinSaleWindow() && RemoteConfig.GetValue(RemoteKeys.UltimateEditionSale, false);
  }

  public static bool TryGetCorrespondingSaleProductID(string productID, out string saleProductID)
  {
    bool correspondingSaleProductId = true;
    saleProductID = productID;
    switch (productID)
    {
      case "sm25_bundle_champion":
        saleProductID = "sm25_bundle_champion_offer";
        break;
      case "sm25_bundle_champion_a":
        saleProductID = "sm25_bundle_champion_offer_a";
        break;
      case "sm25_bundle_mega":
        saleProductID = "sm25_bundle_mega_offer";
        break;
      case "sm25_bundle_mega_a":
        saleProductID = "sm25_bundle_mega_offer_a";
        break;
      case "sm25_bundle_starter_offer":
        saleProductID = "sm25_bundle_starter_offer";
        break;
      case "sm25_bundle_starter_offer_a":
        saleProductID = "sm25_bundle_starter_offer_a";
        break;
      case "sm25_bundle_super":
        saleProductID = "sm25_bundle_super_offer";
        break;
      case "sm25_bundle_super_a":
        saleProductID = "sm25_bundle_super_offer_a";
        break;
      case "sm25_bundle_ultimate":
        saleProductID = "sm25_bundle_ultimate_offer";
        break;
      case "sm25_bundle_ultimate_a":
        saleProductID = "sm25_bundle_ultimate_offer_a";
        break;
      case "sm25_enhanced_edition":
        saleProductID = "sm25_enhanced_edition_offer";
        break;
      case "sm25_enhanced_edition_a":
        saleProductID = "sm25_enhanced_edition_offer_a";
        break;
      case "sm25_gold_1":
        saleProductID = "sm25_gold_1_offer";
        break;
      case "sm25_gold_1_a":
        saleProductID = "sm25_gold_1_offer_a";
        break;
      case "sm25_gold_2":
        saleProductID = "sm25_gold_2_offer";
        break;
      case "sm25_gold_2_a":
        saleProductID = "sm25_gold_2_offer_a";
        break;
      case "sm25_gold_3":
        saleProductID = "sm25_gold_3_offer";
        break;
      case "sm25_gold_3_a":
        saleProductID = "sm25_gold_3_offer_a";
        break;
      case "sm25_gold_4":
        saleProductID = "sm25_gold_4_offer";
        break;
      case "sm25_gold_4_a":
        saleProductID = "sm25_gold_4_offer_a";
        break;
      case "sm25_gold_5":
        saleProductID = "sm25_gold_5_offer";
        break;
      case "sm25_gold_5_a":
        saleProductID = "sm25_gold_5_offer_a";
        break;
      case "sm25_gold_6":
        saleProductID = "sm25_gold_6_offer";
        break;
      case "sm25_gold_6_a":
        saleProductID = "sm25_gold_6_offer_a";
        break;
      case "sm25_ultimate_edition":
        saleProductID = "sm25_ultimate_edition_offer";
        break;
      case "sm25_ultimate_edition_a":
        saleProductID = "sm25_ultimate_edition_offer_a";
        break;
      case "sm26_enhanced_edition":
        saleProductID = "sm26_enhanced_edition_offer";
        break;
      case "sm26_enhanced_edition_a":
        saleProductID = "sm26_enhanced_edition_offer_a";
        break;
      case "sm26_ultimate_edition":
        saleProductID = "sm26_ultimate_edition_offer";
        break;
      case "sm26_ultimate_edition_a":
        saleProductID = "sm26_ultimate_edition_offer_a";
        break;
      default:
        correspondingSaleProductId = false;
        break;
    }
    return correspondingSaleProductId;
  }

  public static bool TryGetUpSellProductID(string productID, out string upSellProductID)
  {
    bool upSellProductId = true;
    upSellProductID = (string) null;
    switch (productID)
    {
      case "sm25_bundle_champion":
        upSellProductID = "sm25_bundle_ultimate_offer";
        break;
      case "sm25_bundle_champion_a":
        upSellProductID = "sm25_bundle_ultimate_offer_a";
        break;
      case "sm25_bundle_mega":
        upSellProductID = "sm25_bundle_champion_offer";
        break;
      case "sm25_bundle_mega_a":
        upSellProductID = "sm25_bundle_champion_offer_a";
        break;
      case "sm25_bundle_super":
        upSellProductID = "sm25_bundle_mega_offer";
        break;
      case "sm25_bundle_super_a":
        upSellProductID = "sm25_bundle_mega_offer_a";
        break;
      case "sm25_gold_1":
        upSellProductID = "sm25_gold_2_offer";
        break;
      case "sm25_gold_1_a":
        upSellProductID = "sm25_gold_2_offer_a";
        break;
      case "sm25_gold_2":
        upSellProductID = "sm25_gold_3_offer";
        break;
      case "sm25_gold_2_a":
        upSellProductID = "sm25_gold_3_offer_a";
        break;
      case "sm25_gold_3":
        upSellProductID = "sm25_gold_4_offer";
        break;
      case "sm25_gold_3_a":
        upSellProductID = "sm25_gold_4_offer_a";
        break;
      case "sm25_gold_4":
        upSellProductID = "sm25_gold_5_offer";
        break;
      case "sm25_gold_4_a":
        upSellProductID = "sm25_gold_5_offer_a";
        break;
      case "sm25_gold_5":
        upSellProductID = "sm25_gold_6_offer";
        break;
      case "sm25_gold_5_a":
        upSellProductID = "sm25_gold_6_offer_a";
        break;
      default:
        upSellProductId = false;
        break;
    }
    return upSellProductId;
  }

  public static ShopProducts.ProductType GetProductType(string productID)
  {
    if (productID.Contains("sm_badge_"))
      return ShopProducts.ProductType.Badge;
    if (productID.Contains("sm_kit_"))
      return ShopProducts.ProductType.Kit;
    ShopProducts.ProductType productType;
    switch (productID)
    {
      case "SpecialOfferBundle":
      case "sm25_bundle_champion":
      case "sm25_bundle_champion_a":
      case "sm25_bundle_champion_offer":
      case "sm25_bundle_champion_offer_a":
      case "sm25_bundle_mega":
      case "sm25_bundle_mega_a":
      case "sm25_bundle_mega_offer":
      case "sm25_bundle_mega_offer_a":
      case "sm25_bundle_starter_offer":
      case "sm25_bundle_starter_offer_a":
      case "sm25_bundle_super":
      case "sm25_bundle_super_a":
      case "sm25_bundle_super_offer":
      case "sm25_bundle_super_offer_a":
      case "sm25_bundle_ultimate":
      case "sm25_bundle_ultimate_a":
      case "sm25_bundle_ultimate_offer":
      case "sm25_bundle_ultimate_offer_a":
        productType = ShopProducts.ProductType.Bundle;
        break;
      case "sm25_boost_1":
      case "sm25_boost_2":
      case "sm25_boost_3":
      case "sm25_boost_4":
        productType = ShopProducts.ProductType.Boosts;
        break;
      case "sm25_cash_1":
      case "sm25_cash_2":
      case "sm25_cash_3":
      case "sm25_cash_4":
      case "sm25_cash_5":
      case "sm25_cash_6":
        productType = ShopProducts.ProductType.Cash;
        break;
      case "sm25_cash_token_1":
      case "sm25_cash_token_2":
      case "sm25_cash_token_3":
      case "sm25_cash_token_4":
        productType = ShopProducts.ProductType.CashToken;
        break;
      case "sm25_enhanced_edition":
      case "sm25_enhanced_edition_a":
      case "sm25_enhanced_edition_offer":
      case "sm25_enhanced_edition_offer_a":
      case "sm26_enhanced_edition":
      case "sm26_enhanced_edition_a":
      case "sm26_enhanced_edition_offer":
      case "sm26_enhanced_edition_offer_a":
        productType = ShopProducts.ProductType.EnhancedEdition;
        break;
      case "sm25_gold_1":
      case "sm25_gold_1_a":
      case "sm25_gold_1_offer":
      case "sm25_gold_1_offer_a":
      case "sm25_gold_2":
      case "sm25_gold_2_a":
      case "sm25_gold_2_offer":
      case "sm25_gold_2_offer_a":
      case "sm25_gold_3":
      case "sm25_gold_3_a":
      case "sm25_gold_3_offer":
      case "sm25_gold_3_offer_a":
      case "sm25_gold_4":
      case "sm25_gold_4_a":
      case "sm25_gold_4_offer":
      case "sm25_gold_4_offer_a":
      case "sm25_gold_5":
      case "sm25_gold_5_a":
      case "sm25_gold_5_offer":
      case "sm25_gold_5_offer_a":
      case "sm25_gold_6":
      case "sm25_gold_6_a":
      case "sm25_gold_6_offer":
      case "sm25_gold_6_offer_a":
        productType = ShopProducts.ProductType.Gold;
        break;
      case "sm25_newgamecash_1":
      case "sm25_newgamecash_2":
        productType = ShopProducts.ProductType.BalanceBoost;
        break;
      case "sm25_prereg_reward":
        productType = ShopProducts.ProductType.PreRegReward;
        break;
      case "sm25_saves_1":
      case "sm25_saves_2":
      case "sm25_saves_3":
      case "sm25_saves_4":
        productType = ShopProducts.ProductType.Saves;
        break;
      case "sm25_ultimate_edition":
      case "sm25_ultimate_edition_a":
      case "sm25_ultimate_edition_offer":
      case "sm25_ultimate_edition_offer_a":
      case "sm26_ultimate_edition":
      case "sm26_ultimate_edition_a":
      case "sm26_ultimate_edition_offer":
      case "sm26_ultimate_edition_offer_a":
        productType = ShopProducts.ProductType.UltimateEdition;
        break;
      case "sms_multi_reward":
        productType = ShopProducts.ProductType.GiveawayRedeemAll;
        break;
      default:
        productType = ShopProducts.ProductType.None;
        break;
    }
    return productType;
  }

  public static bool IsSpecialEditionProduct(string productId)
  {
    bool flag;
    switch (ShopProducts.GetProductType(productId))
    {
      case ShopProducts.ProductType.UltimateEdition:
      case ShopProducts.ProductType.EnhancedEdition:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public static bool IsVIPProduct(string productId)
  {
    return ShopProducts.GetProductType(productId) == ShopProducts.ProductType.UltimateEdition;
  }

  public static bool ProductContainsExtraSaveSlots(string productId)
  {
    bool flag;
    switch (ShopProducts.GetProductType(productId))
    {
      case ShopProducts.ProductType.Saves:
      case ShopProducts.ProductType.UltimateEdition:
      case ShopProducts.ProductType.EnhancedEdition:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public enum ProductType
  {
    None,
    Gold,
    Cash,
    CashToken,
    Boosts,
    Saves,
    Bundle,
    UltimateEdition,
    EnhancedEdition,
    ClubStore,
    PreRegReward,
    BalanceBoost,
    GiveawayRedeemAll,
    Kit,
    Badge,
    ManagerCosmetic,
  }
}
