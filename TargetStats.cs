// Decompiled with JetBrains decompiler
// Type: TargetStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TargetStats
{
  public float AverageFirstTeamRating { get; set; }

  public float AverageSquadRating { get; set; }

  public float AverageFirstTeamAge { get; set; }

  public float AverageSquadAge { get; set; }

  public void SetFromSquadStats(SquadStats squadStats)
  {
    this.AverageFirstTeamRating = squadStats.AverageFirstTeamRating;
    this.AverageSquadRating = squadStats.AverageSquadRating;
    this.AverageFirstTeamAge = squadStats.AverageFirstTeamAge;
    this.AverageSquadAge = squadStats.AverageSquadAge;
  }
}
