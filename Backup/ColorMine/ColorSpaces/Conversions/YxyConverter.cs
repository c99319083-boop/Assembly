// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.YxyConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.Utility;

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class YxyConverter
{
  internal static void ToColorSpace(IRgb color, IYxy item)
  {
    Xyz xyz = new Xyz();
    xyz.Initialize(color);
    item.Y1 = xyz.Y;
    double a1 = xyz.X + xyz.Y + xyz.Z;
    item.X = DoubleExtension.BasicallyEqualTo(a1, 0.0) ? 0.0 : xyz.X / a1;
    double a2 = xyz.X + xyz.Y + xyz.Z;
    item.Y2 = DoubleExtension.BasicallyEqualTo(a2, 0.0) ? 0.0 : xyz.Y / (xyz.X + xyz.Y + xyz.Z);
  }

  internal static IRgb ToColor(IYxy item)
  {
    return new Xyz()
    {
      X = (item.X * (item.Y1 / item.Y2)),
      Y = item.Y1,
      Z = ((1.0 - item.X - item.Y2) * (item.Y1 / item.Y2))
    }.ToRgb();
  }
}
