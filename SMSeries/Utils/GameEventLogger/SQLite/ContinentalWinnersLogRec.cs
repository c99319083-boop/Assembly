// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ContinentalWinnersLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ContinentalWinnersLogRec
{
  public int seasonId { get; set; }

  public int type { get; set; }

  public int winningClubId { get; set; }

  public string winningClubName { get; set; }

  public int winningGoals { get; set; }

  public int losingClubId { get; set; }

  public string losingClubName { get; set; }

  public int losingGoals { get; set; }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.seasonId, (object) this.type, (object) this.winningClubId, (object) this.winningClubName, (object) this.winningGoals, (object) this.losingClubId, (object) this.losingClubName, (object) this.losingGoals);
  }
}
