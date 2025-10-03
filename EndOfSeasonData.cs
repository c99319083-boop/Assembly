// Decompiled with JetBrains decompiler
// Type: EndOfSeasonData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class EndOfSeasonData
{
  public int LeaguePosition { get; }

  public int GamesPlayed { get; }

  public int GamesWon { get; }

  public int GoalsScored { get; }

  public int GoalsConceded { get; }

  public int CleanSheets { get; }

  public int AverageAttendance { get; }

  public int TrophyCount { get; }

  public List<ClubObjectivesData> Objectives { get; }

  public EndOfSeasonData(
    ManagedClubProfile clubProfile,
    List<ClubObjectivesData> objectives,
    string seasonID)
  {
    this.LeaguePosition = Season.GetLeaguePosition(clubProfile.CurrentClubID, seasonID);
    this.GamesPlayed = (int) clubProfile.GetGamesPlayedSeason(seasonID);
    this.GamesWon = (int) clubProfile.GetGamesWonSeason(seasonID);
    this.GoalsScored = (int) clubProfile.GoalsScoredSeason;
    this.GoalsConceded = (int) clubProfile.GoalsConcededSeason;
    this.CleanSheets = (int) clubProfile.CleanSheetsSeason;
    this.AverageAttendance = clubProfile.GetAverageAttendance();
    this.TrophyCount = clubProfile.GetSeasonTrophyCount(Game.GetCurrentUserClubID(), seasonID);
    this.Objectives = objectives;
  }
}
