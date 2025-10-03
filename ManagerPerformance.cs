// Decompiled with JetBrains decompiler
// Type: ManagerPerformance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class ManagerPerformance
{
  internal Dictionary<int, float> ManagerScore { get; set; } = new Dictionary<int, float>();

  internal void Reset() => this.ManagerScore.Clear();

  internal float GetManagerScore(int managerId) => this.ManagerScore[managerId];

  internal void UpdateManagerScore(int managerId, float score)
  {
    float num;
    if (this.ManagerScore.TryGetValue(managerId, out num))
      this.ManagerScore[managerId] = num + score;
    else
      this.ManagerScore[managerId] = score;
  }

  internal List<int> GetTopManagers(int numManagers)
  {
    return this.ManagerScore.GetKeysInValueDescendingOrder<int, float>(numManagers);
  }
}
