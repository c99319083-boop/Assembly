// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadActivityRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SquadActivityRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string ClubName { get; set; }

  public int StartSize { get; set; }

  public int SquadSize { get; set; }

  public int Bought { get; set; }

  public int Sold { get; set; }

  public int FreeIn { get; set; }

  public int FreeOut { get; set; }

  public int Respawn { get; set; }

  public int Retired { get; set; }

  public int LoanedIn { get; set; }

  public int LoanedOut { get; set; }

  public int Emergency { get; set; }

  public long Income { get; set; }

  public long Expend { get; set; }

  public int LeagueId { get; set; }

  public int ClubId { get; set; }

  public int TransferTierId { get; set; }

  public void Initialise(ClubOverallRec clubOverallRec)
  {
    this.Clear();
    this.ClubName = clubOverallRec.ClubName;
    this.ClubId = clubOverallRec.ClubId;
    this.LeagueId = clubOverallRec.LeagueId;
    this.TransferTierId = clubOverallRec.TransferTierId;
    this.StartSize = clubOverallRec.SquadCount;
  }

  public void Clear()
  {
    this.Sold = this.Bought = 0;
    this.FreeOut = this.FreeIn = 0;
    this.Retired = this.Respawn = this.Emergency = 0;
    this.Income = this.Expend = 0L;
    this.LoanedIn = this.LoanedOut = 0;
  }

  public void AddSeason(ClubOverallRec clubSeason)
  {
    this.Sold += clubSeason.Sold;
    this.Bought += clubSeason.Bought;
    this.FreeOut += clubSeason.FreeOut;
    this.FreeIn += clubSeason.FreeIn;
    this.Retired += clubSeason.Retired;
    this.Respawn += clubSeason.Respawn;
    this.Emergency += clubSeason.Emergency;
    this.Income += clubSeason.Income;
    this.Expend += clubSeason.Expend;
    this.SquadSize = clubSeason.SquadCount;
    this.LoanedIn = clubSeason.LoanedIn;
    this.LoanedOut = clubSeason.LoanedOut;
  }
}
