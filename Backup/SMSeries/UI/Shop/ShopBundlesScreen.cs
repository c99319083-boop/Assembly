// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopBundlesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopBundlesScreen : MonoBehaviour
{
  private BundlesScreenConfig layout;
  [SerializeField]
  private List<BundleProductPanel> productPanels;

  private void Start()
  {
    this.layout = BundlesScreenConfig.Instance;
    this.PopulatePanels();
  }

  private void OnEnable() => AnalyticsController.LogEvent("visitShopBundles");

  private void PopulatePanels()
  {
    bool flag = CustomerDataController.Instance.CanHaveSpecialOffer();
    string specialOfferType = CustomerDataController.Instance.GetSpecialOfferType();
    for (int index = 0; index < this.layout.Items.Length; ++index)
      this.productPanels[index].PopulateProduct(this.layout.Items[index]);
    if (!flag || !(specialOfferType == "sm25_bundle_starter_offer"))
      return;
    this.PopulateStarterBundlePanel();
  }

  private void PopulateStarterBundlePanel()
  {
    this.productPanels[this.layout.StarterBundlePosition].PopulateProduct(this.layout.GetStarterBundleItem());
  }
}
