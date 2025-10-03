// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.SavesScreenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.Shop;

[Serializable]
public class SavesScreenConfig
{
  private static SavesScreenConfig instance;
  public FirebaseProduct[] Items;

  public static SavesScreenConfig Instance
  {
    get
    {
      if (SavesScreenConfig.instance == null || RemoteConfig.UseEditorRemoteConfig)
        SavesScreenConfig.instance = RemoteConfig.GetJSON<SavesScreenConfig>(RemoteKeys.SavesScreenConfig, "{\"Items\":[{\"ProductID\":\"sm25_saves_1\",\"Image\":\"sm25_saves_1\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":\"\"},{\"ProductID\":\"sm25_saves_2\",\"Image\":\"sm25_saves_2\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_saves_3\",\"Image\":\"sm25_saves_3\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null},{\"ProductID\":\"sm25_saves_4\",\"Image\":\"sm25_saves_4\",\"Style\":\"\",\"ExtraAmount\":null,\"InfoBanner\":null}]}");
      return SavesScreenConfig.instance;
    }
  }

  public static List<AvailableProduct<SmSaves>> GetAvailableProducts()
  {
    List<AvailableProduct<SmSaves>> availableProducts = new List<AvailableProduct<SmSaves>>();
    SavesScreenConfig instance = SavesScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      string newProductID = instance.Items[index].ProductID;
      SmSaves savesItem = ShopProducts.InGameItems.GetSavesItem(newProductID, out newProductID);
      AvailableProduct<SmSaves> availableProduct = new AvailableProduct<SmSaves>()
      {
        ProductID = newProductID,
        Product = savesItem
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
}
