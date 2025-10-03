// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.ReportsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class ReportsScreen : MonoBehaviour
{
  [SerializeField]
  private GameMode gameMode;
  [SerializeField]
  private List<ReportsSubScreen> screens;

  private void OnEnable() => this.Populate();

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(52);

  private void Populate()
  {
    SquadReportData squadReportData = this.gameMode == GameMode.Club ? Game.CurrentUserClubData.SquadReportData : Game.CurrentUserInternationalTeam.SquadReportData;
    for (int index = 0; index < this.screens.Count; ++index)
      this.screens[index].CacheReport(squadReportData);
  }
}
