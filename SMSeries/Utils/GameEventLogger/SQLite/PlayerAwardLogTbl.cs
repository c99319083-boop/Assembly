// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerAwardLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerAwardLogTbl : DataServiceTbl
{
  public PlayerAwardLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerAwardLogRec>();
    this.Command.CreateInsertCommand("PlayerAwardLogRec (Date, SeasonId, AwardType, Association, Month,\r\n\t\t\t\t\t\t\t\t\tCompetitionType, CompetitionId, PlayerId, PlayerName, PlayerAge, ClubId, ClubName,\r\n\t\t\t\t\t\t\t\t\tGames, AverageRating, Goals, CleanSheets");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerAwardLogRec record) => record.AddItem(this.Command);

  [Conditional("LOG_PLAYER")]
  public void AddSeasonAward(
    PlayerData playerData,
    AwardType type,
    string associationName,
    int competitionType,
    int competitionId,
    int games,
    float avgRating,
    short goals,
    short cleanSheets)
  {
    int num = Game.instance.CurrentDate.Month - 1;
    if (num == 0)
      num = 12;
    string str = "";
    if (!playerData.IsFreeAgent)
      str = playerData.ClubData.Name;
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) Game.instance.g_season.SeasonID, (object) (int) type, (object) associationName, (object) num, (object) competitionType, (object) competitionId, (object) playerData.Id, (object) playerData.Name, (object) playerData.Age, (object) playerData.ClubId, (object) str, (object) games, (object) avgRating, (object) goals, (object) cleanSheets);
  }

  public void AwardGoldenBoot(int winningPlayerId, ChosenLeague chosenLeague)
  {
    Game.playerData(winningPlayerId).CareerStats.CurrentLeagueStats(chosenLeague.LeagueDataID);
  }

  public void AwardLeaguePlaymaker(int winnerId, ChosenLeague chosenLeague)
  {
    Game.playerData(winnerId).CareerStats.CurrentLeagueStats(chosenLeague.LeagueDataID);
  }
}
