// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LeagueAgeGroupRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LeagueAgeGroupRec
{
  public string League { get; set; } = "";

  public string AgeGroup { get; set; } = "";

  public int LowestRating { get; set; }

  public int HighestRating { get; set; }

  public int AverageRating { get; set; }

  public int LowestPotential { get; set; }

  public int HighestPotential { get; set; }

  public int AveragePotential { get; set; }

  public int LowestValue { get; set; }

  public int HighestValue { get; set; }

  public long AverageValue { get; set; }

  public int LowestWageBill { get; set; }

  public int HighestWageBill { get; set; }

  public long AverageWageBill { get; set; }

  public int Count { get; set; }

  public void Check(PlayerData playerData)
  {
    int ratingQuick = (int) playerData.RatingQuick;
    this.HighestRating = Math.Max(ratingQuick, this.HighestRating);
    this.LowestRating = Math.Min(ratingQuick, this.LowestRating);
    this.AverageRating += ratingQuick;
    int generatedPotential = (int) playerData.GeneratedPotential;
    this.HighestPotential = Math.Max(generatedPotential, this.HighestPotential);
    this.LowestPotential = Math.Min(generatedPotential, this.LowestPotential);
    this.AveragePotential += generatedPotential;
    int val1 = playerData.Value;
    this.HighestValue = Math.Max(val1, this.HighestValue);
    this.LowestValue = Math.Min(val1, this.LowestValue);
    this.AverageValue += (long) val1;
    ++this.Count;
  }

  public void AddRow(SQLiteCommand command)
  {
    this.AveragePotential /= this.Count;
    this.AverageRating /= this.Count;
    this.AverageValue /= (long) this.Count;
    command.AddRow((object) this.League, (object) this.AgeGroup, (object) this.LowestRating, (object) this.HighestRating, (object) this.AverageRating, (object) this.LowestPotential, (object) this.HighestPotential, (object) this.AveragePotential, (object) this.LowestValue, (object) this.HighestValue, (object) this.AverageValue, (object) this.LowestWageBill, (object) this.HighestWageBill, (object) this.AverageWageBill);
  }
}
