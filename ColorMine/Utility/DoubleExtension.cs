// Decompiled with JetBrains decompiler
// Type: ColorMine.Utility.DoubleExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.Utility;

public static class DoubleExtension
{
  private const double DefaultPrecision = 0.0001;

  internal static bool BasicallyEqualTo(this double a, double b)
  {
    return DoubleExtension.BasicallyEqualTo(a, b, 0.0001);
  }

  internal static bool BasicallyEqualTo(this double a, double b, double precision)
  {
    return Math.Abs(a - b) <= precision;
  }
}
