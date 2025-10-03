// Decompiled with JetBrains decompiler
// Type: GameEventLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Utils.GameEventLogger;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
public class GameEventLogger
{
  private static IGameEventLoggerBackend instance;

  public static void SetBackend(IGameEventLoggerBackend backend)
  {
    global::GameEventLogger.instance?.Dispose();
    global::GameEventLogger.instance = backend;
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddTransferHistory(TransferPlayer transferPlayer)
  {
    global::GameEventLogger.instance?.AddTransferHistory(transferPlayer);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddLoanHistory(TransferPlayer transferPlayer)
  {
    global::GameEventLogger.instance?.AddLoanHistory(transferPlayer);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddTransferWindow(short assocId, bool isOpening)
  {
    global::GameEventLogger.instance?.AddTransferWindow(assocId, isOpening);
  }

  [Conditional("LOG_TRANSFER")]
  public static void UpdateDiagnostics(
    Dictionary<eLeagueDataId, WeeklyActivity> activityList)
  {
    global::GameEventLogger.instance?.UpdateDiagnostics(activityList);
  }

  [Conditional("LOG_TRANSFER")]
  public static void LoanListLog(PlayerData playerData)
  {
    global::GameEventLogger.instance?.LoanListLog(playerData);
  }

  [Conditional("LOG_TRANSFER")]
  public static void LoanListEndOfSeason(List<int> loanList)
  {
    global::GameEventLogger.instance?.LoanListEndOfSeason(loanList);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddTransferBid(TransferBid bid, string message)
  {
    global::GameEventLogger.instance?.AddTransferBid(bid, message);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddTransferBid(TransferBase bid, string message)
  {
    global::GameEventLogger.instance?.AddTransferBid(bid, message);
  }

  [Conditional("LOG_TRANSFER")]
  public static void TransferBidStatusChanged(TransferBid bid)
  {
    global::GameEventLogger.instance?.TransferBidStatusChanged(bid);
  }

  [Conditional("LOG_PLAYER")]
  public static void AddFreeAgentSignedHistory(PlayerData playerData, short clubBidFromId)
  {
    global::GameEventLogger.instance?.AddFreeAgentSignedHistory(playerData, clubBidFromId);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddFreeAgentReleasedHistory(PlayerData playerData, short clubId)
  {
    global::GameEventLogger.instance?.AddFreeAgentSignedHistory(playerData, clubId);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddClubTransferBudget(Club club, int amount, string reason)
  {
    global::GameEventLogger.instance?.AddClubTransferBudget(club, amount, reason);
  }

  [Conditional("LOG_PLAYER")]
  public static void AwardGoldenBoot(int winnerId, ChosenLeague chosenLeague)
  {
    global::GameEventLogger.instance?.AwardGoldenBoot(winnerId, chosenLeague);
  }

  [Conditional("LOG_PLAYER")]
  public static void AwardLeaguePlaymaker(int winnerId, ChosenLeague chosenLeague)
  {
    global::GameEventLogger.instance?.AwardLeaguePlaymaker(winnerId, chosenLeague);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void AwardWorldPlayerOfTheYear(int winnerId)
  {
    global::GameEventLogger.instance?.AwardWorldPlayerOfTheYear(winnerId);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void AddPlayerRespawn(
    int respawnedplayerId,
    int originalPlayerId,
    RespawnReason _reason)
  {
    global::GameEventLogger.instance?.AddPlayerRespawn(respawnedplayerId, originalPlayerId, _reason);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void PlayerRespawnAsFreeAgentLog(int respawnedplayerId, RespawnReason _reason)
  {
    global::GameEventLogger.instance?.PlayerRespawnAsFreeAgentLog(respawnedplayerId, _reason);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void PlayerRespawnForClubLog(int respawnedplayerId, RespawnReason _reason)
  {
    global::GameEventLogger.instance?.PlayerRespawnForClubLog(respawnedplayerId, _reason);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void AddRetiredPlayer(PlayerData playerData)
  {
    global::GameEventLogger.instance?.AddRetiredPlayer(playerData);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void AddEmergencyPlayerRespawn(int respawnedplayerId, int _reason)
  {
    global::GameEventLogger.instance?.AddEmergencyPlayerRespawn(respawnedplayerId, _reason);
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public static void AddEmergencyPlayerSigned(int respawnedplayerId, EmergencySigningType isRespawn = EmergencySigningType.Respawn)
  {
    global::GameEventLogger.instance?.AddEmergencyPlayerSigned(respawnedplayerId, isRespawn);
  }

  [Conditional("LOG_SEASON")]
  public static void EndOfSeasonForAssociation(CountryAssociationID associationId)
  {
    global::GameEventLogger.instance?.EndOfSeasonForAssociation(associationId);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerHiring(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerHiring(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerSacking(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerSacking(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerResigning(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerResigning(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerRetiring(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerRetiring(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerPoaching(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerPoaching(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerRespawn(ManagerData manager)
  {
    global::GameEventLogger.instance?.AddManagerRespawn(manager);
  }

  [Conditional("LOG_MANAGER")]
  public static void AddManagerCareer(ManagerData managerData)
  {
    global::GameEventLogger.instance?.AddManagerCareer(managerData);
  }

  [Conditional("LOG_COMPETITION")]
  public static void FixtureStatsLog(Fixture fixture)
  {
    global::GameEventLogger.instance?.FixtureStatsLog(fixture);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddTrophyEvent(
    TrophyEvent trophyEvent,
    string clubName,
    string assocName,
    string leagueName,
    int cupId = 0)
  {
    global::GameEventLogger.instance?.AddTrophyEvent(trophyEvent, clubName, assocName, leagueName, cupId);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddIntenationalTrophyEvent(
    string compName,
    string hostName,
    string winnerName,
    string runnerUpName)
  {
    global::GameEventLogger.instance?.AddIntenationalTrophyEvent(compName, hostName, winnerName, runnerUpName);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddFailedBidTransferHistory(PlayerTransferSuitability reason)
  {
    global::GameEventLogger.instance?.AddFailedBidTransferHistory(reason);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddPlayerContractRenewalHistory(PlayerData playerData)
  {
    global::GameEventLogger.instance?.AddPlayerContractRenewalHistory(playerData);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddCupDrawItem(
    string cupTitle,
    string cupRound,
    string homeClubName,
    string awayClubName)
  {
    global::GameEventLogger.instance?.AddCupDrawItem(cupTitle, cupRound, homeClubName, awayClubName);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddBigPlayerTransferHistory(TransferPlayer transferPlayer)
  {
    global::GameEventLogger.instance?.AddBigPlayerTransferHistory(transferPlayer);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddPromotedAndRelegatedClubs(short relegatedClubId, short promotedClubId)
  {
    global::GameEventLogger.instance?.AddPromotedAndRelegatedClubs(relegatedClubId, promotedClubId);
  }

  [Conditional("SQL_LOGGING")]
  internal static void AddAssociationRetirementCount(
    string name,
    AssociationRetirementStats associationRetirementStats)
  {
    global::GameEventLogger.instance?.AddAssociationRetirementCount(name, associationRetirementStats);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddInternationalTrophyEvent(
    string name,
    string s,
    string getTeamName,
    string getTeamName1)
  {
    global::GameEventLogger.instance?.AddInternationalTrophyEvent(name, s, getTeamName, getTeamName1);
  }

  [Conditional("LOG_COMPETITION")]
  public static void AddManagerInternationalHiring(ManagerData manager, string teamName)
  {
    global::GameEventLogger.instance?.AddManagerInternationalHiring(manager, teamName);
  }

  [Conditional("SQL_LOGGING")]
  public static void AddPlayerOfTheMonth(PlayerData playerData, short clubId)
  {
    global::GameEventLogger.instance?.AddPlayerOfTheMonth(playerData, clubId);
  }

  [Conditional("SQL_LOGGING")]
  public static void AddClubPlayerOfTheYear(PlayerData playerData, short clubId)
  {
    global::GameEventLogger.instance?.AddClubPlayerOfTheYear(playerData, clubId);
  }

  [Conditional("SQL_LOGGING")]
  public static void AwardGoldenGlove(PlayerData playerData, ChosenLeague chosenLeague)
  {
    global::GameEventLogger.instance?.AwardGoldenGlove(playerData, chosenLeague);
  }

  [Conditional("SQL_LOGGING")]
  public static void AwardPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
    global::GameEventLogger.instance?.AwardPlayerOfTheYear(playerData, chosenLeague);
  }

  [Conditional("SQL_LOGGING")]
  public static void AwardYoungPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
    global::GameEventLogger.instance?.AwardYoungPlayerOfTheYear(playerData, chosenLeague);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddSquadAnalysisRefresh(short clubId, SquadAnalysis squadAnalysis)
  {
    global::GameEventLogger.instance?.AddSquadAnalysisRefresh(clubId, squadAnalysis);
  }

  [Conditional("LOG_TRANSFER")]
  public static void AddTransferTargetRatingChange(
    short clubId,
    TargetStats targetStats,
    float change)
  {
    global::GameEventLogger.instance?.AddTransferTargetRatingChange(clubId, targetStats, change);
  }
}
