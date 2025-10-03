// Decompiled with JetBrains decompiler
// Type: FixtureGoalEventTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureGoalEventTbl : DataServiceTbl
{
  public FixtureGoalEventTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command = new SQLiteCommand(this.dbConnection);
    this.Command.CreateInsertCommand("FixtureGoalEvent (FixtureId, CompetitionId, EventType, PlayerId, Time");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureGoalEvent>();

  public IEnumerable<FixtureGoalEvent> GetAllForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureGoalEvent>) this.dbConnection.Table<FixtureGoalEvent>().Where((Expression<Func<FixtureGoalEvent, bool>>) (x => x.FixtureId == fixtureId));
  }

  public void Add(List<Goal> goals, int fixtureId, int competitionId)
  {
    foreach (Goal goal in goals)
      this.Command.AddRow((object) fixtureId, (object) competitionId, (object) goal.type, (object) goal.playerid, (object) goal.time);
  }

  public void Restore(List<Goal> goal, int fixtureId)
  {
    foreach (FixtureGoalEvent fixtureGoalEvent in this.GetAllForFixture(fixtureId))
    {
      List<Goal> goalList = goal;
      Goal goal1 = new Goal();
      goal1.playerid = fixtureGoalEvent.PlayerId;
      goal1.time = fixtureGoalEvent.Time;
      goal1.type = fixtureGoalEvent.EventType;
      goalList.Add(goal1);
    }
  }
}
