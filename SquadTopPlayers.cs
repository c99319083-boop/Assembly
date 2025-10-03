// Decompiled with JetBrains decompiler
// Type: SquadTopPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SquadTopPlayers
{
  private const int DefaultPlayerCount = 25;
  private PlayerSquad playerSquad;

  internal void Init(PlayerSquad playerSquad) => this.playerSquad = playerSquad;

  internal void GetPlayers(List<PlayerData> list, int numPlayers = 25)
  {
    int index = this.playerSquad.Players.Count - 1;
    for (numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count); numPlayers > 0; --numPlayers)
    {
      list.Add(this.playerSquad.Players[index]);
      --index;
    }
  }

  internal bool Contains(int playerId, int numPlayers = 25)
  {
    bool flag = false;
    int index = this.playerSquad.Players.Count - 1;
    for (numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count); numPlayers > 0; --numPlayers)
    {
      if (this.playerSquad.Players[index].Id == playerId)
      {
        flag = true;
        break;
      }
      --index;
    }
    return flag;
  }

  internal long TotalValue(int numPlayers = 25)
  {
    long num = 0;
    int index = this.playerSquad.Players.Count - 1;
    for (numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count); numPlayers > 0; --numPlayers)
    {
      num += (long) this.playerSquad.Players[index].Value;
      --index;
    }
    return num;
  }

  internal int AverageRating(int numPlayers = 25)
  {
    int num = 0;
    int index1 = this.playerSquad.Players.Count - 1;
    numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count);
    for (int index2 = numPlayers; index2 > 0; --index2)
    {
      num += (int) this.playerSquad.Players[index1].CacheRating;
      --index1;
    }
    return numPlayers > 0 ? num / numPlayers : 0;
  }

  internal int AverageDisplayRating(int numPlayers = 25)
  {
    int num = 0;
    int index1 = this.playerSquad.Players.Count - 1;
    numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count);
    for (int index2 = numPlayers; index2 > 0; --index2)
    {
      num += this.playerSquad.Players[index1].DisplayRating;
      --index1;
    }
    return numPlayers > 0 ? num / numPlayers : 0;
  }

  internal int AverageAge(int numPlayers = 25)
  {
    int num = 0;
    int index1 = this.playerSquad.Players.Count - 1;
    numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count);
    for (int index2 = numPlayers; index2 > 0; --index2)
    {
      num += this.playerSquad.Players[index1].Age;
      --index1;
    }
    return numPlayers > 0 ? num / numPlayers : 0;
  }

  internal int PositionCount(PlayerPosition position, int numPlayers = 25)
  {
    int num = 0;
    int index = this.playerSquad.Players.Count - 1;
    for (numPlayers = Math.Min(numPlayers, this.playerSquad.Players.Count); numPlayers > 0; --numPlayers)
    {
      if (((PlayerPosition) this.playerSquad.Players[index].Position & position) != PlayerPosition.None)
        ++num;
      --index;
    }
    return num;
  }
}
