// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.OverviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class OverviewScreen : MonoBehaviour
{
  [SerializeField]
  private GameMode gameMode;
  [SerializeField]
  private List<PlayerCard> topPlayers = new List<PlayerCard>();
  [SerializeField]
  private CoachReportPanel coachReportPanel;
  [SerializeField]
  private TeamSummaryPanel teamSummaryPanel;
  private SquadReportData squadReportData;

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    this.squadReportData = this.gameMode == GameMode.Club ? Game.CurrentUserClubData.SquadReportData : Game.CurrentUserInternationalTeam.SquadReportData;
    this.PopulateTopPlayers(this.squadReportData.GetTopRatedPlayers(this.topPlayers.Count, this.gameMode == GameMode.International));
    this.coachReportPanel.Populate(this.squadReportData.CoachReportData);
    if (this.gameMode == GameMode.Club)
      this.teamSummaryPanel.Populate(Game.CurrentUserClubData);
    else
      this.teamSummaryPanel.Populate(Game.CurrentUserInternationalTeam);
  }

  private void PopulateTopPlayers(List<PlayerData> topRatedPlayers)
  {
    for (int index = 0; index < this.topPlayers.Count; ++index)
    {
      PlayerCard topPlayer = this.topPlayers[index];
      bool flag = index < topRatedPlayers.Count;
      topPlayer.gameObject.SetActive(flag);
      if (flag)
        topPlayer.Populate(topRatedPlayers[index]);
    }
  }
}
