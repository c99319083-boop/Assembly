// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.LchConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class LchConverter
{
  internal static void ToColorSpace(IRgb color, ILch item)
  {
    Lab lab = color.To<Lab>();
    double num1 = Math.Atan2(lab.B, lab.A);
    double num2 = num1 <= 0.0 ? 360.0 - Math.Abs(num1) / Math.PI * 180.0 : num1 / Math.PI * 180.0;
    item.L = lab.L;
    item.C = Math.Sqrt(Math.Pow(lab.A, 2.0) + Math.Pow(lab.B, 2.0));
    item.H = num2 % 360.0;
  }

  internal static IRgb ToColor(ILch item)
  {
    double num = Math.PI * item.H / 180.0;
    return (IRgb) new Lab()
    {
      L = item.L,
      A = (Math.Cos(num) * item.C),
      B = (Math.Sin(num) * item.C)
    }.To<Rgb>();
  }
}
