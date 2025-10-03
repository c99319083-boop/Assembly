// Decompiled with JetBrains decompiler
// Type: PlayerAwardTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class PlayerAwardTbl : DataServiceTbl
{
  public PlayerAwardTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerAwardRec>();
    this.Command.CreateInsertCommand("PlayerAwardRec (AwardType, SeasonId, Month, CompetitionType, CompetitionId,\r\n\t\t                            PlayerId, ClubId, AverageRating, Goals, CleanSheets");
  }

  public void AddMonthAward(
    int playerID,
    float averageRating,
    AwardType type,
    int month,
    eCompetitionType competitionType,
    CompetitionID competitionID)
  {
    this.Command.AddRow((object) (int) type, (object) Game.instance.g_season.SeasonID, (object) month, (object) (int) competitionType, (object) (int) competitionID, (object) playerID, (object) Game.playerData(playerID).ClubId, (object) averageRating, (object) 0, (object) 0);
  }

  public void AddSeasonAward(
    int playerID,
    AwardType type,
    eCompetitionType competitionType,
    CompetitionID competitionId,
    float averageRating,
    short goals,
    short cleanSheets)
  {
    int num = Game.instance.CurrentDate.Month - 1;
    if (num == 0)
      num = 12;
    this.Command.AddRow((object) (int) type, (object) Game.instance.g_season.SeasonID, (object) num, (object) (int) competitionType, (object) (int) competitionId, (object) playerID, (object) Game.playerData(playerID).ClubId, (object) averageRating, (object) goals, (object) cleanSheets);
  }

  public List<PlayerAwardContainer> GetCurrentSeasonAwards(int playerId, string seasonId)
  {
    IEnumerable<PlayerAwardRec> list = (IEnumerable<PlayerAwardRec>) this.dbConnection.Table<PlayerAwardRec>().Where((Expression<Func<PlayerAwardRec, bool>>) (x => x.PlayerId == playerId && x.SeasonId == seasonId)).ToList<PlayerAwardRec>();
    foreach (PlayerAwardRec playerAwardRec in list)
    {
      int awardType = playerAwardRec.AwardType;
    }
    return PlayerAwardTbl.ToList(list);
  }

  public List<PlayerAwardContainer> GetLeagueMonthAwards(
    eLeagueDataId competitionId,
    eCompetitionType competitionType,
    string seasonId,
    int month)
  {
    return PlayerAwardTbl.ToList((IEnumerable<PlayerAwardRec>) this.dbConnection.Table<PlayerAwardRec>().Where((Expression<Func<PlayerAwardRec, bool>>) (item => item.CompetitionId == (int) competitionId && item.CompetitionType == (int) competitionType && item.SeasonId == seasonId && item.Month == month)).ToList<PlayerAwardRec>());
  }

  public AwardsContainerList GetSeasonAward(AwardType award, string seasonId)
  {
    return PlayerAwardTbl.ToList50((IEnumerable<PlayerAwardRec>) this.dbConnection.Table<PlayerAwardRec>().Where((Expression<Func<PlayerAwardRec, bool>>) (item => item.AwardType == (int) award && item.SeasonId == seasonId)).ToList<PlayerAwardRec>());
  }

  public AwardsContainerList GetLeagueSeasonAward(AwardType award, string seasonId, int leagueId)
  {
    return PlayerAwardTbl.ToList50((IEnumerable<PlayerAwardRec>) this.dbConnection.Table<PlayerAwardRec>().Where((Expression<Func<PlayerAwardRec, bool>>) (item => item.AwardType == (int) award && item.SeasonId == seasonId && item.CompetitionId == leagueId)).ToList<PlayerAwardRec>());
  }

  private static List<PlayerAwardContainer> ToList(IEnumerable<PlayerAwardRec> list)
  {
    return list.Select<PlayerAwardRec, PlayerAwardContainer>((Func<PlayerAwardRec, PlayerAwardContainer>) (awardRec => new PlayerAwardContainer()
    {
      playerId = awardRec.PlayerId,
      awardType = (AwardType) awardRec.AwardType,
      clubId = awardRec.ClubId,
      month = awardRec.Month,
      seasonID = awardRec.SeasonId,
      compType = awardRec.CompetitionType,
      compId = awardRec.CompetitionId
    })).ToList<PlayerAwardContainer>();
  }

  private static AwardsContainerList ToList50(IEnumerable<PlayerAwardRec> list)
  {
    AwardsContainerList list50 = new AwardsContainerList();
    foreach (PlayerAwardRec playerAwardRec in list)
      list50.Add(new AwardsContainer()
      {
        playerid = playerAwardRec.PlayerId,
        clubid = playerAwardRec.ClubId
      });
    return list50;
  }

  public AwardsContainerList LastSeasonsAwardWinners(string seasonId)
  {
    return PlayerAwardTbl.ToList50((IEnumerable<PlayerAwardRec>) this.dbConnection.Table<PlayerAwardRec>().Where((Expression<Func<PlayerAwardRec, bool>>) (item => (item.AwardType == 11 || item.AwardType == 13 || item.AwardType == 12 || item.AwardType == 14) && item.SeasonId == seasonId)).ToList<PlayerAwardRec>());
  }

  public void RemoveRunnersUp()
  {
    TableQuery<PlayerAwardRec> tableQuery = this.dbConnection.Table<PlayerAwardRec>();
    Expression<Func<PlayerAwardRec, bool>> predExpr = (Expression<Func<PlayerAwardRec, bool>>) (item => item.AwardType == 13 || item.AwardType == 14);
    foreach (object objectToDelete in (IEnumerable<PlayerAwardRec>) tableQuery.Where(predExpr))
      this.dbConnection.Delete(objectToDelete);
  }
}
