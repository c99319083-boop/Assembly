// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferHistoryLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferHistoryLogRec
{
  public int Id { get; set; }

  public string Date { get; set; }

  public string Name { get; set; }

  public string ClubFrom { get; set; }

  public string ClubTo { get; set; }

  public string Nationality { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Amount { get; set; }

  public int FromBudget { get; set; }

  public int ToBudget { get; set; }

  public string AssociationFrom { get; set; }

  public string LeagueFrom { get; set; }

  public int ClubFromTier { get; set; }

  public int SquadFromCount { get; set; }

  public string AssociationTo { get; set; }

  public string LeagueTo { get; set; }

  public int ClubToTier { get; set; }

  public int SquadToCount { get; set; }

  public string SeasonId { get; set; }

  public int PlayerNationalityId { get; set; }

  public int AssociationFromId { get; set; }

  public int LeagueFromId { get; set; }

  public int AssociationToId { get; set; }

  public int LeagueToId { get; set; }

  public int ClubFromId { get; set; }

  public int ClubToId { get; set; }

  public string PreviousSquadStatus { get; set; }

  public string TransferWantedReason { get; set; }

  public void Add(TransferPlayer record)
  {
    this.Id = record.PlayerId;
    this.Name = record.playerData.ShortName;
    this.PlayerNationalityId = (int) record.playerData.CountryDataId;
    this.Nationality = Game.instance.g_CountryData[(int) record.playerData.CountryDataId].Name;
    this.Rating = (int) record.playerData.CacheRating;
    this.Potential = (int) record.playerData.GeneratedPotential;
    this.Position = (int) record.playerData.PrimaryRole;
    this.Age = record.playerData.Age;
    this.Amount = record.Amount;
    this.SeasonId = Season.GetCurrentSeasonID();
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.AssociationFromId = (int) record.ClubBidToData.AssociationId;
    this.AssociationFrom = CountryData.GetName(record.ClubBidToData.AssociationId);
    this.LeagueFromId = (int) record.ClubBidToData.LeagueID;
    this.LeagueFrom = LeagueData.GetName(record.ClubBidToData.LeagueID);
    this.ClubFrom = record.ClubBidToData.Name;
    this.ClubFromId = (int) record.ClubBidToData.ID;
    this.ClubFromTier = (int) record.ClubBidToData.transferTier;
    this.SquadFromCount = record.ClubBidToData.squad.Count;
    this.AssociationToId = (int) record.ClubBidFromData.AssociationId;
    this.AssociationTo = CountryData.GetName(record.ClubBidFromData.AssociationId);
    this.LeagueToId = (int) record.ClubBidFromData.LeagueID;
    this.LeagueTo = LeagueData.GetName(record.ClubBidFromData.LeagueID);
    this.ClubTo = record.ClubBidFromData.Name;
    this.ClubToId = (int) record.ClubBidFromData.ID;
    this.ClubToTier = (int) record.ClubBidFromData.transferTier;
    this.FromBudget = record.ClubBidToData.TransferBudget;
    this.ToBudget = record.ClubBidFromData.TransferBudget;
    this.SquadToCount = record.ClubBidFromData.squad.Count;
    this.PreviousSquadStatus = record.PreviousSquadStatus.ToString();
    this.TransferWantedReason = record.TransferWantedReason.ToString();
  }
}
