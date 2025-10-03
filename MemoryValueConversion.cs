// Decompiled with JetBrains decompiler
// Type: MemoryValueConversion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public static class MemoryValueConversion
{
  private const long OneKb = 1024 /*0x0400*/;
  private const long OneMb = 1048576 /*0x100000*/;
  private const long OneGb = 1073741824 /*0x40000000*/;
  private const long OneTb = 1099511627776 /*0x010000000000*/;

  public static string ToPrettySize(this int value, int decimalPlaces = 0)
  {
    return ((long) value).ToPrettySize(decimalPlaces);
  }

  public static string ToPrettySize(this long value, int decimalPlaces = 0)
  {
    double num1 = Math.Round((double) value / 1099511627776.0, decimalPlaces);
    Math.Round((double) value / 1073741824.0, decimalPlaces);
    double num2 = Math.Round((double) value / 1048576.0, decimalPlaces);
    double num3 = Math.Round((double) value / 1024.0, decimalPlaces);
    if (num1 > 1.0)
      return $"{num1}Tb";
    if (num2 > 1.0)
      return $"{num2}Mb";
    return num3 <= 1.0 ? $"{Math.Round((double) value, decimalPlaces)}B" : $"{num3}Kb";
  }
}
