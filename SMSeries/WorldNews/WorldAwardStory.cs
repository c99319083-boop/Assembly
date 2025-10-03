// Decompiled with JetBrains decompiler
// Type: SMSeries.WorldNews.WorldAwardStory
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

public class WorldAwardStory : MonoBehaviour
{
  private Message message;
  private Image leftImage;
  private Image rightImage;
  private Button button;

  public void Draw(Message message)
  {
    this.message = message;
    this.leftImage = this.transform.Find("LeftContainer/TrophyImage/TeamImage").GetComponent<Image>();
    this.rightImage = this.transform.Find("LeftContainer/TrophyImage/Trophy").GetComponent<Image>();
    this.button = this.transform.Find("Compinfo/ViewButton").GetComponent<Button>();
    this.transform.Find("Headline/Text").GetComponent<TextMeshProUGUI>().text = message.title.ToUpper();
    this.transform.Find("Headline/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(message.Date);
    this.transform.Find("Compinfo/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = message.Text;
    this.PopulateImages();
    this.SetButton();
  }

  private void PopulateImages()
  {
    switch (this.message.TemplateID)
    {
      case MessageId.League_Player_Month:
      case MessageId.League_Player_Year:
      case MessageId.League_Young_Player_Year:
        ImageController.GetInstance().LoadImage((int) this.message.Club.LeagueID, this.leftImage, ImageType.League);
        this.rightImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Player);
        break;
      case MessageId.League_Team_Month:
        ImageController.GetInstance().LoadGenericImage("icon_squad", this.leftImage, ImageType.Generic);
        ImageController.GetInstance().LoadImage((int) this.message.Club.LeagueID, this.rightImage, ImageType.League);
        break;
      case MessageId.League_Team_Year:
        ImageController.GetInstance().LoadGenericImage("icon_squad", this.leftImage, ImageType.Generic);
        ImageController.GetInstance().LoadImage((int) this.message.Club.LeagueID, this.rightImage, ImageType.League);
        break;
      case MessageId.World_Player_Year:
      case MessageId.World_Goalkeeper_Year:
        ImageController.GetInstance().LoadGenericImage("world", this.leftImage, ImageType.Generic);
        this.rightImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Player);
        break;
      case MessageId.Goal50:
        ImageController.GetInstance().LoadGenericImage("goal-logo-elmwood-01", this.leftImage, ImageType.Generic);
        this.rightImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Player);
        break;
      case MessageId.NxGn_Best_U19:
        ImageController.GetInstance().LoadGenericImage("goal-logo-elmwood-01", this.leftImage, ImageType.Generic);
        this.rightImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Player);
        break;
    }
  }

  private void SetButton()
  {
    this.button.onClick.RemoveAllListeners();
    if (this.message.ButtonTypes.Count < 1)
    {
      Debug.LogError((object) ("Message is expected a button, but doesn't have one - " + this.message.TemplateID.ToString()));
    }
    else
    {
      this.button.transform.Find("Container/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText(this.message.ButtonTypes[0].TextKey);
      switch (this.message.ButtonTypes[0].Type)
      {
        case MessageButtonType.Show_Award_Nominations:
          List<int> nominations = new List<int>()
          {
            this.message.Players[0].PlayerId,
            this.message.Players[1].PlayerId,
            this.message.Players[2].PlayerId
          };
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowAwardNominationsModal(this.message.Club.AwardType, nominations, nominations[0])));
          break;
        case MessageButtonType.Goal_Top_50:
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTop50Modal(AwardType.Goal50)));
          break;
        case MessageButtonType.NxtGn_Top_50:
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTop50Modal(AwardType.NxGnU19)));
          break;
        case MessageButtonType.Team_Of_The_Month:
          int month = this.message.Date.Month - 1;
          if (month < 1)
            month = 12;
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamOfMonth(month, this.message.Club.LeagueID, this.message.Club.SeasonID)));
          break;
        case MessageButtonType.Team_Of_The_Year:
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowTeamOfYear(this.message.Club.LeagueID)));
          break;
        case MessageButtonType.Continental_Team_Of_The_Year:
          this.button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowContinentalTeamOfYear(this.message.Club.CompetitionID)));
          break;
      }
    }
  }
}
