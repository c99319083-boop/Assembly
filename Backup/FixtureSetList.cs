// Decompiled with JetBrains decompiler
// Type: FixtureSetList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class FixtureSetList
{
  public System.Collections.Generic.List<FixtureSet> List { get; set; } = new System.Collections.Generic.List<FixtureSet>();

  public void Add(FixtureSet list) => this.List.Add(list);

  public FixtureSet this[int index]
  {
    get => this.List[index];
    set => this.List[index] = value;
  }

  public void Insert(int i, FixtureSet set) => this.List.Insert(i, set);

  public int Count() => this.List.Count;
}
