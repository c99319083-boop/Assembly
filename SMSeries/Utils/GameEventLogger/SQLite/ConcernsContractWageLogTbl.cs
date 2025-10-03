// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsContractWageLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsContractWageLogTbl : DataServiceTbl
{
  public ConcernsContractWageLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ConcernsContractWageLogRec>();
    this.Command.CreateInsertCommand("ConcernsContractWageLogRec (ActualWage, ExpectedWage, Date, PlayerId, PlayerName,\r\n\t\t\t\t\t\t\t\t\tPlayerDataId, Age, PeakAge, Rating, Potential, ClubID, ClubName, Ambition, Loyalty,\r\n\t\t\t\t\t\t\t\t\tHandlingPressure, ConcernChange, ConcernValue");
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  public void AddItem(PlayerContractWageConcernChangeDebug log)
  {
  }
}
