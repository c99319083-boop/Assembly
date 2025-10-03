// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.NewUserSaleModal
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

public class NewUserSaleModal : MonoBehaviour
{
  private const int MaxHourDisplayLimit = 100;
  [SerializeField]
  private Button shopButton;
  [Header("Timer")]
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
  private DateTime saleEndTime;

  private void Awake()
  {
    this.saleEndTime = RemoteConfig.GetJSON<NewUserSaleData>(RemoteKeys.NewUserSale, "{\"IsActive\":false,\"MaxRetentionDay\":4}").GetLastEligibleDate();
    this.shopButton.onClick.AddListener(new UnityAction(this.OnClickShopButton));
    this.SetTimerLabels();
  }

  private void Update() => this.SetTimerText();

  private void OnClickShopButton()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Gold);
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
