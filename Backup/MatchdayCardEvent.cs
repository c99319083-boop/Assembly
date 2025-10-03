// Decompiled with JetBrains decompiler
// Type: MatchdayCardEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;

#nullable disable
public class MatchdayCardEvent : MatchdayUIEventBase
{
  public bool WasHome;
  public int PlayerGettingCard;
  public float Time;
  public bool RedCard;

  public MatchdayCardEvent(bool home, int Player, float Time, bool isRed)
  {
    this.Time = Time;
    this.WasHome = home;
    this.PlayerGettingCard = Player;
    this.RedCard = isRed;
  }
}
