// Decompiled with JetBrains decompiler
// Type: Util
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class Util
{
  public static string NumberFormatter(float number) => number.ToString("n0");

  public static int[] SortArrayAscending(int[] arrayOfIDs)
  {
    int[] numArray = new int[arrayOfIDs.Length];
    for (int index = 0; index < arrayOfIDs.Length; ++index)
      numArray[index] = (int) Game.playerData(arrayOfIDs[index]).GetRating(Game.instance.CurrentDate);
    bool flag;
    do
    {
      flag = false;
      for (int index = 0; index < numArray.Length - 1; ++index)
      {
        if (numArray[index] > numArray[index + 1])
        {
          int num = numArray[index + 1];
          numArray[index + 1] = numArray[index];
          numArray[index] = num;
          flag = true;
        }
        if (numArray[index] == numArray[index + 1] && string.Compare(Game.playerData(numArray[index]).GetSurname(), Game.playerData(numArray[index + 1]).GetSurname()) == 1)
        {
          int num = numArray[index + 1];
          numArray[index + 1] = numArray[index];
          numArray[index] = num;
          flag = true;
        }
      }
    }
    while (flag);
    return numArray;
  }

  public static List<int> SortListDescending(List<int> listOfIDs)
  {
    List<int> intList1 = new List<int>();
    List<int> intList2 = new List<int>();
    List<int> intList3 = new List<int>();
    List<string> stringList1 = new List<string>();
    List<string> stringList2 = new List<string>();
    List<int> intList4 = new List<int>();
    int count = listOfIDs.Count;
    for (int index = 0; index < count; ++index)
    {
      PlayerData playerData = Game.playerData(listOfIDs[index]);
      intList2.Add((int) playerData.CacheRating);
      intList1.Add(listOfIDs[index]);
      stringList1.Add(playerData.GetSurname());
      stringList2.Add(stringList1[index]);
    }
    stringList2.Sort();
    for (int index = 0; index < stringList1.Count; ++index)
      intList4.Add(stringList2.IndexOf(stringList1[index]));
    bool flag;
    do
    {
      flag = false;
      for (int index = 0; index < intList2.Count - 1; ++index)
      {
        if (intList2[index] < intList2[index + 1])
        {
          int num1 = intList2[index + 1];
          intList2[index + 1] = intList2[index];
          intList2[index] = num1;
          int num2 = intList1[index + 1];
          intList1[index + 1] = intList1[index];
          intList1[index] = num2;
          int num3 = intList4[index + 1];
          intList4[index + 1] = intList4[index];
          intList4[index] = num3;
          flag = true;
        }
        if (intList2[index] == intList2[index + 1] && intList4[index] > intList4[index + 1])
        {
          int num4 = intList2[index + 1];
          intList2[index + 1] = intList2[index];
          intList2[index] = num4;
          int num5 = intList1[index + 1];
          intList1[index + 1] = intList1[index];
          intList1[index] = num5;
          int num6 = intList4[index + 1];
          intList4[index + 1] = intList4[index];
          intList4[index] = num6;
          flag = true;
        }
      }
    }
    while (flag);
    for (int index = 0; index < intList3.Count; ++index)
      intList1.Add(intList3[index]);
    return intList1;
  }

  public static List<int> SortListAscending(List<int> listOfIDs)
  {
    List<int> intList1 = new List<int>();
    List<int> intList2 = new List<int>();
    List<int> intList3 = new List<int>();
    List<string> stringList1 = new List<string>();
    List<string> stringList2 = new List<string>();
    List<int> intList4 = new List<int>();
    int count = listOfIDs.Count;
    for (int index = 0; index < count; ++index)
    {
      PlayerData playerData = Game.playerData(listOfIDs[index]);
      intList2.Add((int) playerData.RatingQuick);
      intList1.Add(listOfIDs[index]);
      stringList1.Add(playerData.GetSurname());
      stringList2.Add(stringList1[index]);
    }
    stringList2.Sort();
    for (int index = 0; index < stringList1.Count; ++index)
      intList4.Add(stringList2.IndexOf(stringList1[index]));
    bool flag;
    do
    {
      flag = false;
      for (int index = 0; index < intList2.Count - 1; ++index)
      {
        if (intList2[index] > intList2[index + 1])
        {
          int num1 = intList2[index + 1];
          intList2[index + 1] = intList2[index];
          intList2[index] = num1;
          int num2 = intList1[index + 1];
          intList1[index + 1] = intList1[index];
          intList1[index] = num2;
          int num3 = intList4[index + 1];
          intList4[index + 1] = intList4[index];
          intList4[index] = num3;
          flag = true;
        }
        if (intList2[index] == intList2[index + 1] && intList4[index] > intList4[index + 1])
        {
          int num4 = intList2[index + 1];
          intList2[index + 1] = intList2[index];
          intList2[index] = num4;
          int num5 = intList1[index + 1];
          intList1[index + 1] = intList1[index];
          intList1[index] = num5;
          int num6 = intList4[index + 1];
          intList4[index + 1] = intList4[index];
          intList4[index] = num6;
          flag = true;
        }
      }
    }
    while (flag);
    for (int index = 0; index < intList3.Count; ++index)
      intList1.Add(intList3[index]);
    return intList1;
  }

  public static void ForceGarbageCollection()
  {
    Resources.UnloadUnusedAssets();
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }
}
