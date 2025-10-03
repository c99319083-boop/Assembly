// Decompiled with JetBrains decompiler
// Type: MultiKeyDictionary`3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class MultiKeyDictionary<T1, T2, T3> : Dictionary<T1, Dictionary<T2, T3>>
{
  public new Dictionary<T2, T3> this[T1 key]
  {
    get
    {
      if (!this.ContainsKey(key))
        this.Add(key, new Dictionary<T2, T3>());
      Dictionary<T2, T3> dictionary;
      this.TryGetValue(key, out dictionary);
      return dictionary;
    }
  }

  public bool ContainsKey(T1 key1, T2 key2)
  {
    Dictionary<T2, T3> dictionary;
    this.TryGetValue(key1, out dictionary);
    return dictionary != null && dictionary.ContainsKey(key2);
  }
}
