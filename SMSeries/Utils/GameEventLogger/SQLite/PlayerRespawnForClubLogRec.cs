// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnForClubLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnForClubLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Date { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public int LeagueId { get; set; }

  public string LeagueName { get; set; }

  public int AssociationId { get; set; }

  public string AssociationName { get; set; }

  public int NationalityId { get; set; }

  public string Nationality { get; set; }

  public string DateOfBirth { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public string Reason { get; set; }

  [Conditional("LOG_PLAYER_RESPAWN")]
  internal void SetClubInformation()
  {
    if (this.ClubId == -1)
      return;
    Club club = Game.clubData((short) this.ClubId);
    this.ClubName = club.Name;
    this.LeagueId = (int) club.LeagueID;
    this.LeagueName = LeagueData.GetName(club.LeagueID);
    this.AssociationId = (int) club.AssociationId;
    this.AssociationName = CountryData.GetName(club.AssociationId);
  }
}
