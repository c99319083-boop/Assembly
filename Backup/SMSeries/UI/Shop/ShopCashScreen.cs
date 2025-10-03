// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopCashScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopCashScreen : MonoBehaviour
{
  private Transform topRow;
  private Transform bottomRow;

  private void Awake()
  {
    this.topRow = this.transform.Find("ScreenContainer/CashContainer/TopRow");
    this.bottomRow = this.transform.Find("ScreenContainer/CashContainer/BottomRow");
    this.DrawProducts();
  }

  private void OnEnable() => AnalyticsController.LogEvent("visitShopCash");

  private void DrawProducts()
  {
    CashScreenConfig instance = CashScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      FirebaseProduct product = instance.Items[index];
      Transform parent = index < 3 ? this.topRow : this.bottomRow;
      ProductPanel.CreateProductPanel(product.ProductID, parent).PopulateProduct(product);
    }
  }
}
