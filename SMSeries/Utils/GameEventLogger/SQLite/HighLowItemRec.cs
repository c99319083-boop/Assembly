// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.HighLowItemRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class HighLowItemRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int TierId { get; set; }

  public int ClubCount { get; set; }

  public string Type { get; set; }

  public long SmallestValue { get; set; }

  public string SmallestClub { get; set; }

  public long LargestValue { get; set; }

  public string LargestClub { get; set; }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.TierId, (object) this.ClubCount, (object) this.Type, (object) this.SmallestValue, (object) this.SmallestClub, (object) this.LargestValue, (object) this.LargestClub);
  }
}
