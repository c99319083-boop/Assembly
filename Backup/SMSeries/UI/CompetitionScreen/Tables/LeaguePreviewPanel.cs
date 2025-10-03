// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.LeaguePreviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class LeaguePreviewPanel : MonoBehaviour
{
  [SerializeField]
  private Image leagueImage;
  [SerializeField]
  private TMP_Text leagueName;
  [SerializeField]
  private GameObject headerRow;
  [SerializeField]
  private CompetitionTablesRow helperRow;
  [SerializeField]
  [Range(1f, 10f)]
  private int maxRowsForLeague = 5;

  public void Populate(Club club)
  {
    this.leagueName.SetText(LeagueData.GetName(club.LeagueID));
    ImageController.GetInstance().LoadImage((int) club.LeagueID, this.leagueImage, ImageType.League);
    ChosenLeague chosenLeague = ChosenLeague.GetOrCreateChosenLeague(club.LeagueID);
    List<int> neighbourPositions = chosenLeague.GetClubAndNeighbourPositions(club.ID, this.maxRowsForLeague);
    Transform parent = this.helperRow.transform.parent;
    int childCount = parent.childCount;
    parent.DisableAllChildren();
    this.headerRow.SetActive(true);
    for (int index = 0; index < neighbourPositions.Count; ++index)
    {
      CompetitionTablesRow competitionTablesRow = index >= childCount - 1 ? Object.Instantiate<CompetitionTablesRow>(this.helperRow, parent) : parent.GetChild(index + 1).GetComponent<CompetitionTablesRow>();
      competitionTablesRow.Populate(chosenLeague, neighbourPositions[index]);
      competitionTablesRow.gameObject.SetActive(true);
    }
  }

  public void Populate(PreSeasonCompetition preSeasonCompetition)
  {
    this.leagueName.SetText(preSeasonCompetition.competitionName);
    Helpers.LoadCompetitionImage(eCompetitionType.Friendly, CompetitionID.None, this.leagueImage);
    Transform parent = this.helperRow.transform.parent;
    int childCount = parent.childCount;
    int rowIndex = 0;
    parent.DisableAllChildren();
    this.headerRow.SetActive(true);
    foreach (KeyValuePair<short, int> keyValuePair in preSeasonCompetition.tournamentLeagueTable)
    {
      short key = keyValuePair.Key;
      int teamPoints = keyValuePair.Value;
      CompetitionTablesRow competitionTablesRow = rowIndex >= childCount - 1 ? Object.Instantiate<CompetitionTablesRow>(this.helperRow, parent) : parent.GetChild(rowIndex + 1).GetComponent<CompetitionTablesRow>();
      competitionTablesRow.PopulatePreSeason(key, teamPoints, rowIndex);
      competitionTablesRow.gameObject.SetActive(true);
      ++rowIndex;
    }
  }
}
