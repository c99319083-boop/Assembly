// Decompiled with JetBrains decompiler
// Type: ManagerAwardTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class ManagerAwardTbl : DataServiceTbl
{
  internal ManagerAwardTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ManagerAwardRec>();
    this.Command.CreateInsertCommand("ManagerAwardRec (SeasonId, AwardType, Month, CompetitionId, ManagerId, ClubId");
  }

  internal void AddMonthAward(
    string seasonId,
    AwardType type,
    int month,
    CompetitionID competitionId,
    int managerId,
    short clubId)
  {
    this.Command.AddRow((object) seasonId, (object) (int) type, (object) month, (object) (int) competitionId, (object) managerId, (object) clubId);
  }

  internal ManagerAwardContainer GetLeagueMonthAward(eLeagueDataId Id, string seasonId, int month)
  {
    ManagerAwardRec managerAwardRec = this.dbConnection.Table<ManagerAwardRec>().Where((Expression<Func<ManagerAwardRec, bool>>) (item => item.CompetitionId == (int) Id && item.AwardType == 17 && item.SeasonId == seasonId && item.Month == month)).FirstOrDefault();
    return managerAwardRec != null ? this.Map(managerAwardRec) : (ManagerAwardContainer) null;
  }

  internal ManagerAwardContainer GetLeagueManagerOfTheSeasonAward(eLeagueDataId Id, string seasonId)
  {
    ManagerAwardRec managerAwardRec = this.dbConnection.Table<ManagerAwardRec>().Where((Expression<Func<ManagerAwardRec, bool>>) (item => item.CompetitionId == (int) Id && item.AwardType == 18 && item.SeasonId == seasonId)).FirstOrDefault();
    return managerAwardRec != null ? this.Map(managerAwardRec) : (ManagerAwardContainer) null;
  }

  internal List<ManagerAwardContainer> GetAwardsForManager(int managerId)
  {
    TableQuery<ManagerAwardRec> tableQuery = this.dbConnection.Table<ManagerAwardRec>().Where((Expression<Func<ManagerAwardRec, bool>>) (item => item.ManagerId == managerId));
    List<ManagerAwardContainer> awardsForManager = new List<ManagerAwardContainer>(tableQuery.Count());
    foreach (ManagerAwardRec managerAwardRec in tableQuery)
      awardsForManager.Add(this.Map(managerAwardRec));
    return awardsForManager;
  }

  private ManagerAwardContainer Map(ManagerAwardRec managerAwardRec)
  {
    return new ManagerAwardContainer()
    {
      ManagerId = managerAwardRec.ManagerId,
      ClubId = managerAwardRec.ClubId,
      AwardType = (AwardType) managerAwardRec.AwardType,
      Month = managerAwardRec.Month,
      SeasonID = managerAwardRec.SeasonId,
      CompId = managerAwardRec.CompetitionId
    };
  }
}
