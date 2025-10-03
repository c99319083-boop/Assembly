// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SQLiteLogService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SQLiteLogService : IDisposable
{
  private string LogsPath = Application.persistentDataPath + "/Logs";

  internal ClubSqlLogging ClubSqlLogging { get; } = new ClubSqlLogging();

  internal CompetitionSqlLogging CompetitionSqlLogging { get; } = new CompetitionSqlLogging();

  internal FixtureSqlLogging FixtureSqlLogging { get; } = new FixtureSqlLogging();

  internal ManagerSqlLogging ManagerSqlLogging { get; } = new ManagerSqlLogging();

  internal PlayerSqlLogging PlayerSqlLogging { get; } = new PlayerSqlLogging();

  internal PlayerRespawnSqlLogging PlayerRespawnSqlLogging { get; } = new PlayerRespawnSqlLogging();

  internal PlayerConcernsSqlLogging PlayerConcernsSqlLogging { get; } = new PlayerConcernsSqlLogging();

  internal SeasonSqlLogging SeasonSqlLogging { get; } = new SeasonSqlLogging();

  internal TransferLoggingTableManager TransferLoggingTableManager { get; set; } = new TransferLoggingTableManager();

  internal PromotionRelegationTbl PromotionRelegationTbl { get; set; }

  internal AssociationRetirementCountTbl AssociationRetirementCountTbl { get; set; }

  internal TransferBidManagerTbl TransferBidManagerTbl
  {
    get => this.TransferLoggingTableManager.transferBidManagerTbl;
  }

  public SQLiteConnection dbConnection { get; set; }

  public string dbName { get; set; }

  private string LogFullPathFileName(string saveId) => $"{this.LogsPath}/{saveId}_Log.db";

  internal bool DoesLogFileExist(string saveId) => File.Exists(this.LogFullPathFileName(saveId));

  internal void DeleteLogFile(string saveId)
  {
    if (!this.DoesLogFileExist(saveId))
      return;
    File.Delete(this.LogFullPathFileName(saveId));
  }

  internal void CopyLogFile(string oldSaveId, string newSaveId)
  {
    File.Move(this.LogFullPathFileName(oldSaveId), this.LogFullPathFileName(newSaveId));
  }

  internal void Start(string saveId)
  {
    this.OpenSQLiteLog(saveId);
    this.PromotionRelegationTbl = new PromotionRelegationTbl(this.dbConnection);
  }

  internal void CloseConnection()
  {
    if (this.dbConnection == null)
      return;
    this.dbConnection.Close();
    this.dbConnection = (SQLiteConnection) null;
  }

  internal void OpenSQLiteLog(string saveId)
  {
    this.OpenDb(saveId);
    this.AssociationRetirementCountTbl = new AssociationRetirementCountTbl(this.dbConnection);
    this.ClubSqlLogging.Open(this.dbConnection);
  }

  public void OpenDb(string saveId)
  {
    if (!Directory.Exists(this.LogsPath))
      Directory.CreateDirectory(this.LogsPath);
    this.dbName = this.LogFullPathFileName(saveId);
    this.dbConnection = new SQLiteConnection(this.dbName, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
  }

  internal void EndOfSeasonForAssociation(CountryAssociationID associationId)
  {
    if (Game.instance.ManagedClubCountryId != associationId)
      return;
    this.ClubSqlLogging.EndSeason();
    this.ManagerSqlLogging.EndSeason();
  }

  [Conditional("SQL_LOGGING")]
  public void BeginTransaction() => this.dbConnection.BeginTransaction();

  [Conditional("SQL_LOGGING")]
  public void EndTransaction()
  {
    this.dbConnection.Commit();
    this.dbConnection = new SQLiteConnection(this.dbName, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
  }

  [Conditional("LOG_COMPETITION")]
  public void AddPromotedAndRelegatedClubs(short relegatedClubId, short promotedClubId)
  {
    this.PromotionRelegationTbl.Add(relegatedClubId, promotedClubId);
  }

  internal void AddAssociationRetirementCount(
    string name,
    AssociationRetirementStats associationRetirementStats)
  {
    this.AssociationRetirementCountTbl.AddItem(name, associationRetirementStats);
  }

  public void Dispose() => this.dbConnection?.Dispose();
}
