// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.LabConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class LabConverter
{
  private const double RefX = 95.047;
  private const double RefY = 100.0;
  private const double RefZ = 108.883;

  internal static void ToColorSpace(IRgb color, ILab item)
  {
    Xyz xyz = new Xyz();
    xyz.Initialize(color);
    double num1 = LabConverter.PivotXyz(xyz.X / 95.047);
    double num2 = LabConverter.PivotXyz(xyz.Y / 100.0);
    double num3 = LabConverter.PivotXyz(xyz.Z / 108.883);
    item.L = Math.Max(0.0, 116.0 * num2 - 16.0);
    item.A = 500.0 * (num1 - num2);
    item.B = 200.0 * (num2 - num3);
  }

  internal static IRgb ToColor(ILab item)
  {
    double x1 = (item.L + 16.0) / 116.0;
    double x2 = item.A / 500.0 + x1;
    double x3 = x1 - item.B / 200.0;
    double num1 = Math.Pow(x1, 3.0) > 0.008856 ? Math.Pow(x1, 3.0) : (x1 - 0.0) / 7.787;
    double num2 = Math.Pow(x2, 3.0) > 0.008856 ? Math.Pow(x2, 3.0) : (x2 - 0.0) / 7.787;
    double num3 = Math.Pow(x3, 3.0) > 0.008856 ? Math.Pow(x3, 3.0) : (x3 - 0.0) / 7.787;
    return new Xyz()
    {
      X = (95.047 * num2),
      Y = (100.0 * num1),
      Z = (108.883 * num3)
    }.ToRgb();
  }

  private static double PivotXyz(double n)
  {
    double num = LabConverter.CubicRoot(n);
    return n <= 0.008856 ? 7.787 * n + 0.0 : num;
  }

  private static double CubicRoot(double n) => Math.Pow(n, 1.0 / 3.0);
}
