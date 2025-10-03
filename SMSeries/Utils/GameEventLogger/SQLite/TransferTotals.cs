// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTotals
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTotals
{
  internal static void Process()
  {
    TransferLoggingTableManager loggingTableManager = SqlGameEventLoggerBackEnd.Instance.LogService.TransferLoggingTableManager;
    PlayerSqlLogging playerSqlLogging = SqlGameEventLoggerBackEnd.Instance.LogService.PlayerSqlLogging;
    loggingTableManager.OpenTotalsTables();
    TransferHistoryLogTbl transferHistoryLogTbl = loggingTableManager.TransferHistoryLogTbl;
    TransferTotalLeagueRec rec1 = new TransferTotalLeagueRec();
    TransferTotalClubRec rec2 = new TransferTotalClubRec();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      rec1.Clear();
      rec1.LeagueId = leagueData.Id;
      rec1.Name = leagueData.Name;
      rec1.FreeIn = playerSqlLogging.FreeAgentSignedSignedLogTbl.AllForLeague(leagueData.Id).Count;
      rec1.FreeOut = playerSqlLogging.FreeAgentReleasedLogTbl.AllForLeague(leagueData.Id).Count;
      foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForLeagueFrom(leagueData.Id))
      {
        ++rec1.TransfersOut;
        rec1.Income += (long) transferHistoryLogRec.Amount;
      }
      foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForLeagueTo(leagueData.Id))
      {
        ++rec1.TransfersIn;
        rec1.Expenditure += (long) transferHistoryLogRec.Amount;
      }
      loggingTableManager.TransferTotalLeagueTbl.Add(rec1);
      foreach (Club club in leagueData.Clubs)
      {
        rec2.Clear();
        rec2.ClubId = (int) club.ID;
        rec2.Name = club.Name;
        rec2.FreeIn = playerSqlLogging.FreeAgentSignedSignedLogTbl.AllForClub(club.ID).Count;
        rec2.FreeOut = playerSqlLogging.FreeAgentReleasedLogTbl.AllForClub(club.ID).Count;
        foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForClubFrom(club.ID))
        {
          ++rec2.TransfersOut;
          rec2.Income += (long) transferHistoryLogRec.Amount;
        }
        foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForClubTo(club.ID))
        {
          ++rec2.TransfersIn;
          rec2.Expenditure += (long) transferHistoryLogRec.Amount;
        }
        loggingTableManager.TransferTotalClubTbl.Add(rec2);
      }
    }
    TransferTotalTransferTierRec rec3 = new TransferTotalTransferTierRec();
    foreach (TransferTier transferTier in TransfersController.instance.TransferTierList.list)
    {
      rec3.Clear();
      rec3.TierId = transferTier.Id;
      rec3.FreeIn = playerSqlLogging.FreeAgentSignedSignedLogTbl.AllForTransferTier(transferTier.Id).Count;
      rec3.FreeOut = playerSqlLogging.FreeAgentReleasedLogTbl.AllForTransferTier(transferTier.Id).Count;
      foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForTransferTierFrom(transferTier.Id))
      {
        ++rec3.TransfersOut;
        rec3.Income += (long) transferHistoryLogRec.Amount;
      }
      foreach (TransferHistoryLogRec transferHistoryLogRec in transferHistoryLogTbl.AllForTransferTierTo(transferTier.Id))
      {
        ++rec3.TransfersIn;
        rec3.Expenditure += (long) transferHistoryLogRec.Amount;
      }
      loggingTableManager.TransferTotalTransferTierTbl.Add(rec3);
    }
  }
}
