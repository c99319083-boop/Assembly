// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.CmyConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class CmyConverter
{
  internal static void ToColorSpace(IRgb color, ICmy item)
  {
    item.C = 1.0 - color.R / (double) byte.MaxValue;
    item.M = 1.0 - color.G / (double) byte.MaxValue;
    item.Y = 1.0 - color.B / (double) byte.MaxValue;
  }

  internal static IRgb ToColor(ICmy item)
  {
    return (IRgb) new Rgb()
    {
      R = ((1.0 - item.C) * (double) byte.MaxValue),
      G = ((1.0 - item.M) * (double) byte.MaxValue),
      B = ((1.0 - item.Y) * (double) byte.MaxValue)
    };
  }
}
