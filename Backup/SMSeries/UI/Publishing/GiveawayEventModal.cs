// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Publishing.GiveawayEventModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.CreateClub.UI;
using SMSeries.Publishing;
using SMSeries.Publishing.GiveawayEvents;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Publishing;

public class GiveawayEventModal : MonoBehaviour
{
  [Header("Claim Available View")]
  [SerializeField]
  private GameObject claimContent;
  [SerializeField]
  private GiveawayOptionPanel helperRow;
  [SerializeField]
  private RenderTextureImage backgroundImage;
  [SerializeField]
  private GameObject descriptionPanel;
  private List<GiveawayOptionPanel> optionPanels = new List<GiveawayOptionPanel>();
  [Header("Redeem All Panel")]
  [SerializeField]
  private GameObject redeemAllPanel;
  [SerializeField]
  private Button redeemAllButton;
  [SerializeField]
  private TMP_Text redeemAllPrice;
  [Header("Already Claimed View")]
  [SerializeField]
  private GameObject alreadyClaimedContent;
  [SerializeField]
  private TMP_Text hours;
  [SerializeField]
  private TMP_Text minutes;
  [SerializeField]
  private TMP_Text seconds;
  private bool alreadyClaimedToday;
  private DateTime nextAvailableClaimDate;
  [Header("Product Sprites")]
  [SerializeField]
  private Sprite goldSprite;
  [SerializeField]
  private Sprite boostSprite;
  [SerializeField]
  private Sprite cashTokenSprite;
  [SerializeField]
  private AvailableBadgeCustomisationAssets badgeCustomisationAssets;
  [SerializeField]
  private AvailableKitCustomisationAssets kitCustomisationAssets;

  public System.Action OnRevealRemainingProducts { get; set; }

  private void Awake()
  {
    this.redeemAllPanel.SetActive(false);
    this.redeemAllButton.onClick.AddListener(new UnityAction(this.OnClickRedeemAllButton));
    ShopController.OnPurchaseProcessed += new Action<string>(this.OnPurchaseProcessed);
    this.LogTrackingEvent();
  }

  private void OnDestroy()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.OnPurchaseProcessed);
    SceneManager.UnloadSceneAsync("GiveawayEvent", UnloadSceneOptions.UnloadAllEmbeddedSceneObjects).completed += new Action<AsyncOperation>(this.UnloadScene);
  }

  private void OnPurchaseProcessed(string productId)
  {
    if (!(productId == "sms_multi_reward"))
      return;
    this.Populate();
  }

  [ContextMenu("Populate")]
  public void Populate()
  {
    this.alreadyClaimedToday = CustomerDataController.Instance.GiveawayClaimedToday;
    if (!this.alreadyClaimedToday)
    {
      GiveawayEvent currentEvent = GiveawayEvent.CurrentEvent;
      for (int index = 0; index < currentEvent.CurrentDayRewards.Count; ++index)
      {
        GiveawayOptionPanel giveawayOptionPanel = UnityEngine.Object.Instantiate<GiveawayOptionPanel>(this.helperRow, this.helperRow.transform.parent);
        Sprite productSprite = this.GetProductSprite(currentEvent.CurrentDayRewards[index]);
        giveawayOptionPanel.Populate(currentEvent, productSprite, index);
        giveawayOptionPanel.OnProductClaimed += new System.Action(this.OnProductClaimed);
        this.optionPanels.Add(giveawayOptionPanel);
      }
      this.optionPanels[0].transform.ShuffleChildIndex();
      List<GiveawayOptionPanel> optionPanels = this.optionPanels;
      optionPanels[optionPanels.Count - 1].transform.ShuffleChildIndex();
      this.redeemAllPrice.SetText(ShopController.Instance.GetPriceText("sms_multi_reward"));
      this.helperRow.gameObject.SetActive(false);
    }
    else
      this.nextAvailableClaimDate = CustomerDataController.Instance.ServerTime.Date.AddDays(1.0);
    this.claimContent.SetActive(!this.alreadyClaimedToday);
    this.alreadyClaimedContent.SetActive(this.alreadyClaimedToday);
  }

  public void InjectRenderTexture(string textureId, RenderTexture renderTexture)
  {
    for (int index = 0; index < this.optionPanels.Count; ++index)
      this.optionPanels[index].InjectRenderTexture(textureId, renderTexture);
    this.backgroundImage.Populate(textureId, renderTexture);
  }

  private void Update()
  {
    if (!this.alreadyClaimedToday)
      return;
    TimeSpan timeSpan = this.nextAvailableClaimDate - CustomerDataController.Instance.ServerTime;
    this.hours.SetText("{0:00}", (float) (int) Math.Floor(timeSpan.TotalHours));
    this.minutes.SetText("{0:00}", (float) timeSpan.Minutes);
    this.seconds.SetText("{0:00}", (float) timeSpan.Seconds);
  }

  private void OnClickRedeemAllButton() => this.RedeemRemainingProducts();

  private void OnProductClaimed()
  {
    for (int index = 0; index < this.optionPanels.Count; ++index)
      this.optionPanels[index].PlayRevealAnimation();
    this.descriptionPanel.SetActive(false);
    this.redeemAllPanel.SetActive(GiveawayEvent.CurrentEvent.ShowIAP);
    System.Action remainingProducts = this.OnRevealRemainingProducts;
    if (remainingProducts == null)
      return;
    remainingProducts();
  }

  private void UnloadScene(AsyncOperation asyncOperation) => UnityEngine.Resources.UnloadUnusedAssets();

  private void RedeemRemainingProducts()
  {
    ShopHelpers.PurchaseInAppProduct("sms_multi_reward", this.gameObject);
  }

  public static string GetModalName()
  {
    string modalName;
    switch (GiveawayEvent.CurrentEvent.EventTheme)
    {
      case EventTheme.Easter:
        modalName = "GiveawayEvent_Easter_Modal";
        break;
      case EventTheme.Halloween:
        modalName = "GiveawayEvent_Halloween_Modal";
        break;
      case EventTheme.Xmas:
        modalName = "GiveawayEvent_Xmas_Modal";
        break;
      default:
        modalName = "GiveawayEvent_Modal";
        break;
    }
    return modalName;
  }

  private Sprite GetProductSprite(Reward reward)
  {
    switch (reward.ProductType)
    {
      case ShopProducts.ProductType.Gold:
        return this.goldSprite;
      case ShopProducts.ProductType.CashToken:
        return this.cashTokenSprite;
      case ShopProducts.ProductType.Boosts:
        return this.boostSprite;
      case ShopProducts.ProductType.Kit:
        CustomisationAssetData kitAsset = this.kitCustomisationAssets.GetKitAsset(reward.ItemId);
        return !((UnityEngine.Object) kitAsset != (UnityEngine.Object) null) ? (Sprite) null : kitAsset.assetImage;
      case ShopProducts.ProductType.Badge:
        CustomisationAssetData badgeAsset = this.badgeCustomisationAssets.GetBadgeAsset(reward.ItemId);
        return !((UnityEngine.Object) badgeAsset != (UnityEngine.Object) null) ? (Sprite) null : badgeAsset.assetImage;
      case ShopProducts.ProductType.ManagerCosmetic:
        return (Sprite) null;
      default:
        return (Sprite) null;
    }
  }

  private void LogTrackingEvent()
  {
    AnalyticsController.LogEvent("eventModalView", new Dictionary<string, string>()
    {
      {
        "eventName",
        GiveawayEvent.ActiveEventId
      },
      {
        "previousScreen",
        FirebaseEventLogger.GetScreenName(global::UI.GetInstance().g_currentscreen)
      }
    });
  }
}
