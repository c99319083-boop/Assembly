// Decompiled with JetBrains decompiler
// Type: MatchdayBoostPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class MatchdayBoostPlayer
{
  public int PlayerID { get; set; }

  public float BoostAmount { get; set; }

  public byte NewRating { get; set; }

  public bool HasBeenBoosted { get; set; }

  public MatchdayBoostPlayer(int playerID) => this.PlayerID = playerID;
}
