// Decompiled with JetBrains decompiler
// Type: PlayerClubResultsConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerClubResultsConcernChangeDebug(
  PlayerData playerData,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerData.Id, concernChange, concernValue)
{
  public bool IsGreatLeaguePosition { get; set; }

  public int GreatLeaguePositionDiff { get; set; }

  public bool IsAcceptableLeaguePosition { get; set; }

  public int AcceptableLeaguePositionDiff { get; set; }

  public int PredictedLeaguePosition { get; set; }

  public int ActualLeaguePosition { get; set; }

  public float RecentPointsPerGame { get; set; }

  public override string ToString()
  {
    return base.ToString() + $"IsGreatLeaguePosition: <color={(this.IsGreatLeaguePosition ? (object) "green" : (object) "white")}>{this.IsGreatLeaguePosition}</color>, " + $"GreatLeaguePositionDiff: {this.GreatLeaguePositionDiff}, " + $"IsAcceptableLeaguePosition: <color={(this.IsAcceptableLeaguePosition ? (object) "orange" : (object) "red")}>{this.IsAcceptableLeaguePosition}</color>, " + $"AcceptableLeaguePositionDiff: {this.AcceptableLeaguePositionDiff}, " + $"PredictedLeaguePosition: {this.PredictedLeaguePosition}, " + $"ActualLeaguePosition: <color={(this.ActualLeaguePosition <= this.PredictedLeaguePosition ? (object) "green" : (object) "red")}>{this.ActualLeaguePosition}</color>, " + $"RecentPointsPerGame: <color={((double) this.RecentPointsPerGame >= 2.25 ? (object) "green" : (object) "white")}>{this.RecentPointsPerGame}</color>";
  }
}
