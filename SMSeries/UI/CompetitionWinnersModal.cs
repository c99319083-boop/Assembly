// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionWinnersModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class CompetitionWinnersModal : MonoBehaviour
{
  [SerializeField]
  private Button continueButton;
  [SerializeField]
  private Image teamImage;
  [Header("Competition")]
  [SerializeField]
  private TextMeshProUGUI competitionNameText;
  [SerializeField]
  private Image trophyImage;
  [SerializeField]
  private Sprite defaultTrophyImage;
  [Header("Reward")]
  [SerializeField]
  private TextMeshProUGUI cashReward;
  private int prizeMoney;

  private void Awake()
  {
    this.continueButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }

  public void Populate(
    eCompetitionType competitionType,
    int prizeMoney,
    CompetitionID competitionID = CompetitionID.None)
  {
    this.prizeMoney = prizeMoney;
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Cup Name",
        Helpers.GetCompetitionName(competitionType, competitionID)
      },
      {
        "Club Name",
        Game.CurrentUserClubData.Name
      },
      {
        "Amount",
        MonetaryHelpers.GetValueText((double) prizeMoney)
      }
    };
    this.competitionNameText.SetText(Translation.TemplateReplace(Translation.GetText("competition-winner-modal"), replacements));
    Sprite trophySprite = TrophyImageController.GetInstance().GetTrophySprite(competitionID, competitionType);
    this.trophyImage.sprite = (Object) trophySprite != (Object) null ? trophySprite : this.defaultTrophyImage;
    if (!Competition.IsCompetitionInternational(competitionID))
      this.PopulateContinentalCompetition(replacements);
    else
      this.PopulateInternationalCompetition();
    this.GetComponent<Animation>().PlayQueued("ShowTrophyWinner");
  }

  private void PopulateContinentalCompetition(Dictionary<string, string> replacements)
  {
    ImageController.GetInstance().LoadImage((int) Game.instance.CurrentManagedClubId, this.teamImage, ImageType.Club);
    this.cashReward.SetText(this.prizeMoney > 0 ? Translation.TemplateReplace(Translation.GetText("msg-cup-prizemoney"), replacements) : "");
  }

  private void PopulateInternationalCompetition()
  {
    ImageController.GetInstance().LoadInternationalTeamImage(Game.instance.CurrentManagedInternationalTeam, this.teamImage);
    this.cashReward.SetText("");
  }
}
