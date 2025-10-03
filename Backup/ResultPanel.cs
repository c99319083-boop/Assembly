// Decompiled with JetBrains decompiler
// Type: ResultPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ResultPanel : MonoBehaviour
{
  [SerializeField]
  private Transform transferBidPanel;
  [SerializeField]
  private Sprite CloseButtonSprite;
  [SerializeField]
  private Sprite NegotiateButtonSprite;
  [SerializeField]
  private TextMeshProUGUI resultText;
  [SerializeField]
  private Button resultButton;
  private PlayerData playerData;
  private TransferBid winningBid;

  public void SetupPanel(PlayerData data, TransferBid bid)
  {
    this.playerData = data;
    this.winningBid = bid;
    this.transferBidPanel.gameObject.SetActive(false);
    this.gameObject.SetActive(true);
    this.transform.Find("ImageSuccess").gameObject.SetActive(bid.IsManagedClubBidFrom);
    this.transform.Find("ImageFail").gameObject.SetActive(!bid.IsManagedClubBidFrom);
    if (bid.IsManagedClubBidFrom)
      this.SetupUserWonContent();
    else
      this.SetupUserLostContent();
  }

  private void SetupUserWonContent()
  {
    this.resultText.text = Translation.TemplateReplace(Translation.GetText("transfer-outgoing-accepted1"), new Dictionary<string, string>()
    {
      {
        "Parent Club Name",
        this.winningBid.ClubBidToName
      }
    });
    this.resultButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("negotiate-contract");
    this.resultButton.GetComponent<Image>().sprite = this.NegotiateButtonSprite;
    this.resultButton.onClick.RemoveAllListeners();
    this.resultButton.onClick.AddListener((UnityAction) (() =>
    {
      ModalController.Instance().CloseModal();
      PlayerProfileHelpers.OfferContract(this.playerData);
    }));
  }

  private void SetupUserLostContent()
  {
    if (this.winningBid.HasClubOfferBeenAccepted)
      this.resultText.text = Translation.TemplateReplace(Translation.GetText("transfer-outgoing-failed3"), new Dictionary<string, string>()
      {
        {
          "Parent Club Name",
          this.winningBid.ClubBidToName
        },
        {
          "Winning Club Name",
          this.winningBid.ClubBidFromName
        }
      });
    else
      this.resultText.text = Translation.GetText("all-bids-too-low");
    this.transform.Find("ImageSuccess").gameObject.SetActive(false);
    this.transform.Find("ImageFail").gameObject.SetActive(true);
    this.SetupCloseButton();
  }

  public void SetupWithdrawnPanel()
  {
    this.transferBidPanel.gameObject.SetActive(false);
    this.gameObject.SetActive(true);
    this.resultText.text = Translation.GetText("live-bids-user-withdrawn");
    this.SetupCloseButton();
  }

  public void SetupAllBidsTooLow()
  {
    this.transferBidPanel.gameObject.SetActive(false);
    this.gameObject.SetActive(true);
    this.resultText.text = Translation.GetText("all-bids-too-low");
    this.transform.Find("ImageSuccess").gameObject.SetActive(false);
    this.transform.Find("ImageFail").gameObject.SetActive(true);
    this.SetupCloseButton();
  }

  public void UpdateWithdrawnPanel(TransferBid winningBid)
  {
    if ((Object) this.resultText == (Object) null)
      this.SetupWithdrawnPanel();
    this.resultText.text = Translation.TemplateReplace(Translation.GetText("user-withdrawn-auction-end"), new Dictionary<string, string>()
    {
      {
        "Parent Club Name",
        winningBid.ClubBidToName
      },
      {
        "Winning Club Name",
        winningBid.ClubBidFromName
      },
      {
        "Value",
        MonetaryHelpers.GetLongValueText((double) winningBid.Amount)
      }
    });
  }

  private void SetupCloseButton()
  {
    this.resultButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("Close");
    this.resultButton.GetComponent<Image>().sprite = this.CloseButtonSprite;
    this.resultButton.onClick.RemoveAllListeners();
    this.resultButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }
}
