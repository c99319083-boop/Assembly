// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.DivisionPromRelegLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class DivisionPromRelegLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int seasonId { get; set; }

  public int divisionId { get; set; }

  public int clubId { get; set; }

  public string clubName { get; set; }

  public int points { get; set; }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.Id, (object) this.seasonId, (object) this.divisionId, (object) this.clubId, (object) this.clubName, (object) this.points);
  }
}
