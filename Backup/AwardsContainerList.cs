// Decompiled with JetBrains decompiler
// Type: AwardsContainerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AwardsContainerList
{
  public System.Collections.Generic.List<AwardsContainer> List = new System.Collections.Generic.List<AwardsContainer>();

  public void Add(AwardsContainer item) => this.List.Add(item);

  public AwardsContainer this[int index]
  {
    get => this.List[index];
    set => this.List[index] = value;
  }

  public void Insert(int i, AwardsContainer set) => this.List.Insert(i, set);

  public int Count() => this.List.Count;
}
