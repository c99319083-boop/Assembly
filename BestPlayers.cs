// Decompiled with JetBrains decompiler
// Type: BestPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class BestPlayers
{
  internal List<int> PlayerIdList { get; set; } = new List<int>();

  internal List<float> AveragePerformanceList { get; set; } = new List<float>();

  internal int Count => this.PlayerIdList.Count<int>();

  internal void Add(int playerId, float averagePerformance)
  {
    if (this.Contains(playerId))
      return;
    this.PlayerIdList.Add(playerId);
    this.AveragePerformanceList.Add(averagePerformance);
  }

  private bool Contains(int requestedPlayerId)
  {
    bool flag = false;
    foreach (int playerId in this.PlayerIdList)
    {
      if (playerId == requestedPlayerId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }
}
