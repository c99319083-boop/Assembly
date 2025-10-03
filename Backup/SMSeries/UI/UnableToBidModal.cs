// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.UnableToBidModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI;

public class UnableToBidModal : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private PurchaseButton buyNowButton;
  private PlayerData playerData;

  public void Populate(PlayerData data)
  {
    this.playerData = data;
    this.description.SetText(this.GetRejectionText());
    this.playerCard.Populate(this.playerData);
    this.buyNowButton.onClick.AddListener(new UnityAction(this.BuyNow));
    this.buyNowButton.Populate(string.Format("{0:#,###0}", (object) Player.GetCreditPlayerValue(this.playerData.ValueForShop)));
  }

  private string GetRejectionText()
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Player name",
        this.playerData.Surname
      },
      {
        "Parent Club Name",
        Club.GetName(this.playerData.ClubId)
      }
    };
    string rejectionText;
    switch (this.playerData.CanMakeTransferBidFor)
    {
      case CanTransferBid.RetiringSoon:
        rejectionText = Translation.TemplateReplace(Translation.GetText("player-retire-end-season"), replacements);
        break;
      case CanTransferBid.TransferBanned:
        rejectionText = Translation.TemplateReplace(Translation.GetText("transfer-banned-buy-now-option"), replacements);
        break;
      case CanTransferBid.CantSpare:
        rejectionText = Translation.TemplateReplace(Translation.GetText("cannot-spare-player-buy-now-option"), replacements);
        break;
      case CanTransferBid.TooImportant:
        rejectionText = Translation.TemplateReplace(Translation.GetText("player-too-important-buy-now-option"), replacements);
        break;
      default:
        rejectionText = "";
        break;
    }
    return rejectionText;
  }

  private void BuyNow()
  {
    int creditPlayerValue = Player.GetCreditPlayerValue(this.playerData.ValueForShop);
    if (CustomerDataController.Instance.HasEnoughCredits(creditPlayerValue))
    {
      SpotlightController.Instance.SignPlayer(this.playerData, SpotlightController.PlayerSignType.Gold);
      ModalController.Instance().CloseModal();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, creditPlayerValue);
  }
}
