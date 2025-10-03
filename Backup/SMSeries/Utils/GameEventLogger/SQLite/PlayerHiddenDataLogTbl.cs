// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerHiddenDataLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerHiddenDataLogTbl : DataServiceTbl
{
  public PlayerHiddenDataLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerHiddenDataLogRec>();
    this.Command.CreateInsertCommand("PlayerHiddenDataLogRec (PlayerDataId, PlayerName, Age, Rating, Potential,\r\n\t\t                            GeneratedPotential, RGYBCode, Ambition, HandlingPressure");
  }

  [Conditional("LOG_PLAYER_CONCERNS")]
  public void AddItem(int playerId)
  {
    PlayerData playerData = Game.playerData(playerId);
    this.Command.AddRow((object) playerData.WikiId, (object) playerData.ShortName, (object) playerData.Age, (object) playerData.Rating, (object) playerData.SupposedPotential, (object) playerData.GeneratedPotential, (object) playerData.RGYBCode.ToString(), (object) playerData.AmbitionValue, (object) playerData.LoyaltyValue, (object) playerData.HandlingPressureValue);
  }
}
