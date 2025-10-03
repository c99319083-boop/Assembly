// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.BoostProductPanel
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

public class BoostProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text contentAmount;
  [SerializeField]
  private TMP_Text price;
  private string productID;
  private SmBoost product;
  private FirebaseProduct firebaseProduct;
  private Sprite productSprite;

  public override void PopulateProduct(FirebaseProduct boostItem)
  {
    this.firebaseProduct = boostItem;
    this.transform.name = boostItem.ProductID;
    this.product = ShopProducts.InGameItems.GetBoostItem(boostItem.ProductID);
    this.productID = boostItem.ProductID;
    this.productSprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + this.firebaseProduct.Image);
    this.contentAmount.SetText(TranslationHelpers.GetTallyAmount(this.product.Boosts));
    this.PopulateProductImage(boostItem.Image);
    this.PopulateBackgroundImage(boostItem.Style);
    this.PopulateInfoBanner(boostItem.InfoBanner);
    this.PopulateExtraAmount(boostItem.ExtraAmount);
    this.price.GetComponent<TMP_Text>().SetText("{0}", (float) this.product.Cost);
  }

  protected override void OnClickProduct()
  {
    ModalController.Instance().ShowShopConfirm(this.productID, TranslationHelpers.GetTallyAmount(this.product.Boosts), this.product.Cost, this.productSprite, (Action<string>) (_param1 =>
    {
      ModalController.Instance().CloseModal();
      this.PurchaseProduct();
    }));
  }

  private void PurchaseProduct()
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> dictionary = new Dictionary<string, object>()
    {
      {
        "productid",
        (object) this.productID
      }
    };
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
    Dictionary<string, object> postData = dictionary;
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(this.PurchaseProductCallBack);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.buyNonIapItem);
  }

  private void PurchaseProductCallBack(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      JObject jobject = JObject.Parse(response.downloadHandler.text);
      if (CustomerDataController.JsonDataGetSuccess(jobject))
      {
        string str = jobject["productid"].ToString();
        AnalyticsController.LogInGamePurchaseEvent(str, (int) this.product.Cost);
        AnalyticsController.TrackCreditsOutEvent((int) this.product.Cost, "shopBoosts");
        ShopController.NonInAppPurchaseProcessed(str);
        CustomerDataController.Instance.UpdateCustomerData(jobject);
        global::UI.GetInstance().HideGenericLoading();
        return;
      }
    }
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
    global::UI.GetInstance().HideGenericLoading();
  }
}
