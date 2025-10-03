// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.SeasonalShopOfferModal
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
namespace SMSeries.UI.Shop;

public class SeasonalShopOfferModal : MonoBehaviour
{
  private const int MaxHourDisplayLimit = 100;
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Image productImage;
  [SerializeField]
  private Button shopButton;
  [SerializeField]
  private Button closeButton;
  [Header("Timer")]
  [SerializeField]
  private GameObject timerParent;
  [SerializeField]
  private GameObject labelParent;
  [SerializeField]
  private TMP_Text hours;
  [SerializeField]
  private TMP_Text hoursLabel;
  [SerializeField]
  private TMP_Text minutes;
  [SerializeField]
  private TMP_Text minutesLabel;
  [SerializeField]
  private TMP_Text seconds;
  [SerializeField]
  private TMP_Text secondsLabel;
  private SeasonalShopOfferData shopOfferData;
  private DateTime saleEndTime;

  private void Awake()
  {
    this.shopOfferData = SeasonalShopOfferData.GetShopOfferData();
    this.saleEndTime = this.shopOfferData.GetSaleEndTime();
    this.title.SetText(Translation.GetText(this.shopOfferData.Header));
    this.description.SetText(Translation.GetText(this.shopOfferData.Description));
    this.PopulateProductImage();
    this.PopulateTimer();
    this.shopButton.onClick.AddListener(new UnityAction(this.OnClickShopButton));
    this.closeButton.onClick.AddListener(new UnityAction(this.OnClickCloseButton));
    AnalyticsController.LogEvent("visitSaleModal");
  }

  private void PopulateProductImage()
  {
    if (string.IsNullOrEmpty(this.shopOfferData.ProductImage))
      return;
    Sprite sprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + this.shopOfferData.ProductImage);
    if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
      return;
    this.productImage.sprite = sprite;
  }

  private void PopulateTimer()
  {
    this.timerParent.SetActive(this.shopOfferData.ShowTimer);
    this.labelParent.SetActive(this.shopOfferData.ShowTimer);
    this.SetTimerLabels();
  }

  private void OnClickShopButton()
  {
    this.LogInteractionEvent("visitShop");
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowShopModal(this.shopOfferData.GetShopScreen());
    AnalyticsController.LogEvent("shopVisitSaleModal");
  }

  private void OnClickCloseButton() => this.LogInteractionEvent("closed");

  private void LogInteractionEvent(string interactionType)
  {
    ScreenId gCurrentscreen = (ScreenId) global::UI.GetInstance().g_currentscreen;
    AnalyticsController.LogEvent("saleModalInteract", new Dictionary<string, string>()
    {
      {
        "interaction",
        interactionType
      },
      {
        "initialScreenName",
        gCurrentscreen.ToString()
      }
    });
  }

  private void Update()
  {
    if (!this.shopOfferData.ShowTimer)
      return;
    this.SetTimerText();
  }

  private void SetTimerText()
  {
    TimeSpan timeSpan = this.saleEndTime - CustomerDataController.Instance.ServerTime;
    if (timeSpan.TotalSeconds > 0.0)
    {
      if (timeSpan.TotalHours >= 100.0)
      {
        this.hours.SetText("{0:00}", (float) timeSpan.Days);
        this.minutes.SetText("{0:00}", (float) timeSpan.Hours);
        this.seconds.SetText("{0:00}", (float) timeSpan.Minutes);
      }
      else
      {
        this.hours.SetText("{0:00}", (float) (int) Math.Floor(timeSpan.TotalHours));
        this.minutes.SetText("{0:00}", (float) timeSpan.Minutes);
        this.seconds.SetText("{0:00}", (float) timeSpan.Seconds);
      }
    }
    else
    {
      this.hours.SetText("00");
      this.minutes.SetText("00");
      this.seconds.SetText("00");
    }
  }

  private void SetTimerLabels()
  {
    if ((this.saleEndTime - CustomerDataController.Instance.ServerTime).TotalHours >= 100.0)
    {
      this.hoursLabel.SetText(Translation.GetText("days"));
      this.minutesLabel.SetText(Translation.GetText("hours"));
      this.secondsLabel.SetText(Translation.GetText("minutes"));
    }
    else
    {
      this.hoursLabel.SetText(Translation.GetText("hours"));
      this.minutesLabel.SetText(Translation.GetText("minutes"));
      this.secondsLabel.SetText(Translation.GetText("seconds"));
    }
  }
}
