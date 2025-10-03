// Decompiled with JetBrains decompiler
// Type: TransferHistoryTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class TransferHistoryTbl : DataServiceTbl
{
  private List<TransferHistoryRec> transferHistoryRecList { get; } = new List<TransferHistoryRec>();

  public TransferHistoryTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("TransferHistoryRec (TransferType, SeasonId, Date, PlayerId, FromAssociationId,\r\n\t\t\t\t\t\t\t\t\tFromClubId, ToClubId, Amount");
  }

  public void Persist()
  {
    foreach (TransferHistoryRec transferHistoryRec in this.transferHistoryRecList)
      this.Command.AddRow((object) transferHistoryRec.TransferType, (object) transferHistoryRec.SeasonId, (object) transferHistoryRec.Date, (object) transferHistoryRec.PlayerId, (object) (int) transferHistoryRec.FromAssociationId, (object) transferHistoryRec.FromClubId, (object) transferHistoryRec.ToClubId, (object) transferHistoryRec.Amount);
    this.transferHistoryRecList.Clear();
  }

  public void CreateTable() => this.dbConnection.CreateTable<TransferHistoryRec>();

  public List<TransferHistoryRec> RecList
  {
    get => this.dbConnection.Table<TransferHistoryRec>().ToList<TransferHistoryRec>();
  }

  public List<Transfer> GetHistory()
  {
    List<Transfer> history = new List<Transfer>();
    foreach (TransferHistoryRec transferSQL in this.dbConnection.Table<TransferHistoryRec>())
      history.Add(new Transfer(transferSQL));
    foreach (TransferHistoryRec transferHistoryRec in this.transferHistoryRecList)
      history.Add(new Transfer(transferHistoryRec));
    return history;
  }

  public List<Transfer> GetHistoryForSeason(string seasonId)
  {
    List<Transfer> historyForSeason = new List<Transfer>();
    try
    {
      TableQuery<TransferHistoryRec> tableQuery = this.dbConnection.Table<TransferHistoryRec>();
      Expression<Func<TransferHistoryRec, bool>> predExpr = (Expression<Func<TransferHistoryRec, bool>>) (x => x.SeasonId == seasonId && x.TransferType == 0);
      foreach (TransferHistoryRec transferSQL in tableQuery.Where(predExpr))
        historyForSeason.Add(new Transfer(transferSQL));
    }
    catch (Exception ex)
    {
    }
    if (seasonId == Season.GetCurrentSeasonID())
    {
      foreach (TransferHistoryRec transferSQL in this.transferHistoryRecList.Where<TransferHistoryRec>((Func<TransferHistoryRec, bool>) (x => x.SeasonId == seasonId && x.TransferType == 0)))
        historyForSeason.Add(new Transfer(transferSQL));
    }
    return historyForSeason;
  }

  public List<Transfer> GetHistoryForPlayer(int PlayerId)
  {
    List<Transfer> transfers = new List<Transfer>();
    try
    {
      foreach (TransferHistoryRec transferHistoryRec in this.dbConnection.Table<TransferHistoryRec>())
        this.AddItemIfForPlayer(PlayerId, transfers, transferHistoryRec);
    }
    catch (Exception ex)
    {
    }
    foreach (TransferHistoryRec transferHistoryRec in this.transferHistoryRecList)
      this.AddItemIfForPlayer(PlayerId, transfers, transferHistoryRec);
    return transfers;
  }

  private void AddItemIfForPlayer(
    int playerId,
    List<Transfer> transfers,
    TransferHistoryRec transferHistoryRec)
  {
    if (transferHistoryRec.PlayerId != playerId)
      return;
    transfers.Add(new Transfer(transferHistoryRec));
  }

  public void AddItem(Transfer record)
  {
    this.transferHistoryRecList.Add(new TransferHistoryRec(record));
  }
}
