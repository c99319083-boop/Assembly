// Decompiled with JetBrains decompiler
// Type: ColorMine.ColorSpaces.ColorSpace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ColorMine.ColorSpaces.Comparisons;

#nullable disable
namespace ColorMine.ColorSpaces;

public abstract class ColorSpace : IColorSpace
{
  public abstract void Initialize(IRgb color);

  public abstract IRgb ToRgb();

  public double Compare(IColorSpace compareToValue, IColorSpaceComparison comparer)
  {
    return comparer.Compare((IColorSpace) this, compareToValue);
  }

  public T To<T>() where T : IColorSpace, new()
  {
    if (typeof (T) == this.GetType())
      return (T) this.MemberwiseClone();
    T obj = new T();
    obj.Initialize(this.ToRgb());
    return obj;
  }
}
