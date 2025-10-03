// Decompiled with JetBrains decompiler
// Type: ContinentalSeasonLogDictionary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class ContinentalSeasonLogDictionary
{
  public System.Collections.Generic.Dictionary<string, short> Dictionary = new System.Collections.Generic.Dictionary<string, short>();

  public void Add(string seasonId, short clubId) => this.Dictionary[seasonId] = clubId;

  public void Remove(string seasonId) => this.Dictionary.Remove(seasonId);

  public short this[string seasonId]
  {
    get => this.Dictionary[seasonId];
    set => this.Dictionary[seasonId] = value;
  }

  public int Count() => this.Dictionary.Count;

  public bool ContainsKey(string key) => this.Dictionary.ContainsKey(key);

  public System.Collections.Generic.Dictionary<string, short>.KeyCollection Keys()
  {
    return this.Dictionary.Keys;
  }
}
