// Decompiled with JetBrains decompiler
// Type: LiveBidsReceivedController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LiveBidsReceivedController : MonoBehaviour
{
  private const int RoundLimit = 3;
  public PlayerData playerData;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private LiveBidsTopPanel liveBidsTopPanel;
  [SerializeField]
  private LiveBidCurrentBids currentBidsPanel;
  [SerializeField]
  private InterestedClubsPanel interestedClubsPanel;
  [SerializeField]
  private FeedbackPanel feedbackPanel;
  [SerializeField]
  private LiveBidsTimer timer;
  [Header("Confirm Modal")]
  [SerializeField]
  private GameObject exitPopUpPanel;
  [SerializeField]
  private Button confirmYesButton;
  [SerializeField]
  private Button confirmNoButton;
  private int roundCounter = 1;
  private bool allBidsWithdrawn;
  private bool screenFirstVisit;

  private bool IsLastRound => this.roundCounter >= 3;

  private void OnDisable()
  {
    if (!this.screenFirstVisit)
      return;
    TutorialController.OnTutorialClose -= new System.Action(this.ResumeTimer);
  }

  public void Populate(PlayerData data, List<AuctionBid> bids)
  {
    this.playerData = data;
    TransfersController.instance.PlayerAuction.CreateInterestedUnmanagedClubsForPlayer(this.playerData);
    TransfersController.instance.PlayerAuction.Initialise(this.playerData, bids);
    this.playerCard.Populate(this.playerData);
    this.feedbackPanel.DisplayInitialReceivedFeedback(this.playerData);
    this.interestedClubsPanel.SetupPanel(this.GetInterestedClubsList());
    this.liveBidsTopPanel.SetupReceivedCloseButton(this.gameObject, true);
    this.currentBidsPanel.SetRoundCounter();
    this.currentBidsPanel.DrawPanel();
    this.currentBidsPanel.SetupBidRowButtons();
    this.currentBidsPanel.DisplayUserInfoText(this.GetinitialReceivedBidText());
    this.currentBidsPanel.SetupReceivedBidButtons();
  }

  private void ShowTutorialOnLaunchIfRequired()
  {
    string key = "TutorialShownForScreen" + (byte) 105.ToString();
    if (PlayerPrefs.HasKey(key))
      return;
    if ((UnityEngine.Object) TutorialData.Instance != (UnityEngine.Object) null)
      TutorialData.Instance.ShowTutorial();
    this.timer.StopTimerUpdating();
    PlayerPrefs.SetInt(key, 1);
    this.screenFirstVisit = true;
    TutorialController.OnTutorialClose += new System.Action(this.ResumeTimer);
  }

  private void ResumeTimer() => this.timer.ResumeTimer();

  public void DrawNextRound()
  {
    ++this.roundCounter;
    TransfersController.instance.PlayerAuction.CreateNextRound(this.IsLastRound);
    this.currentBidsPanel.DrawPanel();
    this.currentBidsPanel.DisplayUserInfoText(Translation.GetText("live-received-bids-round-text"));
    this.timer.ResetTimer(this.roundCounter);
    if (!this.IsAuctionEnd())
      return;
    if (this.allBidsWithdrawn)
    {
      this.liveBidsTopPanel.SetupReceivedCloseButton(this.gameObject, bidAccepted: true);
      this.RejectExternalBids();
      PlayerProfileHelpers.RefreshPlayerProfile();
    }
    else
      this.liveBidsTopPanel.SetupReceivedCloseButton(this.gameObject, true);
    this.DrawEndOfAuction();
    this.ToggleDemandMoreButton(false);
  }

  private bool IsAuctionEnd()
  {
    this.allBidsWithdrawn = TransfersController.instance.PlayerAuction.AreAllBidsWithdrawn;
    return this.IsLastRound || this.allBidsWithdrawn;
  }

  private void DrawEndOfAuction()
  {
    this.DrawAuctionEndedContent();
    this.ToggleDemandMoreButton(false);
  }

  public void ToggleDemandMoreButton(bool isEnabled)
  {
    this.currentBidsPanel.ToggleDemandMoreButton(isEnabled);
    if (isEnabled)
      return;
    this.timer.StopTimerUpdating();
  }

  private List<Club> GetInterestedClubsList()
  {
    return TransfersController.instance.PlayerAuction.InterestedClubsList;
  }

  public void AcceptBid(AuctionBid bid)
  {
    bid.ClubAcceptBid();
    TransfersController.instance.PlayerAuction.SetAcceptedBidState(bid);
    this.currentBidsPanel.DrawPanel();
    PlayerProfileHelpers.RefreshPlayerProfile();
    if ((UnityEngine.Object) global::UI.GetInstance().InboxScreen != (UnityEngine.Object) null)
    {
      global::UI.GetInstance().InboxScreen.RefreshInboxScreen();
      global::UI.GetInstance().InboxScreen.UpdateMessageBlobs();
    }
    this.liveBidsTopPanel.SetupReceivedCloseButton(this.gameObject, bidAccepted: true);
    this.ToggleDemandMoreButton(false);
    this.DrawAuctionEndedContent((TransferBid) bid);
  }

  public void DemandMoreMoney()
  {
    this.currentBidsPanel.DisplayUserInfoText(this.GetNoAcceptedBidsText());
    TransfersController.instance.PlayerAuction.RejectBids(eBidStatus.ClubRejectedBidTooLow);
    this.DrawNextRound();
  }

  public void EndAuctionPopUp()
  {
    this.exitPopUpPanel.SetActive(true);
    this.timer.StopTimerUpdating();
    this.SetupPopUpModal();
  }

  private void SetupPopUpModal()
  {
    this.confirmYesButton.onClick.RemoveAllListeners();
    this.confirmYesButton.onClick.AddListener(new UnityAction(this.EndAuctionRejectedAll));
    this.confirmNoButton.onClick.RemoveAllListeners();
    this.confirmNoButton.onClick.AddListener(new UnityAction(this.CancelCloseAuction));
  }

  private void CancelCloseAuction()
  {
    this.exitPopUpPanel.SetActive(false);
    this.timer.ResumeTimer();
    BackButtonAction.SetBackBtnFunction(new System.Action(this.EndAuctionPopUp));
  }

  public void EndAuctionRejectedAll()
  {
    this.RejectExternalBids();
    PlayerProfileHelpers.RefreshPlayerProfile();
    ModalController.Instance().CloseModal();
  }

  private void RejectExternalBids()
  {
    Messages.DeleteOffersReceivedForPlayer(this.playerData.Id);
    TransfersController.instance.TransferBidManager.RemoveUnprocessedTransferBids(this.playerData.Id);
    if (!((UnityEngine.Object) global::UI.GetInstance().InboxScreen != (UnityEngine.Object) null))
      return;
    global::UI.GetInstance().InboxScreen.RefreshInboxScreen();
    global::UI.GetInstance().InboxScreen.UpdateMessageBlobs();
  }

  private void DrawAuctionEndedContent(TransferBid acceptedBid = null)
  {
    this.currentBidsPanel.DisplayUserInfoText(acceptedBid != null ? this.GetBidAcceptedText(acceptedBid) : this.GetNoAcceptedBidsText());
    PlayerProfileHelpers.RefreshPlayerProfile();
  }

  private string GetinitialReceivedBidText()
  {
    return TransfersController.instance.PlayerAuction.Bids.Count > 1 ? Translation.TemplateReplace(Translation.GetText("initial-received-bids-text-multiple"), this.SetupReplacementDictionary()) : Translation.TemplateReplace(Translation.GetText("initial-received-bids-text-single"), this.SetupReplacementDictionary((TransferBid) TransfersController.instance.PlayerAuction.Bids[0]));
  }

  private string GetBidAcceptedText(TransferBid acceptedBid)
  {
    return Translation.TemplateReplace(Translation.GetText("received-bid-user-accepted") + Environment.NewLine + Translation.GetText("msg-transfer-bidaccepted-transfer-more"), this.SetupReplacementDictionary(acceptedBid));
  }

  private string GetNoAcceptedBidsText()
  {
    return Translation.TemplateReplace(Translation.GetText(this.allBidsWithdrawn ? "received-bids-all-withdrawn" : "received-bids-all rejected"), this.SetupReplacementDictionary());
  }

  public string GetBidRejectedText(TransferBid bid)
  {
    return Translation.TemplateReplace(Translation.GetText("user-rejected-bid"), this.SetupReplacementDictionary(bid));
  }

  private Dictionary<string, string> SetupReplacementDictionary(TransferBid acceptedBid = null)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    if (acceptedBid != null)
    {
      dictionary.Add("Value", MonetaryHelpers.GetLongValueText((double) acceptedBid.Amount));
      dictionary.Add("Club From Name", acceptedBid.ClubBidFromName);
    }
    dictionary.Add("Player Name", this.playerData.Surname);
    return dictionary;
  }
}
