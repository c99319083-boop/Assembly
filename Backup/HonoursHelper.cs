// Decompiled with JetBrains decompiler
// Type: HonoursHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class HonoursHelper
{
  private short WinnerId;

  private string SeasonId { get; set; }

  public void AddWinnerToHonours(Cup cup, short winnerId, string seasonId)
  {
    this.SeasonId = seasonId;
    this.WinnerId = winnerId;
    this.AddWinnerToHonours(cup.Honours);
  }

  public void AddWinnerToHonours(LeagueData league, short winnerId, string seasonId)
  {
    this.SeasonId = seasonId;
    this.WinnerId = winnerId;
    this.AddWinnerToHonours(league.Honours);
  }

  public void AddWinnerToHonours(Competition comp, short winnerId, string seasonId)
  {
    this.SeasonId = seasonId;
    this.WinnerId = winnerId;
    this.AddWinnerToHonours(comp.Honours);
  }

  private void AddWinnerToHonours(Dictionary<short, short> honours)
  {
    short year = (short) Game.instance.CurrentDate.Year;
    if (honours.ContainsKey(year))
      honours[year] = this.WinnerId;
    else
      honours.Add(year, this.WinnerId);
  }
}
