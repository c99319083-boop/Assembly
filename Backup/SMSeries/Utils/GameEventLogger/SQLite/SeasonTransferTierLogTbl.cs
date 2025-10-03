// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonTransferTierLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonTransferTierLogTbl
{
  internal List<SeasonTransferTierLogRec> records = new List<SeasonTransferTierLogRec>();
  internal List<int> clubsInTierCounts = new List<int>();

  internal SQLiteConnection DbConnection { get; set; }

  internal SQLiteCommand SeasonTransferTierLogCommand { get; set; }

  public SeasonTransferTierLogTbl(SQLiteConnection dbConnection)
  {
    this.DbConnection = dbConnection;
    this.DbConnection.CreateTable<SeasonTransferTierLogRec>();
    this.SeasonTransferTierLogCommand = new SQLiteCommand(this.DbConnection);
    this.SeasonTransferTierLogCommand.CreateInsertCommand("SeasonTransferTierLogRec (Season, TierId,\r\n\t\t\t\tSquadAgeMin, SquadAgeMax, SquadAgeAvg, SquadCountMin, SquadCountMax,\r\n\t\t        SquadCountAvg, SquadValueMin, SquadValueMax, SquadValueAvg,\r\n\t\t        WageBillMin, WageBillMax, WageBillAvg,\r\n\t\t        U23CountGk, U23CountDef, U23CountMid, U23CountAtt,\r\n\t\t        PrimeCountGk, PrimeCountDef, PrimeCountMid, PrimeCountAtt,\r\n\t\t        O30CountGk, O30CountDef, O30CountMid, O30CountAtt,\r\n\t\t        LoanOutCount, LoanInCount");
  }

  public void Init()
  {
    for (int index = 0; index < TransfersController.instance.TransferTierList.list.Count; ++index)
    {
      this.records.Add(new SeasonTransferTierLogRec());
      this.records[index].TierId = index;
      this.clubsInTierCounts.Add(0);
    }
  }

  public void AddClubs(List<KeyValuePair<Club, ClubOverallRec>> list)
  {
    foreach (KeyValuePair<Club, ClubOverallRec> keyValuePair in list)
    {
      if ((int) keyValuePair.Key.transferTier < this.clubsInTierCounts.Count)
      {
        this.records[(int) keyValuePair.Key.transferTier].Add(keyValuePair.Value);
        this.clubsInTierCounts[(int) keyValuePair.Key.transferTier]++;
      }
    }
  }

  public void Commit()
  {
    foreach (SeasonTransferTierLogRec record in this.records)
    {
      if (this.clubsInTierCounts[record.TierId] > 0)
        record.AddItem(this.SeasonTransferTierLogCommand, this.clubsInTierCounts[record.TierId]);
    }
  }
}
