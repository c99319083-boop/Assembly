// Decompiled with JetBrains decompiler
// Type: LiveBidCurrentBids
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LiveBidCurrentBids : MonoBehaviour
{
  private const int RoundLimit = 3;
  [SerializeField]
  private Transform LiveBidsModal;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private TextMeshProUGUI userActionText;
  [SerializeField]
  private TextMeshProUGUI roundCounterText;
  [Header("Sprites")]
  [SerializeField]
  private Sprite AcceptedSprite;
  [SerializeField]
  private Sprite RejectedSprite;
  private Transform rowPanel;
  private Transform currentRow;
  private int roundCounter;
  [Header("Received Bids")]
  [SerializeField]
  private Button demandMoreButton;

  private void OnEnable() => this.rowPanel = this.helperRow.transform.parent;

  public void SetRoundCounter() => this.roundCounter = 1;

  private void IncrementRoundCounter()
  {
    this.roundCounterText.SetText("{0}/{1} " + Translation.GetText("live-bids-rounds"), (float) this.roundCounter, 3f);
    ++this.roundCounter;
  }

  public void DrawPanel()
  {
    this.SetupPanelForDisplay();
    this.DrawRows();
    this.IncrementRoundCounter();
  }

  public void DrawFirstRoundPanel()
  {
    this.SetupPanelForDisplay();
    this.IncrementRoundCounter();
  }

  private void SetupPanelForDisplay() => this.ClearRows();

  private void ClearRows()
  {
    for (int index = 0; index < this.rowPanel.childCount - 1; ++index)
      this.rowPanel.transform.Find("TransferBidRow" + index.ToString()).gameObject.SetActive(false);
  }

  private void DrawRows()
  {
    List<AuctionBid> bids = TransfersController.instance.PlayerAuction.Bids;
    for (int index = 0; index < bids.Count; ++index)
    {
      if (this.DetermineWhetherToDisplayRow(index))
      {
        AuctionBid bid = bids[index];
        this.currentRow = this.FindRow(index, (TransferBid) bid);
        this.DrawRow(bid);
      }
    }
  }

  private bool DetermineWhetherToDisplayRow(int index)
  {
    return TransfersController.instance.PlayerAuction.Bids[index].Processed != eBidStatus.BidCancelled;
  }

  private Transform FindRow(int iteration, TransferBid bid)
  {
    if (!((Object) this.rowPanel.transform.Find("TransferBidRow" + iteration.ToString()) == (Object) null))
      return this.rowPanel.transform.Find("TransferBidRow" + iteration.ToString());
    GameObject gameObject = Object.Instantiate<GameObject>(this.helperRow, this.rowPanel);
    gameObject.name = "TransferBidRow" + iteration.ToString();
    return gameObject.transform;
  }

  private void DrawRow(AuctionBid bid)
  {
    this.currentRow.gameObject.SetActive(true);
    this.currentRow.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = Club.GetName(bid.ClubBidFromId);
    ImageController.GetInstance().LoadImage((int) bid.ClubBidFromId, this.currentRow.Find("Cell0/Image").GetComponent<Image>(), ImageType.Club);
    this.currentRow.Find("Cell2/Text").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetLongValueText((double) bid.Amount);
    if ((int) bid.ClubBidToId == (int) Game.instance.CurrentManagedClubId)
      this.currentRow.Find("Cell3/Image/HeartFill").GetComponent<Image>().fillAmount = bid.AppealToPlayer;
    this.DrawBidState(bid.Processed);
  }

  private void DrawBidState(eBidStatus bidState) => this.ToggleReceivedBidsButtonPanel(bidState);

  private void ToggleReceivedBidsButtonPanel(eBidStatus bidState)
  {
    if (bidState == eBidStatus.BidCancelled)
    {
      this.currentRow.Find("TransferAmount").GetComponent<TextMeshProUGUI>().text = Translation.GetText("bid-withdrawn");
      if (!((Object) this.currentRow.Find("ButtonPanel") != (Object) null))
        return;
      this.currentRow.Find("ButtonPanel").gameObject.SetActive(false);
    }
    else
    {
      if (!((Object) this.currentRow.Find("ButtonPanel") != (Object) null))
        return;
      if (bidState == eBidStatus.Accepted || bidState == eBidStatus.AcceptedFinalised)
        this.currentRow.Find("ButtonPanel").gameObject.SetActive(false);
      else
        this.currentRow.Find("ButtonPanel").gameObject.SetActive(true);
    }
  }

  public void DrawSpecificBidStateImage(eBidStatus bidStatus, int bidIndex)
  {
    this.currentRow = this.rowPanel.transform.Find("TransferBidRow" + bidIndex.ToString());
    this.DrawBidState(bidStatus);
  }

  public void DrawBidStateImages(TransferBid winningBid)
  {
    List<AuctionBid> bids = TransfersController.instance.PlayerAuction.Bids;
    for (int index = 0; index < bids.Count; ++index)
    {
      this.currentRow = this.rowPanel.transform.Find("TransferBidRow" + index.ToString());
      this.currentRow.Find("Cell3").gameObject.SetActive(true);
      Image component = this.currentRow.Find("Cell3/Image/Image").GetComponent<Image>();
      if ((int) bids[index].ClubBidFromId == (int) winningBid.ClubBidFromId)
      {
        component.sprite = this.AcceptedSprite;
        this.currentRow.GetComponent<Animation>().Play("BidAccepted");
      }
      else
      {
        this.currentRow.GetComponent<Animation>().Play("BidRejected");
        component.sprite = this.RejectedSprite;
      }
    }
  }

  public void SetupBidRowButtons()
  {
    List<AuctionBid> bidList = TransfersController.instance.PlayerAuction.Bids;
    for (int index1 = 0; index1 < bidList.Count; ++index1)
    {
      if (index1 < this.rowPanel.childCount - 1)
      {
        Transform row = this.rowPanel.Find("TransferBidRow" + index1.ToString());
        if (!bidList[index1].IsCancelled)
        {
          Button acceptButton = row.Find("Cell4/Image/Button_Primary").GetComponent<Button>();
          acceptButton.onClick.RemoveAllListeners();
          int index = index1;
          acceptButton.onClick.AddListener((UnityAction) (() =>
          {
            this.LiveBidsModal.GetComponent<LiveBidsReceivedController>().AcceptBid(bidList[index]);
            this.currentRow = row;
            acceptButton.interactable = false;
          }));
        }
      }
    }
  }

  public void SetupReceivedBidButtons() => this.SetupDemandMoreButton();

  private void SetupDemandMoreButton()
  {
    this.demandMoreButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("request-improved-bids");
    this.demandMoreButton.onClick.RemoveAllListeners();
    this.demandMoreButton.onClick.AddListener(new UnityAction(this.LiveBidsModal.GetComponent<LiveBidsReceivedController>().DemandMoreMoney));
  }

  public void ToggleAllReceviedBidsButtons(bool enabled) => this.ToggleDemandMoreButton(enabled);

  public void ToggleDemandMoreButton(bool enabled) => this.demandMoreButton.interactable = enabled;

  public void UpdateBidState(eBidStatus bidState) => this.DrawBidState(bidState);

  public void DisplayUserInfoText(string userInfoString)
  {
    this.userActionText.text = userInfoString;
  }

  public void ChangeInforTextPanelColour(bool bidTooLow = false)
  {
    if (bidTooLow)
      this.transform.Find("InformationPanel").GetComponent<Image>().color = Helpers.HexToColour("B30008");
    else
      this.transform.Find("InformationPanel").GetComponent<Image>().color = Helpers.HexToColour("303642");
  }
}
