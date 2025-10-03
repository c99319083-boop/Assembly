// Decompiled with JetBrains decompiler
// Type: ScoutManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ScoutManager
{
  public Dictionary<int, Scout> g_Scouts { get; set; } = new Dictionary<int, Scout>();

  public List<ScoutSearch> g_ScoutingSearch { get; set; } = new List<ScoutSearch>();

  public ScoutSearch g_lastScoutSearch { get; set; } = new ScoutSearch();

  public List<int> g_lastScoutCountries { get; set; } = new List<int>();

  public Dictionary<int, ScoutedAttributesPlayer> g_PlayersScouted { get; set; } = new Dictionary<int, ScoutedAttributesPlayer>();

  public bool HasScoutReady()
  {
    foreach (Scout scout in this.g_Scouts.Values)
    {
      if (scout.GetCurrentSearch() == null)
        return true;
    }
    return false;
  }

  public Scout GetScoutAtIndex(int index)
  {
    int num = 0;
    foreach (KeyValuePair<int, Scout> gScout in this.g_Scouts)
    {
      if (num == index)
        return gScout.Value;
      ++num;
    }
    return (Scout) null;
  }
}
