// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubTop25Tbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubTop25Tbl : DataServiceTbl
{
  public ClubTop25Tbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ClubTop25Rec>();
    this.Command.CreateInsertCommand("ClubTop25Rec (Season, LeagueId, ClubId, ClubName, TransferTierId,\r\n\t\t                            MinRating, MaxRating, AvgRating,\r\n\t\t                            MinPotential, MaxPotential, AvgPotential, SquadValue, WageBill,\r\n\t\t                            U23CountGk, U23CountDef, U23CountMid, U23CountAtt,\r\n\t\t                            PrimeCountGk, PrimeCountDef, PrimeCountMid, PrimeCountAtt,\r\n\t\t                            O30CountGk, O30CountDef, O30CountMid, O30CountAtt");
  }
}
