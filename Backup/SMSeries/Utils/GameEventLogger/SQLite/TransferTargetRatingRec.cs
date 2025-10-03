// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTargetRatingRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTargetRatingRec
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

  public float Change { get; set; }

  public float TargetFirstTeamRating { get; set; }

  public float TargetSquadRating { get; set; }

  public DateTime Date { get; set; }

  public void Add(short clubId, TargetStats targetStats, float change)
  {
    this.ClubId = (int) clubId;
    this.ClubName = Game.clubData(clubId).Name;
    this.Country = Game.clubData(clubId).Country.Name;
    this.LeagueId = (int) Game.clubData(clubId).LeagueID;
    this.TransferTier = (int) Game.clubData(clubId).transferTier;
    this.TransferBudget = Game.clubData(clubId).TransferBudget;
    this.Change = change;
    this.TargetFirstTeamRating = targetStats.AverageFirstTeamRating;
    this.TargetSquadRating = targetStats.AverageSquadRating;
    this.Date = Game.instance.CurrentDate;
  }
}
