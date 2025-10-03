// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LoanReportModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class LoanReportModal : MonoBehaviour
{
  [SerializeField]
  private LoanReportRow helperRow;
  [SerializeField]
  private GameObject noData;
  private int currentSeason;
  private List<PlayerSeasonStats> seasonStats = new List<PlayerSeasonStats>();

  private void Start()
  {
    global::UI.GetInstance().ShowGenericLoading();
    this.currentSeason = Game.instance.g_season.seasonIdStringManager.FindID(Game.instance.g_season.SeasonID);
    List<LoanReport> loanReports = Game.instance.g_trainingManager.LoanReports;
    this.CheckIncorrectReports(loanReports);
    this.FillStats(loanReports);
  }

  private void CheckIncorrectReports(List<LoanReport> reports)
  {
    List<LoanReport> loanReportList = new List<LoanReport>();
    foreach (LoanReport report in reports)
    {
      if (!this.IsPlayerValid(report.PlayerID))
        loanReportList.Add(report);
    }
    foreach (LoanReport loanReport in loanReportList)
      reports.Remove(loanReport);
  }

  private bool IsPlayerValid(int playerID)
  {
    PlayerData playerData = Game.playerData(playerID);
    return playerData.HasClub && (int) playerData.ClubIDLoanParent == (int) Game.instance.CurrentManagedClubId;
  }

  private async void FillStats(List<LoanReport> reports)
  {
    for (int i = 0; i < reports.Count; ++i)
    {
      List<PlayerSeasonStats> playerSeasonStatsList = this.seasonStats;
      playerSeasonStatsList.Add(await this.GetPlayerStats(Game.playerData(reports[i].PlayerID)));
      playerSeasonStatsList = (List<PlayerSeasonStats>) null;
    }
    for (int index = 0; index < reports.Count; ++index)
      UnityEngine.Object.Instantiate<LoanReportRow>(this.helperRow, this.helperRow.transform.parent).Populate(reports[index], this.seasonStats[index]);
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(reports.Count <= 0);
    global::UI.GetInstance().HideGenericLoading();
  }

  private async Task<PlayerSeasonStats> GetPlayerStats(PlayerData playerData)
  {
    return await Task.Run<PlayerSeasonStats>((Func<PlayerSeasonStats>) (() => new PlayerSeasonStats(playerData, this.currentSeason)));
  }
}
