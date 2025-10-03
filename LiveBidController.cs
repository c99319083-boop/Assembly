// Decompiled with JetBrains decompiler
// Type: LiveBidController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LiveBidController : MonoBehaviour
{
  public const int RoundLimit = 3;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private Button withdrawButton;
  [SerializeField]
  private PurchaseButton buyNowButton;
  [SerializeField]
  private Transform closeButton;
  [SerializeField]
  private ResultPanel resultPanel;
  [SerializeField]
  private NumberPad numberPad;
  [SerializeField]
  private LiveBidCurrentBids currentBidsPanel;
  [SerializeField]
  private InterestedClubsPanel interestedClubsPanel;
  [SerializeField]
  private FeedbackPanel feedbackPanel;
  [SerializeField]
  private PurchaseButton submitBidButton;
  [Header("Values")]
  [SerializeField]
  private TMP_Text offerValue;
  [SerializeField]
  private TMP_Text signingValue;
  [SerializeField]
  private TMP_Text totalValue;
  [SerializeField]
  private TMP_Text agentFeeValue;
  private int roundCounter;
  private int agentFeeCost;
  private ManagedClub managedClub;

  private bool IsLastRound => this.roundCounter >= 3;

  public bool AuctionEnded
  {
    get
    {
      return this.IsLastRound || TransfersController.instance.PlayerAuction.BidList.AreAllBidsWithdrawn || TransfersController.instance.PlayerAuction.HasAuctionBeenWon;
    }
  }

  public PlayerData PlayerData { get; private set; }

  private void OnEnable() => ModalController.Instance().ToggleActiveModalRaycast(false);

  private void OnDisable()
  {
    ModalController.Instance().ToggleActiveModalRaycast(true);
    this.numberPad.OnValueChanged -= new System.Action(this.DrawValues);
  }

  private void ShowTutorialOnLaunchIfRequired()
  {
    string key = "TutorialShownForScreen" + (byte) 104.ToString();
    if (PlayerPrefs.HasKey(key))
      return;
    if ((UnityEngine.Object) TutorialData.Instance != (UnityEngine.Object) null)
      TutorialData.Instance.ShowTutorial();
    PlayerPrefs.SetInt(key, 1);
  }

  public void Populate(PlayerData data)
  {
    this.managedClub = Game.instance.CurrentManagedClub;
    this.PlayerData = data;
    this.numberPad.OnValueChanged += new System.Action(this.DrawValues);
    this.agentFeeCost = this.PlayerData.CalculateAgentFee();
    this.numberPad.Populate();
    TransfersController.instance.PlayerAuction.CreateInterestedUnmanagedClubsForPlayer(this.PlayerData);
    this.playerCard.Populate(this.PlayerData);
    this.SetupInitialScreenElements();
  }

  private void SetupInitialScreenElements()
  {
    this.DrawScreenElements();
    this.SetupWithdrawButton();
    this.SetupBuyNowButton();
    this.DisplayInitialUserInfoText();
    this.DrawValues();
    this.submitBidButton.Populate(this.agentFeeCost);
  }

  private void DrawValues()
  {
    float totalSigningFee = this.PlayerData.CalculateTotalSigningFee(Game.instance.CurrentManagedClubId);
    double num = this.numberPad.offerValue + (double) totalSigningFee;
    this.offerValue.text = MonetaryHelpers.GetLongValueText(this.numberPad.offerValue);
    this.signingValue.text = MonetaryHelpers.GetLongValueText((double) totalSigningFee);
    this.totalValue.text = MonetaryHelpers.GetLongValueText(num);
    this.totalValue.color = num > this.managedClub.Balance ? Color.red : this.signingValue.color;
    this.agentFeeValue.text = this.agentFeeCost.ToString();
  }

  private void DrawScreenElements()
  {
    this.currentBidsPanel.DrawFirstRoundPanel();
    this.currentBidsPanel.SetRoundCounter();
    this.interestedClubsPanel.SetupPanel(this.GetInterestedClubsList());
    this.feedbackPanel.DisplayInitialSentFeedback(this.PlayerData);
  }

  private List<Club> GetInterestedClubsList()
  {
    return TransfersController.instance.PlayerAuction.interestedUnmanagedClubsForPlayer.ClubsInterested != null ? TransfersController.instance.PlayerAuction.interestedUnmanagedClubsForPlayer.ClubsInterested : new List<Club>();
  }

  private void DrawNextRound()
  {
    ++this.roundCounter;
    if (this.roundCounter > 1)
      TransfersController.instance.PlayerAuction.DoNextRound(this.IsLastRound);
    TransfersController.instance.PlayerAuction.OrderByAmountDescending();
    this.currentBidsPanel.DrawPanel();
    this.currentBidsPanel.DisplayUserInfoText("");
    this.DisplayRoundText();
    if (!this.AuctionEnded)
      return;
    this.EndAuction();
  }

  private void EndAuction()
  {
    this.numberPad.EndAuction();
    this.withdrawButton.interactable = false;
    AuctionBid winningBid = TransfersController.instance.PlayerAuction.WinningBid;
    AuctionBid isAutoWinningBid = TransfersController.instance.PlayerAuction.IsAutoWinningBid;
    bool exceptManagedClubBid = false;
    if (winningBid != null)
    {
      this.DisplayEndOfAuctionText((TransferBid) winningBid);
      this.ProcessWinningBid((TransferBid) winningBid);
      this.LogTrackingEvent(winningBid);
      exceptManagedClubBid = winningBid.IsManagedClubBidFrom;
    }
    else if (isAutoWinningBid != null)
    {
      this.DisplayEndOfAuctionText((TransferBid) isAutoWinningBid);
      this.ProcessWinningBid((TransferBid) isAutoWinningBid);
      this.LogTrackingEvent(isAutoWinningBid);
      exceptManagedClubBid = isAutoWinningBid.IsManagedClubBidFrom;
    }
    else
    {
      this.DisplayEndOfAuctionText();
      this.resultPanel.SetupAllBidsTooLow();
      this.LogTrackingEvent();
    }
    if (!exceptManagedClubBid)
      TransfersController.instance.AddPlayerToBlackList(this.PlayerData.Id);
    PlayerProfileHelpers.RefreshPlayerProfile();
    TransfersController.instance.PlayerAuction.EndAuction(exceptManagedClubBid);
    this.closeButton.gameObject.SetActive(true);
  }

  private void LogTrackingEvent(AuctionBid winningBid = null)
  {
    Dictionary<string, string> parameters = new Dictionary<string, string>()
    {
      {
        "rounds",
        TransfersController.instance.PlayerAuction.BidRoundsCompleted.ToString()
      },
      {
        "playerName",
        this.PlayerData.Name
      }
    };
    if (winningBid != null && winningBid.IsManagedClubBidFrom)
    {
      int num = this.PlayerData.DisplayRating - (int) ((double) this.PlayerData.CalculateTotalSigningFee(Game.instance.CurrentManagedClubId) * App.CurrencyConversionRate);
      parameters.Add("valueCash", MonetaryHelpers.GetValueText((double) this.PlayerData.Value));
      parameters.Add("valueDiff", num.ToString());
      AnalyticsController.LogEvent("liveBidWon", parameters);
    }
    else
    {
      string longValueText = MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance);
      parameters.Add("clubBalance", longValueText);
      parameters.Add(nameof (winningBid), winningBid != null ? winningBid.Amount.ToString() : "-1");
      AnalyticsController.LogEvent("liveBidLost", parameters);
    }
  }

  public void ProcessWinningBid(TransferBid winningBid)
  {
    winningBid.WonAuction();
    this.currentBidsPanel.DrawBidStateImages(winningBid);
    this.SetupResultPanel(winningBid);
    PlayerProfileHelpers.RefreshPlayerProfile();
  }

  private void SetupResultPanel(TransferBid winningBid)
  {
    this.resultPanel.SetupPanel(this.PlayerData, winningBid);
    if ((int) winningBid.ClubBidFromId == (int) Game.GetCurrentUserClubID())
    {
      TransferTrackingManager.TransferBidAccepted(winningBid);
      TransferTrackingManager.TransferContractNegotiations(winningBid.PlayerId, winningBid);
    }
    EventManager.Instance.Trigger<OnOutgoingLiveBidCompleteEvent>(new OnOutgoingLiveBidCompleteEvent(winningBid, this.IsLastRound));
  }

  public void UpdateUsersBid(int amount, AuctionBid usersBid = null)
  {
    TransfersController.instance.PlayerAuction.UpdateUsersBid(amount, usersBid);
    this.withdrawButton.interactable = true;
    this.DrawNextRound();
  }

  private void SetupWithdrawButton()
  {
    this.withdrawButton.onClick.RemoveAllListeners();
    this.withdrawButton.onClick.AddListener((UnityAction) (() =>
    {
      this.WithdrawBid();
      this.withdrawButton.interactable = false;
    }));
    this.withdrawButton.interactable = false;
  }

  private void WithdrawBid()
  {
    TransfersController.instance.PlayerAuction.BidList.WithdrawUserBid();
    if (this.roundCounter < 3)
    {
      for (int roundCounter = this.roundCounter; roundCounter < 3; ++roundCounter)
        this.DrawNextRound();
    }
    this.resultPanel.SetupWithdrawnPanel();
    this.closeButton.gameObject.SetActive(true);
  }

  private void SetupBuyNowButton()
  {
    if (!this.PlayerData.IsOnLoan)
    {
      this.buyNowButton.Populate(string.Format("{0:#,###0}", (object) Player.GetCreditPlayerValue(this.PlayerData.ValueForShop)));
      this.buyNowButton.onClick.AddListener(new UnityAction(this.OnClickBuyNowButton));
    }
    else
      this.buyNowButton.interactable = false;
  }

  private void OnClickBuyNowButton()
  {
    SpotlightController.Instance.SignPlayer(this.PlayerData, SpotlightController.PlayerSignType.Gold);
    Messages.DeleteAcceptedMessage(this.PlayerData.Id);
    this.closeButton.gameObject.SetActive(true);
  }

  private void DisplayInitialUserInfoText()
  {
    this.currentBidsPanel.DisplayUserInfoText(Translation.TemplateReplace(Translation.GetText("live-bid-intial-action"), this.SetupReplacementDictionary()));
  }

  private void DisplayRoundText()
  {
    this.feedbackPanel.UpdateText(Translation.TemplateReplace(Translation.GetText("live-bid-rejected-next-action"), this.SetupReplacementDictionary()));
  }

  private void DisplayEndOfAuctionText(TransferBid winningBid = null)
  {
    if (winningBid != null)
    {
      if ((int) winningBid.ClubBidFromId == (int) Game.instance.CurrentManagedClubId)
        this.feedbackPanel.UpdateText(Translation.TemplateReplace(Translation.GetText("user-bid-accepted"), this.SetupReplacementDictionary(winningBid)));
      else
        this.feedbackPanel.UpdateText(Translation.GetText("non-user-bid-accepted"));
    }
    else
      this.feedbackPanel.UpdateText(Translation.GetText("all-bids-too-low"));
  }

  private Dictionary<string, string> SetupReplacementDictionary(TransferBid acceptedBid = null)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    if (acceptedBid != null)
    {
      dictionary.Add("Value", MonetaryHelpers.GetLongValueText((double) acceptedBid.Amount));
      dictionary.Add("Club From Name", acceptedBid.ClubBidFromName);
    }
    dictionary.Add("Player Name", this.PlayerData.Surname);
    dictionary.Add("Parent Club Name", Club.GetName(this.PlayerData.ClubId));
    return dictionary;
  }
}
