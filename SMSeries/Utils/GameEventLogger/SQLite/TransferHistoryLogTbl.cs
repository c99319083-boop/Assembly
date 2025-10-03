// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferHistoryLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferHistoryLogTbl : DataServiceTbl
{
  private TransferHistoryLogRec transferHistoryLogRec { get; set; }

  public TransferHistoryLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.transferHistoryLogRec = new TransferHistoryLogRec();
    this.dbConnection.CreateTable<TransferHistoryLogRec>();
  }

  public void AddItem(TransferPlayer _Record)
  {
    this.transferHistoryLogRec.Add(_Record);
    this.dbConnection.Insert((object) this.transferHistoryLogRec);
  }

  public List<TransferHistoryLogRec> AllForLeagueFrom(eLeagueDataId leagueId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.LeagueFromId == (int) leagueId)).ToList<TransferHistoryLogRec>();
  }

  public List<TransferHistoryLogRec> AllForLeagueTo(eLeagueDataId leagueId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.LeagueToId == (int) leagueId)).ToList<TransferHistoryLogRec>();
  }

  public List<TransferHistoryLogRec> AllForClubFrom(short clubId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.ClubFromId == (int) clubId)).ToList<TransferHistoryLogRec>();
  }

  public List<TransferHistoryLogRec> AllForClubTo(short clubId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.ClubToId == (int) clubId)).ToList<TransferHistoryLogRec>();
  }

  public List<TransferHistoryLogRec> AllForTransferTierFrom(int tierId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.ClubFromTier == tierId)).ToList<TransferHistoryLogRec>();
  }

  public List<TransferHistoryLogRec> AllForTransferTierTo(int tierId)
  {
    return this.dbConnection.Table<TransferHistoryLogRec>().Where((Expression<Func<TransferHistoryLogRec, bool>>) (transferHistoryLogRec => transferHistoryLogRec.LeagueToId == tierId)).ToList<TransferHistoryLogRec>();
  }
}
