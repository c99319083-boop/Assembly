// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnForClubLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnForClubLogTbl : DataServiceTbl
{
  public PlayerRespawnForClubLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerRespawnForClubLogRec>();
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public void AddItem(int playerId, RespawnReason reason)
  {
    PlayerData playerData = Game.playerData(playerId);
    this.dbConnection.Insert((object) new PlayerRespawnForClubLogRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      ClubId = (int) playerData.ClubId,
      PlayerId = playerId,
      PlayerName = playerData.ShortName,
      Age = playerData.Age,
      NationalityId = (int) playerData.CountryDataId,
      Nationality = CountryData.GetName(playerData.CountryDataId),
      DateOfBirth = playerData.DateOfBirth.ToString("yy-MM-dd"),
      Position = (int) playerData.PrimaryRole,
      Skill = (int) playerData.RatingQuick,
      Potential = (int) playerData.SupposedPotential,
      Reason = reason.ToString()
    });
  }
}
