// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.HslConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.Utility;
using UnityEngine;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class HslConverter
{
  internal static void ToColorSpace(IRgb color, IHsl item)
  {
    float a = (float) (color.R / (double) byte.MaxValue);
    float b1 = (float) (color.G / (double) byte.MaxValue);
    float b2 = (float) (color.B / (double) byte.MaxValue);
    float num1 = Mathf.Min(Mathf.Min(a, b1), b2);
    float num2 = Mathf.Max(Mathf.Max(a, b1), b2);
    float num3 = num2 - num1;
    float num4 = 0.0f;
    float num5 = 0.0f;
    float num6 = (float) (((double) num2 + (double) num1) / 2.0);
    if ((double) num3 != 0.0)
    {
      num5 = (double) num6 >= 0.5 ? num3 / (2f - num2 - num1) : num3 / (num2 + num1);
      if ((double) a == (double) num2)
        num4 = (b1 - b2) / num3;
      else if ((double) b1 == (double) num2)
        num4 = (float) (2.0 + ((double) b2 - (double) a) / (double) num3);
      else if ((double) b2 == (double) num2)
        num4 = (float) (4.0 + ((double) a - (double) b1) / (double) num3);
    }
    item.H = (double) num4;
    item.S = (double) num5;
    item.L = (double) num6;
  }

  internal static IRgb ToColor(IHsl item)
  {
    double temp3 = item.H / 360.0;
    double num1 = 0.0;
    double num2 = 0.0;
    double num3 = 0.0;
    double a1 = item.S / 100.0;
    double a2 = item.L / 100.0;
    if (!DoubleExtension.BasicallyEqualTo(a2, 0.0))
    {
      if (DoubleExtension.BasicallyEqualTo(a1, 0.0))
      {
        double num4;
        num3 = num4 = a2;
        num2 = num4;
        num1 = num4;
      }
      else
      {
        double temp2 = a2 < 0.5 ? a2 * (1.0 + a1) : a2 + a1 - a2 * a1;
        double temp1 = 2.0 * a2 - temp2;
        num1 = HslConverter.GetColorComponent(temp1, temp2, temp3 + 1.0 / 3.0);
        num2 = HslConverter.GetColorComponent(temp1, temp2, temp3);
        num3 = HslConverter.GetColorComponent(temp1, temp2, temp3 - 1.0 / 3.0);
      }
    }
    return (IRgb) new Rgb()
    {
      R = ((double) byte.MaxValue * num1),
      G = ((double) byte.MaxValue * num2),
      B = ((double) byte.MaxValue * num3)
    };
  }

  private static double GetColorComponent(double temp1, double temp2, double temp3)
  {
    temp3 = HslConverter.MoveIntoRange(temp3);
    if (temp3 < 1.0 / 6.0)
      return temp1 + (temp2 - temp1) * 6.0 * temp3;
    if (temp3 < 0.5)
      return temp2;
    return temp3 < 2.0 / 3.0 ? temp1 + (temp2 - temp1) * (2.0 / 3.0 - temp3) * 6.0 : temp1;
  }

  private static double MoveIntoRange(double temp3)
  {
    if (temp3 < 0.0)
      return temp3 + 1.0;
    return temp3 > 1.0 ? temp3 - 1.0 : temp3;
  }
}
