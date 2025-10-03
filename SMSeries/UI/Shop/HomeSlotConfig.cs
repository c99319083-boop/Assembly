// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.HomeSlotConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class HomeSlotConfig
{
  public int DisplayInterval = 3;
  public FirebaseProduct[] Items;

  public static HomeSlotConfig GetReplacementSlot()
  {
    int num = CustomerDataController.Instance.IsUltimateEditionUser ? 1 : 0;
    bool enhancedEditionUser = CustomerDataController.Instance.IsEnhancedEditionUser;
    if (num != 0)
      return new HomeSlotConfig()
      {
        Items = new FirebaseProduct[1]
        {
          new FirebaseProduct("sm25_bundle_ultimate")
        }
      };
    if (enhancedEditionUser)
      return new HomeSlotConfig()
      {
        Items = new FirebaseProduct[4]
        {
          new FirebaseProduct("sm25_gold_6"),
          new FirebaseProduct("sm25_gold_5"),
          new FirebaseProduct("sm25_gold_4"),
          new FirebaseProduct("sm25_gold_3")
        }
      };
    return new HomeSlotConfig()
    {
      Items = new FirebaseProduct[1]
      {
        new FirebaseProduct("Spotlight")
      }
    };
  }
}
