// Decompiled with JetBrains decompiler
// Type: InternationalPlayerIdList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
internal class InternationalPlayerIdList
{
  public System.Collections.Generic.List<int> List = new System.Collections.Generic.List<int>();
  private int requiredKeepers;
  private int requiredOutfield;

  public System.Collections.Generic.List<PlayerData> PlayerList
  {
    get
    {
      return this.List.Select<int, PlayerData>((Func<int, PlayerData>) (x => Game.playerData(x))).ToList<PlayerData>();
    }
  }

  public bool RequiresPlayers => this.requiredKeepers + this.requiredOutfield > 0;

  public InternationalPlayerIdList()
  {
    this.requiredKeepers = 3;
    this.requiredOutfield = 22;
  }

  public bool Add(PlayerData playerData)
  {
    if (playerData.IsGoalKeeper && this.requiredKeepers > 0 && !this.List.Contains(playerData.Id))
    {
      this.List.Add(playerData.Id);
      --this.requiredKeepers;
      return true;
    }
    if (playerData.IsGoalKeeper || this.requiredOutfield <= 0 || this.List.Contains(playerData.Id))
      return false;
    this.List.Add(playerData.Id);
    --this.requiredOutfield;
    return true;
  }

  public void AddRange(IEnumerable<PlayerData> players)
  {
    foreach (PlayerData player in players)
      this.Add(player);
  }
}
