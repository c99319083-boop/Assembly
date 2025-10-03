// Decompiled with JetBrains decompiler
// Type: BestTeamAwardTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class BestTeamAwardTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private const int SeasonAward = 0;

  public void CreateTable() => this.dbConnection.CreateTable<BestTeamAwardRec>();

  public void AddSeason(
    string _SeasonId,
    CompetitionID _CompetitionId,
    eCompetitionType _CompetitionType,
    BestTeamDictionary _Team)
  {
    this.Add(_SeasonId, 0, _CompetitionId, _CompetitionType, _Team);
  }

  public void Add(
    string _SeasonId,
    int _Month,
    CompetitionID _CompetitionId,
    eCompetitionType _CompetitionType,
    BestTeamDictionary _Team)
  {
    BestTeamAwardRec bestTeamAwardRec = new BestTeamAwardRec()
    {
      SeasonId = _SeasonId,
      MonthId = _Month,
      CompetitionId = (int) _CompetitionId,
      CompetitionType = (int) _CompetitionType
    };
    bestTeamAwardRec.PackPlayers(_Team);
    this.dbConnection.Insert((object) bestTeamAwardRec);
  }

  public PlayerForBestTeamList SeasonAwards(
    string seasonId,
    CompetitionID _CompetitionId,
    eCompetitionType _CompetitionType)
  {
    return this.BuildBestTeamList((IEnumerable<BestTeamAwardRec>) this.dbConnection.Table<BestTeamAwardRec>().Where((Expression<Func<BestTeamAwardRec, bool>>) (x => x.SeasonId == seasonId && x.MonthId == 0 && x.CompetitionId == (int) _CompetitionId && x.CompetitionType == (int) _CompetitionType)));
  }

  public PlayerForBestTeamList MonthAwards(
    string seasonId,
    int _Month,
    eLeagueDataId _CompetitionId,
    eCompetitionType _CompetitionType)
  {
    return this.BuildBestTeamList((IEnumerable<BestTeamAwardRec>) this.dbConnection.Table<BestTeamAwardRec>().Where((Expression<Func<BestTeamAwardRec, bool>>) (x => x.SeasonId == seasonId && x.MonthId == _Month && x.CompetitionId == (int) _CompetitionId && x.CompetitionType == (int) _CompetitionType)));
  }

  private PlayerForBestTeamList BuildBestTeamList(IEnumerable<BestTeamAwardRec> list)
  {
    PlayerForBestTeamList teamList = new PlayerForBestTeamList();
    foreach (BestTeamAwardRec bestTeamAwardRec in list)
      bestTeamAwardRec.UnpackPlayers(teamList);
    return teamList;
  }
}
