// Decompiled with JetBrains decompiler
// Type: BestTeamDictionary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class BestTeamDictionary
{
  internal int SeasonId;
  internal int Month;
  internal int CompetitionId;
  public Dictionary<int, PlayerForBestTeamList> List = new Dictionary<int, PlayerForBestTeamList>();

  public void Add(int key, PlayerForBestTeamList value) => this.List.Add(key, value);

  public PlayerForBestTeamList this[int key]
  {
    get => this.List[key];
    set => this.List[key] = value;
  }

  public bool ContainsKey(int key) => this.List.ContainsKey(key);

  public int Count
  {
    get
    {
      int count = 0;
      foreach (PlayerForBestTeamList playerForBestTeamList in this.List.Values)
        count += playerForBestTeamList.Count();
      return count;
    }
  }
}
