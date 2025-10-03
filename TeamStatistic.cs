// Decompiled with JetBrains decompiler
// Type: TeamStatistic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TeamStatistic
{
  public short TeamID { get; set; }

  public short GamesPlayed { get; set; }

  public short GamesWon { get; set; }

  public short GamesLost { get; set; }

  public short GamesDrawn { get; set; }

  public short GoalsFor { get; set; }

  public short GoalsAgainst { get; set; }

  public short Points { get; set; }

  public int GoalDifference => (int) this.GoalsFor - (int) this.GoalsAgainst;

  public TeamStatistic()
  {
  }

  public TeamStatistic(short teamID) => this.TeamID = teamID;
}
