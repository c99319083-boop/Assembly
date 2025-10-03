// Decompiled with JetBrains decompiler
// Type: BoostTypeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public static class BoostTypeExtensions
{
  public static string Name(this BoostType boostType)
  {
    switch (boostType)
    {
      case BoostType.None:
        return "None";
      case BoostType.Fitness:
        return "Fitness";
      case BoostType.Morale:
        return "Morale";
      case BoostType.Chemistry:
        return "Chemistry";
      case BoostType.Suspension:
        return "Suspension";
      case BoostType.Injury:
        return "Injury";
      default:
        throw new Exception("BoostType not supported");
    }
  }
}
