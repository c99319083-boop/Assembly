// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.CashProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class CashProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text contentAmount;
  [SerializeField]
  private TMP_Text price;
  private string productID;
  private SmCash product;
  private FirebaseProduct firebaseProduct;

  public override void PopulateProduct(FirebaseProduct cashItem)
  {
    this.firebaseProduct = cashItem;
    this.product = ShopProducts.InGameItems.GetCashItem(cashItem.ProductID);
    this.productID = cashItem.ProductID;
    this.transform.name = cashItem.ProductID;
    this.contentAmount.SetText(MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(this.product.Cash)));
    this.PopulateProductImage(cashItem.Image);
    this.PopulateBackgroundImage(cashItem.Style);
    this.PopulateInfoBanner(cashItem.InfoBanner);
    this.PopulateExtraAmount(cashItem.ExtraAmount);
    this.price.SetText(string.Format("{0:#,###0}", (object) this.product.Cost));
  }

  protected override void OnClickProduct()
  {
    this.ShowConfirmModal(MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(this.product.Cash)), (int) this.product.Cost);
  }

  private void ShowConfirmModal(string cashAmountText, int creditCost)
  {
    if (CustomerDataController.Instance.HasEnoughCredits(creditCost))
    {
      Sprite sprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + this.firebaseProduct.Image);
      ModalController.Instance().ShowShopConfirm(this.productID, cashAmountText, (long) creditCost, sprite, (Action<string>) (_param1 => this.PurchaseConfirmed(this.productID)));
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, creditCost);
  }

  private void PurchaseConfirmed(string productID)
  {
    ModalController.Instance().CloseModal();
    SmCash cashItem = ShopProducts.InGameItems.GetCashItem(productID);
    ShopHelpers.GiveCashInjection((double) App.instance.GetCashAmount(cashItem.Cash), (int) cashItem.Cost);
    AudioController.Instance.PlaySmallPurchaseSFX();
  }
}
