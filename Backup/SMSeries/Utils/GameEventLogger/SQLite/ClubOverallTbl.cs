// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubOverallTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubOverallTbl : DataServiceTbl
{
  public ClubOverallTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ClubOverallRec>();
    this.Command.CreateInsertCommand("ClubOverallRec (Season, ClubName, Budget, Bought, FreeIn,Respawn, Sold, FreeOut,\r\n\t\t\t\t\t\t\t\t\tRetired, LoanedIn, LoanedOut, Income, Expend, Emergency,\r\n\t\t                            LeagueId, ClubId, TransferTierId,\r\n\t\t                            SquadCount, SquadValue, SquadAvgAge, WageBill,\r\n\t\t                            Top25AvgRat, Top25Value, Top25AvgAge,\r\n\t\t                            TeamAvgRat, TeamValue, TeamAvgAge,\r\n\t\t                            U23CountGk, U23CountDef, U23CountMid,U23CountAtt,\r\n\t\t                            PrimeCountGk, PrimeCountDef, PrimeCountMid, PrimeCountAtt,\r\n\t\t                            O30CountGk, O30CountDef, O30CountMid, O30CountAtt,\r\n\t\t                            LoanOutCount, LoanInCount");
  }
}
