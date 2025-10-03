// Decompiled with JetBrains decompiler
// Type: ListExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public static class ListExtensions
{
  public static T RandomElement<T>(this List<T> list)
  {
    int index = Game.instance.Random.GetRand() % list.Count;
    return list[index];
  }

  public static void Shuffle<T>(this IList<T> list) => list.SeededShuffle<T>();

  public static void SeededShuffle<T>(this IList<T> list)
  {
    int count = list.Count;
    while (count-- > 0)
    {
      int index = (int) (Game.instance.Random.GetRand(0.0, 1.0) * (double) count) | 0;
      T obj = list[count];
      list[count] = list[index];
      list[index] = obj;
    }
  }

  public static List<T> Slice<T>(this List<T> collection, int start, int count)
  {
    return collection.GetRange(start, count);
  }

  public static List<T> Splice<T>(this List<T> source, int index, int count)
  {
    List<T> range = source.GetRange(index, count);
    source.RemoveRange(index, count);
    return range;
  }

  public static T Pop<T>(this List<T> list)
  {
    T obj = list.Count > 0 ? list[0] : throw new Exception("Trying to pop from an empty list");
    list.RemoveAt(0);
    return obj;
  }

  public static void RemoveDuplicates<T>(this List<T> list)
  {
    for (int index1 = list.Count - 1; index1 >= 0; --index1)
    {
      for (int index2 = 0; index2 < index1; ++index2)
      {
        if (list[index1].Equals((object) list[index2]))
        {
          list.RemoveAt(index1);
          break;
        }
      }
    }
  }
}
