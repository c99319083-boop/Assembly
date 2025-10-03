// Decompiled with JetBrains decompiler
// Type: TransferRatingMapper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
internal static class TransferRatingMapper
{
  public static int MapRatingToTransferRating(int rating, int age)
  {
    return Math.Clamp(age > 30 ? rating - 1 : (age < 23 ? rating + 1 : rating), 60, 99);
  }
}
