// Decompiled with JetBrains decompiler
// Type: FixtureClubStatsTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureClubStatsTbl : DataServiceTbl
{
  public FixtureClubStatsTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("FixtureClubStatsRec (fixtureId, competitionId, ClubId, managerId, possession,\r\n\t\t\t\t\t\t\t\t\tshotsongoal, shotsontarget, corners, formationId");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureClubStatsRec>();

  public IEnumerable<FixtureClubStatsRec> GetClubStatsRecsForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureClubStatsRec>) this.dbConnection.Table<FixtureClubStatsRec>().Where((Expression<Func<FixtureClubStatsRec, bool>>) (x => x.fixtureId == fixtureId));
  }

  public void AddItem(FixtureClub fixtureClub, int fixtureId, int competitionId)
  {
    this.Command.AddRow((object) fixtureId, (object) competitionId, (object) fixtureClub.clubId, (object) fixtureClub.managerId, (object) fixtureClub.possession, (object) fixtureClub.shotsongoal, (object) fixtureClub.shotsontarget, (object) fixtureClub.corners, (object) fixtureClub.formationId);
  }
}
