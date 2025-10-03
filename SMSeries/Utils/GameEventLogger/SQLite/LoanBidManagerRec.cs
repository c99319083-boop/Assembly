// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanBidManagerRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanBidManagerRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string date { get; set; }

  public string dateSubmitted { get; set; }

  public string Type { get; set; }

  public int Amount { get; set; }

  public string PlayerName { get; set; }

  public string ClubBidToName { get; set; }

  public string ClubBidFromName { get; set; }

  public string AssociationToName { get; set; }

  public string AssociationFromName { get; set; }

  public string LeagueToName { get; set; }

  public string LeagueFromName { get; set; }

  public void Add(LoanBid loanBid)
  {
    this.date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.dateSubmitted = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.Type = TransferEnum.TypeString(loanBid.Type);
    this.Amount = loanBid.Amount;
    this.PlayerName = loanBid.playerData.Name;
    this.ClubBidToName = loanBid.ClubBidToData.Name;
    this.ClubBidFromName = loanBid.ClubBidFromData.Name;
    this.AssociationToName = CountryData.GetName(loanBid.ClubBidToData.AssociationId);
    this.AssociationFromName = CountryData.GetName(loanBid.ClubBidFromData.AssociationId);
    this.LeagueToName = LeagueData.GetName(loanBid.ClubBidToData.LeagueID);
    this.LeagueFromName = LeagueData.GetName(loanBid.ClubBidFromData.LeagueID);
  }
}
