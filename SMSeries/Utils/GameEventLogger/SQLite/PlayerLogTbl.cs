// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerLogTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  [Conditional("LOG_PLAYER")]
  public void CreateTable() => this.dbConnection.CreateTable<PlayerLogRec>();

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData)
  {
    this.dbConnection.Insert((object) new PlayerLogRec()
    {
      ClubId = (int) playerData.ClubId,
      TierId = 0,
      PlayerId = playerData.Id,
      PlayerName = playerData.ShortName,
      NationalityName = Game.instance.g_CountryData[(int) playerData.CountryDataId].Name,
      Age = playerData.Age,
      Position = (int) playerData.PrimaryRole,
      Skill = (int) playerData.RatingQuick,
      Potential = (int) playerData.SupposedPotential
    });
  }
}
