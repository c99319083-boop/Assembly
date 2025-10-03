// Decompiled with JetBrains decompiler
// Type: ListInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ListInt
{
  public System.Collections.Generic.List<int> List { get; set; } = new System.Collections.Generic.List<int>();

  public void Add(int list) => this.List.Add(list);

  public int this[int index]
  {
    get => this.List[index];
    set => this.List[index] = value;
  }

  public int Count() => this.List.Count;

  public bool Contains(int value) => this.List.Contains(value);

  public void RemoveAt(int index) => this.List.RemoveAt(index);
}
