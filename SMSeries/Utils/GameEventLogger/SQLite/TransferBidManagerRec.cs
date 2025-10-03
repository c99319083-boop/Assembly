// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferBidManagerRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferBidManagerRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int BidId { get; set; }

  public string DateSubmitted { get; set; }

  public string Status { get; set; }

  public string Message { get; set; }

  public string Type { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int Age { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int TierFrom { get; set; }

  public int TierTo { get; set; }

  public string ClubBidToName { get; set; }

  public string ClubBidFromName { get; set; }

  public int ClubBidFromBudget { get; set; }

  public string AssociationBidTo { get; set; }

  public string AssociationBidFrom { get; set; }

  public string LeagueBidTo { get; set; }

  public string LeagueBidFrom { get; set; }

  public int Amount { get; set; }

  public void Add(TransferBid transferBid, string message)
  {
    this.DateSubmitted = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.BidId = transferBid.Id;
    this.Status = TransferEnum.ProcessedString(transferBid.Processed);
    this.Type = TransferEnum.TypeString(transferBid.Type);
    this.Message = message;
    this.PlayerId = transferBid.playerData.Id;
    this.PlayerName = transferBid.playerData.Name;
    this.Age = transferBid.playerData.Age;
    this.Rating = (int) transferBid.playerData.CacheRating;
    this.Potential = (int) transferBid.playerData.GeneratedPotential;
    this.ClubBidFromName = transferBid.ClubBidFromData.Name;
    this.ClubBidFromBudget = transferBid.ClubBidFromData.TransferBudget;
    this.TierTo = (int) transferBid.ClubBidFromData.transferTier;
    if (transferBid.ClubBidToData == null)
    {
      this.ClubBidToName = this.AssociationBidTo = this.LeagueBidTo = "";
      this.TierFrom = 0;
    }
    else
    {
      this.ClubBidToName = transferBid.ClubBidToData.Name;
      this.TierFrom = (int) transferBid.ClubBidToData.transferTier;
      this.AssociationBidTo = CountryData.GetName(transferBid.ClubBidToData.AssociationId);
      this.LeagueBidTo = LeagueData.GetName(transferBid.ClubBidToData.LeagueID);
    }
    this.AssociationBidFrom = CountryData.GetName(transferBid.ClubBidFromData.AssociationId);
    this.LeagueBidFrom = LeagueData.GetName(transferBid.ClubBidFromData.LeagueID);
    this.Amount = transferBid.Amount;
  }

  public void Add(TransferBase transferBase, string message)
  {
    this.DateSubmitted = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.BidId = transferBase.Id;
    this.Status = "";
    this.Type = TransferEnum.TypeString(transferBase.Type);
    this.Message = message;
    this.PlayerId = transferBase.playerData.Id;
    this.PlayerName = transferBase.playerData.Name;
    this.Rating = (int) transferBase.playerData.CacheRating;
    this.ClubBidToName = transferBase.ClubBidToData.Name;
    this.ClubBidFromName = transferBase.ClubBidFromData.Name;
    this.TierTo = (int) transferBase.ClubBidFromData.transferTier;
    this.TierFrom = (int) transferBase.ClubBidToData.transferTier;
    this.AssociationBidTo = CountryData.GetName(transferBase.ClubBidToData.AssociationId);
    this.AssociationBidFrom = CountryData.GetName(transferBase.ClubBidFromData.AssociationId);
    this.LeagueBidTo = LeagueData.GetName(transferBase.ClubBidToData.LeagueID);
    this.LeagueBidFrom = LeagueData.GetName(transferBase.ClubBidFromData.LeagueID);
    this.Amount = transferBase.Amount;
  }
}
