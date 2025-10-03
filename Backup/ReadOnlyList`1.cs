// Decompiled with JetBrains decompiler
// Type: ReadOnlyList`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ReadOnlyList<T>
{
  protected List<T> list;

  public T this[int index] => this.list[index];

  public int Count => this.list.Count;

  public ReadOnlyList(List<T> list)
  {
    this.list = list ?? throw new ArgumentNullException(nameof (list));
  }

  public List<T>.Enumerator GetEnumerator() => this.list.GetEnumerator();

  public virtual bool Contains(T item) => this.list.Contains(item);
}
