// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ContinentalWinnersLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ContinentalWinnersLogTbl : DataServiceTbl
{
  public ContinentalWinnersLogRec continentalWinnersLogRec = new ContinentalWinnersLogRec();

  public ContinentalWinnersLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ContinentalWinnersLogRec>();
    this.Command.CreateInsertCommand("ContinentalWinnersLogRec (seasonId, type,\r\n\t\t                            winningClubId, winningClubName, winningGoals,\r\n\t\t                            losingClubId, losingClubName, losingGoals");
  }

  [Conditional("LOG_COMPETITION")]
  public void AddItem() => this.continentalWinnersLogRec.AddItem(this.Command);
}
