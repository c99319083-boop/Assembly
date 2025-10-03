// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.IColorSpace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Comparisons;

#nullable disable
namespace ColorMine.ColorSpaces;

public interface IColorSpace
{
  void Initialize(IRgb color);

  IRgb ToRgb();

  T To<T>() where T : IColorSpace, new();

  double Compare(IColorSpace compareToValue, IColorSpaceComparison comparer);
}
