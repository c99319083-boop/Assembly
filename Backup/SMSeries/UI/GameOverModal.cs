// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.GameOverModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class GameOverModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text injectionDescription;
  [Header("Buttons")]
  [SerializeField]
  private PurchaseButton purchaseButton;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private Button exitButton;
  private SmCash cashProduct;
  private string productID;

  private void Start()
  {
    this.cashProduct = this.GetRecommendedCashProduct();
    ImageController.GetInstance().LoadImage((int) Game.CurrentUserClubData.ID, this.teamLogo, ImageType.Club);
    this.injectionDescription.SetText(Translation.TemplateReplace(Translation.GetText("game-over-purchase-info"), new Dictionary<string, string>()
    {
      {
        "amount",
        MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(this.cashProduct.Cash))
      },
      {
        "clubName",
        Club.GetName(Game.GetCurrentUserClubID())
      }
    }));
    this.PopulateButtons();
  }

  private SmCash GetRecommendedCashProduct()
  {
    return ShopProducts.InGameItems.GetRecommendedCashProduct(Game.instance.CurrentManagedClub.Balance * -1.0, out this.productID);
  }

  private void PopulateButtons()
  {
    this.purchaseButton.Populate((int) this.cashProduct.Cost);
    this.purchaseButton.onClick.AddListener(new UnityAction(this.OnClickPurchaseButton));
    this.exitButton.onClick.AddListener(new UnityAction(App.instance.ExitGame));
  }

  private void OnClickPurchaseButton()
  {
    string valueText = MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(this.cashProduct.Cash));
    Sprite sprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + this.productID);
    ModalController.Instance().ShowShopConfirm(this.productID, valueText, this.cashProduct.Cost, sprite, (Action<string>) (productID =>
    {
      if (CustomerDataController.Instance.HasEnoughCredits((int) this.cashProduct.Cost))
      {
        this.PurchaseCashInjection();
      }
      else
      {
        ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Gold);
        Helpers.ShowToast(Translation.GetText("not-enough-credits"));
      }
    }));
  }

  private void PurchaseCashInjection()
  {
    Game.instance.CaCGameOverManager.Reset();
    AnalyticsController.LogEvent("gameContinue");
    ShopHelpers.GiveCashInjection((double) App.instance.GetCashAmount(this.cashProduct.Cash), (int) this.cashProduct.Cost);
    ModalController.Instance().CloseAllModals();
  }
}
