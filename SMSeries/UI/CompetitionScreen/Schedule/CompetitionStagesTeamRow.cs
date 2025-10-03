// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionStagesTeamRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionStagesTeamRow : MonoBehaviour
{
  [SerializeField]
  private Image colourIndicatorImage;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamNameText;

  public void Populate(short clubID, Color colour)
  {
    this.teamNameText.SetText(Club.GetName(clubID, nonPlayerRelated: true));
    this.colourIndicatorImage.color = colour;
    ImageController.GetInstance().LoadImage((int) clubID, this.teamImage, ImageType.Club);
    this.gameObject.SetActive(true);
  }

  public void PopulateInternationalRow(short teamID, Color colour)
  {
    InternationalTeam internationalTeam = Game.instance.g_InternationalTeam[(CountryAssociationID) teamID];
    this.teamNameText.SetText(internationalTeam.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
    this.colourIndicatorImage.color = colour;
    this.gameObject.SetActive(true);
  }
}
