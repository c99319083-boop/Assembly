// Decompiled with JetBrains decompiler
// Type: FixtureDisciplinaryEventTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureDisciplinaryEventTbl : DataServiceTbl
{
  public FixtureDisciplinaryEventTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("FixtureDisciplinaryEventRec (FixtureId, CompetitionId, EventType, PlayerId, Time");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureDisciplinaryEventRec>();

  public IEnumerable<FixtureDisciplinaryEventRec> GetAllForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureDisciplinaryEventRec>) this.dbConnection.Table<FixtureDisciplinaryEventRec>().Where((Expression<Func<FixtureDisciplinaryEventRec, bool>>) (x => x.FixtureId == fixtureId));
  }

  public void Add(Fixture fixture)
  {
    foreach (FixtureEvent fixtureEvent in fixture.yellow)
      this.Command.AddRow((object) fixture.FixtureDbRecordId, (object) (int) fixture.CompetitionID, (object) 0, (object) fixtureEvent.playerid, (object) fixtureEvent.time);
    foreach (FixtureEvent fixtureEvent in fixture.red)
      this.Command.AddRow((object) fixture.FixtureDbRecordId, (object) (int) fixture.CompetitionID, (object) 1, (object) fixtureEvent.playerid, (object) fixtureEvent.time);
  }

  public void Restore(Fixture fixture)
  {
    foreach (FixtureDisciplinaryEventRec disciplinaryEventRec in this.GetAllForFixture(fixture.FixtureDbRecordId))
    {
      if (disciplinaryEventRec.EventType == 0)
        fixture.yellow.Add(new FixtureEvent()
        {
          playerid = disciplinaryEventRec.PlayerId,
          time = disciplinaryEventRec.Time
        });
      else
        fixture.red.Add(new FixtureEvent()
        {
          playerid = disciplinaryEventRec.PlayerId,
          time = disciplinaryEventRec.Time
        });
    }
  }
}
