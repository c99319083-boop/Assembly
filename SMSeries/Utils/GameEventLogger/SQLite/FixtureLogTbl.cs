// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FixtureLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FixtureLogTbl : DataServiceTbl
{
  public FixtureLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<FixtureLogRec>();
    this.Command.CreateInsertCommand("FixtureLogRec (Date, seasonId, countryId, competitionType, competitionId,\r\n\t\t\t\t\t\t\t\t\tisViewMatch, homeClubId, awayClubId, stadiumId, attendance, manofmatch, homeScore, awayScore,\r\n\t\t\t\t\t\t\t\t\thomeLeg1Score, awayLeg1Score, homePenalty, awayPenalty, homePossession, awayPossession,\r\n\t\t\t\t\t\t\t\t\thomeShotsongoal, awayShotsongoal, homeShotsontarget, awayShotsontarget, homeCorners, awayCorners,\r\n\t\t\t\t\t\t\t\t\thomeFormationId, awayFormationId, homeGkRating, awayGkRating, homeDefRating, awayDefRating,\r\n\t\t                            homeMidRating, awayMidRating, homeAttRating, awayAttRating");
  }

  public void AddItem(Fixture fixture)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    int num5 = 0;
    int num6 = 0;
    int num7 = 0;
    int num8 = 0;
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) (int) fixture.countryid, (object) (int) fixture.competitiontype, (object) false, (object) fixture.HomeTeamID, (object) fixture.AwayTeamID, (object) fixture.stadiumid, (object) fixture.attendance, (object) fixture.leg1Score[0], (object) fixture.leg1Score[1], (object) fixture.homeScore, (object) fixture.awayScore, (object) fixture.homePenalty, (object) fixture.awayPenalty, (object) fixture.manofmatch, (object) fixture.fixtureClubs[0].possession, (object) fixture.fixtureClubs[1].possession, (object) fixture.fixtureClubs[0].shotsongoal, (object) fixture.fixtureClubs[1].shotsongoal, (object) fixture.fixtureClubs[0].shotsontarget, (object) fixture.fixtureClubs[1].shotsontarget, (object) fixture.fixtureClubs[0].corners, (object) fixture.fixtureClubs[0].corners, (object) fixture.fixtureClubs[0].formationId, (object) fixture.fixtureClubs[1].formationId, (object) num1, (object) num2, (object) num3, (object) num4, (object) num5, (object) num6, (object) num7, (object) num8);
  }
}
