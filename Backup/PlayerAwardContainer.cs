// Decompiled with JetBrains decompiler
// Type: PlayerAwardContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerAwardContainer
{
  public int playerId { get; set; }

  public short clubId { get; set; }

  public AwardType awardType { get; set; }

  public int month { get; set; }

  public string seasonID { get; set; }

  public int compType { get; set; }

  public int compId { get; set; }
}
