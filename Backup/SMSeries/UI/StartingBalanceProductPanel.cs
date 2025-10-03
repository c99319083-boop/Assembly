// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.StartingBalanceProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class StartingBalanceProductPanel : MonoBehaviour
{
  public static Action<SmBalanceBoost> OnProductPurchased;
  [SerializeField]
  private TMP_Text productTitle;
  [SerializeField]
  private TMP_Text productMultiplier;
  [SerializeField]
  private TMP_Text newCashBalance;
  [SerializeField]
  private TMP_Text productPrice;
  private SmBalanceBoost product;

  private void Awake()
  {
    ShopController.OnPurchaseProcessed += new Action<string>(this.CheckPurchasedStartBalanceBoost);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPurchase));
  }

  private void OnDestroy()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.CheckPurchasedStartBalanceBoost);
  }

  public void Populate(string productId)
  {
    this.product = ShopProducts.InGameItems.GetBalanceBoostItem(productId);
    this.productTitle.SetText(this.product.ProductTitle);
    this.newCashBalance.SetText(MonetaryHelpers.GetValueTextPrecise(Game.instance.CurrentManagedClub.Balance * (double) this.product.Multiplier));
    this.productMultiplier.SetText("x{0}", (float) this.product.Multiplier);
    this.productPrice.SetText(ShopController.Instance.GetPriceText(productId));
  }

  private void OnClickPurchase()
  {
    if (this.product == null)
    {
      ModalController.Instance().CloseModal();
      AnalyticsController.LogEvent("claimCashInjection", "injectionSelection", "free");
    }
    else
      ShopHelpers.PurchaseInAppProduct(this.product.ProductID);
  }

  private void CheckPurchasedStartBalanceBoost(string productId)
  {
    if (this.product == null || !(this.product.ProductID == productId))
      return;
    double num = Game.instance.CurrentManagedClub.Balance * (double) this.product.Multiplier;
    Game.instance.CurrentManagedClub.IncreaseBalance("StartingBalance", num - Game.instance.CurrentManagedClub.Balance);
    AnalyticsController.LogEvent("claimCashInjection", "injectionSelection", this.product.ProductTitle);
    Action<SmBalanceBoost> productPurchased = StartingBalanceProductPanel.OnProductPurchased;
    if (productPurchased == null)
      return;
    productPurchased(this.product);
  }
}
