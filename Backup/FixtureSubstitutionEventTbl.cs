// Decompiled with JetBrains decompiler
// Type: FixtureSubstitutionEventTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureSubstitutionEventTbl : DataServiceTbl
{
  public FixtureSubstitutionEventTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("FixtureSubstitutionEventRec (competitionId, fixtureId, playerOnId, playerOffId, subTime");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureSubstitutionEventRec>();

  public IEnumerable<FixtureSubstitutionEventRec> GetAllForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureSubstitutionEventRec>) this.dbConnection.Table<FixtureSubstitutionEventRec>().Where((Expression<Func<FixtureSubstitutionEventRec, bool>>) (x => x.fixtureId == fixtureId));
  }

  public void Add(List<Sub> subList, int fixtureId, int competitionId)
  {
    foreach (Sub sub in subList)
      this.Command.AddRow((object) fixtureId, (object) competitionId, (object) sub.playeronid, (object) sub.playeroffid, (object) sub.time);
  }

  public void Restore(List<Sub> subList, int fixtureId)
  {
    foreach (FixtureSubstitutionEventRec substitutionEventRec in this.GetAllForFixture(fixtureId))
      subList.Add(new Sub()
      {
        playeronid = substitutionEventRec.playerOnId,
        playeroffid = substitutionEventRec.playerOffId,
        time = substitutionEventRec.subTime
      });
  }
}
