// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.CmykConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.Utility;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class CmykConverter
{
  internal static void ToColorSpace(IRgb color, ICmyk item)
  {
    Cmy cmy = new Cmy();
    cmy.Initialize(color);
    double a = 1.0;
    if (cmy.C < a)
      a = cmy.C;
    if (cmy.M < a)
      a = cmy.M;
    if (cmy.Y < a)
      a = cmy.Y;
    item.K = a;
    if (DoubleExtension.BasicallyEqualTo(a, 1.0))
    {
      item.C = 0.0;
      item.M = 0.0;
      item.Y = 0.0;
    }
    else
    {
      item.C = (cmy.C - a) / (1.0 - a);
      item.M = (cmy.M - a) / (1.0 - a);
      item.Y = (cmy.Y - a) / (1.0 - a);
    }
  }

  internal static IRgb ToColor(ICmyk item)
  {
    return new Cmy()
    {
      C = (item.C * (1.0 - item.K) + item.K),
      M = (item.M * (1.0 - item.K) + item.K),
      Y = (item.Y * (1.0 - item.K) + item.K)
    }.ToRgb();
  }
}
