// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.IGameEventLoggerBackend
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger;

public interface IGameEventLoggerBackend : IDisposable
{
  void AddTransferHistory(TransferPlayer transferPlayer);

  void AddLoanHistory(TransferPlayer transferPlayer);

  void AddTransferWindow(short assocId, bool isOpening);

  void UpdateDiagnostics(
    Dictionary<eLeagueDataId, WeeklyActivity> activityList);

  void LoanListLog(PlayerData playerData);

  void LoanListEndOfSeason(List<int> loanList);

  void AddTransferBid(TransferBid bid, string message);

  void AddTransferBid(TransferBase bid, string message);

  void TransferBidStatusChanged(TransferBid bid);

  void AddFreeAgentSignedHistory(PlayerData playerData, short clubBidFromId);

  void AddFreeAgentReleasedHistory(PlayerData playerData, short clubId);

  void AddClubTransferBudget(Club club, int amount, string reason);

  void AwardGoldenBoot(int winnerId, ChosenLeague chosenLeague);

  void AwardLeaguePlaymaker(int winnerId, ChosenLeague chosenLeague);

  void AwardWorldPlayerOfTheYear(int winnerId);

  void AddPlayerRespawn(int respawnedplayerId, int originalPlayerId, RespawnReason reason);

  void PlayerRespawnAsFreeAgentLog(int respawnedplayerId, RespawnReason reason);

  void PlayerRespawnForClubLog(int respawnedplayerId, RespawnReason reason);

  void AddRetiredPlayer(PlayerData playerData);

  void AddEmergencyPlayerRespawn(int respawnedplayerId, int reason);

  void AddEmergencyPlayerSigned(int respawnedplayerId, EmergencySigningType isRespawn = EmergencySigningType.Respawn);

  void EndOfSeasonForAssociation(CountryAssociationID associationId);

  void AddManagerHiring(ManagerData manager);

  void AddManagerSacking(ManagerData manager);

  void AddManagerResigning(ManagerData manager);

  void AddManagerRetiring(ManagerData manager);

  void AddManagerPoaching(ManagerData manager);

  void AddManagerRespawn(ManagerData manager);

  void AddManagerCareer(ManagerData managerData);

  void FixtureStatsLog(Fixture fixture);

  void AddTrophyEvent(
    TrophyEvent trophyEvent,
    string clubName,
    string assocName,
    string leagueName,
    int cupId = 0);

  void AddIntenationalTrophyEvent(
    string compName,
    string hostName,
    string winnerName,
    string runnerUpName);

  void AddFailedBidTransferHistory(PlayerTransferSuitability reason);

  void AddPlayerContractRenewalHistory(PlayerData playerData);

  void AddCupDrawItem(string cupTitle, string cupRound, string homeClubName, string awayClubName);

  void AddBigPlayerTransferHistory(TransferPlayer transferPlayer);

  void AddPromotedAndRelegatedClubs(short relegatedClubId, short promotedClubId);

  void AddAssociationRetirementCount(
    string name,
    AssociationRetirementStats associationRetirementStats);

  void AddInternationalTrophyEvent(
    string compName,
    string hostName,
    string winnerName,
    string runnerUpName);

  void AddManagerInternationalHiring(ManagerData manager, string teamName);

  void AddPlayerOfTheMonth(PlayerData playerData, short clubId);

  void AddClubPlayerOfTheYear(PlayerData playerData, short clubId);

  void AwardGoldenGlove(PlayerData playerData, ChosenLeague chosenLeague);

  void AwardPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague);

  void AwardYoungPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague);

  void AddSquadAnalysisRefresh(short clubId, SquadAnalysis squadAnalysis);

  void AddTransferTargetRatingChange(short clubId, TargetStats targetStats, float change);
}
