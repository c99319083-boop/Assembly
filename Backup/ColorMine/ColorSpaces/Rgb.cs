// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Rgb
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Conversions;

#nullable disable
namespace ColorMine.ColorSpaces;

public class Rgb : ColorSpace, IRgb, IColorSpace
{
  public double R { get; set; }

  public double G { get; set; }

  public double B { get; set; }

  public override void Initialize(IRgb color) => RgbConverter.ToColorSpace(color, (IRgb) this);

  public override IRgb ToRgb() => RgbConverter.ToColor((IRgb) this);
}
