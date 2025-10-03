// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.InsufficientFundsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public class InsufficientFundsModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text modalText;
  [SerializeField]
  private Transform itemParent;
  [SerializeField]
  private Button cancelButton;
  [SerializeField]
  private Button shopButton;
  private ShopModalController.ScreenTypes shopScreen;
  private CurrencyType currencyType;
  private bool disableShop;

  private void OnEnable()
  {
    AudioController.Instance.PlayCashRegister();
    AnalyticsController.LogEvent("visitInsufficientFunds", "currencyType", this.currencyType.ToString());
    ShopController.OnNonInAppPurchaseProcessed += new Action<string>(this.OnNonIapPurchaseProcessed);
  }

  private void OnDisable()
  {
    ShopController.OnNonInAppPurchaseProcessed -= new Action<string>(this.OnNonIapPurchaseProcessed);
  }

  private void OnNonIapPurchaseProcessed(string _)
  {
    ModalController.Instance().CloseModal(this.gameObject.name);
  }

  public void Populate(CurrencyType currencyType, int cost, bool disableShop = false)
  {
    this.currencyType = currencyType;
    this.disableShop = disableShop;
    this.PopulateDescriptionText();
    this.cancelButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
    switch (this.currencyType)
    {
      case CurrencyType.Gold:
        this.PopulateGoldProducts(cost - CustomerDataController.Instance.GoldBalance);
        this.shopScreen = ShopModalController.ScreenTypes.Gold;
        break;
      case CurrencyType.Boosts:
        this.PopulateBoostProducts(cost - CustomerDataController.Instance.BoostsBalance);
        this.shopScreen = ShopModalController.ScreenTypes.Boosts;
        break;
      case CurrencyType.Cash:
      case CurrencyType.CashTokens:
        this.PopulateCashTokenProducts(cost - (int) Game.instance.CurrentManagedClub.Balance);
        this.shopScreen = ShopModalController.ScreenTypes.Cash;
        break;
    }
    this.PopulateShopButton();
    this.PopulateBundleProduct();
  }

  private void PopulateShopButton()
  {
    if (!this.disableShop)
      this.shopButton.onClick.AddListener(new UnityAction(this.OnClickShopButton));
    this.shopButton.gameObject.SetActive(!this.disableShop);
  }

  private void OnClickShopButton()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowShopModal(this.shopScreen);
  }

  private void PopulateDescriptionText()
  {
    string key = "";
    switch (this.currencyType)
    {
      case CurrencyType.Gold:
        key = "gold";
        break;
      case CurrencyType.Boosts:
        key = "boosts";
        break;
      case CurrencyType.Cash:
        key = "cash";
        break;
    }
    this.modalText.SetText(Translation.SingularReplace("insufficient-currency", Translation.GetText(key)) + Environment.NewLine + Translation.SingularReplace("insufficient-currency-text", Translation.GetText(key)));
  }

  private void PopulateGoldProducts(int requiredAmount)
  {
    this.DrawProduct(GoldScreenConfig.Instance.GetRecommendedProduct((float) requiredAmount));
    this.DrawProduct(GoldScreenConfig.Instance.GetHighestValueProduct());
  }

  private void PopulateBoostProducts(int requiredAmount)
  {
    string productID;
    ShopProducts.GetRecommendedBoostItem((float) requiredAmount, out productID);
    this.DrawProduct(BoostsScreenConfig.Instance.GetFirebaseProduct(productID));
    this.DrawProduct(BoostsScreenConfig.Instance.GetHighestValueProduct());
  }

  private void PopulateCashTokenProducts(int requiredAmount)
  {
    string productID;
    ShopProducts.GetRecommendedCashTokenProduct((float) requiredAmount, out productID);
    this.DrawProduct(CashTokenScreenConfig.Instance.GetFirebaseProduct(productID));
    this.DrawProduct(CashTokenScreenConfig.Instance.GetHighestValueProduct());
  }

  private void PopulateBundleProduct()
  {
    this.DrawProduct(BundlesScreenConfig.Instance.GetHighestValueProduct());
  }

  private void DrawProduct(FirebaseProduct firebaseProduct)
  {
    ProductPanel.CreateProductPanel(firebaseProduct.ProductType, this.itemParent).PopulateProduct(firebaseProduct);
  }
}
