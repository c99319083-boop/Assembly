// Decompiled with JetBrains decompiler
// Type: ReadOnlyListExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class ReadOnlyListExtensions
{
  public static void AddRange<T>(this List<T> list, ReadOnlyList<T> readOnlyList)
  {
    foreach (T obj in readOnlyList)
      list.Add(obj);
  }
}
