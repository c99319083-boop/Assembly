// Decompiled with JetBrains decompiler
// Type: ManagedTeamProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public abstract class ManagedTeamProfile
{
  public string CurrentSeasonID => Game.instance.g_season.SeasonID;

  public Dictionary<short, CareerEntry> CareerHistory { get; set; } = new Dictionary<short, CareerEntry>();

  public Dictionary<short, TrophyList> WonTrophies { get; set; } = new Dictionary<short, TrophyList>();

  public int RecordAttendance { get; set; }

  public int RecordAttendanceID { get; set; } = -1;

  public int[] RecordWinScore { get; set; } = new int[2];

  public short RecordWinOppositionID { get; set; } = -1;

  public int HighestWinStreak { get; set; }

  public int HighestUnbeatenStreak { get; set; }

  public int[] RecordLossScore { get; set; } = new int[2];

  public short RecordLossOppositionID { get; set; } = -1;

  public int CurrentUnbeatenStreak { get; set; }

  public int CurrentWinStreak { get; set; }

  public void AddNewCareerEntry(short teamID)
  {
    this.CareerHistory.Add(teamID, new CareerEntry(teamID, Game.instance.CurrentDate, this.CurrentSeasonID));
  }

  public virtual void InitNewSeason(short teamID)
  {
    this.AddNewSeasonHistory(teamID, Game.instance.g_season.SeasonID);
  }

  private void AddNewSeasonHistory(short teamID, string nextSeasonID)
  {
    if (!this.CareerHistory.ContainsKey(teamID))
      this.AddNewCareerEntry(teamID);
    if (this.CareerHistory[teamID].seasonHistory.ContainsKey(this.CurrentSeasonID))
      return;
    this.CareerHistory[teamID].seasonHistory.Add(this.CurrentSeasonID, new SeasonHistory(nextSeasonID));
  }

  protected void AddOrUpdateTrophy(Trophy trophy, short teamID)
  {
    if (!this.WonTrophies.ContainsKey(teamID))
      this.WonTrophies.Add(teamID, new TrophyList(trophy));
    else if (!this.WonTrophies[teamID].Trophies.Any<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophy.TrophyID)))
    {
      this.WonTrophies[teamID].Trophies.Add(trophy);
    }
    else
    {
      ++this.WonTrophies[teamID].Trophies.FirstOrDefault<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophy.TrophyID)).TimesWon;
      this.WonTrophies[teamID].Trophies.FirstOrDefault<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophy.TrophyID)).SeasonsWon.Add(Game.instance.g_season.SeasonID);
    }
    if (!this.CareerHistory.ContainsKey(teamID))
      this.AddNewCareerEntry(teamID);
    SeasonHistory seasonHistory;
    if (!this.CareerHistory[teamID].seasonHistory.TryGetValue(this.CurrentSeasonID, out seasonHistory))
      return;
    ++seasonHistory.TrophiesWon;
  }

  public int GetSeasonTrophyCount(short teamID, string seasonID)
  {
    return this.WonTrophies.ContainsKey(teamID) ? this.WonTrophies[teamID].Trophies.Where<Trophy>((Func<Trophy, bool>) (i => i.SeasonsWon.Contains(seasonID))).Count<Trophy>() : 0;
  }

  private void SetRecordAttendance(int attendance, int clubID)
  {
    this.RecordAttendance = attendance;
    this.RecordAttendanceID = clubID;
  }

  private void SetRecordWin(int[] score, short oppClub)
  {
    this.RecordWinScore = score;
    this.RecordWinOppositionID = oppClub;
  }

  private void SetRecordLoss(int[] score, short oppClub)
  {
    this.RecordLossScore = score;
    this.RecordLossOppositionID = oppClub;
  }

  public virtual void PlayedHomeMatch(Fixture fixture)
  {
    if (this.RecordAttendance >= fixture.attendance)
      return;
    this.SetRecordAttendance(fixture.attendance, (int) fixture.AwayTeamID);
  }

  internal virtual void PostMatch(Matchday.MatchResult result, short userTeamId, short oppClubId)
  {
    this.AddNewSeasonHistory(userTeamId, this.CurrentSeasonID);
    ++this.CareerHistory[userTeamId].seasonHistory[this.CurrentSeasonID].GamesPlayed;
    switch (result)
    {
      case Matchday.MatchResult.Win:
        ++this.CareerHistory[userTeamId].seasonHistory[this.CurrentSeasonID].Wins;
        ++this.CurrentWinStreak;
        ++this.CurrentUnbeatenStreak;
        if (((int) Game.instance.g_matchday_nextfix.HomeTeamID == (int) userTeamId ? (int) Game.instance.g_matchday_nextfix.homeScore : (int) Game.instance.g_matchday_nextfix.awayScore) > ((IEnumerable<int>) this.RecordWinScore).Max())
        {
          this.SetRecordWin(new int[2]
          {
            (int) Game.instance.g_matchday_nextfix.homeScore,
            (int) Game.instance.g_matchday_nextfix.awayScore
          }, oppClubId);
          break;
        }
        break;
      case Matchday.MatchResult.Lose:
        ++this.CareerHistory[userTeamId].seasonHistory[this.CurrentSeasonID].Loses;
        this.CurrentWinStreak = 0;
        this.CurrentUnbeatenStreak = 0;
        if (((int) Game.instance.g_matchday_nextfix.HomeTeamID == (int) userTeamId ? (int) Game.instance.g_matchday_nextfix.awayScore : (int) Game.instance.g_matchday_nextfix.homeScore) > ((IEnumerable<int>) this.RecordLossScore).Max())
        {
          this.SetRecordLoss(new int[2]
          {
            (int) Game.instance.g_matchday_nextfix.homeScore,
            (int) Game.instance.g_matchday_nextfix.awayScore
          }, oppClubId);
          break;
        }
        break;
      case Matchday.MatchResult.Draw:
        ++this.CareerHistory[userTeamId].seasonHistory[this.CurrentSeasonID].Draws;
        this.CurrentWinStreak = 0;
        ++this.CurrentUnbeatenStreak;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (result), (object) result, (string) null);
    }
    this.SetPostMatchRecords();
    this.SetSeasonResult(userTeamId);
    EventManager.Instance.Trigger<OnCareerHistoryUpdatedEvent>(new OnCareerHistoryUpdatedEvent(this.CareerHistory[userTeamId]));
  }

  private void SetSeasonResult(short teamID)
  {
    byte gamesPlayed = this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].GamesPlayed;
    byte wins = this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].Wins;
    byte draws = this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].Draws;
    byte loses = this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].Loses;
    this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].WinPercentage = (float) ((double) wins / (double) gamesPlayed * 100.0);
    this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].DrawPercentage = (float) ((double) draws / (double) gamesPlayed * 100.0);
    this.CareerHistory[teamID].seasonHistory[this.CurrentSeasonID].LosePercentage = (float) ((double) loses / (double) gamesPlayed * 100.0);
  }

  private void SetPostMatchRecords()
  {
    if (this.HighestWinStreak < this.CurrentWinStreak)
      this.HighestWinStreak = this.CurrentWinStreak;
    if (this.HighestUnbeatenStreak >= this.CurrentUnbeatenStreak)
      return;
    this.HighestUnbeatenStreak = this.CurrentUnbeatenStreak;
  }
}
