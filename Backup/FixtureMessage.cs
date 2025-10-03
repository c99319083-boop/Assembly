// Decompiled with JetBrains decompiler
// Type: FixtureMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class FixtureMessage
{
  public DateTime Date { get; set; }

  public short homeClubId { get; set; } = -1;

  public short awayClubId { get; set; } = -1;

  public eCompetitionType competitiontype { get; set; }

  public CompetitionID competitionid { get; set; }

  public CountryAssociationID countryid { get; set; } = CountryAssociationID.NoAssociation;

  public int stadiumid { get; set; }

  public byte homeScore { get; set; }

  public byte awayScore { get; set; }

  public short homePenalties { get; set; }

  public short awayPenalties { get; set; }

  public FixtureMessage()
  {
  }

  public FixtureMessage(Fixture fixture)
  {
    this.Date = fixture.Time;
    this.homeClubId = fixture.HomeTeamID;
    this.awayClubId = fixture.AwayTeamID;
    this.competitiontype = fixture.competitiontype;
    this.competitionid = fixture.CompetitionID;
    this.countryid = fixture.countryid;
    this.stadiumid = fixture.stadiumid;
    this.homeScore = fixture.homeScore;
    this.awayScore = fixture.awayScore;
    this.homePenalties = fixture.homePenalties;
    this.awayPenalties = fixture.awayPenalties;
  }

  public Fixture GetFixtureObject()
  {
    List<FixtureSet> fixtureSetsInDateRange = Game.instance.g_season.Schedule.GetFixtureSetsInDateRange(this.Date, this.Date);
    Fixture fixtureObject = (Fixture) null;
    foreach (FixtureSet fixtureSet in fixtureSetsInDateRange)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if ((int) fixture.HomeTeamID == (int) this.homeClubId && (int) fixture.AwayTeamID == (int) this.awayClubId)
        {
          fixtureObject = fixture;
          break;
        }
      }
    }
    return fixtureObject;
  }
}
