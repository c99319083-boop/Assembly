// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.Lab
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Conversions;

#nullable disable
namespace ColorMine.ColorSpaces;

public class Lab : ColorSpace, ILab, IColorSpace
{
  public double L { get; set; }

  public double A { get; set; }

  public double B { get; set; }

  public override void Initialize(IRgb color) => LabConverter.ToColorSpace(color, (ILab) this);

  public override IRgb ToRgb() => LabConverter.ToColor((ILab) this);
}
