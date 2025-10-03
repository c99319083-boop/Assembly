// Decompiled with JetBrains decompiler
// Type: ShopModalController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ShopModalController : MonoBehaviour
{
  public static ShopModalController Instance;
  [SerializeField]
  private Button closeButton;
  [SerializeField]
  private Transform tabsParent;
  [Header("Sale Indicators")]
  [SerializeField]
  private GameObject goldSaleHighlight;
  [SerializeField]
  private GameObject bundlesSaleHighlight;
  [SerializeField]
  private GameObject homeScreenHighlight;
  private Dictionary<ShopModalController.ScreenTypes, Toggle> sideBarItems = new Dictionary<ShopModalController.ScreenTypes, Toggle>();

  private void OnEnable() => AudioController.Instance.PlayCashRegister();

  private void Awake()
  {
    if ((Object) ShopModalController.Instance == (Object) null)
      ShopModalController.Instance = this;
    else
      Object.Destroy((Object) this.gameObject);
    this.PopulateTabs();
    this.ToggleSaleTabs();
    this.closeButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }

  private void PopulateTabs()
  {
    this.sideBarItems[ShopModalController.ScreenTypes.Front] = this.tabsParent.Find("Home").GetComponent<Toggle>();
    this.sideBarItems[ShopModalController.ScreenTypes.Bundles] = this.tabsParent.Find("Bundles").GetComponent<Toggle>();
    this.tabsParent.Find("Bundles").gameObject.SetActive(RemoteConfig.GetValue(RemoteKeys.BundleTabActive, true));
    this.sideBarItems[ShopModalController.ScreenTypes.Gold] = this.tabsParent.Find("Gold").GetComponent<Toggle>();
    this.sideBarItems[ShopModalController.ScreenTypes.Cash] = this.tabsParent.Find("CashTokens").GetComponent<Toggle>();
    this.sideBarItems[ShopModalController.ScreenTypes.Spotlight] = this.tabsParent.Find("Spotlight").GetComponent<Toggle>();
    this.sideBarItems[ShopModalController.ScreenTypes.Boosts] = this.tabsParent.Find("Boosts").GetComponent<Toggle>();
  }

  private void ToggleSaleTabs()
  {
    this.goldSaleHighlight.SetActive(ShopProducts.AnyGoldProductOnSale);
    this.homeScreenHighlight.SetActive(ShopProducts.IsEnhancedEditionProductOnSale() || ShopProducts.IsUltimateEditionProductOnSale());
    this.bundlesSaleHighlight.SetActive(ShopProducts.AnyBundleProductOnSale);
  }

  public void DrawShopScreen(ShopModalController.ScreenTypes screenType)
  {
    this.sideBarItems[screenType].isOn = true;
    this.sideBarItems[screenType].onValueChanged?.Invoke(true);
  }

  public enum ScreenTypes
  {
    Front,
    Bundles,
    Spotlight,
    Boosts,
    Gold,
    Cash,
  }
}
