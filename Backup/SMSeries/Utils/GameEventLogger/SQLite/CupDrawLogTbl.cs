// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.CupDrawLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class CupDrawLogTbl : DataServiceTbl
{
  public CupDrawLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<CupDrawLogRec>();
    this.Command.CreateInsertCommand("CupDrawLogRec (Cup,Round,HomeClub,AwayClub");
  }

  public void AddItem(string cupTitle, string cupRound, string homeClubName, string awayClubName)
  {
    this.Command.AddRow((object) cupTitle, (object) cupRound, (object) homeClubName, (object) awayClubName);
  }
}
