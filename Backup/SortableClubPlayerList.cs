// Decompiled with JetBrains decompiler
// Type: SortableClubPlayerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SortableClubPlayerList
{
  private static List<PlayerData> _players { get; } = new List<PlayerData>();

  public PlayerData this[int key] => SortableClubPlayerList._players[key];

  public void Add(PlayerData Value) => SortableClubPlayerList._players.Add(Value);

  public int Count => SortableClubPlayerList._players.Count;

  public void Clear() => SortableClubPlayerList._players.Clear();

  public List<PlayerData> Sort(Comparison<PlayerData> comparison)
  {
    SortableClubPlayerList._players.Sort(comparison);
    return SortableClubPlayerList._players;
  }

  public int IndexOf(int playerId)
  {
    for (int index = 0; index < SortableClubPlayerList._players.Count; ++index)
    {
      if (SortableClubPlayerList._players[index].Id == playerId)
        return index;
    }
    return -1;
  }
}
