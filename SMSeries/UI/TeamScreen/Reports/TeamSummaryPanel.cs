// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.TeamSummaryPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class TeamSummaryPanel : MonoBehaviour
{
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private RatingIcon averageRating;
  [SerializeField]
  private TMP_Text averageAge;
  [SerializeField]
  private TMP_Text averageValue;
  [SerializeField]
  private TMP_Text totalValue;
  [SerializeField]
  private TMP_Text squadSize;

  public void Populate(Club club)
  {
    ImageController.GetInstance().LoadImage((int) club.ID, this.teamLogo, ImageType.Club);
    this.averageRating.Populate((float) club.Top15AverageDisplayRating());
    this.averageAge.SetText("{0}", (float) club.AverageAge);
    this.averageValue.SetText(MonetaryHelpers.GetValueText((double) club.AverageSquadValue));
    this.totalValue.SetText(MonetaryHelpers.GetValueText(club.SquadValue));
    this.squadSize.SetText("{0}", (float) club.SquadSize);
  }

  public void Populate(InternationalTeam internationalTeam)
  {
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamLogo);
    this.averageRating.Populate((float) internationalTeam.AverageRating);
    this.averageAge.SetText("{0}", (float) internationalTeam.AverageAge);
    this.averageValue.SetText(MonetaryHelpers.GetValueText((double) internationalTeam.AverageSquadValue));
    this.totalValue.SetText(MonetaryHelpers.GetValueText(internationalTeam.SquadValue));
    this.squadSize.SetText("{0}", (float) internationalTeam.SquadSize);
  }
}
