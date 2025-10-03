// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerInjuryLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerInjuryLogTbl : DataServiceTbl
{
  public PlayerInjuryLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerInjuryLogRec>();
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(int playerID, DateTime _endDate, int _type)
  {
    PlayerData playerData = Game.playerData(playerID);
    this.dbConnection.Insert((object) new PlayerInjuryLogRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      InjuryEndDate = _endDate.ToString("yy-MM-dd"),
      DateOfBirth = playerData.DateOfBirth.ToString("yy-MM-dd"),
      Age = playerData.Age,
      PlayerId = playerID,
      PlayerName = playerData.ShortName,
      ClubName = Club.GetName(playerData.ClubId),
      Position = (int) playerData.PrimaryRole,
      Skill = (int) playerData.RatingQuick,
      InjuryType = _type
    });
  }
}
