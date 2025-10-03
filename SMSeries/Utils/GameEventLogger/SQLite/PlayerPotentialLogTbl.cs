// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerPotentialLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerPotentialLogTbl : DataServiceTbl
{
  public PlayerPotentialLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerPotentialLogRec>();
    this.Command.CreateInsertCommand("PlayerPotentialLogRec (PlayerDataId, PlayerName, Age, Rating, Potential, GeneratedPotential");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(int playerId)
  {
    PlayerData playerData = Game.playerData(playerId);
    this.Command.AddRow((object) playerData.WikiId, (object) playerData.ShortName, (object) playerData.Age, (object) playerData.Rating, (object) playerData.SupposedPotential, (object) playerData.GeneratedPotential);
  }
}
