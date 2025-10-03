// Decompiled with JetBrains decompiler
// Type: SMSeries.WorldNews.WorldTransferStory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.WorldNews;

public class WorldTransferStory : MonoBehaviour
{
  [SerializeField]
  private Color highlightColor;
  private Message message;
  private int playerID;
  private short clubIDTo = -1;
  private short clubIDFrom = -1;
  private short clubImageIDTo = -1;
  private short clubImageIDFrom = -1;
  private Transform teamImage1;
  private Transform teamImage2;

  public void Draw(Message message)
  {
    this.message = message;
    this.playerID = message.Player.PlayerId;
    this.teamImage1 = this.transform.Find("LeftContainer/TeamImage");
    this.teamImage2 = this.transform.Find("LeftContainer/TeamImage2");
    this.teamImage2.Find("Arrow").gameObject.SetActive(false);
    this.teamImage2.Find("QuestionMark").gameObject.SetActive(false);
    this.teamImage2.Find("eliminatedcross").gameObject.SetActive(false);
    if (message.TemplateID == MessageId.Transfer_Contract_Accepted || message.TemplateID == MessageId.Unmanaged_Transfer_Completed)
      this.TransferBidAccepted();
    else if (message.TemplateID == MessageId.Transfer_Bid_Sent || message.TemplateID == MessageId.Unmanaged_Transfer_Bid_Placed)
      this.TransferBidSent();
    else if (message.TemplateID == MessageId.Transfer_Bid_Rejected || message.TemplateID == MessageId.Unmanaged_Transfer_Bid_Rejected)
      this.TransferBidRejected();
    else if (message.TemplateID == MessageId.Free_Agent_Transfer_Bid)
      this.FreeAgentTransferBid();
    else if (message.Player.MessageTransfer != null)
    {
      this.clubIDTo = message.Player.MessageTransfer.ClubBidToId;
      this.clubIDFrom = message.Player.MessageTransfer.ClubBidFromId;
      this.clubImageIDTo = this.clubIDTo;
      this.clubImageIDFrom = this.clubIDFrom;
    }
    this.PopulateHeader();
    this.PopulateMessageContent();
    if (this.playerID > -1)
    {
      this.PopulateTrophyButton();
      if (this.clubIDTo <= (short) -1 && this.clubIDFrom <= (short) -1)
        this.clubIDTo = Game.playerData(this.playerID).ClubId;
    }
    this.PopulateClubImage((int) this.clubImageIDTo, this.teamImage1);
    this.PopulateClubImage((int) this.clubImageIDFrom, this.teamImage2);
  }

  private void TransferBidAccepted()
  {
    this.clubIDTo = this.message.Player.ClubID2;
    this.clubIDFrom = this.message.Player.ClubID;
    this.clubImageIDTo = this.clubIDFrom;
    this.clubImageIDFrom = this.clubIDTo;
    this.teamImage2.Find("Arrow").gameObject.SetActive(true);
  }

  private void TransferBidSent()
  {
    this.clubIDTo = this.message.Player.ClubID;
    this.clubIDFrom = this.message.Player.ClubID2;
    this.clubImageIDTo = this.clubIDFrom;
    this.clubImageIDFrom = this.clubIDTo;
    this.teamImage2.Find("QuestionMark").gameObject.SetActive(true);
  }

  private void TransferBidRejected()
  {
    this.clubIDTo = this.message.Player.ClubID;
    this.clubIDFrom = this.message.Player.ClubID2;
    this.clubImageIDTo = this.clubIDTo;
    this.clubImageIDFrom = this.clubIDFrom;
    this.teamImage2.Find("eliminatedcross").gameObject.SetActive(true);
  }

  private void FreeAgentTransferBid()
  {
    this.clubIDTo = this.message.Player.ClubID;
    this.clubImageIDTo = this.clubIDTo;
    this.teamImage2.gameObject.SetActive(false);
  }

  private void PopulateHeader()
  {
    this.transform.Find("Headline/Text").GetComponent<TextMeshProUGUI>().text = this.message.title.ToUpper();
    this.transform.Find("Headline/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(this.message.Date);
  }

  private void PopulateMessageContent()
  {
    PlayerData playerData = Game.playerData(this.message.Player.PlayerId);
    Club club1 = (Club) null;
    if (this.clubIDTo != (short) -1)
      club1 = Game.clubData(this.clubIDTo);
    Club club2 = (Club) null;
    if (this.clubIDFrom != (short) -1)
      club2 = Game.clubData(this.clubIDFrom);
    int ID = club1 != null ? (int) club1.StadiumDataId : (int) short.MinValue;
    double num = (double) this.message.Player.Value;
    string name = this.clubIDTo > (short) 0 ? Game.clubData(this.clubIDTo).Name : "";
    bool? nullable = this.message.Player.MessageTransfer != null ? this.message.Player.MessageTransfer?.IsUndisclosed : new bool?(false);
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Player Name",
        $"<color=#{this.highlightColor.ToHex()}>{playerData.Name}</color>"
      },
      {
        "Position",
        Helpers.GetPlayerDescriptionString((int) playerData.GetDescription())
      },
      {
        "Club To Name",
        $"<color=#{this.highlightColor.ToHex()}>{club1?.Name}</color>"
      },
      {
        "Club From Name",
        $"<color=#{this.highlightColor.ToHex()}>{club2?.Name}</color>"
      },
      {
        "Amount",
        nullable.Value ? Translation.GetText("abbr-undisclosed") : MonetaryHelpers.GetValueText(num)
      },
      {
        "Injury",
        playerData.InjuryName ?? "INJURY"
      },
      {
        "Stadium Name",
        StadiumData.GetName(ID) ?? "STADIUM NAME"
      },
      {
        "Nationality",
        playerData.CountryData().Nationality
      },
      {
        "Club Name",
        name
      }
    };
    this.message.Text = Translation.TemplateReplace(this.message.Text, replacements);
    this.transform.Find("Compinfo/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(this.message.Text, replacements);
  }

  private void PopulateTrophyButton()
  {
    Button component = this.transform.Find("LeftContainer/TrophyImage/Trophy").GetComponent<Button>();
    ImageController.GetInstance().LoadImage(this.playerID, component.GetComponent<Image>(), ImageType.Player);
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileModal(this.playerID)));
  }

  private void PopulateClubImage(int clubID, Transform clubImage)
  {
    clubImage.GetComponent<Button>().onClick.RemoveAllListeners();
    clubImage.gameObject.SetActive(clubID > -1);
    if (clubID <= -1)
      return;
    ImageController.GetInstance().LoadImage(clubID, clubImage.GetComponent<Image>(), ImageType.Club);
    if (clubID == (int) Game.GetCurrentUserClubID())
      return;
    clubImage.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowOppositionClubModal(clubID)));
  }
}
