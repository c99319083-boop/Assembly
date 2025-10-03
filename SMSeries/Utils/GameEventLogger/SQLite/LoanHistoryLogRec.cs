// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanHistoryLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanHistoryLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Name { get; set; }

  public int Rating { get; set; }

  public int Position { get; set; }

  public int Age { get; set; }

  public string FromName { get; set; }

  public string ToName { get; set; }

  public string ReturnDate { get; set; }

  public string ContractDate { get; set; }

  public string AssocOld { get; set; }

  public string AssocNew { get; set; }

  public string LeagueOld { get; set; }

  public string LeagueNew { get; set; }

  public string SeasonId { get; set; }

  public string Date { get; set; }

  public void Add(TransferBase _Record)
  {
    this.Name = _Record.playerData.ShortName;
    this.Rating = (int) _Record.playerData.CacheRating;
    this.Position = (int) _Record.playerData.PrimaryRole;
    this.Age = _Record.playerData.Age;
    this.AssocOld = Game.instance.g_CountryData[(int) _Record.ClubBidToData.AssociationId].Name;
    this.LeagueOld = Game.instance.g_LeagueData[_Record.ClubBidToData.LeagueID].Name;
    this.FromName = _Record.ClubBidToData.Name;
    this.ContractDate = _Record.playerData.Contract.ExpiryDate.ToString("yy-MM-dd");
    this.ReturnDate = TransfersController.instance.LoanManager.ReturnManager.GetPlayersLoanEnd(_Record.PlayerId).ReturnDate.ToString("yy-MM-dd");
    this.AssocNew = Game.instance.g_CountryData[(int) _Record.ClubBidFromData.AssociationId].Name;
    this.LeagueNew = Game.instance.g_LeagueData[_Record.ClubBidFromData.LeagueID].Name;
    this.ToName = _Record.ClubBidFromData.Name;
    this.SeasonId = Season.GetCurrentSeasonID();
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
  }
}
