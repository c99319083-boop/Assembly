// Decompiled with JetBrains decompiler
// Type: SeasonalShopOfferData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class SeasonalShopOfferData
{
  public string Header;
  public string Description;
  public bool SaleActive;
  public string ModalName;
  public bool ShowTimer;
  public string ProductImage;
  public string ShopDestination;

  public DateTime GetSaleEndTime()
  {
    long num = RemoteConfig.GetValue(RemoteKeys.SaleEndTime, 1577880000000L);
    return Constants.UnixEpochTime.AddMilliseconds((double) num);
  }

  private ShopProducts.ProductType GetSaleType() => ShopProducts.GetProductType(this.ProductImage);

  public ShopModalController.ScreenTypes GetShopScreen()
  {
    ShopModalController.ScreenTypes result;
    return Enum.TryParse<ShopModalController.ScreenTypes>(this.ShopDestination, true, out result) ? result : ShopModalController.ScreenTypes.Front;
  }

  public static SeasonalShopOfferData GetShopOfferData()
  {
    return RemoteConfig.GetJSON<SeasonalShopOfferData>(RemoteKeys.SaleObject, "{\"Header\":\"iap-sale-default\",\"Description\":\"iap-sale-descrip-default\",\"SaleActive\":false,\"ModalName\":\"DefaultShopOffer_Modal\",\"ShowTimer\":true,\"ProductImage\":\"sm25_bundle_ultimate\",\"ShopDestination\":\"Gold\"}");
  }

  public static bool ShouldModalTrigger()
  {
    SeasonalShopOfferData shopOfferData = SeasonalShopOfferData.GetShopOfferData();
    return shopOfferData.SaleActive && SeasonalShopOfferData.IsSaleValidForUser(shopOfferData) && SeasonalShopOfferData.CheckToSeeIfSale() && ShopController.WithinSaleWindow();
  }

  private static bool IsSaleValidForUser(SeasonalShopOfferData shopOfferData)
  {
    bool flag;
    switch (shopOfferData.GetSaleType())
    {
      case ShopProducts.ProductType.UltimateEdition:
        flag = !CustomerDataController.Instance.IsUltimateEditionUser;
        break;
      case ShopProducts.ProductType.EnhancedEdition:
        flag = !CustomerDataController.Instance.IsEnhancedEditionUser || !CustomerDataController.Instance.IsUltimateEditionUser;
        break;
      default:
        flag = true;
        break;
    }
    return flag;
  }

  private static bool CheckToSeeIfSale()
  {
    SeasonalShopOfferData shopOfferData = SeasonalShopOfferData.GetShopOfferData();
    return !shopOfferData.ShowTimer || shopOfferData.GetSaleEndTime() > CustomerDataController.Instance.ServerTime;
  }

  private enum SaleTypes
  {
    Cash,
    Credits,
    Boosts,
    Bundle,
    VIP,
  }
}
