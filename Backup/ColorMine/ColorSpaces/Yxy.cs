// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Yxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Conversions;

#nullable disable
namespace ColorMine.ColorSpaces;

public class Yxy : ColorSpace, IYxy, IColorSpace
{
  public double Y1 { get; set; }

  public double X { get; set; }

  public double Y2 { get; set; }

  public override void Initialize(IRgb color) => YxyConverter.ToColorSpace(color, (IYxy) this);

  public override IRgb ToRgb() => YxyConverter.ToColor((IYxy) this);
}
