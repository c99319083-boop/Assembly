// Decompiled with JetBrains decompiler
// Type: BestPlayerDictionary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class BestPlayerDictionary
{
  public Dictionary<int, BestPlayer> List = new Dictionary<int, BestPlayer>();

  public void Add(int key, BestPlayer value) => this.List.Add(key, value);

  public BestPlayer this[int key]
  {
    get => this.List[key];
    set => this.List[key] = value;
  }

  public int Count() => this.List.Count;

  public bool ContainsKey(int key) => this.List.ContainsKey(key);
}
