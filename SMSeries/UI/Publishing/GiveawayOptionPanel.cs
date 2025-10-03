// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Publishing.GiveawayOptionPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SMSeries.Publishing;
using SMSeries.Publishing.GiveawayEvents;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Publishing;

public class GiveawayOptionPanel : MonoBehaviour
{
  public System.Action OnProductClaimed;
  [Header("Reveal")]
  [SerializeField]
  private GameObject revealPanel;
  [SerializeField]
  private RenderTextureImage renderTextureImage;
  [SerializeField]
  private Image productImage2D;
  [SerializeField]
  private TMP_Text rewardContents;
  [SerializeField]
  private Button revealButton;
  [SerializeField]
  private GameObject claimedIndicator;
  [SerializeField]
  private GameObject lockedIndicator;
  [SerializeField]
  private AnimationClip revealAnimation;
  private Reward reward;
  private int optionIndex;
  private GiveawayEvent giveawayEvent;

  private void OnEnable()
  {
    this.revealButton.onClick.AddListener(new UnityAction(this.RedeemProduct));
  }

  public void Populate(GiveawayEvent giveawayEvent, Sprite productSprite, int optionIndex)
  {
    this.giveawayEvent = giveawayEvent;
    this.reward = giveawayEvent.CurrentDayRewards[optionIndex];
    this.optionIndex = optionIndex;
    this.revealPanel.SetActive(false);
    this.claimedIndicator.SetActive(false);
    this.productImage2D.sprite = productSprite;
    this.renderTextureImage.SetTextureId($"giveaway_{optionIndex}");
    this.rewardContents.SetText(this.reward.ProductType.GetTranslation() + " x{0}", (float) this.reward.Quantity);
    this.rewardContents.transform.parent.gameObject.SetActive(false);
  }

  public void InjectRenderTexture(string textureId, RenderTexture renderTexture)
  {
    if (!(this.renderTextureImage.RenderTextureId == textureId))
      return;
    this.renderTextureImage.Populate(textureId, renderTexture);
  }

  public void PlayRevealAnimation()
  {
    this.revealPanel.SetActive(true);
    this.revealButton.GetComponent<Animation>().Play(this.revealAnimation.name);
    this.rewardContents.transform.parent.gameObject.SetActive(true);
    this.lockedIndicator.SetActive(true);
  }

  private void RedeemProduct()
  {
    global::UI.GetInstance().ShowGenericLoading();
    GiveawayEventEndpoints.ClaimEventReward(GiveawayEvent.ActiveEventId, int.Parse(GiveawayEvent.ActiveEventIndexes[this.optionIndex]), this.giveawayEvent.CurrentDay, new AjaxRequestUnityWebRequestCallback(this.RedeemProductCallback));
  }

  private void RedeemProductCallback(UnityWebRequest response)
  {
    if (response.result == UnityWebRequest.Result.Success)
    {
      JsonConvert.DeserializeObject<GiveawayResponse>(((JObject) JObject.Parse(response.downloadHandler.text)["itemsadded"]).ToString());
      CustomerDataController.Instance.ClaimGiveawayReward();
      System.Action onProductClaimed = this.OnProductClaimed;
      if (onProductClaimed != null)
        onProductClaimed();
      this.claimedIndicator.SetActive(true);
      this.lockedIndicator.SetActive(false);
      CustomerDataController.Instance.FetchLatestCustomerData();
      this.LogTrackingEvent();
    }
    global::UI.GetInstance().HideGenericLoading();
  }

  private void LogTrackingEvent()
  {
    AnalyticsController.LogEvent("eventRewardClaimed", new Dictionary<string, string>()
    {
      {
        "rewardId",
        this.reward.ItemId
      },
      {
        "quantity",
        this.reward.Quantity.ToString()
      }
    });
  }
}
