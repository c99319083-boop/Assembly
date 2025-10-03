// Decompiled with JetBrains decompiler
// Type: SQLiteService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class SQLiteService
{
  private string path = Application.persistentDataPath + "/";

  private SQLiteConnection connection { get; set; }

  internal SaveInfoTbl saveInfoTbl { get; set; }

  internal FixtureTableManager fixtureTableManager { get; set; }

  internal TransferTableManager transferTableManager { get; set; }

  internal CareerItemTbl careerTbl { get; set; }

  internal InternationalCareerItemTbl internationalCareerTbl { get; set; }

  internal PlayerAwardTbl playerAwardTbl { get; set; }

  internal ManagerAwardTbl managerAwardTbl { get; set; }

  internal PlayerInjuryTbl playerInjuryTbl { get; set; }

  internal BestTeamAwardTbl bestTeamAwardTbl { get; set; }

  internal void AddFixtureToSql(Fixture fixture) => this.fixtureTableManager.AddToSql(fixture);

  internal void AddFixtureClubToSQL(FixtureClub fixtureClub, int fixtureId, int competitionId)
  {
    this.fixtureTableManager.AddFixtureClubToSQL(fixtureClub, fixtureId, competitionId);
  }

  internal void RestoreFixtureEvents(Fixture fixture)
  {
    this.fixtureTableManager.RestoreEvents(fixture);
  }

  internal void AddHistoryItem(Transfer transfer) => this.transferTableManager.AddHistory(transfer);

  internal List<Transfer> TransferHistory() => this.transferTableManager.TransferHistory();

  internal List<Transfer> TransferHistoryForPlayer(int playerId)
  {
    return this.transferTableManager.TransferHistoryForPlayer(playerId);
  }

  internal List<Transfer> TransferHistoryForSeason(string seasonId)
  {
    return this.transferTableManager.TransferHistoryForSeason(seasonId);
  }

  internal SQLiteService.DbIntegrity ValidateDbIntegrity()
  {
    string str = this.connection.ExecuteScalar<string>("PRAGMA quick_check");
    return new SQLiteService.DbIntegrity()
    {
      result = str == "ok",
      message = str
    };
  }

  internal void OpenConnection(int slotNumber = 0)
  {
    if (this.connection != null)
      return;
    this.OpenOrCreateDatabase(slotNumber);
  }

  internal void OpenConnection(string dbName)
  {
    this.connection = new SQLiteConnection(this.path + dbName, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
    this.OpenTables();
  }

  internal void CloseConnection()
  {
    if (this.connection == null)
      return;
    this.connection.Close();
    this.connection = (SQLiteConnection) null;
  }

  internal void CloseConnectionWithGarbageCollection()
  {
    this.CloseConnection();
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  public void BeginTransaction() => this.connection.BeginTransaction();

  public void EndTransaction() => this.connection.Commit();

  public void RecreateSavedGameDatabase(int slotNumber)
  {
    this.CloseConnectionWithGarbageCollection();
    this.DeleteDatabase(slotNumber);
    this.OpenConnection(slotNumber);
  }

  private void PopulateNewDatabaseTables()
  {
    try
    {
      this.CreatePlayerTables();
      this.bestTeamAwardTbl.CreateTable();
      this.fixtureTableManager.CreateTables();
      this.transferTableManager.CreateTables();
      this.CreateSaveInformationTable();
    }
    catch
    {
      DebugSM.LogError("SQLiteService.PopulateNewDatabaseTables() exception raised.");
    }
  }

  private void CreateSaveInformationTable() => this.saveInfoTbl.CreateTable();

  private void CreatePlayerTables()
  {
    this.careerTbl.CreateTable();
    this.internationalCareerTbl.CreateTable();
    this.playerInjuryTbl.CreateTable();
  }

  public void CreateInjuryTbl() => this.playerInjuryTbl.RecreateTable();

  public void RemoveAllSingleSeasonData()
  {
    try
    {
      if (this.connection == null)
        return;
      this.BeginTransaction();
      PlayerCareerStats.PersistSeasonStats();
      this.fixtureTableManager.EndOfSeason(this.connection);
      this.EndTransaction();
    }
    catch (Exception ex)
    {
      DebugSM.LogError("RemoveAllSingleSeasonData SQLite error - recreating");
      CrashReportLogging.Log(ex.Message);
      this.RecreateSavedGameDatabase(Save.CurrentSlot);
    }
  }

  private void OpenOrCreateDatabase(int slotNumber)
  {
    string str = this.path + Save.GetDatabaseFileName(slotNumber);
    int num = File.Exists(str) ? 1 : 0;
    this.connection = new SQLiteConnection(str, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
    this.OpenTables();
    if (num != 0)
      return;
    string saveUid = Save.saveUID;
    this.PopulateNewDatabaseTables();
  }

  private void OpenTables()
  {
    this.careerTbl = new CareerItemTbl(this.connection);
    this.internationalCareerTbl = new InternationalCareerItemTbl(this.connection);
    this.playerInjuryTbl = new PlayerInjuryTbl(this.connection);
    this.playerAwardTbl = new PlayerAwardTbl(this.connection);
    this.managerAwardTbl = new ManagerAwardTbl(this.connection);
    this.saveInfoTbl = new SaveInfoTbl(this.connection);
    this.bestTeamAwardTbl = new BestTeamAwardTbl(this.connection);
    this.fixtureTableManager = new FixtureTableManager();
    this.fixtureTableManager.OpenTables(this.connection);
    this.transferTableManager = new TransferTableManager();
    this.transferTableManager.OpenTables(this.connection);
  }

  public void DeleteDatabase(int slotNumber = 0)
  {
    string str = "/" + Save.GetDatabaseFileName(slotNumber);
    if (Save.CurrentSlot == slotNumber)
      this.CloseConnection();
    try
    {
      string path = this.path + str;
      if (!File.Exists(path))
        return;
      File.Delete(path);
    }
    catch (Exception ex)
    {
      if (ex == null || string.IsNullOrEmpty(ex.Message))
        return;
      DebugSM.LogError($"Error: {ex.Message} - trying to delete sqlite database {str}");
    }
  }

  internal bool StartTransactionAndPersist(long serverTimeTicks)
  {
    try
    {
      this.OpenConnection(Save.CurrentSlot);
      this.BeginTransaction();
      this.transferTableManager.Persist();
      Game.instance.g_season.Schedule.PersistPlayedFixtures();
      Game.instance.g_injuredPlayers.Persist();
      this.saveInfoTbl.Persist(serverTimeTicks);
      return true;
    }
    catch (Exception ex)
    {
      if (ex != null && !string.IsNullOrEmpty(ex.Message))
        DebugSM.LogError("SQLiteService.Persist() failed. " + ex.Message);
      throw new Exception("SQLiteService.Persist() failed. " + ex.Message, ex);
    }
  }

  internal void RestoreAll()
  {
    this.BeginTransaction();
    this.playerInjuryTbl.RestoreAll();
    this.EndTransaction();
  }

  public void NewGameStarted()
  {
    this.CloseConnectionWithGarbageCollection();
    int currentSlot = Save.CurrentSlot;
    this.DeleteDatabase(currentSlot);
    this.OpenConnection(currentSlot);
  }

  public void LoadGameOpenConnection(int slotNumber)
  {
    this.CloseConnectionWithGarbageCollection();
    this.OpenConnection(slotNumber);
  }

  public struct DbIntegrity
  {
    public bool result;
    public string message;
  }
}
