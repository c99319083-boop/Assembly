// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.SuspensionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class SuspensionsScreen : ReportsSubScreen
{
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private eCompetitionType nextFixCompType;
  private CompetitionID nextFixCompID;

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    this.GetNextFixtureInfo();
    this.PopulatePlayers(this.squadReportData.SuspendedPlayers);
  }

  private void GetNextFixtureInfo()
  {
    this.nextFixCompType = eCompetitionType.None;
    this.nextFixCompID = CompetitionID.None;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.GetCurrentUserClubID());
    if (nextFixtureForTeam == null)
      return;
    this.nextFixCompType = nextFixtureForTeam.fixture.competitiontype;
    this.nextFixCompID = nextFixtureForTeam.fixture.CompetitionID;
  }

  private void PopulatePlayers(List<PlayerData> players)
  {
    this.helperRow.transform.parent.DisableAllChildren();
    bool flag = players.Count > 0;
    if (flag)
      this.StartCoroutine(Helpers.ExecuteWithInterval<PlayerData>(players, new Action<PlayerData>(this.DrawPlayerRow), this.rowDisplayInterval));
    this.noDataRow.SetActive(!flag);
    this.helperRow.SetActive(false);
  }

  private void DrawPlayerRow(PlayerData playerData)
  {
    Transform parent = this.helperRow.transform.parent;
    Transform transform = parent.Find(playerData.Id.ToString());
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      transform = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, parent).transform;
    transform.GetComponent<SuspensionPlayerRow>().Populate(playerData, this.nextFixCompType, this.nextFixCompID);
  }
}
