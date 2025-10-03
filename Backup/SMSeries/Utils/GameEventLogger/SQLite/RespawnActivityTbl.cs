// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.RespawnActivityTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class RespawnActivityTbl : DataServiceTbl
{
  public RespawnActivityTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<RespawnActivityRec>();
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(int playerId, short clubId, bool removing)
  {
    PlayerData playerData = Game.playerData(playerId);
    RespawnActivityRec respawnActivityRec = new RespawnActivityRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      PlayerId = playerId,
      PlayerName = playerData.ShortName,
      Age = playerData.Age,
      DateOfBirth = playerData.DateOfBirth.ToString("yy-MM-dd"),
      Position = (int) playerData.PrimaryRole,
      Skill = (int) playerData.RatingQuick,
      Potential = (int) playerData.SupposedPotential,
      Removing = removing
    };
    respawnActivityRec.ClubName = clubId == (short) -1 ? "Retired" : Game.instance.g_ClubData[(int) clubId].Name;
    this.dbConnection.Insert((object) respawnActivityRec);
  }
}
