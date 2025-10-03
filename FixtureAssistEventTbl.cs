// Decompiled with JetBrains decompiler
// Type: FixtureAssistEventTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureAssistEventTbl : DataServiceTbl
{
  public FixtureAssistEventTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("FixtureAssistEventRec (FixtureId, CompetitionId, EventType, PlayerId, Time");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureAssistEventRec>();

  public IEnumerable<FixtureAssistEventRec> GetAllForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureAssistEventRec>) this.dbConnection.Table<FixtureAssistEventRec>().Where((Expression<Func<FixtureAssistEventRec, bool>>) (x => x.FixtureId == fixtureId));
  }

  public void Add(List<Assist> assists, int fixtureId, int competitionId)
  {
    foreach (Assist assist in assists)
      this.Command.AddRow((object) fixtureId, (object) competitionId, (object) assist.type, (object) assist.playerid, (object) assist.time);
  }

  public void Restore(List<Assist> assist, int fixtureId)
  {
    foreach (FixtureAssistEventRec fixtureAssistEventRec in this.GetAllForFixture(fixtureId))
    {
      List<Assist> assistList = assist;
      Assist assist1 = new Assist();
      assist1.playerid = fixtureAssistEventRec.PlayerId;
      assist1.time = fixtureAssistEventRec.Time;
      assist1.type = fixtureAssistEventRec.EventType;
      assistList.Add(assist1);
    }
  }
}
