// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnedLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnedLogTbl : DataServiceTbl
{
  public PlayerRespawnedLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerRespawnedLogRec>();
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public void AddItem(int playerId, int origPlayerId, RespawnReason reason)
  {
    PlayerData playerData1 = Game.playerData(playerId);
    PlayerData playerData2 = Game.playerData(origPlayerId);
    PlayerRespawnedLogRec playerRespawnedLogRec = new PlayerRespawnedLogRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      PlayerId = playerId,
      PlayerName = playerData1.ShortName,
      Nationality = CountryData.GetName(playerData1.CountryDataId),
      Age = playerData1.Age,
      DateOfBirth = playerData1.DateOfBirth.ToString("yy-MM-dd"),
      Position = (int) playerData1.PrimaryRole,
      Skill = (int) playerData1.RatingQuick,
      Potential = (int) playerData1.SupposedPotential,
      Reason = reason.ToString(),
      OrigPlayerId = origPlayerId,
      OrigPlayerName = playerData2.ShortName,
      OrigNationality = CountryData.GetName(playerData2.CountryDataId),
      OrigAge = playerData2.Age,
      OrigDateOfBirth = playerData2.DateOfBirth.ToString("yy-MM-dd"),
      OrigPosition = (int) playerData2.PrimaryRole,
      OrigSkill = (int) playerData2.RatingQuick,
      OrigPotential = (int) playerData2.SupposedPotential
    };
    if (playerData1.HasClub)
      playerRespawnedLogRec.ClubName = playerData1.ClubData.Name;
    if (playerData2.HasClub)
      playerRespawnedLogRec.OrigClubName = Game.instance.g_ClubData[(int) playerData2.ClubId].Name;
    this.dbConnection.Insert((object) playerRespawnedLogRec);
  }
}
