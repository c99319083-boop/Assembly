// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public abstract class CompetitionTablesRow : MonoBehaviour
{
  [SerializeField]
  public Image rowHighlightImage;
  [SerializeField]
  public Image positionHighlightImage;
  [SerializeField]
  public Image teamImage;
  [SerializeField]
  private TMP_Text positionText;
  [SerializeField]
  protected TMP_Text teamNameText;
  public short TeamID;
  private ChosenLeague chosenLeague;
  private LeagueData leagueDataToShow;

  public virtual void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    this.chosenLeague = chosenLeague;
    this.leagueDataToShow = Game.instance.g_LeagueData[this.chosenLeague.LeagueDataID];
    this.TeamID = chosenLeague.LeagueTable.LeagueTableItems[rowIndex].ClubId;
    this.SetPositionColour(rowIndex);
    this.DrawBasicComponents(rowIndex);
  }

  public virtual void PopulatePreSeason(short teamId, int teamPoints, int rowIndex)
  {
    this.TeamID = teamId;
    this.teamNameText.SetText(Club.GetShortName(teamId));
    ImageController.GetInstance().LoadImage((int) teamId, this.teamImage, ImageType.Club);
    this.rowHighlightImage.gameObject.SetActive(this.HighlightRowRequired());
    this.positionText.SetText("{0}", (float) (rowIndex + 1));
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickCompetitionTablesRow));
    this.gameObject.SetActive(true);
  }

  public virtual void Populate(List<TeamStatistic> statistics, int rowIndex)
  {
    this.TeamID = statistics[rowIndex].TeamID;
    this.SetPositionColour(rowIndex);
    this.DrawBasicComponents(rowIndex);
  }

  public virtual void Populate(CupGroup group, int rowIndex, int groupIndex)
  {
    this.TeamID = group.TeamIDs[groupIndex];
    this.SetPositionColour(rowIndex);
    this.DrawBasicComponents(rowIndex);
  }

  public virtual void PopulateInternational(CupGroup group, int rowIndex, int groupIndex)
  {
    this.TeamID = group.TeamIDs[groupIndex];
    this.SetPositionColour(rowIndex);
    this.DrawBasicInternationalComponents(rowIndex);
  }

  private void DrawBasicComponents(int rowIndex)
  {
    this.rowHighlightImage.gameObject.SetActive(this.HighlightRowRequired());
    this.positionText.SetText("{0}", (float) (rowIndex + 1));
    this.teamNameText.SetText(Game.clubData(this.TeamID).Name);
    ImageController.GetInstance().LoadImage((int) this.TeamID, this.teamImage, ImageType.Club);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickCompetitionTablesRow));
    this.gameObject.SetActive(true);
  }

  private void DrawBasicInternationalComponents(int rowIndex)
  {
    this.positionText.SetText("{0}", (float) (rowIndex + 1));
    InternationalTeam internationalTeam = Game.instance.g_InternationalTeam[(CountryAssociationID) this.TeamID];
    this.teamNameText.SetText(internationalTeam.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
    this.gameObject.SetActive(true);
  }

  public virtual void SetPositionColour(int rowIndex)
  {
    ++rowIndex;
    int numPromoted = (int) this.leagueDataToShow.NumPromoted;
    int numPlayoffPromoted = (int) this.leagueDataToShow.NumPlayoffPromoted;
    int numRelegated = (int) this.leagueDataToShow.NumRelegated;
    bool flag = numPlayoffPromoted != 0;
    this.positionHighlightImage.gameObject.SetActive(false);
    if (this.leagueDataToShow.ContinentalPlacesForLeague >= rowIndex)
      this.SetPositionHighlightImage("74c500");
    if (rowIndex <= numPromoted && !flag)
      this.SetPositionHighlightImage("74c500");
    else if (flag)
    {
      if (rowIndex <= numPromoted - 1 + numPlayoffPromoted)
        this.SetPositionHighlightImage("0085F7");
      if (rowIndex <= numPromoted - 1)
        this.SetPositionHighlightImage("74c500");
    }
    if (rowIndex == 1)
      this.SetPositionHighlightImage("EFAD41");
    if ((int) this.chosenLeague.NumClubs - rowIndex >= numRelegated)
      return;
    this.SetPositionHighlightImage("b24026");
  }

  private void SetPositionHighlightImage(string colourCode)
  {
    this.positionHighlightImage.gameObject.SetActive(true);
    this.positionHighlightImage.GetComponent<Image>().color = Helpers.HexToColour(colourCode);
  }

  public virtual bool HighlightRowRequired()
  {
    return (int) this.TeamID == (int) Game.GetCurrentUserClubID();
  }

  private void OnClickCompetitionTablesRow()
  {
    ModalController.Instance().ShowOppositionClubModal((int) this.TeamID);
  }
}
