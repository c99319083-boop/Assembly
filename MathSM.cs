// Decompiled with JetBrains decompiler
// Type: MathSM
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class MathSM
{
  public static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
  {
    if (min.CompareTo(max) > 0)
      throw new Exception("Min must be less than Max");
    if (value.CompareTo(max) > 0)
      return max;
    return value.CompareTo(min) < 0 ? min : value;
  }

  public static bool NearlyEqual(float a, float b, float tolerance = 0.0001f)
  {
    return (double) Math.Abs(a - b) <= (double) tolerance;
  }
}
