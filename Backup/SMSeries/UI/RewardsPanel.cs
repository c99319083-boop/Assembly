// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RewardsPanel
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

public class RewardsPanel : MonoBehaviour
{
  [SerializeField]
  private Button freePackRewardAd;
  [SerializeField]
  private Button freePackOpen;
  [SerializeField]
  private Button freePackTimer;
  [SerializeField]
  private Button freePackUnavailable;
  [SerializeField]
  private TMP_Text freePackCountdown;
  [SerializeField]
  private Button offerWall;
  private bool freePackOffline;
  private bool freePackAvailable;
  private bool rewardAdPackAvailable;

  private void Awake() => this.PopulatePanel();

  private void Update() => this.UpdateFreePackState();

  private void PopulatePanel()
  {
    this.PopulateFreePackOptions();
    this.PopulateOfferWall();
  }

  private void PopulateFreePackOptions()
  {
    this.PopulateFreePackAvailable();
    this.PopulateFreePackRewardAd();
    this.PopulateFreePackCountdown();
  }

  private void PopulateFreePackAvailable()
  {
    this.freePackOpen.onClick.RemoveAllListeners();
    this.freePackOpen.onClick.AddListener((UnityAction) (() =>
    {
      ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front);
      ModalController.Instance().ShowFreeBonusModal(3);
    }));
  }

  private void PopulateFreePackRewardAd()
  {
    this.freePackRewardAd.onClick.RemoveAllListeners();
    this.freePackRewardAd.onClick.AddListener((UnityAction) (() =>
    {
      ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front);
      AdsController.Instance.ShowRewardVideoPlacementRandomReward();
    }));
  }

  private void PopulateFreePackCountdown()
  {
    this.freePackTimer.onClick.RemoveAllListeners();
    this.freePackTimer.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front)));
  }

  private void UpdateFreePackState()
  {
    this.freePackOffline = CustomerDataController.Instance.CustomerDataHolder.Userdata.FreePackDate == 0L;
    this.freePackAvailable = CustomerDataController.Instance.ServerTime > CustomerDataController.Instance.GetFreePackEndTime();
    this.rewardAdPackAvailable = UserManagerProfileController.CanClaimRewardVideoPack();
    if (this.freePackOffline)
      this.ChangeFreePackState(App.PackState.Offline);
    else if (this.freePackAvailable)
      this.ChangeFreePackState(App.PackState.PackAvailable);
    else if (Application.isMobilePlatform && this.rewardAdPackAvailable)
    {
      this.ChangeFreePackState(App.PackState.RewardVideoPackAvailable);
    }
    else
    {
      this.ChangeFreePackState(App.PackState.WaitForNextPack);
      this.UpdateFreePackCountdown();
    }
  }

  private void ChangeFreePackState(App.PackState packState)
  {
    if (packState != App.instance.freePackState)
      App.instance.freePackState = packState;
    this.freePackRewardAd.gameObject.SetActive(packState == App.PackState.RewardVideoPackAvailable);
    this.freePackTimer.gameObject.SetActive(packState == App.PackState.WaitForNextPack);
    this.freePackOpen.gameObject.SetActive(packState == App.PackState.PackAvailable);
    this.freePackUnavailable.gameObject.SetActive(packState == App.PackState.Offline);
  }

  private void UpdateFreePackCountdown()
  {
    TimeSpan timeSpan = CustomerDataController.Instance.GetFreePackEndTime() - CustomerDataController.Instance.ServerTime;
    this.freePackCountdown.SetText("{0:00}:{1:00}:{2:00}", (float) timeSpan.Hours, (float) timeSpan.Minutes, (float) timeSpan.Seconds);
  }

  private void PopulateOfferWall() => this.offerWall.gameObject.SetActive(false);
}
