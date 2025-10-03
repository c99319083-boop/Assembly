// Decompiled with JetBrains decompiler
// Type: SeasonStatsCombined
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class SeasonStatsCombined
{
  public PlayerSeasonStats SeasonStats;
  public List<StatContainer> InternationalStats;

  public SeasonStatsCombined(PlayerSeasonStats playerStats, List<StatContainer> intStats)
  {
    this.SeasonStats = playerStats;
    this.InternationalStats = intStats;
  }
}
