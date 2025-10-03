// Decompiled with JetBrains decompiler
// Type: AspectRatioCalculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AspectRatioCalculator
{
  public static string GetAspectRatio(int width, int height)
  {
    int num = width * height / AspectRatioCalculator.LowestCommonMultiple(width, height);
    return $"{width / num}:{height / num}";
  }

  private static int GreatestCommonDivisor(int a, int b)
  {
    while (b != 0)
    {
      int num = b;
      b = a % b;
      a = num;
    }
    return a;
  }

  private static int LowestCommonMultiple(int a, int b)
  {
    return a / AspectRatioCalculator.GreatestCommonDivisor(a, b) * b;
  }
}
