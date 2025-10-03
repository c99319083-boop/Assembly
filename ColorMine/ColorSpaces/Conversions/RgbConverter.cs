// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Conversions.RgbConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ColorMine.ColorSpaces.Conversions;

internal static class RgbConverter
{
  internal static void ToColorSpace(IRgb color, IRgb item)
  {
    item.R = color.R;
    item.G = color.G;
    item.B = color.B;
  }

  internal static IRgb ToColor(IRgb item) => item;
}
