// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

internal class SquadStats
{
  internal int AverageAge { get; set; }

  internal int U23Count { get; set; }

  internal int PrimeCount { get; set; }

  internal int O29Count { get; set; }

  internal int Top15Rating { get; set; }

  internal int Top15AverageAge { get; set; }

  [Conditional("LOG_CLUB")]
  public void Calculate(PlayerSquad clubSquad)
  {
    this.AverageAge = this.U23Count = this.PrimeCount = this.O29Count = this.Top15Rating = this.Top15AverageAge = 0;
    if (clubSquad.Players.Count <= 14)
      return;
    foreach (PersonData player in (ReadOnlyList<PlayerData>) clubSquad.Players)
    {
      int age = player.Age;
      this.AverageAge += age;
      if (age < 23)
        ++this.U23Count;
      else if (age > 29)
        ++this.O29Count;
      else
        ++this.PrimeCount;
    }
    this.AverageAge /= clubSquad.Players.Count;
    List<PlayerData> list = new List<PlayerData>();
    clubSquad.GetTop15Players(list);
    foreach (PlayerData playerData in list)
    {
      this.Top15Rating += (int) playerData.Rating;
      this.Top15AverageAge += playerData.Age;
    }
    this.Top15Rating /= 15;
    this.Top15AverageAge /= 15;
  }
}
