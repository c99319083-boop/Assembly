// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferLoggingTableManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable enable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferLoggingTableManager
{
  internal 
  #nullable disable
  FailedTransferBidHistoryLogTbl FailedTransferBidHistoryLogTbl { get; set; }

  internal BigPlayerTransferBidHistoryLogTbl BigPlayerTransferBidHistoryLogTbl { get; set; }

  internal TransferHistoryLogTbl TransferHistoryLogTbl { get; set; }

  internal TransferBidManagerTbl transferBidManagerTbl { get; set; }

  internal TransferWindowLogTbl transferWindowLogTbl { get; set; }

  internal TransferWeeklyActivityLogTbl transferWeeklyActivityLogTbl { get; set; }

  internal TransferTransactionLogTbl transferTransactionLogTbl { get; set; }

  internal TransferClubInTransactionPeriodTbl TransferClubInTransactionPeriodTbl { get; set; }

  internal TransferClubOutTransactionPeriodTbl TransferClubOutTransactionPeriodTbl { get; set; }

  internal TransferTargetTbl TransferTargetTbl { get; set; }

  internal TransferTotalClubTbl TransferTotalClubTbl { get; set; }

  internal TransferTotalLeagueTbl TransferTotalLeagueTbl { get; set; }

  internal TransferTotalTransferTierTbl TransferTotalTransferTierTbl { get; set; }

  internal 
  #nullable enable
  LoanListLogTbl? loanListLogTbl { get; set; }

  internal LoanListSeasonEndLogTbl? loanListSeasonEndLogTbl { get; set; }

  internal LoanHistoryLogTbl? loanHistoryLogTbl { get; set; }

  internal SquadAnalysisTbl? SquadAnalysisTbl { get; set; }

  internal TransferTargetRatingTbl? TransferTargetRatingTbl { get; set; }

  private 
  #nullable disable
  SQLiteConnection DbConnection { get; set; }

  [Conditional("LOG_TRANSFER")]
  internal void OpenTables(SQLiteConnection dbConnection)
  {
    this.DbConnection = dbConnection;
    this.transferBidManagerTbl = new TransferBidManagerTbl(dbConnection);
    this.transferWindowLogTbl = new TransferWindowLogTbl(dbConnection);
    this.transferWeeklyActivityLogTbl = new TransferWeeklyActivityLogTbl(dbConnection);
    this.transferTransactionLogTbl = new TransferTransactionLogTbl(dbConnection);
    this.TransferClubInTransactionPeriodTbl = new TransferClubInTransactionPeriodTbl(dbConnection);
    this.TransferClubOutTransactionPeriodTbl = new TransferClubOutTransactionPeriodTbl(dbConnection);
    this.TransferHistoryLogTbl = new TransferHistoryLogTbl(dbConnection);
    this.TransferTargetTbl = new TransferTargetTbl(dbConnection);
    this.BigPlayerTransferBidHistoryLogTbl = new BigPlayerTransferBidHistoryLogTbl(dbConnection);
    this.FailedTransferBidHistoryLogTbl = new FailedTransferBidHistoryLogTbl(dbConnection);
    this.loanHistoryLogTbl = new LoanHistoryLogTbl(dbConnection);
    this.loanListLogTbl = new LoanListLogTbl(dbConnection);
    this.loanListSeasonEndLogTbl = new LoanListSeasonEndLogTbl(dbConnection);
    this.SquadAnalysisTbl = new SquadAnalysisTbl(dbConnection);
    this.TransferTargetRatingTbl = new TransferTargetRatingTbl(dbConnection);
  }

  internal void OpenTotalsTables()
  {
    this.TransferTotalClubTbl = new TransferTotalClubTbl(this.DbConnection);
    this.TransferTotalLeagueTbl = new TransferTotalLeagueTbl(this.DbConnection);
    this.TransferTotalTransferTierTbl = new TransferTotalTransferTierTbl(this.DbConnection);
  }

  public void TransferClubTransactionPeriodAddItem(
    TransferTransactionsPeriod transactions,
    Club clubData)
  {
    this.TransferClubInTransactionPeriodTbl.AddItem(transactions.TransactionsIn, clubData);
    this.TransferClubOutTransactionPeriodTbl.AddItem(transactions.TransactionsOut, clubData);
  }

  [Conditional("LOG_TRANSFER")]
  public void EndSeason()
  {
    Team team = new Team();
    foreach (Club clubData in Game.instance.g_ClubData.Values)
    {
      if (clubData.squad.Count > 18 && team.PickBestTeamIgnoreAvailability(clubData))
      {
        team.BuildTeamPlayerDataList();
        FormationHelper formationHelper = team.FormationHelper;
      }
    }
    this.FailedTransferBidHistoryLogTbl.SeasonEnd();
  }

  public void AddTransferHistory(TransferPlayer transferPlayer)
  {
    this.TransferHistoryLogTbl.AddItem(transferPlayer);
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.TransferTotals.Transfers;
  }
}
