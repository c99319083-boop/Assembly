// Decompiled with JetBrains decompiler
// Type: CandidateList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class CandidateList
{
  public List<PlayerData> players = new List<PlayerData>();

  public PlayerData this[int i] => this.players[i];

  public void Clear() => this.players.Clear();

  public int Count => this.players.Count;

  public void Add(PlayerData player)
  {
    if (this.Contains(player.Id))
      return;
    this.players.Add(player);
  }

  public void Sort()
  {
    this.players.Sort((Comparison<PlayerData>) ((a, b) => (int) b.CacheRating - (int) a.CacheRating));
  }

  private bool Contains(int playerId)
  {
    for (int index = 0; index < this.players.Count; ++index)
    {
      if (this.players[index].Id == playerId)
        return true;
    }
    return false;
  }
}
