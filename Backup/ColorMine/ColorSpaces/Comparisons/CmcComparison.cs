// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Comparisons.CmcComparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.ColorSpaces.Comparisons;

public class CmcComparison : IDeltaEComparison, IColorSpaceComparison
{
  public const double DefaultLightness = 2.0;
  public const double DefaultChroma = 1.0;
  private readonly double _lightness;
  private readonly double _chroma;

  public CmcComparison()
  {
    this._lightness = 2.0;
    this._chroma = 1.0;
  }

  public CmcComparison(double lightness = 2.0, double chroma = 1.0)
  {
    this._lightness = lightness;
    this._chroma = chroma;
  }

  public double Compare(IColorSpace colorA, IColorSpace colorB)
  {
    Lab lab1 = colorA.To<Lab>();
    Lab lab2 = colorB.To<Lab>();
    double a1 = lab1.L - lab2.L;
    double num1 = Math.Atan2(lab1.B, lab1.A);
    double x = Math.Sqrt(Math.Pow(lab1.A, 2.0) + Math.Pow(lab1.B, 2.0));
    double num2 = Math.Sqrt(Math.Pow(lab2.A, 2.0) + Math.Pow(lab2.B, 2.0));
    double num3 = x - num2;
    double a2 = Math.Sqrt(Math.Pow(lab1.A - lab2.A, 2.0) + Math.Pow(lab1.B - lab2.B, 2.0) - Math.Pow(num3, 2.0));
    double num4 = 164.0 <= num1 || num1 >= 345.0 ? 0.56 + Math.Abs(0.2 * Math.Cos(num1 + 168.0)) : 0.36 + Math.Abs(0.4 * Math.Cos(num1 + 35.0));
    double num5 = Math.Sqrt(Math.Pow(x, 4.0) / (Math.Pow(x, 4.0) + 1900.0));
    double num6 = lab1.L < 16.0 ? 0.511 : 0.040975 * lab1.L / (1.0 + 0.01765 * lab1.L);
    double num7 = 0.0638 * x / (1.0 + 0.0131 * x) + 0.638;
    double dividend1 = num7 * (num5 * num4 + 1.0 - num5);
    double dividend2 = this._lightness * num6;
    return Math.Sqrt(CmcComparison.DistanceDivided(a1, dividend2) + CmcComparison.DistanceDivided(num3, this._chroma * num7) + CmcComparison.DistanceDivided(a2, dividend1));
  }

  private static double DistanceDivided(double a, double dividend) => Math.Pow(a / dividend, 2.0);
}
