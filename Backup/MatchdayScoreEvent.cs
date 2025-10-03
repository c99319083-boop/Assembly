// Decompiled with JetBrains decompiler
// Type: MatchdayScoreEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;

#nullable disable
public class MatchdayScoreEvent : MatchdayUIEventBase
{
  public bool WasHome;
  public int PlayerScored;
  public float Time;

  public MatchdayScoreEvent(bool homeScored, int Player, float Time)
  {
    this.Time = Time;
    this.WasHome = homeScored;
    this.PlayerScored = Player;
  }
}
