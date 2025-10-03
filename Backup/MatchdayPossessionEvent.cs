// Decompiled with JetBrains decompiler
// Type: MatchdayPossessionEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;

#nullable disable
public class MatchdayPossessionEvent : MatchdayUIEventBase
{
  public float StateLength;
  public TeamID TeamInPos;
  public int PlayerOnBall;

  public MatchdayPossessionEvent(float len, TeamID team, int pl)
  {
    this.StateLength = len;
    this.TeamInPos = team;
    this.PlayerOnBall = pl;
  }
}
