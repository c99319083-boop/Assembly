// Decompiled with JetBrains decompiler
// Type: FixtureTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureTbl : DataServiceTbl
{
  public FixtureTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command = new SQLiteCommand(this.dbConnection);
    this.Command.CreateInsertCommand("FixtureRec (time, isPlayed, countryId, competitionType, competitionId, homeClubId, awayClubId, stadiumId, attendance, homeLeg1Score, awayLeg1Score, homeScore, awayScore, homePenalty, awayPenalty, manofmatch");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureRec>();

  public int AddItem(Fixture fixture)
  {
    this.Command.AddRow((object) fixture.Time, (object) fixture.isPlayed, (object) (int) fixture.countryid, (object) (int) fixture.competitiontype, (object) (int) fixture.CompetitionID, (object) fixture.TeamIDs[0], (object) fixture.TeamIDs[1], (object) fixture.stadiumid, (object) fixture.attendance, (object) fixture.leg1Score[0], (object) fixture.leg1Score[1], (object) fixture.homeScore, (object) fixture.awayScore, (object) fixture.homePenalty, (object) fixture.awayPenalty, (object) fixture.manofmatch);
    return (int) SQLite3.LastInsertRowid(this.dbConnection.Handle);
  }

  public void RemoveAllForCompetitionId(int competitionId)
  {
    TableQuery<FixtureRec> tableQuery = this.dbConnection.Table<FixtureRec>();
    Expression<Func<FixtureRec, bool>> predExpr = (Expression<Func<FixtureRec, bool>>) (x => x.competitionId == competitionId);
    foreach (FixtureRec fixtureRec in (IEnumerable<FixtureRec>) tableQuery.Where(predExpr))
      this.dbConnection.Delete<FixtureRec>((object) fixtureRec.Id);
  }

  public int GetFixtureRecIdForFixture(
    DateTime time,
    int competitionId,
    short homeClubId,
    short awayClubId)
  {
    int fixtureRecIdForFixture = -1;
    TableQuery<FixtureRec> tableQuery = this.dbConnection.Table<FixtureRec>();
    Expression<Func<FixtureRec, bool>> predExpr = (Expression<Func<FixtureRec, bool>>) (x => x.time == time);
    foreach (FixtureRec fixtureRec in tableQuery.Where(predExpr))
    {
      if (fixtureRec.competitionId == competitionId && (int) fixtureRec.homeClubId == (int) homeClubId && (int) fixtureRec.awayClubId == (int) awayClubId)
      {
        fixtureRecIdForFixture = fixtureRec.Id;
        break;
      }
    }
    return fixtureRecIdForFixture;
  }

  public IEnumerable<FixtureRec> GetFixtureRecsForDate(DateTime time)
  {
    return (IEnumerable<FixtureRec>) this.dbConnection.Table<FixtureRec>().Where((Expression<Func<FixtureRec, bool>>) (x => x.time == time));
  }

  public IEnumerable<FixtureRec> GetFixtureRecsForClub(short clubId)
  {
    return (IEnumerable<FixtureRec>) this.dbConnection.Table<FixtureRec>().Where((Expression<Func<FixtureRec, bool>>) (x => (int) x.homeClubId == (int) clubId || (int) x.awayClubId == (int) clubId));
  }
}
