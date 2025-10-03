// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopCashTokenScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopCashTokenScreen : MonoBehaviour
{
  [SerializeField]
  private Transform parent;

  private void Awake() => this.DrawProducts();

  private void OnEnable() => AnalyticsController.LogEvent("visitShopCashToken");

  public void DrawProducts()
  {
    CashTokenScreenConfig instance = CashTokenScreenConfig.Instance;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      FirebaseProduct product = instance.Items[index];
      ProductPanel.CreateProductPanel(product.ProductID, this.parent).PopulateProduct(product);
    }
  }
}
