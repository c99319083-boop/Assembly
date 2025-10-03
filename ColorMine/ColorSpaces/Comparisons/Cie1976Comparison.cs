// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Comparisons.Cie1976Comparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ColorMine.ColorSpaces.Comparisons;

public class Cie1976Comparison : IDeltaEComparison, IColorSpaceComparison
{
  public double Compare(IColorSpace colorA, IColorSpace colorB)
  {
    Lab lab1 = colorA.To<Lab>();
    Lab lab2 = colorB.To<Lab>();
    return Math.Sqrt(Cie1976Comparison.Distance(lab1.L, lab2.L) + Cie1976Comparison.Distance(lab1.A, lab2.A) + Cie1976Comparison.Distance(lab1.B, lab2.B));
  }

  private static double Distance(double a, double b) => Math.Pow(a - b, 2.0);
}
