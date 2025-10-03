// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferClubOutTransactionPeriodRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferClubOutTransactionPeriodRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string DateSubmitted { get; set; }

  public string Type { get; set; }

  public int AssociationId { get; set; }

  public string Association { get; set; }

  public int LeagueId { get; set; }

  public string League { get; set; }

  public string Club { get; set; }

  public int ClubTier { get; set; }

  public int SquadCount { get; set; }

  public int Count { get; set; }

  public int Consecutive { get; set; }

  public int Amount { get; set; }

  public string DateOfLast { get; set; }

  public void Add(global::Club clubData, string position, TransferTransactionsData data)
  {
    this.Type = position;
    this.DateSubmitted = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.AssociationId = (int) clubData.AssociationId;
    this.Association = CountryData.GetName(clubData.AssociationId);
    this.LeagueId = (int) clubData.LeagueID;
    this.League = LeagueData.GetName(clubData.LeagueID);
    this.Club = clubData.Name;
    this.ClubTier = (int) clubData.transferTier;
    this.SquadCount = clubData.squad.Count;
    this.Count = data.Count;
    this.Consecutive = data.Consecutive;
    this.Amount = data.Amount;
    this.DateOfLast = data.DateOfLast.ToString("yy-MM-dd");
  }
}
