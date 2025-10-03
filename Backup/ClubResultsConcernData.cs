// Decompiled with JetBrains decompiler
// Type: ClubResultsConcernData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubResultsConcernData
{
  public int PredictedLeaguePos { get; private set; }

  public int ActualLeaguePosition { get; private set; }

  public int LeaguePositionDiff { get; private set; }

  public int NumGamesPlayed { get; private set; }

  public float RecentPointsPerGame { get; private set; }

  public ClubResultsConcernData(short clubId)
  {
    ChosenLeague chosenLeague = Game.clubData(clubId).ActiveChosenLeague();
    this.PredictedLeaguePos = chosenLeague.GetPredictedLeaguePosition(clubId);
    this.ActualLeaguePosition = chosenLeague.LeaguePositionOfClub(clubId);
    this.LeaguePositionDiff = this.PredictedLeaguePos - this.ActualLeaguePosition;
    this.RecentPointsPerGame = chosenLeague.RecentPointsPerGame(clubId);
  }
}
