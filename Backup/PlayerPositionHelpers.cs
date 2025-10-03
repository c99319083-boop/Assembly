// Decompiled with JetBrains decompiler
// Type: PlayerPositionHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class PlayerPositionHelpers
{
  public static List<PlayerPosition> GetAllPositions()
  {
    return new List<PlayerPosition>()
    {
      PlayerPosition.GK,
      PlayerPosition.DL,
      PlayerPosition.DC,
      PlayerPosition.DR,
      PlayerPosition.DML,
      PlayerPosition.DMC,
      PlayerPosition.DMR,
      PlayerPosition.ML,
      PlayerPosition.MC,
      PlayerPosition.MR,
      PlayerPosition.AML,
      PlayerPosition.AMC,
      PlayerPosition.AMR,
      PlayerPosition.FL,
      PlayerPosition.FC,
      PlayerPosition.FR
    };
  }
}
