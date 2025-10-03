// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OppositionModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.International.Squad;
using SMSeries.UI.TeamScreen.LineUp;
using SMSeries.UI.TeamScreen.Squad;
using SMSeries.UI.TeamScreen.Stats;
using SMSeries.UI.TransfersScreen.Club;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class OppositionModal : MonoBehaviour
{
  [SerializeField]
  private TeamInfoPanel teamInfoPanel;
  [Header("Overview")]
  [SerializeField]
  private SquadOverviewPanel squadPanel;
  [SerializeField]
  private List<PlayerCard> topPlayers;
  [SerializeField]
  private StadiumOverviewPanel stadiumPanel;
  [Header("Tab Screens")]
  [SerializeField]
  private SquadScreen squadScreen;
  [SerializeField]
  private InternationalSquadScreen internationalSquadScreen;
  [SerializeField]
  private SMSeries.UI.ScheduleScreen.ScheduleScreen scheduleScreen;
  [SerializeField]
  private ClubTransfersScreen transfersScreen;
  [SerializeField]
  private LineUpScreen oppositionScreen;
  [SerializeField]
  private StatsScreen statsScreen;
  [Header("Tabs")]
  [SerializeField]
  private GameObject scheduleTab;

  public void Populate(global::Club club)
  {
    this.teamInfoPanel.Populate(club);
    this.squadPanel.Populate(club.ID, GameMode.Club, club.squad);
    this.stadiumPanel.Populate(StadiumData.GetStadium((int) club.StadiumDataId));
    this.PopulateTopPlayers(club.squad.SquadTopPlayers);
    this.squadScreen.CacheSquad(club.ID);
    this.PopulateClubSchedule(club);
    this.transfersScreen.Populate(club.ID);
    this.oppositionScreen.Populate(club.ID);
    this.statsScreen.Populate(club.ID);
  }

  private void PopulateClubSchedule(global::Club clubData)
  {
    bool flag = clubData.Schedule.Count > 0 && clubData.Association.GetTopDivision() != null;
    this.scheduleTab.SetActive(flag);
    if (!flag)
      return;
    this.scheduleScreen.Populate(clubData.ID);
  }

  public void Populate(InternationalTeam internationalTeam)
  {
    short associationId = (short) internationalTeam.AssociationID;
    this.teamInfoPanel.Populate(internationalTeam);
    this.squadPanel.Populate(associationId, GameMode.International, internationalTeam.Squad);
    this.stadiumPanel.Populate(StadiumData.GetStadium(internationalTeam.StadiumID));
    this.PopulateTopPlayers(internationalTeam.Squad.SquadTopPlayers);
    this.internationalSquadScreen.Populate(internationalTeam);
    this.scheduleTab.SetActive(true);
    this.scheduleScreen.Populate(associationId);
    this.oppositionScreen.Populate(associationId);
    this.statsScreen.Populate(associationId);
  }

  private void PopulateTopPlayers(SquadTopPlayers squadTopPlayers)
  {
    List<PlayerData> list = new List<PlayerData>();
    squadTopPlayers.GetPlayers(list, 3);
    for (int index = 0; index < this.topPlayers.Count; ++index)
    {
      PlayerCard topPlayer = this.topPlayers[index];
      if (index < list.Count)
        topPlayer.Populate(list[index]);
      topPlayer.gameObject.SetActive(index < list.Count);
    }
  }
}
