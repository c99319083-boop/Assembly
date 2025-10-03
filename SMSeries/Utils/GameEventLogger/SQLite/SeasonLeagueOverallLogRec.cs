// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonLeagueOverallLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonLeagueOverallLogRec
{
  public string Season { get; set; } = "";

  public int LeagueId { get; set; }

  public string LeagueName { get; set; } = "";

  public int TransferTierMin { get; set; } = 99;

  public int TransferTierMax { get; set; }

  public int SquadAgeMin { get; set; } = 99;

  public int SquadAgeMax { get; set; }

  public int SquadAgeAvg { get; set; }

  public int SquadCountMin { get; set; } = 99;

  public int SquadCountMax { get; set; }

  public int SquadCountAvg { get; set; }

  public long SquadValueMin { get; set; } = 99;

  public long SquadValueMax { get; set; }

  public long SquadValueAvg { get; set; }

  public int WageBillMin { get; set; } = 999999;

  public int WageBillMax { get; set; }

  public int WageBillAvg { get; set; }

  public int U23CountGk { get; set; }

  public int U23CountDef { get; set; }

  public int U23CountMid { get; set; }

  public int U23CountAtt { get; set; }

  public int PrimeCountGk { get; set; }

  public int PrimeCountDef { get; set; }

  public int PrimeCountMid { get; set; }

  public int PrimeCountAtt { get; set; }

  public int O30CountGk { get; set; }

  public int O30CountDef { get; set; }

  public int O30CountMid { get; set; }

  public int O30CountAtt { get; set; }

  public int LoanOutCount { get; set; }

  public int LoanInCount { get; set; }

  public void Clear()
  {
    this.LeagueId = 0;
    this.TransferTierMin = 99;
    this.TransferTierMax = 0;
    this.SquadValueMin = 999999999L;
    this.SquadValueMax = this.SquadValueAvg = 0L;
    this.SquadCountMin = (int) byte.MaxValue;
    this.SquadCountMax = this.SquadCountAvg = 0;
    this.SquadAgeMin = 99;
    this.SquadAgeMax = this.SquadAgeAvg = 0;
    this.WageBillMin = 999999999;
    this.WageBillMax = this.WageBillAvg = 0;
    this.U23CountGk = this.U23CountDef = this.U23CountMid = this.U23CountAtt = 0;
    this.PrimeCountGk = this.PrimeCountDef = this.PrimeCountMid = this.PrimeCountAtt = 0;
    this.O30CountGk = this.O30CountDef = this.O30CountMid = this.O30CountAtt = 0;
    this.LoanOutCount = this.LoanInCount = 0;
  }

  public void AddLeague(
    SQLiteCommand seasonCommand,
    SQLiteCommand clubCommand,
    LeagueData leagueData,
    List<KeyValuePair<Club, ClubOverallRec>> clubOverallRecs)
  {
    this.LeagueId = (int) leagueData.Id;
    this.LeagueName = $"{leagueData.AssociationID.ToString()} {leagueData.Name}";
    this.Season = Game.instance.CurrentDate.ToString("yy-MM-dd");
    foreach (KeyValuePair<Club, ClubOverallRec> clubOverallRec in clubOverallRecs)
    {
      this.Add(clubOverallRec.Value);
      clubOverallRec.Value.AddToDb(clubCommand);
    }
    this.AddToDb(seasonCommand, clubOverallRecs.Count);
  }

  public void Add(ClubOverallRec clubOverallRec)
  {
    this.TransferTier(clubOverallRec.TransferTierId);
    this.SquadAge(clubOverallRec.SquadAvgAge);
    this.SquadValue(clubOverallRec.SquadValue);
    this.SquadCount(clubOverallRec.SquadCount);
    this.SquadWage(clubOverallRec.WageBill);
    this.U23CountGk += clubOverallRec.U23CountGk;
    this.U23CountDef += clubOverallRec.U23CountDef;
    this.U23CountMid += clubOverallRec.U23CountMid;
    this.U23CountAtt += clubOverallRec.U23CountAtt;
    this.PrimeCountGk += clubOverallRec.PrimeCountGk;
    this.PrimeCountDef += clubOverallRec.PrimeCountDef;
    this.PrimeCountMid += clubOverallRec.PrimeCountMid;
    this.PrimeCountAtt += clubOverallRec.PrimeCountAtt;
    this.O30CountGk += clubOverallRec.O30CountGk;
    this.O30CountDef += clubOverallRec.O30CountDef;
    this.O30CountMid += clubOverallRec.O30CountMid;
    this.O30CountAtt += clubOverallRec.O30CountAtt;
    this.LoanOutCount += clubOverallRec.LoanOutCount;
    this.LoanInCount += clubOverallRec.LoanInCount;
  }

  private void TransferTier(int transferTierId)
  {
    this.TransferTierMin = Math.Min(transferTierId, this.TransferTierMin);
    this.TransferTierMax = Math.Max(transferTierId, this.TransferTierMax);
  }

  private void SquadWage(int wageBill)
  {
    this.WageBillMin = Math.Min(wageBill, this.WageBillMin);
    this.WageBillMax = Math.Max(wageBill, this.WageBillMax);
    this.WageBillAvg += wageBill;
  }

  private void SquadAge(int age)
  {
    this.SquadAgeMin = Math.Min(age, this.SquadAgeMin);
    this.SquadAgeMax = Math.Max(age, this.SquadAgeMax);
    this.SquadAgeAvg += age;
  }

  private void SquadCount(int squadCount)
  {
    this.SquadCountMin = Math.Min(squadCount, this.SquadCountMin);
    this.SquadCountMax = Math.Max(squadCount, this.SquadCountMax);
    this.SquadCountAvg += squadCount;
  }

  private void SquadValue(long squadValue)
  {
    if (squadValue < this.SquadValueMin)
      this.SquadValueMin = squadValue;
    if (this.SquadValueMax == 0L || squadValue > this.SquadValueMax)
      this.SquadValueMax = squadValue;
    this.SquadValueAvg += squadValue;
  }

  public void AddToDb(SQLiteCommand command, int count)
  {
    this.SquadAgeAvg /= count;
    this.SquadCountAvg /= count;
    this.SquadValueAvg /= (long) count;
    this.WageBillAvg /= count;
    command.AddRow((object) this.Season, (object) this.LeagueId, (object) this.LeagueName, (object) this.TransferTierMin, (object) this.TransferTierMax, (object) this.SquadAgeMin, (object) this.SquadAgeMax, (object) this.SquadAgeAvg, (object) this.SquadCountMin, (object) this.SquadCountMax, (object) this.SquadCountAvg, (object) this.SquadValueMin, (object) this.SquadValueMax, (object) this.SquadValueAvg, (object) this.WageBillMin, (object) this.WageBillMax, (object) this.WageBillAvg, (object) this.U23CountGk, (object) this.U23CountDef, (object) this.U23CountMid, (object) this.U23CountAtt, (object) this.PrimeCountGk, (object) this.PrimeCountDef, (object) this.PrimeCountMid, (object) this.PrimeCountAtt, (object) this.O30CountGk, (object) this.O30CountDef, (object) this.O30CountMid, (object) this.O30CountAtt, (object) this.LoanOutCount, (object) this.LoanInCount);
    this.Clear();
  }
}
