// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnEmergencyForClubLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnEmergencyForClubLogTbl : DataServiceTbl
{
  public PlayerRespawnEmergencyForClubLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerRespawnEmergencyForClubLogRec>();
    this.Command.CreateInsertCommand("PlayerRespawnEmergencyForClubLogRec (Date, AssociationName, ClubId, ClubName,\r\n\t\t\t\t\t\t\t\t\tSquad, LeagueName, PlayerId, PlayerName, Nationality, DateOfBirth, Age, Position,\r\n\t\t\t\t\t\t\t\t\tSkill, Potential, Reason");
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public void AddItem(int playerId, int reason)
  {
    PlayerData playerData = Game.playerData(playerId);
    Club club = Game.clubData(playerData.ClubId);
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) CountryData.GetName(club.AssociationId), (object) reason, (object) playerData.ClubId, (object) playerId, (object) club.squad.Count, (object) playerData.ShortName, (object) playerData.Age, (object) CountryData.GetName(playerData.CountryDataId), (object) playerData.DateOfBirth.ToString("yy-MM-dd"), (object) (int) playerData.PrimaryRole, (object) playerData.RatingQuick, (object) playerData.SupposedPotential, (object) club.Name, (object) LeagueData.GetName(club.LeagueID));
  }
}
