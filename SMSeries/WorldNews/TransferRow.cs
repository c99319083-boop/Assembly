// Decompiled with JetBrains decompiler
// Type: SMSeries.WorldNews.TransferRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.WorldNews;

public class TransferRow : MonoBehaviour
{
  private Transfer transfer;
  private PlayerData playerData;

  public void Draw(Transfer transfer)
  {
    this.transfer = transfer;
    this.playerData = Game.playerData(transfer.PlayerId);
    this.PopulatePlayerDetails();
    this.PopulateClubFromDetails();
    this.PopulateClubToDetails();
    this.PopulateTransferDetails();
    this.PopulateTransferOnClick();
  }

  private void PopulatePlayerDetails()
  {
    this.transform.Find("Playername").GetComponent<TextMeshProUGUI>().text = this.playerData.ShortName;
    this.transform.Find("Country").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(this.playerData.CountryData().Code);
    this.PopulatePositionAndRating();
  }

  private void PopulatePositionAndRating()
  {
    this.transform.Find("POSImage").GetComponent<Image>().color = Helpers.GetPositionColour(this.playerData.PreferredPosition);
    this.transform.Find("PlayerPos").GetComponent<TextMeshProUGUI>().text = Helpers.GetPlayerPositionString(this.playerData.PreferredPosition);
    this.transform.Find("PlayerPos").GetComponent<TextMeshProUGUI>().color = Helpers.GetPositionColour(this.playerData.Position);
    Helpers.SetPlayerRatingAndColour(this.transform.Find("Rating/RatingHexagon").gameObject, (float) this.playerData.DisplayRating);
  }

  private void PopulateClubFromDetails()
  {
    Image component = this.transform.Find("ClubToBadge").GetComponent<Image>();
    ImageController.GetInstance().LoadImage((int) this.transfer.ClubBidFromId, component, ImageType.Club);
    this.transform.Find("ClubToName").GetComponent<TextMeshProUGUI>().text = Club.GetName(this.transfer.ClubBidFromId);
  }

  private void PopulateClubToDetails()
  {
    Image component = this.transform.Find("ClubFromBadge").GetComponent<Image>();
    ImageController.GetInstance().LoadImage((int) this.transfer.ClubBidToId, component, ImageType.Club);
    this.transform.Find("ClubFromName").GetComponent<TextMeshProUGUI>().text = Club.GetName(this.transfer.ClubBidToId);
  }

  private void PopulateTransferDetails()
  {
    this.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetTransferText(this.transfer);
    this.transform.Find("Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(this.transfer.Date);
  }

  private void PopulateTransferOnClick()
  {
    Button component = this.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileModal(this.transfer.PlayerId)));
  }
}
