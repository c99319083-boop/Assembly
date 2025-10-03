// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopHomeScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopHomeScreen : MonoBehaviour
{
  private void Awake() => this.DrawProducts();

  private void OnEnable()
  {
    AnalyticsController.LogEvent("visitShopHome");
    ShopController.OnPurchaseProcessed += new Action<string>(this.CheckPurchasedSpecialEdition);
  }

  private void OnDisable()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.CheckPurchasedSpecialEdition);
  }

  private void OnApplicationPause(bool pause)
  {
    if (!pause)
      this.StartCoroutine(this.RedrawProducts());
    UnityEngine.Debug.Log((object) $"Shop Refresh Test - OnApplicationPause State: {pause}");
  }

  private void DrawProducts()
  {
    GameObject original = (GameObject) Resources.Load("Screens/Shop/HomeLayouts/" + HomeScreenConfig.Instance.LayoutID);
    if ((UnityEngine.Object) original == (UnityEngine.Object) null)
      original = (GameObject) Resources.Load("Screens/Shop/HomeLayouts/HomeConfig_1");
    UnityEngine.Object.Instantiate<GameObject>(original, this.transform.Find("ScreenContainer")).GetComponent<HomeScreenLayout>().PopulateProducts();
  }

  private void CheckPurchasedSpecialEdition(string productID)
  {
    if (!ShopProducts.IsSpecialEditionProduct(productID))
      return;
    this.StartCoroutine(this.RedrawProducts());
  }

  private IEnumerator RedrawProducts()
  {
    this.DeleteExistingLayout();
    yield return (object) new WaitForEndOfFrame();
    this.DrawProducts();
  }

  private void DeleteExistingLayout()
  {
    foreach (Component component in this.transform.Find("ScreenContainer"))
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
  }
}
