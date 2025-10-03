// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopSaveSlotsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopSaveSlotsScreen : MonoBehaviour
{
  private void Awake() => this.DrawProducts();

  private void OnEnable()
  {
    if (!Save.SaveSlotLoaded)
      return;
    AnalyticsController.LogEvent("visitShopSaves");
  }

  private void DrawProducts()
  {
    this.transform.Find("ScreenContainer").GetComponent<SavesScreenLayout>().PopulateProducts();
  }
}
