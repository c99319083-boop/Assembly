// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadAnalysisRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Text;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SquadAnalysisRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public string Country { get; set; }

  public int LeagueId { get; set; }

  public int TransferTier { get; set; }

  public int TransferBudget { get; set; }

  public float CurrentFirstTeamRating { get; set; }

  public float TargetFirstTeamRating { get; set; }

  public bool NeedFirstTeamQuality { get; set; }

  public float CurrentFirstTeamAge { get; set; }

  public float TargetFirstTeamAge { get; set; }

  public float CurrentSquadRating { get; set; }

  public float TargetSquadRating { get; set; }

  public bool NeedSquadQuality { get; set; }

  public float CurrentSquadAge { get; set; }

  public float TargetSquadAge { get; set; }

  public string PositionDiff { get; set; }

  public bool NeedPosition { get; set; }

  public string LowestRatedLineup { get; set; }

  public DateTime Date { get; set; }

  public void Add(short clubId, SquadAnalysis squadAnalysis)
  {
    Club club = Game.clubData(clubId);
    this.ClubId = (int) clubId;
    this.ClubName = club.Name;
    this.Country = club.Country.Name;
    this.LeagueId = (int) club.LeagueID;
    this.TransferTier = (int) club.transferTier;
    this.TransferBudget = club.TransferBudget;
    this.CurrentFirstTeamRating = squadAnalysis.CurrentStats.AverageFirstTeamRating;
    this.TargetFirstTeamRating = squadAnalysis.TargetStats.AverageFirstTeamRating;
    this.NeedFirstTeamQuality = squadAnalysis.NeedFirstTeamQuality;
    this.CurrentFirstTeamAge = squadAnalysis.CurrentStats.AverageFirstTeamAge;
    this.TargetFirstTeamAge = squadAnalysis.TargetStats.AverageFirstTeamAge;
    this.CurrentSquadRating = squadAnalysis.CurrentStats.AverageSquadRating;
    this.TargetSquadRating = squadAnalysis.TargetStats.AverageSquadRating;
    this.NeedSquadQuality = squadAnalysis.NeedSquadQuality;
    this.CurrentSquadAge = squadAnalysis.CurrentStats.AverageSquadAge;
    this.TargetSquadAge = squadAnalysis.TargetStats.AverageSquadAge;
    this.PositionDiff = this.GetPositionDiffString(squadAnalysis);
    this.NeedPosition = squadAnalysis.NeedPositionalCover;
    this.LowestRatedLineup = Helpers.GetPlayerPositionString((int) squadAnalysis.LowRatedFirstTeamPositions);
    this.Date = Game.instance.CurrentDate;
  }

  private string GetPositionDiffString(SquadAnalysis squadAnalysis)
  {
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < squadAnalysis.PositionCountDiff.Count; ++index)
    {
      stringBuilder.Append(squadAnalysis.PositionCountDiff[index]);
      stringBuilder.Append(" ");
    }
    return stringBuilder.ToString();
  }
}
