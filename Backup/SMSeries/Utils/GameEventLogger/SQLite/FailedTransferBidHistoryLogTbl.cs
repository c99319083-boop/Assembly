// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FailedTransferBidHistoryLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FailedTransferBidHistoryLogTbl : DataServiceTbl
{
  internal Dictionary<PlayerTransferSuitability, int> FailedTransferBidHistoryLog { get; } = new Dictionary<PlayerTransferSuitability, int>();

  internal Dictionary<PlayerTransferSuitability, int> FailedTransferBidSeasonHistoryLog { get; } = new Dictionary<PlayerTransferSuitability, int>();

  public FailedTransferBidHistoryLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<FailedTransferBidHistoryLogRec>();
  }

  public void IncrementItem(PlayerTransferSuitability reason)
  {
    this.FailedTransferBidHistoryLog.TryAdd(reason, 0);
    this.FailedTransferBidHistoryLog[reason]++;
    this.FailedTransferBidSeasonHistoryLog.TryAdd(reason, 0);
    this.FailedTransferBidSeasonHistoryLog[reason]++;
  }

  public void SeasonEnd()
  {
    FailedTransferBidHistoryLogRec bidHistoryLogRec = new FailedTransferBidHistoryLogRec();
    foreach (KeyValuePair<PlayerTransferSuitability, int> keyValuePair in this.FailedTransferBidSeasonHistoryLog)
    {
      if (keyValuePair.Value > 0)
      {
        bidHistoryLogRec.Add(keyValuePair.Key, keyValuePair.Value);
        this.dbConnection.Insert((object) bidHistoryLogRec);
      }
    }
    this.FailedTransferBidSeasonHistoryLog.Clear();
  }
}
