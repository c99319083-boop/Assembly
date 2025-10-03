// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerAgeLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerAgeLogRec
{
  public string Season { get; set; }

  public int Count { get; set; }

  public int Age { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int GoalKeepers { get; set; }

  public int Defenders { get; set; }

  public int Midfielders { get; set; }

  public int Attackers { get; set; }

  [Conditional("LOG_PLAYER")]
  public void Add(PlayerData playerData)
  {
    ++this.Count;
    this.Age = playerData.Age;
    this.Rating += (int) playerData.Rating;
    this.Potential += (int) playerData.SupposedPotential;
    switch (playerData.BasicPosition)
    {
      case BasicPosition.Keeper:
        ++this.GoalKeepers;
        break;
      case BasicPosition.Defender:
        ++this.Defenders;
        break;
      case BasicPosition.Midfielder:
        ++this.Midfielders;
        break;
      case BasicPosition.Forward:
        ++this.Attackers;
        break;
    }
  }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.Season, (object) this.Count, (object) this.Age, (object) this.Rating, (object) this.Potential, (object) this.GoalKeepers, (object) this.Defenders, (object) this.Midfielders, (object) this.Attackers);
  }
}
