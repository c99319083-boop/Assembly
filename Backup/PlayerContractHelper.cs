// Decompiled with JetBrains decompiler
// Type: PlayerContractHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerContractHelper
{
  public PlayerData PlayerData { get; set; }

  public byte TeamOneYearContractCount { get; set; }

  public double LeagueRatingMultiplier { get; set; }

  public byte LeagueStartMonth { get; set; }

  public bool IsPlayableLeague { get; set; }

  public double TeamRatingMultiplier { get; set; }

  public byte TeamAverageRating { get; set; }

  public void SetupForClub(short clubID)
  {
    Club club = Game.clubData(clubID);
    byte averageRating = club.AverageRating;
    this.SetupLeague(club.LeagueID, PlayerData.GetLeagueRatingMultiplier((float) LeagueData.GetRatingQuick(club.LeagueID)), club.League.SeasonOneStart);
    this.SetupClub(PlayerData.GetTeamRatingMultiplier((int) averageRating), (int) averageRating);
  }

  public void SetupLeague(
    eLeagueDataId leagueId,
    double LeagueRatingMultiplier,
    byte LeagueStartMonth)
  {
    this.LeagueRatingMultiplier = LeagueRatingMultiplier;
    this.LeagueStartMonth = LeagueStartMonth;
    CountryAssociationID assocId = LeagueData.GetAssocID(leagueId);
    if (Game.instance.ChosenCountries.Contains(assocId) && Game.instance.g_LeagueData.ContainsKey(leagueId))
      this.IsPlayableLeague = true;
    else
      this.IsPlayableLeague = false;
  }

  public void SetupClub(double TeamRatingMultiplier, int TeamAverageRating)
  {
    this.TeamRatingMultiplier = Math.Max(0.7, TeamRatingMultiplier);
    this.TeamAverageRating = (byte) Math.Max(60, TeamAverageRating);
    this.TeamOneYearContractCount = (byte) 0;
  }
}
