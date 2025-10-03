// Decompiled with JetBrains decompiler
// Type: MatchdayShotEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;

#nullable disable
public class MatchdayShotEvent : MatchdayUIEventBase
{
  public bool WasHome;
  public bool OnTarget;
  public bool Blocked;
  public int PlayerShooting;
  public float Time;
  public bool LeadsToGoal;

  public MatchdayShotEvent(
    bool homeScored,
    int Player,
    float Time,
    bool onTarget,
    bool blocked,
    bool leadsToGoal)
  {
    this.Time = Time;
    this.WasHome = homeScored;
    this.PlayerShooting = Player;
    this.OnTarget = onTarget;
    this.Blocked = blocked;
    this.LeadsToGoal = leadsToGoal;
  }
}
