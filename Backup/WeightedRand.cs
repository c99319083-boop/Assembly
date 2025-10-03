// Decompiled with JetBrains decompiler
// Type: WeightedRand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class WeightedRand
{
  public static byte GetValue(byte[][] data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.Length; ++index)
      num1 += (int) data[index][1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Length; ++index)
    {
      num2 += (int) data[index][1];
      if (num3 < num2)
        return data[index][0];
    }
    return 0;
  }

  public static short GetValue(short[][] data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.Length; ++index)
      num1 += (int) data[index][1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Length; ++index)
    {
      num2 += (int) data[index][1];
      if (num3 < num2)
        return data[index][0];
    }
    return 0;
  }

  public static int GetValue(int[,] data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.GetLength(0); ++index)
      num1 += data[index, 1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Length; ++index)
    {
      num2 += data[index, 1];
      if (num3 < num2)
        return data[index, 0];
    }
    return 0;
  }

  public static short GetValue(short[,] data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.GetLength(0); ++index)
      num1 += (int) data[index, 1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Length; ++index)
    {
      num2 += (int) data[index, 1];
      if (num3 < num2)
        return data[index, 0];
    }
    return 0;
  }

  public static byte GetValue(byte[,] data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.GetLength(0); ++index)
      num1 += (int) data[index, 1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Length; ++index)
    {
      num2 += (int) data[index, 1];
      if (num3 < num2)
        return data[index, 0];
    }
    return 0;
  }

  public static int GetValue(List<int[]> data)
  {
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < data.Count; ++index)
      num1 += data[index][1];
    int num3 = Game.instance.Random.GetRand() % num1;
    for (int index = 0; index < data.Count; ++index)
    {
      num2 += data[index][1];
      if (num3 < num2)
        return data[index][0];
    }
    return 0;
  }
}
