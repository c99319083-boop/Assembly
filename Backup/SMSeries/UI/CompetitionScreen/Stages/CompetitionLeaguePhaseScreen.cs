// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionLeaguePhaseScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Tables;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class CompetitionLeaguePhaseScreen : CompetitionStagesSubScreen
{
  [SerializeField]
  private GameObject headerRow;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;

  public override void Populate(Competition competition)
  {
    this.gameObject.SetActive(true);
    List<TeamStatistic> teamsOrderedByRank = competition.LeaguePhase.GetTeamsOrderedByRank();
    bool flag = teamsOrderedByRank.Count > 0;
    this.parent = this.helperRow.transform.parent;
    this.parent.DisableAllChildren();
    this.noDataRow.SetActive(!flag);
    this.headerRow.SetActive(flag);
    for (int rowIndex = 0; rowIndex < teamsOrderedByRank.Count; ++rowIndex)
      this.DrawTableRow(teamsOrderedByRank, rowIndex);
  }

  private void DrawTableRow(List<TeamStatistic> statistics, int rowIndex)
  {
    Transform transform = this.parent.Find(rowIndex.ToString());
    if ((Object) transform == (Object) null)
    {
      transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
      transform.name = rowIndex.ToString();
    }
    transform.GetComponent<CompetitionTablesRow>().Populate(statistics, rowIndex);
    transform.gameObject.SetActive(true);
  }
}
