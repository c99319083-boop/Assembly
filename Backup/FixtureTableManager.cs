// Decompiled with JetBrains decompiler
// Type: FixtureTableManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class FixtureTableManager
{
  internal FixtureDisciplinaryEventTbl fixtureDisciplinaryEventTbl { get; set; }

  internal FixtureSubstitutionEventTbl fixtureSubstitutionEventTbl { get; set; }

  internal FixtureGoalEventTbl fixtureGoalEventTbl { get; set; }

  internal FixtureAssistEventTbl fixtureAssistEventTbl { get; set; }

  internal FixtureTbl fixtureTbl { get; set; }

  internal FixtureClubTbl fixtureClubTbl { get; set; }

  internal FixtureClubStatsTbl fixtureClubStatsTbl { get; set; }

  internal void AddToSql(Fixture fixture)
  {
    fixture.FixtureDbRecordId = this.fixtureTbl.AddItem(fixture);
    int competitionId = (int) fixture.CompetitionID;
    fixture.fixtureClubs[0].AddToSQL(fixture.FixtureDbRecordId, competitionId);
    fixture.fixtureClubs[1].AddToSQL(fixture.FixtureDbRecordId, competitionId);
    this.fixtureGoalEventTbl.Add(fixture.goal, fixture.FixtureDbRecordId, competitionId);
    this.fixtureAssistEventTbl.Add(fixture.assist, fixture.FixtureDbRecordId, competitionId);
    this.fixtureDisciplinaryEventTbl.Add(fixture);
    this.fixtureSubstitutionEventTbl.Add(fixture.sub, fixture.FixtureDbRecordId, competitionId);
  }

  internal void AddFixtureClubToSQL(FixtureClub fixtureClub, int fixtureId, int competitionId)
  {
    this.fixtureClubTbl.AddItem(fixtureClub, fixtureId, competitionId);
    this.fixtureClubStatsTbl.AddItem(fixtureClub, fixtureId, competitionId);
  }

  internal void RestoreEvents(Fixture fixture)
  {
    this.fixtureGoalEventTbl.Restore(fixture.goal, fixture.FixtureDbRecordId);
    this.fixtureAssistEventTbl.Restore(fixture.assist, fixture.FixtureDbRecordId);
    this.fixtureDisciplinaryEventTbl.Restore(fixture);
    this.fixtureSubstitutionEventTbl.Restore(fixture.sub, fixture.FixtureDbRecordId);
  }

  internal void OpenTables(SQLiteConnection connection)
  {
    this.fixtureTbl = new FixtureTbl(connection);
    this.fixtureClubTbl = new FixtureClubTbl(connection);
    this.fixtureClubStatsTbl = new FixtureClubStatsTbl(connection);
    this.fixtureDisciplinaryEventTbl = new FixtureDisciplinaryEventTbl(connection);
    this.fixtureSubstitutionEventTbl = new FixtureSubstitutionEventTbl(connection);
    this.fixtureGoalEventTbl = new FixtureGoalEventTbl(connection);
    this.fixtureAssistEventTbl = new FixtureAssistEventTbl(connection);
  }

  internal void EndOfSeason(SQLiteConnection connection)
  {
    this.DeleteFixtureTables(connection);
    this.CreateTables();
  }

  internal void CreateTables()
  {
    this.fixtureTbl.CreateTable();
    this.fixtureClubTbl.CreateTable();
    this.fixtureClubStatsTbl.CreateTable();
    this.fixtureDisciplinaryEventTbl.CreateTable();
    this.fixtureSubstitutionEventTbl.CreateTable();
    this.fixtureGoalEventTbl.CreateTable();
    this.fixtureAssistEventTbl.CreateTable();
  }

  private void DeleteFixtureTables(SQLiteConnection connection)
  {
    connection.DropTable<FixtureRec>();
    connection.DropTable<FixtureClubRec>();
    connection.DropTable<FixtureClubStatsRec>();
    connection.DropTable<FixtureDisciplinaryEventRec>();
    connection.DropTable<FixtureSubstitutionEventRec>();
    connection.DropTable<FixtureGoalEvent>();
    connection.DropTable<FixtureAssistEventRec>();
  }

  internal void OpenAndCreateTables(SQLiteConnection dbConnection)
  {
    this.OpenTables(dbConnection);
    this.CreateTables();
  }
}
