// Decompiled with JetBrains decompiler
// Type: AdMobInterstitialsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using GoogleMobileAds.Api;
using Singular;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AdMobInterstitialsController : MonoBehaviour
{
  private const string InterstitialAdUnitId = "ca-app-pub-5249253582571478/2022502377";
  private InterstitialAd interstitialAd;
  private int reloadInterstitialCounter;

  public void LoadInterstitialAd(System.Action onLoadComplete = null)
  {
    if (this.interstitialAd != null)
    {
      this.interstitialAd.Destroy();
      this.interstitialAd = (InterstitialAd) null;
    }
    string advertSession = PlayerPrefs.GetString("analyticsAcquireInterstitialAdvert", "");
    AdRequest adRequest = new AdRequest();
    AdsController.Instance.AdInProgress = false;
    InterstitialAd.Load("ca-app-pub-5249253582571478/2022502377", adRequest, (Action<InterstitialAd, LoadAdError>) ((ad, error) =>
    {
      this.InterstitialTrackingEvents(advertSession, ad, error);
      if (error != null || ad == null)
        return;
      this.RegisterEventHandlers(ad);
      this.interstitialAd = ad;
      System.Action action = onLoadComplete;
      if (action == null)
        return;
      action();
    }));
  }

  private void InterstitialTrackingEvents(
    string advertSession,
    InterstitialAd ad,
    LoadAdError error)
  {
    int num = (int) UnityEngine.Analytics.Analytics.CustomEvent("interstitialadvert-load", (IDictionary<string, object>) new Dictionary<string, object>()
    {
      {
        "advertsession",
        (object) advertSession
      }
    });
    if (error != null)
    {
      AnalyticsController.LogEvent("adInt_failed", "failType", error.GetMessage());
    }
    else
    {
      if (ad != null)
        return;
      AnalyticsController.LogEvent("adInt_failed", "failType", "null ad");
    }
  }

  public void ShowInterstitialAd()
  {
    if (this.IsInterstitialAdReady())
    {
      AdsController.Instance.AdInProgress = true;
      AdsController.Instance.eligibleForInterstitial = false;
      this.reloadInterstitialCounter = 0;
      this.interstitialAd.Show();
    }
    else
    {
      ++this.reloadInterstitialCounter;
      this.LoadInterstitialAd(this.reloadInterstitialCounter >= 3 ? (System.Action) null : (System.Action) (() => this.ShowInterstitialAd()));
    }
  }

  public bool IsInterstitialAdReady()
  {
    return this.interstitialAd != null && this.interstitialAd.CanShowAd();
  }

  private void RegisterEventHandlers(InterstitialAd interstitialAd)
  {
    interstitialAd.OnAdPaid += (Action<AdValue>) (adValue =>
    {
      AnalyticsController.LogEvent("adIntWatched", SKAdNetworkController.Instance.IsAbleToTrack());
      this.HandleInterstitialAdPaidEvent(adValue);
    });
    interstitialAd.OnAdImpressionRecorded += (System.Action) (() => { });
    interstitialAd.OnAdClicked += (System.Action) (() => { });
    interstitialAd.OnAdFullScreenContentOpened += (System.Action) (() => AudioController.Instance.ChangeStateForAdvert(true));
    interstitialAd.OnAdFullScreenContentFailed += (Action<AdError>) (error =>
    {
      AnalyticsController.LogEvent("adInt_failed", "failType", "show");
      this.LoadInterstitialAd();
      AudioController.Instance.ChangeStateForAdvert(false);
    });
  }

  public void SetupAdClosedEvent(System.Action action)
  {
    if (this.interstitialAd == null)
      return;
    this.interstitialAd.OnAdFullScreenContentClosed += (System.Action) (() =>
    {
      this.LoadInterstitialAd();
      AudioController.Instance.ChangeStateForAdvert(false);
      System.Action action1 = action;
      if (action1 == null)
        return;
      action1();
    });
  }

  public void HandleInterstitialAdPaidEvent(AdValue adValue)
  {
    long num = adValue.Value;
    string currencyCode = adValue.CurrencyCode;
    int precision = (int) adValue.Precision;
    double revenue = (double) adValue.Value / 1000000.0;
    ResponseInfo responseInfo = this.interstitialAd.GetResponseInfo();
    responseInfo.GetResponseId();
    AdapterResponseInfo adapterResponseInfo = responseInfo.GetLoadedAdapterResponseInfo();
    string adSourceName = adapterResponseInfo.AdSourceName;
    string sourceInstanceId = adapterResponseInfo.AdSourceInstanceId;
    string sourceInstanceName = adapterResponseInfo.AdSourceInstanceName;
    SingularSDK.AdRevenue(new SingularAdData(adSourceName, currencyCode, revenue).WithAdUnitId(sourceInstanceId).WithAdUnitName(sourceInstanceName).WithNetworkName(adSourceName).WithAdPlacmentName("Interstitial").WithAdType("interstitial"));
  }
}
