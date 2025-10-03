// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Cmyk
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Conversions;

#nullable disable
namespace ColorMine.ColorSpaces;

public class Cmyk : ColorSpace, ICmyk, IColorSpace
{
  public double C { get; set; }

  public double M { get; set; }

  public double Y { get; set; }

  public double K { get; set; }

  public override void Initialize(IRgb color) => CmykConverter.ToColorSpace(color, (ICmyk) this);

  public override IRgb ToRgb() => CmykConverter.ToColor((ICmyk) this);
}
