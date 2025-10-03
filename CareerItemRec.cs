// Decompiled with JetBrains decompiler
// Type: CareerItemRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class CareerItemRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int PlayerId { get; set; }

  public int ClubId { get; set; }

  public int SeasonId { get; set; }

  public int CompetitionId { get; set; }

  public int CompetitionType { get; set; }

  public int Goals { get; set; }

  public int Assists { get; set; }

  public int Appearances { get; set; }

  public int SubstituteAppearances { get; set; }

  public int Yellows { get; set; }

  public int Reds { get; set; }

  public int TotalPerformance { get; set; }

  public int ManOfTheMatch { get; set; }

  public int MinutesPlayed { get; set; }

  public int CleanSheets { get; set; }

  public int OwnGoals { get; set; }

  public int NotAvailable { get; set; }

  public int AveragePerformance { get; set; }

  public int TacklesMade { get; set; }

  public int PassesMade { get; set; }

  public int PassesReceived { get; set; }

  public int Crosses { get; set; }

  public int Intercepts { get; set; }

  public int ShotsOnGoal { get; set; }

  public int Clearances { get; set; }

  public int ChallengesWon { get; set; }

  public int ChallengesLost { get; set; }

  public int Smothers { get; set; }

  public int FailedPasses { get; set; }

  public int PenaltiesTaken { get; set; }

  public int PenaltiesFaced { get; set; }

  public int Warnings { get; set; }

  public int Injuries { get; set; }

  public int Injured { get; set; }

  public int FoulsWon { get; set; }

  public int FoulsConceded { get; set; }

  public int Sprints { get; set; }

  public int Dribbles { get; set; }

  public int DistanceDribbled { get; set; }

  internal void Add(StatContainer statContainer, int seasonId)
  {
    this.ClubId = (int) statContainer.ClubId;
    this.CompetitionId = (int) statContainer.CompetitionStatsInfo.Id;
    this.CompetitionType = (int) statContainer.CompetitionStatsInfo.Type;
    this.SeasonId = seasonId;
    this.Goals = statContainer.Stats[0];
    this.Assists = statContainer.Stats[1];
    this.Appearances = statContainer.Stats[2];
    this.SubstituteAppearances = statContainer.Stats[3];
    this.Yellows = statContainer.Stats[4];
    this.Reds = statContainer.Stats[5];
    this.TotalPerformance = statContainer.Stats[6];
    this.ManOfTheMatch = statContainer.Stats[7];
    this.MinutesPlayed = statContainer.Stats[8];
    this.CleanSheets = statContainer.Stats[9];
    this.OwnGoals = statContainer.Stats[10];
    this.NotAvailable = statContainer.Stats[11];
    this.AveragePerformance = statContainer.Stats[12];
    this.TacklesMade = statContainer.Stats[13];
    this.PassesMade = statContainer.Stats[14];
    this.PassesReceived = statContainer.Stats[15];
    this.Crosses = statContainer.Stats[16 /*0x10*/];
    this.Intercepts = statContainer.Stats[17];
    this.ShotsOnGoal = statContainer.Stats[18];
    this.Clearances = statContainer.Stats[19];
    this.ChallengesWon = statContainer.Stats[20];
    this.ChallengesLost = statContainer.Stats[21];
    this.Smothers = statContainer.Stats[22];
    this.FailedPasses = statContainer.Stats[23];
    this.PenaltiesTaken = statContainer.Stats[24];
    this.PenaltiesFaced = statContainer.Stats[25];
    this.Warnings = statContainer.Stats[26];
    this.Injuries = statContainer.Stats[27];
    this.Injured = statContainer.Stats[28];
    this.FoulsWon = statContainer.Stats[29];
    this.FoulsConceded = statContainer.Stats[30];
    this.Sprints = statContainer.Stats[31 /*0x1F*/];
    this.Dribbles = statContainer.Stats[32 /*0x20*/];
    this.DistanceDribbled = statContainer.Stats[33];
  }

  internal StatContainer ToStatContainer()
  {
    StatContainer statContainer = new StatContainer();
    statContainer.ClubId = (short) this.ClubId;
    statContainer.CompetitionStatsInfo = new CompetitionStatsInfo()
    {
      Id = (CompetitionID) this.CompetitionId,
      Type = (eCompetitionType) this.CompetitionType
    };
    statContainer.Stats[0] = this.Goals;
    statContainer.Stats[1] = this.Assists;
    statContainer.Stats[2] = this.Appearances;
    statContainer.Stats[3] = this.SubstituteAppearances;
    statContainer.Stats[4] = this.Yellows;
    statContainer.Stats[5] = this.Reds;
    statContainer.Stats[6] = this.TotalPerformance;
    statContainer.Stats[7] = this.ManOfTheMatch;
    statContainer.Stats[8] = this.MinutesPlayed;
    statContainer.Stats[9] = this.CleanSheets;
    statContainer.Stats[10] = this.OwnGoals;
    statContainer.Stats[11] = this.NotAvailable;
    statContainer.Stats[12] = this.AveragePerformance;
    statContainer.Stats[13] = this.TacklesMade;
    statContainer.Stats[14] = this.PassesMade;
    statContainer.Stats[15] = this.PassesReceived;
    statContainer.Stats[16 /*0x10*/] = this.Crosses;
    statContainer.Stats[17] = this.Intercepts;
    statContainer.Stats[18] = this.ShotsOnGoal;
    statContainer.Stats[19] = this.Clearances;
    statContainer.Stats[20] = this.ChallengesWon;
    statContainer.Stats[21] = this.ChallengesLost;
    statContainer.Stats[22] = this.Smothers;
    statContainer.Stats[23] = this.FailedPasses;
    statContainer.Stats[24] = this.PenaltiesTaken;
    statContainer.Stats[25] = this.PenaltiesFaced;
    statContainer.Stats[26] = this.Warnings;
    statContainer.Stats[27] = this.Injuries;
    statContainer.Stats[28] = this.Injured;
    statContainer.Stats[29] = this.FoulsWon;
    statContainer.Stats[30] = this.FoulsConceded;
    statContainer.Stats[31 /*0x1F*/] = this.Sprints;
    statContainer.Stats[32 /*0x20*/] = this.Dribbles;
    statContainer.Stats[33] = this.DistanceDribbled;
    return statContainer;
  }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.PlayerId, (object) this.ClubId, (object) this.SeasonId, (object) this.CompetitionId, (object) this.CompetitionType, (object) this.Goals, (object) this.Assists, (object) this.Appearances, (object) this.SubstituteAppearances, (object) this.Yellows, (object) this.Reds, (object) this.TotalPerformance, (object) this.ManOfTheMatch, (object) this.MinutesPlayed, (object) this.CleanSheets, (object) this.OwnGoals, (object) this.NotAvailable, (object) this.AveragePerformance, (object) this.TacklesMade, (object) this.PassesMade, (object) this.PassesReceived, (object) this.Crosses, (object) this.Intercepts, (object) this.ShotsOnGoal, (object) this.Clearances, (object) this.ChallengesWon, (object) this.ChallengesLost, (object) this.Smothers, (object) this.FailedPasses, (object) this.PenaltiesTaken, (object) this.PenaltiesFaced, (object) this.Warnings, (object) this.Injuries, (object) this.Injured, (object) this.FoulsWon, (object) this.FoulsConceded, (object) this.Sprints, (object) this.Dribbles, (object) this.DistanceDribbled);
  }
}
