// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ConsumeCashTokenModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public class ConsumeCashTokenModal : MonoBehaviour
{
  [SerializeField]
  private Animation tokenAnim;
  [Header("Conversion UI")]
  [SerializeField]
  private TMP_Text pendingTokenValue;
  [SerializeField]
  private TMP_Text pendingCashValue;
  [Header("Slider")]
  [SerializeField]
  private Button decreaseSliderButton;
  [SerializeField]
  private Button increaseSliderButton;
  [SerializeField]
  private TMP_Text sliderMinValue;
  [SerializeField]
  private TMP_Text sliderMaxValue;
  [SerializeField]
  private Slider slider;
  [Header("Description")]
  [SerializeField]
  private TMP_Text description1;
  [Header("Buttons")]
  [SerializeField]
  private Button buyMoreButton;
  [SerializeField]
  private Button confirmButton;
  private int tokenBalance;

  private void Awake()
  {
    this.Populate();
    AnalyticsController.LogEvent("visitCashInjection");
  }

  private void Populate()
  {
    this.PopulateSlider();
    this.PopulateDescription();
    this.PopulateButtons();
  }

  private void PopulateSlider()
  {
    this.tokenBalance = CustomerDataController.Instance.CashTokenBalance;
    bool flag = this.tokenBalance > 1;
    this.slider.interactable = flag;
    this.slider.minValue = flag ? 1f : 0.0f;
    this.slider.maxValue = (float) this.tokenBalance;
    this.decreaseSliderButton.interactable = flag;
    this.increaseSliderButton.interactable = flag;
    this.decreaseSliderButton.onClick.AddListener(new UnityAction(this.OnClickDecreaseSliderButton));
    this.increaseSliderButton.onClick.AddListener(new UnityAction(this.OnClickIncreaseSliderButton));
    this.slider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
    this.sliderMinValue.SetText("{0}", this.slider.minValue);
    this.sliderMaxValue.SetText("{0}", this.slider.maxValue);
    this.slider.value = flag ? this.slider.maxValue / 2f : this.slider.maxValue;
  }

  private void OnClickDecreaseSliderButton() => --this.slider.value;

  private void OnClickIncreaseSliderButton() => ++this.slider.value;

  private void OnSliderValueChanged(float value)
  {
    this.tokenAnim.Play();
    this.pendingTokenValue.SetText("{0}", value);
    this.pendingCashValue.SetText(MonetaryHelpers.GetValueText((double) App.instance.GetCashAmount(5000000L * (long) value)));
    this.decreaseSliderButton.interactable = (double) value > 1.0;
    this.increaseSliderButton.interactable = (double) value < (double) this.tokenBalance;
  }

  private void PopulateDescription()
  {
    this.description1.SetText(Translation.TemplateReplace(Translation.GetText("cash-token-consume-description-1"), new Dictionary<string, string>()
    {
      {
        "balance",
        CustomerDataController.Instance.CashTokenBalance.ToString()
      }
    }));
  }

  private void PopulateButtons()
  {
    this.buyMoreButton.onClick.AddListener(new UnityAction(this.OnClickBuyMoreButton));
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
  }

  private void OnClickBuyMoreButton()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Cash);
  }

  private void OnClickConfirmButton()
  {
    ConsumeCashTokenModal.ApplyCashToken((int) this.slider.value);
  }

  public static void ApplyCashToken(int tokenAmount)
  {
    global::UI.GetInstance().ShowGenericLoading();
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "tokenCount",
        (object) tokenAmount
      },
      {
        "saveId",
        (object) Save.saveUID
      }
    }, new AjaxRequestUnityWebRequestCallback(ConsumeCashTokenModal.ApplyCashTokenCallBack), AjaxRequest.DataTitles.ApplyCashTokens);
  }

  public static void ApplyCashTokenCallBack(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      JObject jobject = JObject.Parse(response.downloadHandler.text);
      if (CustomerDataController.JsonDataGetSuccess(jobject))
      {
        int cashTokenBalance1 = CustomerDataController.Instance.CashTokenBalance;
        CustomerDataController.Instance.UpdateCustomerData(jobject);
        int cashTokenBalance2 = CustomerDataController.Instance.CashTokenBalance;
        int num = cashTokenBalance1 - cashTokenBalance2;
        CustomerDataController.Instance.SetCashTokenAmount(CustomerDataController.Instance.CashTokenBalance);
        Game.instance.CurrentManagedClub.IncreaseBalance("CashToken", (double) App.instance.GetCashAmount(5000000L * (long) num));
        AudioController.Instance.PlaySmallPurchaseSFX();
        AnalyticsController.LogEvent("cashTokensOut", "number", num.ToString());
      }
    }
    global::UI.GetInstance().HideGenericLoading();
    ModalController.Instance().CloseModal();
  }
}
