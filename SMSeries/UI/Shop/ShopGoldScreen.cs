// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopGoldScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopGoldScreen : MonoBehaviour
{
  private const string DefaultConfig = "GoldConfig_1";

  private void Awake() => this.DrawProducts();

  private void OnEnable()
  {
    if (!Save.SaveSlotLoaded)
      return;
    AnalyticsController.LogEvent("visitShopGold");
  }

  private void DrawProducts()
  {
    GameObject original = (GameObject) Resources.Load("Screens/Shop/Credits/Layouts/" + GoldScreenConfig.Instance.LayoutID);
    if ((Object) original == (Object) null)
      original = (GameObject) Resources.Load("Screens/Shop/Credits/Layouts/GoldConfig_1");
    Object.Instantiate<GameObject>(original, this.transform).GetComponent<GoldScreenLayout>().PopulateProducts();
  }
}
