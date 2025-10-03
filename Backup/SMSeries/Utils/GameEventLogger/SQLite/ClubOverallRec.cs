// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubOverallRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubOverallRec
{
  public string Season { get; set; } = "";

  public string ClubName { get; set; }

  public int Budget { get; set; }

  public int Bought { get; set; }

  public int FreeIn { get; set; }

  public int Respawn { get; set; }

  public int Sold { get; set; }

  public int FreeOut { get; set; }

  public int Retired { get; set; }

  public int LoanedIn { get; set; }

  public int LoanedOut { get; set; }

  public long Income { get; set; }

  public long Expend { get; set; }

  public int Emergency { get; set; }

  public int LeagueId { get; set; }

  public int ClubId { get; set; }

  public int TransferTierId { get; set; }

  public int SquadCount { get; set; }

  public long SquadValue { get; set; }

  public int SquadAvgAge { get; set; }

  public int WageBill { get; set; }

  public int Top25AvgRat { get; set; }

  public long Top25Value { get; set; }

  public int Top25AvgAge { get; set; }

  public int TeamAvgRat { get; set; }

  public long TeamValue { get; set; }

  public int TeamAvgAge { get; set; }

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

  public void Initialise(Club club)
  {
    this.Clear();
    this.ClubName = club.Name;
    this.ClubId = (int) club.ID;
    this.LeagueId = (int) club.LeagueID;
    this.TransferTierId = (int) club.transferTier;
    this.SquadCount = club.squad.Count;
    this.SquadValue = club.squad.TotalValue;
    this.SquadAvgAge = club.squad.AverageSquadAge;
    this.WageBill = club.squad.TotalWages;
    this.Sold = club.squad.SquadActivity.Sold;
    this.Budget = club.TransferBudget;
    this.Bought = club.squad.SquadActivity.Bought;
    this.FreeOut = club.squad.SquadActivity.FreeOut;
    this.FreeIn = club.squad.SquadActivity.FreeIn;
    this.Retired = club.squad.SquadActivity.Retired;
    this.Respawn = club.squad.SquadActivity.Respawned;
    this.Emergency = club.squad.SquadActivity.Emergency;
    this.Income = club.squad.SquadActivity.Income;
    this.Expend = club.squad.SquadActivity.Expend;
    this.LoanedOut = club.squad.SquadActivity.LoanedOut;
    this.LoanedIn = club.squad.SquadActivity.LoanedIn;
    this.LoanOutCount = club.squad.LoanedOutPlayers.Count;
    this.LoanInCount = club.squad.LoanedInPlayersCount;
  }

  public void Clear()
  {
    this.LeagueId = this.ClubId = this.TransferTierId = 0;
    this.SquadValue = 0L;
    this.SquadCount = this.WageBill = 0;
    this.Top25AvgRat = this.Top25AvgAge = 0;
    this.Top25Value = 0L;
    this.TeamAvgRat = this.TeamAvgAge = 0;
    this.TeamValue = 0L;
    this.U23CountGk = this.U23CountDef = this.U23CountMid = this.U23CountAtt = 0;
    this.PrimeCountGk = this.PrimeCountDef = this.PrimeCountMid = this.PrimeCountAtt = 0;
    this.O30CountGk = this.O30CountDef = this.O30CountMid = this.O30CountAtt = 0;
    this.LoanOutCount = 0;
    this.LoanInCount = 0;
  }

  public void AddTop25Data(PlayerData playerData)
  {
    this.Top25AvgRat += (int) playerData.CacheRating;
    this.Top25AvgAge += playerData.Age;
    this.Top25Value = (long) playerData.Value;
  }

  public void AddData(PlayerData playerData)
  {
    int age = playerData.Age;
    switch (playerData.BasicPosition)
    {
      case BasicPosition.Keeper:
        if (age < 23)
        {
          if (age < 20)
          {
            ++this.U23CountGk;
            break;
          }
          ++this.U23CountGk;
          break;
        }
        if (age > 30)
        {
          ++this.O30CountGk;
          break;
        }
        ++this.PrimeCountGk;
        break;
      case BasicPosition.Defender:
        if (age >= 23)
        {
          if (age > 30)
          {
            ++this.O30CountDef;
            break;
          }
          ++this.PrimeCountDef;
          break;
        }
        ++this.U23CountDef;
        break;
      case BasicPosition.Midfielder:
        if (age >= 23)
        {
          if (age > 30)
          {
            ++this.O30CountMid;
            break;
          }
          ++this.PrimeCountMid;
          break;
        }
        ++this.U23CountMid;
        break;
      case BasicPosition.Forward:
        if (age >= 23)
        {
          if (age > 30)
          {
            ++this.O30CountAtt;
            break;
          }
          ++this.PrimeCountAtt;
          break;
        }
        ++this.U23CountAtt;
        break;
    }
  }

  public void AddToDb(SQLiteCommand command)
  {
    int num = Math.Min(25, this.SquadCount);
    this.Top25AvgAge /= num;
    this.Top25AvgRat /= num;
    command.AddRow();
  }
}
