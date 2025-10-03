// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerAgeLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerAgeLogTbl : DataServiceTbl
{
  public Dictionary<int, PlayerAgeLogRec> PlayerAgeRecs = new Dictionary<int, PlayerAgeLogRec>();

  public PlayerAgeLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerAgeLogRec>();
    this.Command.CreateInsertCommand("PlayerAgeLogRec (Season, Count, Age, Rating, Potential,\r\n\t\t\t\t\t\t\t\t\tGoalKeepers, Defenders, Midfielders, Attackers");
  }

  [Conditional("LOG_PLAYER")]
  public void Persist()
  {
    string seasonId = Game.instance.g_season.SeasonID;
    foreach (PlayerAgeLogRec playerAgeLogRec in this.PlayerAgeRecs.Values)
    {
      playerAgeLogRec.Season = seasonId;
      playerAgeLogRec.Rating /= playerAgeLogRec.Count;
      playerAgeLogRec.Potential /= playerAgeLogRec.Count;
      playerAgeLogRec.AddItem(this.Command);
    }
    this.PlayerAgeRecs.Clear();
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData)
  {
    int age = playerData.Age;
    if (this.PlayerAgeRecs.TryGetValue(age, out PlayerAgeLogRec _))
      return;
    PlayerAgeLogRec playerAgeLogRec = new PlayerAgeLogRec();
    this.PlayerAgeRecs.Add(age, playerAgeLogRec);
  }
}
