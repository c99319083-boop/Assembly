// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.BigPlayerTransferBidHistoryLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class BigPlayerTransferBidHistoryLogRec
{
  public int Id { get; set; }

  public string Date { get; set; }

  public string AssociationFrom { get; set; }

  public string LeagueFrom { get; set; }

  public string ClubFrom { get; set; }

  public int ClubFromBudget { get; set; }

  public string AssociationTo { get; set; }

  public string LeagueTo { get; set; }

  public string ClubTo { get; set; }

  public int ClubToBudget { get; set; }

  public string PlayerName { get; set; }

  public string Nationality { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Amount { get; set; }

  public int TierFrom { get; set; }

  public int TierTo { get; set; }

  public int RatingFrom { get; set; }

  public int RatingTo { get; set; }

  public void Add(TransferBase record)
  {
    this.Id = record.playerData.Id;
    this.PlayerName = record.playerData.ShortName;
    this.Nationality = Game.instance.g_CountryData[(int) record.playerData.CountryDataId].Name;
    this.Rating = (int) record.playerData.CacheRating;
    this.Position = (int) record.playerData.PrimaryRole;
    this.Age = record.playerData.Age;
    this.Potential = (int) record.playerData.GeneratedPotential;
    this.Amount = record.Amount;
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.AssociationFrom = CountryData.GetName(record.ClubBidToData.AssociationId);
    this.LeagueFrom = LeagueData.GetName(record.ClubBidToData.LeagueID);
    this.ClubFrom = record.ClubBidToData.Name;
    this.ClubFromBudget = record.ClubBidToData.TransferBudget;
    this.AssociationTo = CountryData.GetName(record.ClubBidFromData.AssociationId);
    this.LeagueTo = LeagueData.GetName(record.ClubBidFromData.LeagueID);
    this.ClubTo = record.ClubBidFromData.Name;
    this.ClubToBudget = record.ClubBidFromData.TransferBudget;
    this.TierFrom = (int) record.ClubBidToData.transferTier;
    this.TierTo = (int) record.ClubBidFromData.transferTier;
    this.RatingFrom = (int) record.ClubBidToData.OrigAverageRating;
    this.RatingTo = (int) record.ClubBidFromData.OrigAverageRating;
  }
}
