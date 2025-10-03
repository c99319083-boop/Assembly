// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.XyzConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class XyzConverter
{
  internal static void ToColorSpace(IRgb color, IXyz item)
  {
    double num1 = XyzConverter.PivotRgb(color.R / (double) byte.MaxValue);
    double num2 = XyzConverter.PivotRgb(color.G / (double) byte.MaxValue);
    double num3 = XyzConverter.PivotRgb(color.B / (double) byte.MaxValue);
    item.X = num1 * 0.4124 + num2 * 0.3576 + num3 * 0.1805;
    item.Y = num1 * 0.2126 + num2 * (447.0 / 625.0) + num3 * 0.0722;
    item.Z = num1 * 0.0193 + num2 * 0.1192 + num3 * 0.9505;
  }

  internal static IRgb ToColor(IXyz item)
  {
    double num1 = item.X / 100.0;
    double num2 = item.Y / 100.0;
    double num3 = item.Z / 100.0;
    double x1 = num1 * 3.2406 + num2 * -1.5372 + num3 * -0.4986;
    double x2 = num1 * -0.9689 + num2 * 1.8758 + num3 * 0.0415;
    double x3 = num1 * 0.0557 + num2 * -0.204 + num3 * 1.057;
    double n1 = x1 > 0.0031308 ? 1.055 * Math.Pow(x1, 5.0 / 12.0) - 0.055 : 12.92 * x1;
    double n2 = x2 > 0.0031308 ? 1.055 * Math.Pow(x2, 5.0 / 12.0) - 0.055 : 12.92 * x2;
    double n3 = x3 > 0.0031308 ? 1.055 * Math.Pow(x3, 5.0 / 12.0) - 0.055 : 12.92 * x3;
    return (IRgb) new Rgb()
    {
      R = (double) XyzConverter.ToRgb(n1),
      G = (double) XyzConverter.ToRgb(n2),
      B = (double) XyzConverter.ToRgb(n3)
    };
  }

  private static int ToRgb(double n)
  {
    return Math.Min((int) byte.MaxValue, Math.Max(0, (int) (n * (double) byte.MaxValue)));
  }

  private static double PivotRgb(double n)
  {
    return (n > 0.04045 ? Math.Pow((n + 0.055) / 1.055, 2.4) : n / 12.92) * 100.0;
  }
}
