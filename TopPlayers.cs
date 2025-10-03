// Decompiled with JetBrains decompiler
// Type: TopPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class TopPlayers
{
  private List<PlayerData> Players { get; } = new List<PlayerData>(15);

  private int AverageRating { get; set; }

  private int AverageAge { get; set; }

  public TopPlayers(PlayerSquad playerSquad)
  {
    playerSquad.GetTop15Players(this.Players);
    this.Calculate();
  }

  private void Calculate()
  {
    foreach (PlayerData player in this.Players)
    {
      this.AverageRating += (int) player.Rating;
      this.AverageAge += player.Age;
    }
    this.AverageRating /= 15;
    this.AverageAge /= 15;
  }

  public int RatingGrowth(PlayerData playerAdded)
  {
    this.Players.Sort((Comparison<PlayerData>) ((a, b) => (int) b.Rating - (int) a.Rating));
    this.Calculate();
    if (this.Players.Count > 14)
      this.Players.RemoveAt(14);
    this.Players.Add(playerAdded);
    int averageRating = this.AverageRating;
    this.Calculate();
    return this.AverageRating - averageRating;
  }
}
