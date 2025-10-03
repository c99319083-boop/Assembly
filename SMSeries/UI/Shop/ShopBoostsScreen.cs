// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopBoostsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopBoostsScreen : MonoBehaviour
{
  private void Awake() => this.DrawProducts();

  private void OnEnable() => AnalyticsController.LogEvent("visitShopBoosts");

  public void DrawProducts()
  {
    BoostsScreenConfig instance = BoostsScreenConfig.Instance;
    Transform transform1 = this.transform.Find("ScreenContainer/BoostsContainer/TopRow");
    Transform transform2 = this.transform.Find("ScreenContainer/BoostsContainer/BottomRow");
    if (instance == null)
      return;
    for (int index = 0; index < instance.Items.Length; ++index)
    {
      Transform transform3 = (index < 4 ? (Component) transform1 : (Component) transform2).transform.Find($"Boost{index + 1}");
      FirebaseProduct product = instance.Items[index];
      transform3.GetComponent<BoostProductPanel>().PopulateProduct(product);
    }
  }
}
