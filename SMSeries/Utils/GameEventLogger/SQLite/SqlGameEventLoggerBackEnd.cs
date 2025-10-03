// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SqlGameEventLoggerBackEnd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SqlGameEventLoggerBackEnd : IGameEventLoggerBackend, IDisposable
{
  private const string TemporarySaveId = "TEMP";

  public static SqlGameEventLoggerBackEnd Instance { get; private set; }

  internal SQLiteLogService LogService { get; private set; }

  internal StatsController StatsController { get; } = new StatsController();

  public SqlGameEventLoggerBackEnd()
  {
    SqlGameEventLoggerBackEnd.Instance = this;
    this.LogService = new SQLiteLogService();
    this.CreateTemporaryLogDb();
    App.OnSaveGameEntered += new Action<string>(this.OnSaveEntered);
    App.OnSaveGameExit += new System.Action(this.OnSaveExited);
  }

  public void Dispose()
  {
    App.OnSaveGameEntered -= new Action<string>(this.OnSaveEntered);
    App.OnSaveGameExit -= new System.Action(this.OnSaveExited);
  }

  public void OnSaveEntered(string saveId)
  {
    if (this.LogService.DoesLogFileExist(saveId))
      this.DeleteTemporaryLogDb();
    else
      this.RenameTemporaryLogDb(saveId);
    this.LogService.Start(saveId);
    this.LogService.SeasonSqlLogging.SeasonTransferTierLogTbl.Init();
  }

  private void CreateTemporaryLogDb()
  {
    this.DeleteTemporaryLogDb();
    this.LogService.Start("TEMP");
  }

  private void RenameTemporaryLogDb(string saveId)
  {
    this.LogService.CloseConnection();
    this.LogService.CopyLogFile("TEMP", saveId);
  }

  private void DeleteTemporaryLogDb()
  {
    this.LogService.CloseConnection();
    this.LogService.DeleteLogFile("TEMP");
  }

  public void OnSaveExited() => this.LogService.CloseConnection();

  public void AddTransferHistory(TransferPlayer transferPlayer)
  {
    this.LogService.TransferLoggingTableManager.AddTransferHistory(transferPlayer);
  }

  public void AddLoanHistory(TransferPlayer transferPlayer)
  {
    this.LogService.TransferLoggingTableManager.loanHistoryLogTbl.AddItem((TransferBase) transferPlayer);
  }

  public void AddTransferWindow(short assocId, bool isOpening)
  {
    this.LogService.TransferLoggingTableManager.transferWindowLogTbl.AddItem(assocId, isOpening);
  }

  public void UpdateDiagnostics(
    Dictionary<eLeagueDataId, WeeklyActivity> activityList)
  {
    foreach (KeyValuePair<eLeagueDataId, WeeklyActivity> activity in activityList)
    {
      this.LogService.TransferLoggingTableManager.transferWeeklyActivityLogTbl.AddItem((int) activity.Key, activity.Value);
      activity.Value.Reset();
    }
  }

  public void LoanListLog(PlayerData playerData)
  {
    this.LogService.TransferLoggingTableManager.loanListLogTbl.AddItem(playerData);
  }

  public void LoanListEndOfSeason(List<int> loanList)
  {
    foreach (int loan in loanList)
      this.LogService.TransferLoggingTableManager.loanListSeasonEndLogTbl.AddItem(Game.playerData(loan));
  }

  public void AddTransferBid(TransferBid bid, string message)
  {
    this.LogService.TransferBidManagerTbl.AddItem(bid, message);
  }

  public void AddTransferBid(TransferBase bid, string message)
  {
    this.LogService.TransferBidManagerTbl.AddItem(bid, message);
  }

  public void TransferBidStatusChanged(TransferBid bid)
  {
    TransferTrackingManager.Add(bid, "Status changed");
    this.LogService.TransferBidManagerTbl.AddItem(bid);
  }

  public void AddFreeAgentSignedHistory(PlayerData playerData, short clubBidFromId)
  {
  }

  public void AddFreeAgentReleasedHistory(PlayerData playerData, short clubId)
  {
    this.LogService.PlayerSqlLogging.FreeAgentReleasedLogTbl.AddItem(playerData, clubId);
  }

  public void AddClubTransferBudget(Club club, int amount, string reason)
  {
    this.LogService.ClubSqlLogging.ClubBudgetTbl.AddItem(club, amount, reason);
  }

  public void AwardGoldenBoot(int winnerId, ChosenLeague chosenLeague)
  {
    this.LogService.PlayerSqlLogging.playerAwardLogTbl.AwardGoldenBoot(winnerId, chosenLeague);
  }

  public void AwardLeaguePlaymaker(int winnerId, ChosenLeague chosenLeague)
  {
    this.LogService.PlayerSqlLogging.playerAwardLogTbl.AwardLeaguePlaymaker(winnerId, chosenLeague);
  }

  public void AwardWorldPlayerOfTheYear(int winnerId) => Game.playerData(winnerId);

  public void AddPlayerRespawn(int respawnedPlayerId, int originalPlayerId, RespawnReason reason)
  {
    ++this.StatsController.TransferTotals.Respawns;
  }

  public void PlayerRespawnAsFreeAgentLog(int respawnedPlayerId, RespawnReason reason)
  {
  }

  public void PlayerRespawnForClubLog(int respawnedPlayerId, RespawnReason reason)
  {
  }

  public void AddRetiredPlayer(PlayerData playerData)
  {
  }

  public void AddEmergencyPlayerRespawn(int respawnedplayerId, int reason)
  {
  }

  public void AddEmergencyPlayerSigned(int respawnedplayerId, EmergencySigningType isRespawn = EmergencySigningType.Respawn)
  {
  }

  public void EndOfSeasonForAssociation(CountryAssociationID associationId)
  {
    this.LogService.EndOfSeasonForAssociation(associationId);
  }

  public void AddManagerHiring(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Hired(manager);
  }

  public void AddManagerSacking(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Sacked(manager);
  }

  public void AddManagerResigning(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Resigned(manager);
  }

  public void AddManagerRetiring(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Retired(manager);
  }

  public void AddManagerPoaching(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Poached(manager);
  }

  public void AddManagerRespawn(ManagerData manager)
  {
    this.LogService.ManagerSqlLogging.Respawned(manager);
  }

  public void AddManagerCareer(ManagerData managerData)
  {
  }

  public void FixtureStatsLog(Fixture fixture)
  {
    this.LogService.FixtureSqlLogging.fixtureTableManager.AddToSql(fixture);
  }

  public void AddTrophyEvent(
    TrophyEvent trophyEvent,
    string clubName,
    string assocName,
    string leagueName,
    int cupId = 0)
  {
  }

  public void AddIntenationalTrophyEvent(
    string compName,
    string hostName,
    string winnerName,
    string runnerUpName)
  {
  }

  public void AddFailedBidTransferHistory(PlayerTransferSuitability reason)
  {
    this.LogService.TransferLoggingTableManager.FailedTransferBidHistoryLogTbl.IncrementItem(reason);
  }

  public void AddPlayerContractRenewalHistory(PlayerData playerData)
  {
  }

  public void AddCupDrawItem(
    string cupTitle,
    string cupRound,
    string homeClubName,
    string awayClubName)
  {
    this.LogService.CompetitionSqlLogging.CupDrawLogTbl.AddItem(cupTitle, cupRound, homeClubName, awayClubName);
  }

  public void AddBigPlayerTransferHistory(TransferPlayer transferPlayer)
  {
    this.LogService.TransferLoggingTableManager.BigPlayerTransferBidHistoryLogTbl.AddItem((TransferBase) transferPlayer);
  }

  public void AddPromotedAndRelegatedClubs(short relegatedClubId, short promotedClubId)
  {
  }

  public void AddAssociationRetirementCount(
    string name,
    AssociationRetirementStats associationRetirementStats)
  {
    this.LogService.AddAssociationRetirementCount(name, associationRetirementStats);
  }

  public void AddInternationalTrophyEvent(
    string compName,
    string hostName,
    string winnerName,
    string runnerUpName)
  {
  }

  public void AddManagerInternationalHiring(ManagerData manager, string teamName)
  {
  }

  public void AddPlayerOfTheMonth(PlayerData playerData, short clubId)
  {
  }

  public void AddClubPlayerOfTheYear(PlayerData playerData, short clubId)
  {
  }

  public void AwardGoldenGlove(PlayerData playerData, ChosenLeague chosenLeague)
  {
  }

  public void AwardPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
  }

  public void AwardYoungPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
  }

  public void AddSquadAnalysisRefresh(short clubId, SquadAnalysis squadAnalysis)
  {
    this.LogService.TransferLoggingTableManager.SquadAnalysisTbl.AddItem(clubId, squadAnalysis);
  }

  public void AddTransferTargetRatingChange(short clubId, TargetStats targetStats, float change)
  {
    this.LogService.TransferLoggingTableManager.TransferTargetRatingTbl.AddItem(clubId, targetStats, change);
  }
}
