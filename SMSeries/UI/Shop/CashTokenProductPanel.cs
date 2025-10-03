// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.CashTokenProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace SMSeries.UI.Shop;

public class CashTokenProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text contentAmount;
  [SerializeField]
  private TMP_Text price;
  [SerializeField]
  private TMP_Text cashValue;
  private SmCashToken product;
  private FirebaseProduct firebaseProduct;

  public override void PopulateProduct(FirebaseProduct firebaseProduct)
  {
    this.firebaseProduct = firebaseProduct;
    this.product = ShopProducts.InGameItems.GetCashTokenItem(firebaseProduct.ProductID);
    this.transform.name = firebaseProduct.ProductID;
    this.contentAmount.SetText("{0}", (float) this.product.CashTokens);
    this.SetCashValue();
    this.PopulateProductImage(firebaseProduct.Image);
    this.PopulateBackgroundImage(firebaseProduct.Style);
    this.PopulateInfoBanner(firebaseProduct.InfoBanner);
    this.PopulateExtraAmount(firebaseProduct.ExtraAmount);
    this.price.SetText(string.Format("{0:#,###0}", (object) this.product.Cost));
  }

  private void SetCashValue()
  {
    this.cashValue.SetText(MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(5000000L * this.product.CashTokens)));
  }

  protected override void OnClickProduct() => this.ShowConfirmModal((int) this.product.Cost);

  private void ShowConfirmModal(int creditCost)
  {
    if (CustomerDataController.Instance.HasEnoughCredits(creditCost))
    {
      Sprite sprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + this.firebaseProduct.Image);
      ModalController.Instance().ShowShopConfirm(this.product.ProductID, this.product.CashTokens.ToString(), (long) creditCost, sprite, (Action<string>) (_param1 => this.PurchaseConfirmed()));
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, creditCost);
  }

  private void PurchaseConfirmed()
  {
    ModalController.Instance().CloseModal();
    this.PurchaseProduct();
  }

  private void PurchaseProduct()
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> dictionary = new Dictionary<string, object>()
    {
      {
        "productid",
        (object) this.product.ProductID
      }
    };
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
    Dictionary<string, object> postData = dictionary;
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(CashTokenProductPanel.PurchaseProductCallBack);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.buyNonIapItem);
  }

  public static void PurchaseProductCallBack(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      JObject jobject = JObject.Parse(response.downloadHandler.text);
      if (CustomerDataController.JsonDataGetSuccess(jobject))
      {
        string str = jobject["productid"].ToString();
        SmCashToken cashTokenItem = ShopProducts.InGameItems.GetCashTokenItem(str);
        AnalyticsController.LogInGamePurchaseEvent(str, (int) cashTokenItem.Cost);
        AnalyticsController.TrackCreditsOutEvent((int) cashTokenItem.Cost, "shopCashTokens");
        CustomerDataController.Instance.UpdateCustomerData(jobject);
        ShopController.NonInAppPurchaseProcessed(str);
        ModalController.Instance().ShowConsumeCashTokenModal();
        global::UI.GetInstance().HideGenericLoading();
        return;
      }
    }
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
    global::UI.GetInstance().HideGenericLoading();
  }
}
