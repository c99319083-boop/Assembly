// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTargetRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTargetRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Season { get; set; } = "";

  public string Country { get; set; } = "";

  public int DivId { get; set; }

  public int PlayerId { get; set; }

  public string ClubName { get; set; } = "";

  public string Type { get; set; } = "";

  public string PlayerName { get; set; } = "";

  public int Age { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int Position { get; set; }

  public int AdjustedRating { get; set; }

  public int PositionInFormation { get; set; }

  public void Add(TransferTarget transferTarget)
  {
    this.Season = Game.instance.g_season.SeasonID;
    Club clubData = transferTarget.PlayerToReplace.ClubData;
    this.ClubName = clubData.Name;
    this.Country = Game.instance.g_CountryData[(int) clubData.AssociationId].Name;
    this.DivId = (int) clubData.LeagueID;
    this.PlayerId = transferTarget.PlayerToReplace.Id;
    this.PlayerName = transferTarget.PlayerToReplace.Name;
    this.Rating = (int) transferTarget.PlayerToReplace.Rating;
    this.AdjustedRating = transferTarget.AdjustedRating;
    this.Potential = (int) transferTarget.PlayerToReplace.SupposedPotential;
    this.Position = (int) transferTarget.PlayerToReplace.PositionMask;
    this.Age = transferTarget.PlayerToReplace.Age;
    this.PositionInFormation = transferTarget.PositionInFormation;
  }
}
