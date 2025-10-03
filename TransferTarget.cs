// Decompiled with JetBrains decompiler
// Type: TransferTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable enable
public class TransferTarget
{
  public PlayerData? PlayerToReplace { get; set; }

  public int AdjustedRating { get; set; }

  public int Age { get; set; }

  public int PositionInFormation { get; set; }

  public eTargetReason Reason { get; set; }
}
