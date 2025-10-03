// Decompiled with JetBrains decompiler
// Type: PlayerSeasonStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PlayerSeasonStats
{
  public int SeasonID { get; set; }

  public List<StatContainer> LeagueStats { get; set; } = new List<StatContainer>();

  public List<StatContainer> CupStats { get; set; } = new List<StatContainer>();

  public List<StatContainer> ContinentalStats { get; set; } = new List<StatContainer>();

  public StatContainer AllStats { get; set; }

  public PlayerSeasonStats(PlayerData playerData, int seasonID)
  {
    this.SeasonID = seasonID;
    this.LeagueStats = playerData.CareerStats.CompetitionTypeStats(eCompetitionType.League, playerData.Id, seasonID);
    this.CupStats = playerData.CareerStats.CompetitionTypeStats(eCompetitionType.Cup, playerData.Id, seasonID);
    this.ContinentalStats = playerData.CareerStats.CompetitionTypeStats(eCompetitionType.Continental, playerData.Id, seasonID);
    this.PopulateAllStats();
  }

  private void PopulateAllStats()
  {
    this.AllStats = new StatContainer();
    this.AllStats.AddStatContainers(this.LeagueStats);
    this.AllStats.AddStatContainers(this.CupStats);
    this.AllStats.AddStatContainers(this.ContinentalStats);
  }
}
