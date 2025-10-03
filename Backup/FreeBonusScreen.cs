// Decompiled with JetBrains decompiler
// Type: FreeBonusScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class FreeBonusScreen : MonoBehaviour
{
  public Transform currencyBar;
  private AudioSource audioS;
  public Sprite vipGoldImg;
  private RewardVideoType rewardVideoType;
  private const int FreePackRewardCash = 2000000;
  private const int FreePackRewardBoost = 2;
  private const int FreePackRewardCreditsOne = 10;
  private const int FreePackRewardCreditsTwo = 25;
  private const int DoubleFreePackRewardCash = 4000000;
  private const int DoubleFreePackRewardBoost = 4;
  private const int DoubleFreePackRewardCreditsOne = 20;
  private const int DoubleFreePackRewardCreditsTwo = 50;

  private void OnEnable()
  {
    this.audioS = this.GetComponent<AudioSource>();
    this.SetUpCurrencyBar();
    this.transform.GetComponent<Button>().onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
    this.SwapModalsIndex();
    Save.WaitAndSave(5000);
  }

  public void SetUpCurrencyBar()
  {
    double balance = Game.instance.CurrentManagedClub.Balance;
    string str1 = string.Format("{0:#,###0}", (object) CustomerDataController.Instance.GoldBalance);
    string str2 = CustomerDataController.Instance.BoostsBalance.ToString();
    this.currencyBar = this.transform.Find("CurrencyBar");
    this.currencyBar.Find("Cash/Left/Amount").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueTextPrecise(balance);
    this.currencyBar.Find("Credits/Left/Amount").GetComponent<TextMeshProUGUI>().text = str1;
    this.currencyBar.Find("Morale/Left/Amount").GetComponent<TextMeshProUGUI>().text = str2;
  }

  private void SwapModalsIndex()
  {
    if (ModalController.Instance().activeModals.Count == 0 || !ModalController.Instance().IsModalActive("BonusModal(Clone)") || !(ModalController.Instance().activeModals[0].name == "BonusModal(Clone)"))
      return;
    GameObject activeModal = ModalController.Instance().activeModals[0];
    ModalController.Instance().activeModals.RemoveAt(0);
    ModalController.Instance().activeModals.Add(activeModal);
  }

  public void SetNewFreePackRewardVideoDate(RewardVideoType rewardVideoType)
  {
    UserManagerProfileController.GetUserManagerProfileCurrent().RewardVideoFreePackDate = ((DateTimeOffset) CustomerDataController.Instance.ServerTime).ToUnixTimeMilliseconds();
    this.rewardVideoType = rewardVideoType;
    CustomerDataController.Instance.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(this.SetNewFreePackRewardVideoDateCallback));
  }

  private void SetNewFreePackRewardVideoDateCallback(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error) && CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
    {
      this.OpenRewardedVideoPack();
    }
    else
    {
      DebugSM.LogError($"###SetNewFreePackRewardVideoDateCallback() -- Error from SetNewFreePackRewardVideoDateCallback -- {response.responseCode.ToString()} ----- {response.error}");
      ServerRequestController.Instance.ShowRetryError($"Error from SetNewFreePackRewardVideoDateCallback -- {response.responseCode.ToString()} ----- {response.error}", true, (UnityAction) (() => ModalController.Instance().ShowRewardedVideoPackModal(this.rewardVideoType)));
    }
  }

  private void OpenRewardedVideoPack()
  {
    CrashReportLogging.Log($"SM24-2343: RewardVideoType is {this.rewardVideoType}");
    this.transform.Find("BottomPanel/LoadSpin").gameObject.SetActive(false);
    this.transform.Find("BottomPanel/bar").gameObject.SetActive(true);
    if (CustomerDataController.Instance.IsVIPUser)
      this.transform.Find("BottomPanel/bar").GetComponent<Image>().sprite = this.vipGoldImg;
    switch (this.rewardVideoType)
    {
      case RewardVideoType.FreePackRewardVideoCash:
        this.OpenFreePackRewardVideoCash();
        break;
      case RewardVideoType.FreePackRewardVideoBoosts:
        this.OpenFreePackRewardVideoBoosts();
        break;
      case RewardVideoType.FreePackRewardVideoCreditsOne:
        this.OpenFreePackRewardVideoCreditsOne();
        break;
      case RewardVideoType.FreePackRewardVideoCreditsTwo:
        this.OpenFreePackRewardVideoCreditsTwo();
        break;
      case RewardVideoType.DoubleFreePackRewardVideoCash:
        this.OpenDoubleFreePackRewardVideoCash();
        break;
      case RewardVideoType.DoubleFreePackRewardVideoBoosts:
        this.OpenDoubleFreePackRewardVideoBoosts();
        break;
      case RewardVideoType.DoubleFreePackRewardVideoCreditsOne:
        this.OpenDoubleFreePackRewardVideoCreditsOne();
        break;
      case RewardVideoType.DoubleFreePackRewardVideoCreditsTwo:
        this.OpenDoubleFreePackRewardVideoCreditsTwo();
        break;
    }
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      App.instance.freePackState = App.PackState.Unknown;
    Save.SaveData();
  }

  private void OpenFreePackRewardVideoCash()
  {
    float cashAmount = App.instance.GetCashAmount(2000000L);
    Game.instance.CurrentManagedClub.Balance += (double) cashAmount;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].OtherIncome += (double) cashAmount;
    AnalyticsController.TrackCashInEvent("FreePackReward", (double) cashAmount);
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CashSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + string.Format("{0:#,###0}", (object) MonetaryHelpers.GetValueText((double) cashAmount));
  }

  private void OpenFreePackRewardVideoBoosts()
  {
    CustomerDataController.Instance.AddBoosts(2, "FreePackRewardVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/BoostSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + 2.ToString();
  }

  private void OpenFreePackRewardVideoCreditsOne()
  {
    int creditAmount = 10;
    CustomerDataController.Instance.AddCredits(creditAmount, "rewardPackVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CreditsSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + creditAmount.ToString();
  }

  private void OpenFreePackRewardVideoCreditsTwo()
  {
    int creditAmount = 25;
    CustomerDataController.Instance.AddCredits(creditAmount, "rewardPackVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CreditsSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + creditAmount.ToString();
  }

  private void OpenDoubleFreePackRewardVideoCash()
  {
    float cashAmount = App.instance.GetCashAmount(4000000L);
    Game.instance.CurrentManagedClub.Balance += (double) cashAmount;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].OtherIncome += (double) cashAmount;
    AnalyticsController.TrackCashInEvent("DoubleFreePackReward", (double) cashAmount);
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CashSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + cashAmount.ToString();
  }

  private void OpenDoubleFreePackRewardVideoBoosts()
  {
    int num = 4;
    CustomerDataController.Instance.AddBoosts(4, "DoubleFreePackRewardVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/BoostSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + num.ToString();
  }

  private void OpenDoubleFreePackRewardVideoCreditsOne()
  {
    int creditAmount = 20;
    CustomerDataController.Instance.AddCredits(creditAmount, "rewardPackVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CreditsSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + creditAmount.ToString();
  }

  private void OpenDoubleFreePackRewardVideoCreditsTwo()
  {
    int creditAmount = 50;
    CustomerDataController.Instance.AddCredits(creditAmount, "rewardPackVideo");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CreditsSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + creditAmount.ToString();
  }

  public void OpenFreePack(int packID)
  {
    new AjaxRequest().PostAsync(new Dictionary<string, object>(), new AjaxRequestUnityWebRequestCallback(this.OpenPackCallback), AjaxRequest.DataTitles.giveFreepack);
  }

  public void OpenPackCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    int num = CustomerDataController.JsonDataGetSuccess(data) ? 1 : 0;
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      App.instance.freePackState = App.PackState.Unknown;
    if (num != 0)
    {
      AnalyticsController.LogEvent("freePackOpen");
      CustomerDataController.Instance.UpdateFreePackTime((long) data["freepackdate"]);
      JObject jobject = JObject.Parse(data["reward"].ToString());
      NotificationController.Instance.ScheduleFreePackNotification();
      this.transform.Find("BottomPanel/LoadSpin").gameObject.SetActive(false);
      this.transform.Find("BottomPanel/bar").gameObject.SetActive(true);
      if (CustomerDataController.Instance.IsVIPUser)
        this.transform.Find("BottomPanel/bar").GetComponent<Image>().sprite = this.vipGoldImg;
      foreach (KeyValuePair<string, JToken> keyValuePair in jobject)
      {
        switch (keyValuePair.Key)
        {
          case "Boosts":
            this.ConsumeBoostsReward((int) keyValuePair.Value);
            continue;
          case "Credits":
            this.ConsumeCreditsReward((int) keyValuePair.Value);
            continue;
          case "Cash":
            this.ConsumeCashReward(App.instance.GetCashAmount((long) keyValuePair.Value));
            continue;
          default:
            continue;
        }
      }
    }
    else
      Helpers.ShowToast(Translation.GetText("error-server"));
  }

  private void ConsumeBoostsReward(int boosts)
  {
    CustomerDataController.Instance.AddBoosts(boosts, "Reward");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/BoostSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = boosts.ToString();
  }

  private void ConsumeCreditsReward(int credits)
  {
    CustomerDataController.Instance.AddCredits(credits, "rewardPack");
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CreditsSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + credits.ToString();
  }

  private void ConsumeCashReward(float cash)
  {
    Game.instance.CurrentManagedClub.Balance += (double) cash;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].OtherIncome += (double) cash;
    AnalyticsController.TrackCashInEvent("FreePackCash", (double) cash);
    this.transform.Find("BottomPanel/RewardData/RewardsCont/CashSprite").gameObject.SetActive(true);
    this.transform.Find("BottomPanel/bar/Text").GetComponent<TextMeshProUGUI>().text = "+ " + string.Format("{0:#,###0}", (object) MonetaryHelpers.GetValueText((double) cash));
  }
}
