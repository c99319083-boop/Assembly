// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.HomeScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class HomeScreenConfig
{
  public string LayoutID;
  public HomeSlotConfig[] Slots;

  public static HomeScreenConfig Instance => HomeScreenConfig.GetConfig();

  private static HomeScreenConfig GetConfig()
  {
    int num = CustomerDataController.Instance.IsUltimateEditionUser ? 1 : 0;
    bool flag = CustomerDataController.Instance.IsEnhancedEditionUser || CustomerDataController.Instance.IsSteamUser;
    if (num != 0)
      return RemoteConfig.GetJSON<HomeScreenConfig>(RemoteKeys.ShopHomeVIPUserConfig, "{\"LayoutID\":\"HomeConfig_1\",\"Slots\":[{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"sm25_gold_6\",\"Image\":\"sm25_gold_6\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_5\",\"Image\":\"sm25_gold_5\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_4\",\"Image\":\"sm25_gold_4\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_3\",\"Image\":\"sm25_gold_3\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"sm25_bundle_ultimate\",\"Image\":\"sm25_bundle_ultimate\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_bundle_champion\",\"Image\":\"sm25_bundle_champion\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_bundle_mega\",\"Image\":\"sm25_bundle_mega\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_bundle_super\",\"Image\":\"sm25_bundle_super\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"Spotlight\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]}]}");
    return flag ? RemoteConfig.GetJSON<HomeScreenConfig>(RemoteKeys.ShopHomeAdFreeUserConfig, "{\"LayoutID\":\"HomeConfig_1\",\"Slots\":[{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"sm25_gold_6\",\"Image\":\"sm25_gold_6\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_5\",\"Image\":\"sm25_gold_5\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_4\",\"Image\":\"sm25_gold_4\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_gold_3\",\"Image\":\"sm25_gold_3\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"UltimateEdition\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"Spotlight\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]}]}") : RemoteConfig.GetJSON<HomeScreenConfig>(RemoteKeys.ShopHomeDefaultConfig, "{\"LayoutID\":\"HomeConfig_1\",\"Slots\":[{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"EnhancedEdition\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"UltimateEdition\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]},{\"DisplayInterval\":3,\"Items\":[{\"ProductID\":\"Spotlight\",\"Image\":\"\",\"Style\":\"\",\"ExtraAmount\":\"\",\"InfoBanner\":\"\"}]}]}");
  }
}
