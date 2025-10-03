// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LeagueHighLowItemRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LeagueHighLowItemRec
{
  public int LeagueId { get; set; }

  public string League { get; set; }

  public string Association { get; set; }

  public string Type { get; set; }

  public long SmallestValue { get; set; }

  public int SmallestTier { get; set; }

  public string SmallestValueClub { get; set; }

  public long LargestValue { get; set; }

  public int LargestTier { get; set; }

  public string LargestValueClub { get; set; }

  public void AddRow(SQLiteCommand command)
  {
    command.AddRow((object) this.LeagueId, (object) this.League, (object) this.Association, (object) this.Type, (object) this.SmallestValue, (object) this.SmallestTier, (object) this.SmallestValueClub, (object) this.LargestValue, (object) this.LargestTier, (object) this.LargestValueClub);
  }
}
