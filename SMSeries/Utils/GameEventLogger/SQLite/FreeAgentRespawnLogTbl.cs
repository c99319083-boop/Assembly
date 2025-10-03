// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FreeAgentRespawnLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FreeAgentRespawnLogTbl : DataServiceTbl
{
  public FreeAgentRespawnLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<FreeAgentRespawnLogRec>();
    this.Command.CreateInsertCommand("FreeAgentRespawnLogRec (Date, IsRespawn, ClubName, SquadSize, PlayerId,\r\n\t\t\t\t\t\t\t\t\tPlayerName, Nationality, Age, Position, Skill, Potential, Association, Competition");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(int playerId, EmergencySigningType isRespawn = EmergencySigningType.Respawn)
  {
    PlayerData playerData = Game.playerData(playerId);
    Club club = Game.instance.g_ClubData[(int) playerData.ClubId];
    string[] strArray = new string[3]
    {
      "FreeAgent",
      "BoughtPlayer",
      "Respawn"
    };
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) strArray[(int) isRespawn], (object) club.Name, (object) club.squad.Count, (object) playerData.Id, (object) playerData.ShortName, (object) playerData.CountryDataId.ToString(), (object) playerData.Age, (object) Player.GetGenericPositionMask(playerData.Id), (object) playerData.RatingQuick, (object) playerData.SupposedPotential, (object) CountryData.GetName(club.AssociationId), (object) LeagueData.GetName(club.LeagueID));
  }
}
