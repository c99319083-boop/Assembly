// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.IYxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ColorMine.ColorSpaces;

public interface IYxy : IColorSpace
{
  double Y1 { get; set; }

  double X { get; set; }

  double Y2 { get; set; }
}
